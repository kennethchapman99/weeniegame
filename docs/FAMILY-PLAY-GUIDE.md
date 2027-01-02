# Family Play Guide — Cheddar & Cocoa

How Ken can best play this with kids (and the real dogs Cocoa & Cheddar).

> **Active product:** Unity arena only (`unity/CheddarAndCocoa/`). The web prototype is a frozen
> reference for feel, not the family game.

## Launch (exact steps)

### Apple TV (preferred for the living room)

**One-time setup**

1. Unity Hub → Unity 6 LTS → **Add Modules** → **Apple TV Build Support**.
2. Install **Xcode 26.3**, open once, accept the license. Sign into
   **Xcode → Settings → Apple Accounts** as `kenneth.chapman@gmail.com` (Personal Team
   `F5ZZA7DVR5`).
3. Pair the Apple TV: TV **Settings → Remotes and Devices → Remote App and Devices** → Mac
   **Xcode → Window → Devices and Simulators** → Pair (same Wi‑Fi).
4. Pair MFi / Xbox / PlayStation controllers **to the Apple TV**.

**Every family night (one command)**

```bash
./scripts/install-to-appletv.sh
```

Free Personal Team installs expire about every **7 days** — just re-run that command. Details:
[`APPLE-TV.md`](APPLE-TV.md).

### Mac editor / packaged build

1. Open Unity Hub → add `unity/CheddarAndCocoa` → Unity 6 LTS.
2. Open `Assets/Scenes/ArenaScene.unity` and press **Play**.
3. Or launch a packaged build: `unity/builds/dev/CheddarAndCocoa-Arena.app` (macOS).

Cold start lands on the **Family Night home** (big Family Night button; A starts Backyard → … → Pee).
**More Adventures** opens the full library. **Puppy Mode defaults ON** (longer clocks, softer
hazards, wider bark ranges, earlier help). Turn it off later in Pause → **PUPPY** for teens/adults
who want the sharper challenge. On Apple TV, Buddy Pad auto-enables when only one pad is paired.
The **fridge** line shows persistent family bests across nights.

## Best first night (Family Night)

Press **A** on the Family Night button (default focus). On Apple TV **LB / L1** still works; on the
Mac editor, **F10** / **LB** also work. Keep Puppy Mode on:

| Order | Mission | Who should play what | Why |
| --- | --- | --- | --- |
| 1 | **Backyard Rescue** | Younger kid = Cheddar (chaos), older sibling/adult = Cocoa | Meet the dogs, bark, rescue |
| 2 | **Kitchen Falling Food Frenzy** | Kid on counter Cheddar (bark), adult on floor Cocoa (catch/dodge) | Biggest laughs, clear roles |
| 3 | **Weenie Roundup** | Either; pass the controller if someone is tired | Easy physical comedy palate cleanser |
| 4 | **Walkies on the Leash** | Adults take the harder timing if kids are small | Leash tug comedy |
| 5 | **Operation Pee Break** | Teens love the phone-teen joke; younger kids still help bark | Personal finale |

Stop while they still want **one more round**. After each clear, press **Next** (RB) — Family Night
keeps the playlist order automatically. After Pee Break, the **Family Night Complete** card offers
**Play Again**.

## Controllers

Everything on Apple TV (menus, mission picker, Pause toggles, Family Night, Next) is controller /
Siri Remote only — no keyboard or mouse. On-screen glyphs match the connected pad.

### Ideal: two pads (true couch co-op)

- **P1 / left pad → Cheddar** (golden chaos puppy)
- **P2 / right pad → Cocoa** (chocolate spot queen)
- Left stick moves · west face = bark · north face = interact · east = jump · south = wrestle
- **Xbox stickers:** **X** bark · **Y** interact · **B** jump · **A** wrestle
- **A** on home starts Family Night · **LB** also starts it · **Start** pauses · stick/D-pad navigates

### Only one pad: Buddy Pad

On Apple TV this turns on automatically for a single pad. Otherwise Pause → **BUDDY PAD: ON**.

- **Left stick + LB/LT** = Cheddar (bark / interact)
- **Right stick + RB/RT** = Cocoa (bark / interact)
- D-pad up/down helps Cheddar jump/wrestle; d-pad right jumps Cocoa

### Siri Remote fallback

Touch surface = stick/D-pad · click = **A** · Menu = back / leave from mission select.

Mac editor only: WASD+Space/E for Cheddar, Arrows+Enter/R-Shift for Cocoa (Slash jump, Quote wrestle).

### End cards (TV-native)

With a pad connected: **A / Start** Replay · **RB** Next · **B / Menu** Mission Select.

## House rules that make it funnier

1. **Talk out loud.** The game is designed for communication. “Cocoa, plant!” / “Cheddar, bark the counter!” beats silent button mashing.
2. **Swap dogs between missions.** Let a younger kid try Cocoa’s “queen” jobs after they’ve laughed as Cheddar.
3. **Celebrate fails.** Soft-lock help (Button Guide + PAWS A SECOND lesson) will appear if you stall — treat it as a coach, not a fail grade.
4. **Name the real dogs.** Point at the screen: “That’s Cheddar zoomies. That’s Cocoa claiming the spot.” The inside joke *is* the fun.
5. **Teens host, littles mash.** Teen on Cocoa (timing/hold jobs), little on Cheddar (bark/chaos), then swap for Kitchen.

## Challenge ideas (after the first night)

- **No talking for one round** — then compare scores. Communication is the real skill.
- **Buddy Pad speedrun** of Kitchen only.
- **Teen challenge:** turn Puppy Mode **OFF**, keep Guide **ON**, clear Pee Break clean.
- **Costume night:** each human wears the dog’s color (gold vs chocolate).

## Host one-liner

> “Cheddar is chaos; Cocoa is the queen. Follow your dog’s arrow, bark when stuck, and treat every
> mission like the most important emergency in the world.”
