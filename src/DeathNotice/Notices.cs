using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace DeathNoticeMod
{
    /// <summary>Watches every player slot for the moment a player goes from alive to dead, on this player's own screen. That
    /// covers every way to die (monsters, traps, falls, other mods' deaths) without patching any of them. After a short wait
    /// (so Coroner has shared the cause with everyone) it shows the game's own tip pop-up: "Name died" and the cause.
    /// Several deaths at once queue up, one pop-up after another. Nothing is sent over the network: each player's copy
    /// shows its own pop-ups, so it works with players who don't have the mod.</summary>
    internal class Notices : MonoBehaviour
    {
        struct Pending { public PlayerControllerB Player; public string Name; public float DiedAt; }

        readonly Dictionary<int, bool> wasDead = new Dictionary<int, bool>();
        readonly List<Pending> waiting = new List<Pending>();
        StartOfRound seenRound;
        float lastShown = -999f;

#if DEBUG
        /// <summary>Every pop-up shown, for the game test (header, body, from Coroner). Debug builds only.</summary>
        internal static int Skipped;
        internal static readonly List<(string header, string body, bool coroner)> Shown = new List<(string, string, bool)>();
#endif

        void Update()
        {
            var sor = StartOfRound.Instance;
            if (sor == null || sor.localPlayerController == null || sor.allPlayerScripts == null)
            {
                wasDead.Clear(); waiting.Clear(); seenRound = null;
                return;
            }
            if (sor != seenRound) { wasDead.Clear(); waiting.Clear(); seenRound = sor; }   // a new lobby: start fresh

            var players = sor.allPlayerScripts;
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                if (p == null) continue;
                bool dead = p.isPlayerDead;
                if (!wasDead.TryGetValue(i, out bool before)) { wasDead[i] = dead; continue; }   // first look (joining a lobby): no pop-up
                wasDead[i] = dead;
                if (!dead || before) continue;
                if (!Plugin.On) continue;
                if (p == sor.localPlayerController && !Plugin.ShowOwnDeath.Value) continue;
                waiting.Add(new Pending { Player = p, Name = string.IsNullOrWhiteSpace(p.playerUsername) ? "A crewmate" : p.playerUsername, DiedAt = Time.time });
            }

            if (waiting.Count == 0) return;
            var next = waiting[0];
            if (Time.time - next.DiedAt < Plugin.Delay.Value) return;
            if (Time.time - lastShown < Plugin.Gap.Value) return;
            if (OnDeathScreen(sor) && Time.time - next.DiedAt < 20f) return;   // hidden behind "LIFE SUPPORT: OFFLINE": wait
            waiting.RemoveAt(0);
            if (Plugin.NeedTranslator.Value && !HasTranslator())
            {
                Plugin.Log.LogInfo($"No pop-up for {next.Name}'s death: NeedsSignalTranslator is on and the ship has no Signal Translator out");
#if DEBUG
                Skipped++;
#endif
                return;
            }
            Show(next);
        }

        float spectatingSince = -1f;

        /// <summary>The local player is dead and the game still shows its death screen (the HUD, tip panel included, is hidden
        /// until spectating starts). Pop-ups wait until the spectator screen has faded in, so they're seen.</summary>
        bool OnDeathScreen(StartOfRound sor)
        {
            var me = sor.localPlayerController;
            var hud = HUDManager.Instance;
            if (me == null || !me.isPlayerDead || hud == null || hud.spectatingPlayerText == null) { spectatingSince = -1f; return false; }
            if (string.IsNullOrEmpty(hud.spectatingPlayerText.text)) { spectatingSince = -1f; return true; }
            if (spectatingSince < 0f) spectatingSince = Time.time;
            // the spectator screen fades in: wait until it's fully shown (or 4 s, whatever comes first)
            var group = hud.spectatingPlayerText.GetComponentInParent<CanvasGroup>();
            bool shown = group == null || group.alpha >= 0.95f;
            return Time.time - spectatingSince < (shown ? 0.3f : 4f);
        }

        /// <summary>The crew owns the Signal Translator and it isn't packed away in storage. Read from the ship's list of
        /// unlockables; if that has no entry by that name (a mod renamed it), any active Signal Translator in the scene counts.</summary>
        internal static bool HasTranslator() => TranslatorEntry(out bool owned) ? owned : Object.FindObjectOfType<SignalTranslator>() != null;

        internal static bool TranslatorEntry(out bool owned)
        {
            owned = false;
            var list = StartOfRound.Instance?.unlockablesList?.unlockables;
            if (list == null) return false;
            foreach (var u in list)
                if (u != null && u.unlockableName != null && u.unlockableName.Trim().Equals("Signal translator", System.StringComparison.OrdinalIgnoreCase))
                {
                    owned = (u.hasBeenUnlockedByPlayer || u.alreadyUnlocked) && !u.inStorage;
                    return true;
                }
            return false;
        }

        static bool sorDeadLocal() => StartOfRound.Instance?.localPlayerController != null && StartOfRound.Instance.localPlayerController.isPlayerDead;

        void Show(Pending d)
        {
            var hud = HUDManager.Instance;
            if (hud == null || d.Player == null) return;
            string cause = CoronerBridge.CauseText(d.Player, out bool coroner);
            string header = d.Name + " died";
            if (Plugin.Style.Value == PopupStyle.Banner && !sorDeadLocal())
                hud.DisplayGlobalNotification(header + ": " + cause);
            else if (sorDeadLocal())
                SpectatorTip.Show(hud, header, cause, Plugin.RedLook.Value);
            else
                hud.DisplayTip(header, cause, Plugin.RedLook.Value, false, "LC_Tip1");
            lastShown = Time.time;
#if DEBUG
            Shown.Add((header, cause, coroner));
#endif
            Plugin.Log.LogInfo($"Pop-up: {header}: {cause}{(coroner ? "" : " (the game's cause; Coroner had none)")}");
        }
    }
}
