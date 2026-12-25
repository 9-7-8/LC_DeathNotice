# Changelog

## 0.2.1
- Code clean-up; no change in behaviour.

## 0.2.0
- A public API (`DeathNoticeMod.Api`): other mods can give the cause line for deaths they cause, and hear each pop-up.
- If another mod's tip covers a death pop-up in its first seconds, the pop-up comes back once, so a death isn't missed.

## 0.1.1
- Smaller release build: the bookkeeping only the game tests use (a list of every pop-up shown) is left out of it. No change in what you see.

## 0.1.0
- First version: a pop-up when anyone in the crew dies, with Coroner's cause of death; the same line on every screen.
- Dead players see it on the spectator screen.
- Settings: ShowOwnDeath, NeedsSignalTranslator (off by default), Tip or Banner style, red warning look, delay, gap between pop-ups.
