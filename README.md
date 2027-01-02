# Cheddar & Cocoa 🐶🐶

A personal 2D couch co-op game starring two long-haired mini dachshunds: **Cheddar**, the golden chaos
puppy, and **Cocoa**, the chocolate reigning spot queen. Ken and Sue (and the kids) play exaggerated
dog-life adventures built around communication, asymmetric roles, readable chaos, and funny recovery.

> **Active codebase:** Unity only (`unity/CheddarAndCocoa/`). The TypeScript/Canvas build (`src/`,
> `tests/`) and `prototype/` are frozen, read-only behavior and balance references. Do not add or
> edit gameplay there. See `docs/README.md` for the document status index.

## Play with the family (start here)

**Best path tonight (Apple TV):** pair pads → `./scripts/install-to-appletv.sh` → press **A** on the big **Family Night** button (LB still works).  
**Best path tonight (Mac editor):** Unity Arena → **A / F10 / LB Family Night** → Puppy Mode stays ON. Cold start never opens Pee Break.

### Apple TV — one-time setup

1. Unity Hub → your Unity 6 LTS → **Add Modules** → **Apple TV Build Support**
   (install iOS Build Support if Hub asks).
2. Install **Xcode 26.3**, open once, accept the license. **Xcode → Settings → Apple Accounts** →
   sign in as `kenneth.chapman@gmail.com` so Personal Team **`F5ZZA7DVR5`** appears.
3. Pair the Apple TV (same Wi‑Fi): Apple TV **Settings → Remotes and Devices → Remote App and
   Devices** (leave open) → Mac **Xcode → Window → Devices and Simulators** → Pair.
4. Pair Bluetooth controllers **to the Apple TV** (MFi / Xbox / PlayStation). One pad auto-enables
   Buddy Pad.

### Apple TV — everyday command

```bash
./scripts/install-to-appletv.sh
```

Builds the Unity tvOS Xcode project, signs with the free Personal Team, finds the paired Apple TV,
installs, and launches. Free profiles expire about every **7 days** — re-run the same command.
Full notes: [`docs/APPLE-TV.md`](docs/APPLE-TV.md).

### Mac editor launch

1. Install **Unity Hub** + **Unity 6 LTS** (`6000.x` — see `unity/CheddarAndCocoa/ProjectSettings/ProjectVersion.txt`).
2. Hub → **Add** → select `unity/CheddarAndCocoa`.
3. Open `Assets/Scenes/ArenaScene.unity` → press **Play**.
4. Or run a packaged Mac build if you have one: `unity/builds/dev/CheddarAndCocoa-Arena.app`.

### Family Night playlist (**A** on home · **LB** / F10)

1. Backyard Rescue — meet the dogs  
2. Kitchen Falling Food Frenzy — biggest laughs  
3. Weenie Roundup — easy comedy  
4. Walkies on the Leash — leash tug fun  
5. Operation Pee Break — personal finale  

After each clear, press **Next** (RB / D-pad right). After Pee Break, the **Family Night Complete** card offers Play Again. **More Adventures** opens the full library.

### Controls

Face-button **glyphs match the pad in your hands** (Xbox / PlayStation / Switch / keyboard).

| Setup | Cheddar (P1) | Cocoa (P2) |
| --- | --- | --- |
| Two controllers | Left stick + bark / use on the west/north face buttons | Same on pad 2 |
| Xbox stickers | **X** bark · **Y** use · **B** jump · **A** play | Same |
| One controller (Buddy Pad) | L-stick + LB/LT | R-stick + RB/RT |
| Siri Remote (fallback) | Touch surface move · click = A · Menu = back | — |
| Keyboard (Mac only) | WASD, Space bark, E interact | Arrows, Enter bark, R-Shift interact |

Menus: D-pad / stick choose · **A** confirm · **B / Menu** back · **Start** pause.
End cards prefer **A Replay · RB Next · B Mission Select** when a pad is connected.

Pause Comfort toggles: **Audio / Rumble / Shake / Guide / Puppy / Buddy Pad**.

- **Puppy Mode** (default ON): longer timers, softer hazards, wider bark ranges, earlier help.
- **Buddy Pad**: dual-stick split on one controller (auto-on for a single pad on Apple TV).
- **Fridge scoreboard**: best stars/scores persist across nights (mission select home + end cards).

Full host script: **[`docs/FAMILY-PLAY-GUIDE.md`](docs/FAMILY-PLAY-GUIDE.md)**.  
Sue retest checklist: **[`docs/SUE-FAMILY-NIGHT-COUCH-RETEST.md`](docs/SUE-FAMILY-NIGHT-COUCH-RETEST.md)**.

## Deeper docs

1. `AGENTS.md` / `CLAUDE.md` — operating contract (Unity only).
2. `docs/APPLE-TV.md` — Apple TV one-time setup + install command.
3. `docs/FAMILY-SHOWCASE-MANUAL-TEST.md` — hosted family showcase runbook.
4. `docs/ARENA-PLAYABLE.md` — controls, slices, acceptance checks.
5. `docs/GAME-DESIGN-BIBLE.md` — creative north star.
6. `unity/CheddarAndCocoa/README.md` — Unity project layout.

## Product facts

- Unity 6 LTS, C#, two local controllers (or Buddy Pad); Apple TV via tvOS + Bluetooth pads.
- Two-human couch co-op is the headline; Puppy Mode and Family Night make mixed-age nights kinder.
- Bark stays gameplay-relevant; substantial missions keep authored co-op role locks.
