# Documentation Status Index

Use this index before following instructions in older documents. The Unity project is the only
active codebase. The mission roster is **not frozen** (2026-07-22, owner decision) — new missions
and idea-bank levels can be built whenever asked; couch-test opportunistically rather than gating
new work on a formal retest.

## ACTIVE

These documents govern current decisions and work:

- [Next Production Slice](NEXT-PRODUCTION-SLICE.md) — canonical seven-step sequence.
- [Pre-Launch Production Plan](PRELAUNCH-PRODUCTION-PLAN.md) — master plan for the pre-launch-ready
  bar: guidance/anti-stuck ladder, animation, art consistency, first-session flow.
- [Pre-Launch Agent Work Queue](AGENT-WORK-QUEUE-PRELAUNCH.md) — the sized, ordered execution queue
  implementing that plan; one task per agent run, status board inside.
- [Baseline Couch Playtest — 2026-06-20](BASELINE-COUCH-PLAYTEST-2026-06-20.md) — technical evidence,
  cold-session protocol, findings, and current gate decision.
- [Couch Playtest — 2026-07-20 — Pee Break](COUCH-PLAYTEST-2026-07-20-PEE-BREAK.md) — deep-slice
  acceptance-gate results (PARTIAL), fix list, and roster-wide themes to audit. Source docx archived
  in `captures/2026-07-20/`.
- [Couch Test Plan — Pee Break](COUCH-TEST-PLAN-PEE-BREAK.md) — **host runbook** for the pending
  two-player couch retest: preflight, no-coaching rules, beat-by-beat watch-list of the shipped
  fixes, and a print-it quick-reference card. Pairs with the recording form
  [Pee Break Couch Retest sheet](OPERATION-PEE-BREAK-COUCH-RETEST-2026-07-14.md).
- [Couch-Fix Agent Work Queue](AGENT-WORK-QUEUE-COUCHFIX.md) — **the active execution queue**:
  9 Pee Break fixes (CF1) + 8 roster theme audits (CF2) + retest handoff (CF3), one commit-sized
  task per agent run with file/line anchors, traps, and evidence requirements.
- [Game Design Bible](GAME-DESIGN-BIBLE.md) — creative north star; level list is an idea bank.
- [Deep Slice: Operation Pee Break](DEEP-SLICE-OPERATION-PEE-BREAK.md) — only authorized new slice.
- [Gameplay-First Greybox Pivot](GAMEPLAY-FIRST-GREYBOX-PIVOT.md) — generated Unity primitives
  first; realistic backgrounds/photos are deferred until the beat is fun.
- [Design Review 2026-06](DESIGN-REVIEW-2026-06.md) — rationale for the depth pivot.
- [Architecture](ARCHITECTURE.md) — active Unity ownership and Kitchen-first migration.
- [Mission System](MISSION-SYSTEM.md), [Mission Authoring](MISSION-AUTHORING-FRAMEWORK.md), and
  [GameManager Wiring](GAMEMANAGER-WIRING-GUIDE.md) — controller boundary.
- [Co-op Puzzle Design](COOP-PUZZLE-DESIGN.md) — authored co-op beat doctrine.
- [Production Readiness](PRODUCTION-READINESS.md) — technical evidence versus human fun gate.
- [Level Readiness Scores](LEVEL-READINESS-SCORES.md) — current level-design, scenery/assets, and
  couch-readiness scorecard.
- [Visual Readability Contract](VISUAL-READABILITY-CONTRACT.md) — scale, staging, debug-overlay, and
  diegetic-guidance rules for Unity scene readability passes.
- [Family Showcase Manual Test](FAMILY-SHOWCASE-MANUAL-TEST.md) — host script, mission order,
  fallback plan, and acceptance checklist for the family-facing couch session.
- [Sue Family Night Couch Retest](SUE-FAMILY-NIGHT-COUCH-RETEST.md) — short Ken+Sue checklist after
  the Family Night home / fridge / glyph / Pee Break polish pass.
- [Family Play Guide](FAMILY-PLAY-GUIDE.md) — how Ken plays with kids: Family Night, Puppy Mode,
  Buddy Pad, house rules, and challenge ideas.
