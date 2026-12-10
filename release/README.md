# Death Notice

**Know the moment a crewmate dies, and how.** No more "wait, where's Meg?" ten minutes later, or finding out at the end-of-day report. When anyone in the crew dies, everyone gets the game's own pop-up:

```
Meg died
Was eaten by a Bracken.
```

![A crewmate's death, seen by a player still alive](https://raw.githubusercontent.com/9-7-8/LC_DeathNotice/main/docs/alive.png)

- **Coroner's causes of death.** Uses Coroner's death messages, so modded monsters, traps and every Coroner add-on in your pack name the real killer.
- **Dead players see it too.** The game hides its pop-ups while you spectate; Death Notice shows them on the spectator screen, so the dead know who's next.
- **Looks like the game.** The vanilla tip pop-up (or the vanilla one-line banner if you prefer).
- **Optional: earn it.** Turn on `NeedsSignalTranslator` and the pop-ups only work once your crew owns the Signal Translator.
- **Client-side.** Nobody else needs it; nothing goes over the network.
- Every setting in LethalConfig, in game.

![The pop-up on the spectator screen](https://raw.githubusercontent.com/9-7-8/LC_DeathNotice/main/docs/spectating.png)

## Settings
`Enabled`, `ShowOwnDeath`, `NeedsSignalTranslator` (off), `Style` (Tip or Banner), `RedWarningLook`, `DelaySeconds`, `SecondsBetweenPopups`.

## Testing
Tested automatically in two-copy LAN games on v81 with Coroner and a large modpack: the living player and the spectating dead player both saw the pop-up with the same Coroner line; the Signal Translator option was tested with and without the translator. Not yet played by two people.

<details><summary>Every test run</summary>

| Date | Setup | Result |
|---|---|---|
| 2026-12-08 | LAN host + client, Experimentation, lock off | Both saw the pop-up, same line |
| 2026-12-08 | Same, NeedsSignalTranslator on, no translator | No pop-up (as intended) |
| 2026-12-08 | Same, NeedsSignalTranslator on, translator bought | Both saw the pop-up |
| 2026-12-09 | 0.1.1, LAN host + client, Experimentation, lock off | Both saw the pop-up with Coroner's cause |

</details>

Source and details: https://github.com/9-7-8/LC_DeathNotice
