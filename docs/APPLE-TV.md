# Apple TV (tvOS) — Cheddar & Cocoa

Play the Unity arena on the living-room TV with Bluetooth controllers only.

## One-time setup (Mac + Apple TV)

1. **Unity Hub** → Installs → your Unity 6 LTS → **Add Modules** → enable **Apple TV Build Support**
   (install **iOS Build Support** too if Hub requires it).
2. Install **Xcode 26.3** (Ken’s verified toolchain). Open it once, accept the license.
3. **Xcode → Settings → Apple Accounts** → sign in as `kenneth.chapman@gmail.com` so Personal
   Team **`F5ZZA7DVR5`** appears. Browser-only developer.apple.com login is not enough.
4. **Pair the Apple TV** (same Wi‑Fi as the Mac):
   - Apple TV: **Settings → Remotes and Devices → Remote App and Devices** (leave that screen open)
   - Mac: **Xcode → Window → Devices and Simulators** → select the Apple TV → Pair
5. **Pair controllers to the Apple TV** (not the Mac): Settings → Remotes and Devices → Bluetooth
   — MFi, Xbox, or PlayStation pads. For one pad, Buddy Pad auto-enables on Apple TV.

## Everyday command

From the repo root on the Mac:

```bash
./scripts/install-to-appletv.sh
```

That script exports the Unity tvOS Xcode project in batch mode, signs with Personal Team
`F5ZZA7DVR5` using `-allowProvisioningUpdates` / `-allowProvisioningDeviceRegistration`, finds the
paired Apple TV, installs, and launches. Progress prints to the terminal; the full log path is
shown (tail with `tail -f <log>`).

### Free Personal Team limits

- Profiles expire about **every 7 days** — re-run the same command to refresh.
- No paid entitlements (no Game Center / iCloud / Push). Bundle id:
  `com.kennethchapman.cheddarandcocoa`.

## Living-room controls

| Action | Control |
| --- | --- |
| Move / choose | Left stick or D-pad (Siri Remote touch surface works) |
| Confirm / Start | **A** / South (Siri Remote click) |
| Recommended mission | **Y** / North |
| **Family Night** playlist | **LB / L1** (F10 still works in the Mac editor) |
| Pause | **Start** / Options / Select |
| Back / Resume | **B** / East / Menu |
| Next after clear | Right shoulder or D-pad right |
| Buddy Pad (one controller) | Auto-on for a single pad; L-stick+LB/LT = Cheddar, R-stick+RB/RT = Cocoa |

UI uses a television safe area (~6% inset) and larger HUD fonts for couch distance.