- [Apple TV](APPLE-TV.md) — tvOS one-time setup, Personal Team signing, and
  `./scripts/install-to-appletv.sh`.
- [Local Codex Handoff](LOCAL-CODEX-HANDOFF.md) — agent execution contract.

## OPERATIONAL REFERENCE

Use these for current behavior, controls, testing, tuning, art, audio, and reusable systems. They do
not override the active sequence or authorize mission expansion:

- [Arena Playable](ARENA-PLAYABLE.md), [Testing](TESTING.md), [Agent PR Checklist](AGENT-PR-CHECKLIST.md)
- [Mechanics](MECHANICS.md), [Mechanic Modules](MECHANIC-MODULES.md),
  [Co-op Puzzle Primitives](COOP-PUZZLE-PRIMITIVES.md), [Co-op Puzzle Art Needs](COOP-PUZZLE-ART-NEEDS.md)
- [Art Direction](ART-DIRECTION.md), [Art Integration Slice](ART-INTEGRATION-SLICE.md),
  [Art and Animation Completion — 2026-07-26](ART-ANIMATION-COMPLETION-2026-07-26.md),
  [Art Source Inventory](ART-SOURCE-INVENTORY.md), [Asset Catalog](ASSET-CATALOG.md),
  [Asset Production Catalog](ASSET-PRODUCTION-CATALOG.md)
- [Animation State Catalog](ANIMATION-STATE-CATALOG.md),
  [Character Art Model Sheets](CHARACTER-ART-MODEL-SHEETS.md),
  [Character Motion Pack](CHARACTER-MOTION-PACK.md),
  [Character Motion Generation](CHARACTER-MOTION-GENERATION.md), [Audio Direction](AUDIO-DIRECTION.md)

## BACKLOG (not blocked, not scheduled)

Future inventory — pull items in whenever asked; nothing here needs a gate to unlock:

- [Agent Implementation Queue](AGENT-IMPLEMENTATION-QUEUE.md),
  [Production Backlog](PRODUCTION-BACKLOG.md), [Campaign Progression](CAMPAIGN-PROGRESSION.md),
  [Progression System](PROGRESSION-SYSTEM.md), [Launch Vertical Slice](LAUNCH-VERTICAL-SLICE.md)
- [Level Ideas](LEVEL-IDEAS.md) — idea bank, open for building now,
  [Boss Design](BOSS-DESIGN-FRAMEWORK.md),
  [Content Variants](CONTENT-VARIANTS-SYSTEM.md), [Difficulty](DIFFICULTY-FRAMEWORK.md),
  [Meta Game Loop](META-GAME-LOOP.md), [Minigame Framework](MINIGAME-FRAMEWORK.md),
  [NPC Human Framework](NPC-HUMAN-FRAMEWORK.md)
- [Dishwasher/Barf Puzzle Beats](PUZZLE-BEAT-DISHWASHER-CATAPULT.md),
  [Save/Profile Architecture](SAVE-PROFILE-ARCHITECTURE.md), [Scoring Economy](SCORING-ECONOMY.md),
  [Steam Demo Checklist](STEAM-DEMO-CHECKLIST.md)

## HISTORICAL

Keep these for provenance; do not follow them as current implementation instructions:

- [Co-op Vision](COOP-VISION.md), [Build Plan](BUILD-PLAN.md),
  [Unity Pivot Plan](UNITY-PIVOT-PLAN.md), [Unity First Playable](UNITY-FIRST-PLAYABLE.md),
  [Unity Missions Port](UNITY-MISSIONS-PORT.md), [TypeScript Wrappers](WRAPPERS.md),
  [Room Schema](ROOM-SCHEMA.md)
- [Agent Sprint 01](AGENT-SPRINT-01.md)
- Completed Codex goals: [Squirrel Conspiracy](CODEX-GOAL-SQUIRREL-CONSPIRACY.md),
  [Eagle Shadow](CODEX-GOAL-EAGLE-SHADOW.md), [Coyotes Fence](CODEX-GOAL-COYOTES-FENCE.md)
