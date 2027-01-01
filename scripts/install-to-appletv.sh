#!/usr/bin/env bash
# One-command Apple TV install for Cheddar & Cocoa (free Apple Personal Team).
#
# Pattern mirrors Ken's other local-device install scripts (BJJOOP Personal Team +
# xcodebuild -allowProvisioningUpdates + xcrun devicectl): quiet log file, one clear
# progress line, friendly preflight errors, automatic signing, find the paired Apple TV,
# install + launch.
#
# Usage (from repo root, on Ken's Mac):
#   ./scripts/install-to-appletv.sh
#
# One-time setup is documented in README.md and docs/FAMILY-PLAY-GUIDE.md.
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PROJ="$ROOT/unity/CheddarAndCocoa"
OUT_XCODE="$ROOT/unity/builds/tvos/CheddarAndCocoa-AppleTV"
DERIVED="$ROOT/unity/builds/tvos/DerivedData"
BUNDLE_ID="com.kennethchapman.cheddarandcocoa"
TEAM_ID="F5ZZA7DVR5"
APPLE_ID_HINT="kenneth.chapman@gmail.com"
LOG="${TMPDIR:-/tmp}/cheddar-appletv-install-$$.log"
: >"$LOG"

progress() { printf '▶ %s\n' "$*"; }
note() { printf '  %s\n' "$*"; }
die() {
  printf '✗ %s\n' "$*" >&2
  printf '  Full log: %s\n' "$LOG" >&2
  printf '  Tail it with: tail -f %s\n' "$LOG" >&2
  exit 1
}

exec > >(tee -a "$LOG") 2>&1

progress "Cheddar & Cocoa → Apple TV (log: $LOG)"
note "tail -f $LOG"

# ── Preflight: macOS + Xcode ──────────────────────────────────────────────────
[[ "$(uname -s)" == "Darwin" ]] || die "This installer must run on Ken's Mac (Darwin). Current OS: $(uname -s)."

if ! xcode-select -p >/dev/null 2>&1; then
  die "Xcode command-line tools are not selected. Install Xcode 26.3, then: sudo xcode-select -s /Applications/Xcode-26.3.app/Contents/Developer"
fi

DEVELOPER_DIR="$(xcode-select -p)"
note "Xcode: $DEVELOPER_DIR"
if ! xcrun --find xcodebuild >/dev/null 2>&1; then
  die "xcodebuild not found. Open Xcode once, accept the license, and install additional components."
fi
if ! xcrun --find devicectl >/dev/null 2>&1; then
  die "xcrun devicectl not found. Need a recent Xcode (26.3 verified) with the Device Support tools."
fi

# ── Preflight: Unity 6 + tvOS module ──────────────────────────────────────────
progress "Locating Unity 6 with Apple TV Build Support"
HUB_EDITORS="/Applications/Unity/Hub/Editor"
UNITY=""
UNITY_VER=""
if [[ -d "$HUB_EDITORS" ]]; then
  while IFS= read -r ver; do
    cand="$HUB_EDITORS/$ver/Unity.app/Contents/MacOS/Unity"
    tv_mod="$HUB_EDITORS/$ver/PlaybackEngines/AppleTVSupport"
    tv_mod_alt="$HUB_EDITORS/$ver/Unity.app/Contents/PlaybackEngines/AppleTVSupport"
    if [[ -x "$cand" ]] && { [[ -d "$tv_mod" ]] || [[ -d "$tv_mod_alt" ]]; }; then
      UNITY="$cand"
      UNITY_VER="$ver"
      break
    fi
  done < <(find "$HUB_EDITORS" -maxdepth 1 -mindepth 1 -type d -name '6000.*' -exec basename {} \; | sort -Vr)
fi

if [[ -z "$UNITY" ]]; then
  # Fall back to any Unity 6, then complain specifically about the module.
  if [[ -d "$HUB_EDITORS" ]]; then
    while IFS= read -r ver; do
      cand="$HUB_EDITORS/$ver/Unity.app/Contents/MacOS/Unity"
      if [[ -x "$cand" ]]; then
        die "Unity $ver is installed, but Apple TV Build Support is missing.
  Fix: Unity Hub → Installs → gear on Unity $ver → Add Modules → enable
  'Apple TV Build Support' (and iOS Build Support if Hub asks for it), then re-run."
      fi
    done < <(find "$HUB_EDITORS" -maxdepth 1 -mindepth 1 -type d -name '6000.*' -exec basename {} \; | sort -Vr)
  fi
  die "No Unity 6 editor found under $HUB_EDITORS.
  Fix: install Unity 6 LTS via Unity Hub, add this project, then add the Apple TV Build Support module."
fi
note "Unity $UNITY_VER + tvOS module OK"

# ── Preflight: paired Apple TV ────────────────────────────────────────────────
progress "Looking for a paired Apple TV"
DEVICES_JSON="$(mktemp -t cheddar-tv-devices.XXXXXX.json)"
if ! xcrun devicectl list devices --json-output "$DEVICES_JSON" >/dev/null 2>&1; then
  # Older/newer CLI flag variants
  if ! xcrun devicectl list devices >"$DEVICES_JSON" 2>&1; then
    die "Could not list devices via xcrun devicectl. Is Xcode fully installed?"
  fi
fi

DEVICE_ID="$(
  python3 - "$DEVICES_JSON" <<'PY' 2>/dev/null || true
import json, re, sys
path = sys.argv[1]
text = open(path, errors="ignore").read()
# Prefer JSON parse; fall back to text scrape.
try:
    data = json.loads(text)
except Exception:
    data = None

