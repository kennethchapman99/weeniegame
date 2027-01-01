# Cheddar & Cocoa 🐶🐶

A personal 2D couch co-op game starring two long-haired mini dachshunds: **Cheddar**, the golden chaos
puppy, and **Cocoa**, the chocolate reigning spot queen. Ken and Sue (and the kids) play exaggerated
dog-life adventures built around communication, asymmetric roles, readable chaos, and funny recovery.

> **Active codebase:** Unity only (`unity/CheddarAndCocoa/`). The TypeScript/Canvas build (`src/`,
> `tests/`) and `prototype/` are frozen, read-only behavior and balance references. Do not add or
> edit gameplay there. See `docs/README.md` for the document status index.

## Play with the family (start here)

**Best path tonight:** Unity Arena → **F10 Family Night** → Puppy Mode stays ON.

### Launch

1. Install **Unity Hub** + **Unity 6 LTS** (`6000.x` — see `unity/CheddarAndCocoa/ProjectSettings/ProjectVersion.txt`).
2. Hub → **Add** → select `unity/CheddarAndCocoa`.
3. Open `Assets/Scenes/ArenaScene.unity` → press **Play**.
4. Or run a packaged Mac build if you have one: `unity/builds/dev/CheddarAndCocoa-Arena.app`.

### Family Night playlist (F10)

1. Backyard Rescue — meet the dogs  
2. Kitchen Falling Food Frenzy — biggest laughs  
3. Weenie Roundup — easy comedy  
4. Walkies on the Leash — leash tug fun  
5. Operation Pee Break — personal finale  

After each clear, press **Next** — Family Night keeps the order for you.

### Controls

| Setup | Cheddar (P1) | Cocoa (P2) |
| --- | --- | --- |
| Two controllers | Left stick + Y bark / X interact | Left stick + Y bark / X interact |
| One controller | Pause → **BUDDY PAD ON**: L-stick + LB/LT | R-stick + RB/RT |
| Keyboard | WASD, Space bark, E interact | Arrows, Enter bark, R-Shift interact |

Pause menu Comfort toggles: **Audio / Rumble / Shake / Guide / Puppy / Buddy Pad**.

- **Puppy Mode** (default ON): longer timers, softer hazards, wider bark ranges, earlier help.
- **Buddy Pad**: dual-stick split on one controller for true same-couch play with one pad.

Full host script, house rules, and challenge ideas: **[`docs/FAMILY-PLAY-GUIDE.md`](docs/FAMILY-PLAY-GUIDE.md)**.

## Deeper docs

1. `AGENTS.md` / `CLAUDE.md` — operating contract (Unity only).
2. `docs/FAMILY-SHOWCASE-MANUAL-TEST.md` — hosted family showcase runbook.
3. `docs/ARENA-PLAYABLE.md` — controls, slices, acceptance checks.
4. `docs/GAME-DESIGN-BIBLE.md` — creative north star.
5. `unity/CheddarAndCocoa/README.md` — Unity project layout.

## Product facts

- Unity 6 LTS, C#, two local controllers (or Buddy Pad / keyboard).
- Desktop-to-TV on macOS/Windows is first.
- Two-human couch co-op is the headline; Puppy Mode and Family Night make mixed-age nights kinder.
- Bark stays gameplay-relevant; substantial missions keep authored co-op role locks.
