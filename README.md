# Death Notice

A Lethal Company (v81) mod: when anyone in the crew dies, every player who has the mod gets the game's own tip pop-up saying who died and how. The cause is Coroner's text, so modded monsters and Coroner add-ons are covered too. Dead players who are spectating see it as well.

```
Meg died
Was eaten by a Bracken.
```

- **Client-side.** Nothing goes over the network. Each player's copy notices deaths by itself, and Coroner already shares the cause of death with everyone, so players without the mod are unaffected.
- **Coroner** (EliteMasterEric-Coroner) is a dependency of the Thunderstore package. In code it's optional: without it, the pop-up uses a plain line for the game's own cause of death.
- **LethalConfig** and **LobbyCompatibility** are supported (soft dependencies). In LobbyCompatibility it's listed as client-only.

## Settings
| Section | Key | Default | What it does |
|---|---|---|---|
| General | Enabled | true | The whole mod on or off |
| General | ShowOwnDeath | true | Also show the pop-up for your own death (seen once you're spectating) |
| General | NeedsSignalTranslator | false | Only show pop-ups once the crew owns the Signal Translator and it isn't in storage |
| Look | Style | Tip | `Tip` = the game's tip panel (bottom right). `Banner` = the game's one-line notice. A dead player always gets the tip panel |
| Look | RedWarningLook | true | Tip style: the red warning look and sound; off = the plain tip look |
| Timing | DelaySeconds | 1.5 | How long after a death the pop-up shows (Coroner shares the cause a moment after the death) |
| Timing | SecondsBetweenPopups | 4 | Gap between pop-ups when several people die close together |

All settings take effect straight away (no restart).

## How it works
- `Notices` (a MonoBehaviour) checks `StartOfRound.allPlayerScripts[i].isPlayerDead` every frame and catches the change from alive to dead. This covers every way to die, vanilla or modded, without patching any death code. The first look at a lobby (joining or loading) records who is already dead and shows nothing for them.
- After `DelaySeconds`, the cause comes from `Coroner.API.GetCauseOfDeath(player)` and `Coroner.API.StringifyCauseOfDeath(cause, random)`. The random is seeded with the day's `randomMapSeed` and the player's id, so every screen picks the same one of Coroner's lines for the same death. (Coroner's end-of-day report picks its own line, so the report may word the same cause differently.) Without Coroner it uses `PlayerControllerB.causeOfDeath`.
- Alive: `HUDManager.DisplayTip(name + " died", cause, isWarning, useSave: false)`, or `DisplayGlobalNotification` for the Banner style.
- Covered tips (not released yet; play night 2026-12-11, a pop-up was sent but not seen): the game's tip panel shows one tip at a time
  for about 5 seconds, and any other tip in that time takes its place. For 5 s after a death pop-up, `Notices` reads
  `HUDManager.tipsPanelHeader.text` each frame; if another tip took the panel, the death pop-up comes back once after
  `SecondsBetweenPopups`, and the log says which tip covered it. If the game refused the tip outright, the log says so too.
- Dead: the game fades the whole in-game HUD (`IngamePlayerHUD`, alpha 0) while you spectate, tip panel included, so a normal tip is invisible to the dead. Death Notice waits until the spectator screen has faded in, then `SpectatorTip` places a copy of the game's own tip panel (same look and animation) under the spectator UI, where `(Spectating: name)` is drawn. The copy removes itself after 7 seconds.
- `NeedsSignalTranslator`: reads the ship's unlockables list for "Signal translator": `hasBeenUnlockedByPlayer` (or `alreadyUnlocked`) and not `inStorage`. If a mod renamed it, any active `SignalTranslator` in the scene counts. A death with no translator is logged and skipped.

## Public API (not released yet)
`DeathNoticeMod.Api` (static, main thread; best effort stability before 1.0):
- `event Func<PlayerControllerB, string> CauseFor`: asked first for each pop-up's cause line. Return your text for a death your
  mod caused, or null to let Death Notice use Coroner's (or the game's). The first non-empty answer wins; a listener that throws
  is skipped.
- `event Action<PlayerControllerB, string, string> Shown`: each pop-up as it shows (the player, the title, the cause line).

## Game methods patched
None (checked again for 0.1.1 when slimming: no patches, no helpers to merge; the release build leaves out the test-only bookkeeping). It uses no Harmony patches; it calls `HUDManager.DisplayTip`, `HUDManager.DisplayGlobalNotification` and `RoundManager.PlayRandomClip`, and copies the tip panel object.

## Testing
Automated two-copy LAN runs on one PC (host and client, Modpack Builder's smoke test, Blame Finder, the Core essentials, Experimentation), 2026-12-08. The client dies on the moon; each side checks the pop-up's text is in the panel, that the cause came from Coroner, and saves a picture. Details in [TESTING.md](TESTING.md).

| Run | Result |
|---|---|
| Lock off | Host (alive) and client (dead, spectating) both showed "Player #1 died / Unauthorized absence." with the same line; pictures checked by eye |
| NeedsSignalTranslator on, new save (no translator) | No pop-up on either side, logged as skipped |
| NeedsSignalTranslator on, host buys the translator | Both sides showed the pop-up |
| 0.1.1 (2026-12-09), lock off | Both sides passed: pop-up on screen, Coroner's cause; 0 host/client differences; Blame Finder: nothing from this mod |
| API (2026-12-12, solo, Debug `--dn-cover`) | A `CauseFor` listener's text was used for both showings and `Shown` was heard twice; the "Coroner cause" check failed only because the cause came from the API (the check now accepts that) ([lines](test-logs/2026-12-12-api)) |
| Covered tips (2026-12-12, solo, Debug `--dn-cover`, Core essentials + Blame Finder) | A pretend crewmate's pop-up, another tip on top 1 s later: the pop-up came back once; covered again, it was not repeated. All checks passed ([lines](test-logs/2026-12-12-covered-tip)); Blame Finder: nothing from this mod |

Not yet played by two people.

## Building
`python -I tools/package_release.py` builds Release, checks the DLL has no test code and writes `release/Death_Notice-<version>.zip`. The game test (`src/DeathNotice/SelfTest`) is only in Debug builds.

## Licence
GPL-3.0 (LICENSE).