candidates = []

def walk(obj):
    if isinstance(obj, dict):
        name = str(obj.get("name") or obj.get("deviceName") or obj.get("localizedName") or "")
        dtype = str(obj.get("deviceType") or obj.get("hardwareModel") or obj.get("productType") or obj.get("platform") or "")
        udid = str(obj.get("identifier") or obj.get("udid") or obj.get("coreDeviceIdentifier") or obj.get("id") or "")
        conn = str(obj.get("connectionProperties") or obj.get("state") or obj.get("tunnelState") or "")
        blob = " ".join([name, dtype, udid, conn, str(obj)]).lower()
        if udid and ("appletv" in blob or "apple tv" in blob or "tvos" in blob or "appletv" in dtype.lower()):
            candidates.append((name or "Apple TV", udid, blob))
        for v in obj.values():
            walk(v)
    elif isinstance(obj, list):
        for v in obj:
            walk(v)

if data is not None:
    walk(data)
else:
    # Plain text table fallback
    for line in text.splitlines():
        low = line.lower()
        if "apple tv" in low or "appletv" in low:
            m = re.search(r"([0-9A-Fa-f-]{8,})", line)
            if m:
                candidates.append(("Apple TV", m.group(1), low))

# Prefer available/connected entries.
candidates.sort(key=lambda c: (("unavailable" in c[2]) or ("disconnected" in c[2]), c[0]))
if candidates:
    print(candidates[0][1])
PY
)"

if [[ -z "${DEVICE_ID:-}" ]]; then
  die "No paired Apple TV found.
  Pair it once:
    1) On the Apple TV: Settings → Remotes and Devices → Remote App and Devices
       (leave that screen open)
    2) On the Mac: open Xcode → Window → Devices and Simulators → pair the Apple TV
       when it appears (same Wi-Fi as the Mac)
    3) Sign into Xcode → Settings → Apple Accounts with $APPLE_ID_HINT
       so Personal Team $TEAM_ID can sign the free 7-day profile
    4) Re-run: ./scripts/install-to-appletv.sh"
fi
note "Apple TV device id: $DEVICE_ID"

# ── Unity batch export of the tvOS Xcode project ──────────────────────────────
progress "Exporting Unity Apple TV Xcode project (batchmode)"
mkdir -p "$ROOT/unity/builds/tvos"
rm -rf "$OUT_XCODE" "$DERIVED"
"$UNITY" -quit -batchmode -nographics \
  -projectPath "$PROJ" \
  -buildTarget tvOS \
  -executeMethod CheddarAndCocoa.EditorTools.ArenaTvOSBuild.BuildAppleTvXcodeProject \
  -logFile "$ROOT/unity/builds/tvos/unity-export.log" \
  || die "Unity tvOS export failed. See $ROOT/unity/builds/tvos/unity-export.log and $LOG"

XCODEPROJ="$(find "$OUT_XCODE" -maxdepth 3 -name '*.xcodeproj' -print -quit || true)"
[[ -n "$XCODEPROJ" && -d "$XCODEPROJ" ]] || die "Unity finished but no .xcodeproj was found under $OUT_XCODE"
note "Xcode project: $XCODEPROJ"

SCHEME="$(
  xcodebuild -list -project "$XCODEPROJ" 2>/dev/null \
    | awk '/Schemes:/{f=1;next} f&&NF{print $1; exit}'
)"
[[ -n "$SCHEME" ]] || SCHEME="Unity-iPhone"
note "Scheme: $SCHEME"

# ── Sign, build, install, launch ──────────────────────────────────────────────
progress "Building & signing with Personal Team $TEAM_ID (free 7-day profile)"
note "No paid entitlements requested. Re-run this script about weekly to refresh signing."

xcodebuild \
  -project "$XCODEPROJ" \
  -scheme "$SCHEME" \
  -configuration Release \
  -destination "id=$DEVICE_ID" \
  -derivedDataPath "$DERIVED" \
  -allowProvisioningUpdates \
  -allowProvisioningDeviceRegistration \
  DEVELOPMENT_TEAM="$TEAM_ID" \
  CODE_SIGN_STYLE=Automatic \
  PRODUCT_BUNDLE_IDENTIFIER="$BUNDLE_ID" \
  build \
  || die "xcodebuild failed. Open the Xcode project once, select team $TEAM_ID for the app target, then re-run."

APP="$(find "$DERIVED/Build/Products" -type d -name '*.app' | head -n 1 || true)"
[[ -n "$APP" && -d "$APP" ]] || die "Build succeeded but no .app was found under $DERIVED/Build/Products"

progress "Installing on Apple TV"
if ! xcrun devicectl device install app --device "$DEVICE_ID" "$APP"; then
  # Alternate CLI shape used by some Xcode versions
  xcrun devicectl device install app --device "$DEVICE_ID" --path "$APP" \
    || die "Install failed. Unlock/trust the Apple TV and confirm Developer Mode pairing in Xcode Devices."
fi

progress "Launching $BUNDLE_ID"
if ! xcrun devicectl device process launch --device "$DEVICE_ID" "$BUNDLE_ID"; then
  xcrun devicectl device process launch --device "$DEVICE_ID" --bundle-id "$BUNDLE_ID" \
    || note "Install OK but auto-launch failed — open Cheddar and Cocoa from the Apple TV home screen."
fi

progress "Done — play with Bluetooth controllers (Buddy Pad auto-on for one pad; LB = Family Night)"
note "Free Personal Team builds expire ~7 days. Re-run ./scripts/install-to-appletv.sh to refresh."
note "Log saved at $LOG"
