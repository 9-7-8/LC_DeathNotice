# Death Notice

**Know the moment a crewmate dies, and how.** No more "wait, where's Meg?" ten minutes later, or finding out at the
end-of-day report. When anyone in the crew dies, you get the game's own pop-up:

```
Meg died
Was eaten by a Bracken.
```

![A crewmate's death, seen by a player still alive](https://raw.githubusercontent.com/9-7-8/LC_DeathNotice/main/docs/alive.png)

## What you get

- **Coroner's causes of death.** The cause line is Coroner's text, so modded monsters, traps and every Coroner add-on in
  your pack name the real killer.
- **Dead players see it too.** The game hides its pop-ups while you spectate. Death Notice shows them on the spectator
  screen, so the dead know who's next.
- **Looks like the game.** It is the game's own tip pop-up, or its one-line banner if you prefer.
- **A pop-up that gets covered comes back.** If another tip takes the panel within 5 seconds, the death pop-up shows once
  more.
- **Optional: earn it.** Turn on `NeedsSignalTranslator` and the pop-ups only work once your crew owns the Signal
  Translator and it isn't in storage.

![The pop-up on the spectator screen](https://raw.githubusercontent.com/9-7-8/LC_DeathNotice/main/docs/spectating.png)

## What it needs

- Lethal Company v81 and [BepInEx 5](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/).
- [Coroner](https://thunderstore.io/c/lethal-company/p/EliteMasterEric/Coroner/) for the cause of death. Without it the
  mod still runs and shows a plain line for the game's own cause.
- **Client-side.** Nothing goes over the network. Anyone who wants the pop-ups installs it; players without it are
  unaffected.
- Works with [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) (settings in game) and
  LobbyCompatibility (listed as client-only).

## Settings

In the BepInEx config (`nine78.deathnotice.cfg`) or LethalConfig's menu. All of them work straight away.

| Setting | Default | What it does |
|---|---|---|
| `Enabled` | on | The whole mod on or off |
| `ShowOwnDeath` | on | Also show the pop-up for your own death, once you're spectating |
| `NeedsSignalTranslator` | off | Only show pop-ups once the crew owns the Signal Translator |
| `Style` | Tip | `Tip` = the tip panel, bottom right. `Banner` = the one-line notice. A dead player always gets the tip panel |
| `RedWarningLook` | on | The red warning look and sound for the tip panel |
| `DelaySeconds` | 1.5 | How long after a death the pop-up shows |
| `SecondsBetweenPopups` | 4 | The gap between pop-ups when several people die close together |

## Install

Download the zip from the [releases page](https://github.com/9-7-8/LC_DeathNotice/releases) and import it in your mod
manager (r2modman or Gale: import local mod), or copy the zip's `BepInEx` folder into the game folder.

## Known limits

- Coroner's end-of-day report picks its own wording, so it may word the same death differently from the pop-up.
- The pop-up shows about 1.5 seconds after the death, because Coroner shares the cause a moment later.

## Testing

Tested automatically in two-copy LAN games on v81 with Coroner and a large modpack: the living player and the spectating
dead player both saw the pop-up with the same Coroner line, and the Signal Translator option was tested with and without
the translator. Not yet played by two people. Several deaths close together and the Banner style have not been checked
on screen.

## Licence

[GPL-3.0](https://github.com/9-7-8/LC_DeathNotice/blob/HEAD/LICENSE). The cause-of-death text comes from Coroner by
EliteMasterEric at run time; none of it ships with this mod.

Developers: see [DEVELOPERS.md](https://github.com/9-7-8/LC_DeathNotice/blob/HEAD/DEVELOPERS.md).
