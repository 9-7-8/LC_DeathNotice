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
        struct Pending { public PlayerControllerB Player; public string Name; public float DiedAt; public bool Again; }

        readonly Dictionary<int, bool> wasDead = new Dictionary<int, bool>();
        readonly List<Pending> waiting = new List<Pending>();
        StartOfRound seenRound;
        float lastShown = -999f;
        /// <summary>The tip pop-up on screen now and when it went up (null when it's a banner, a spectator tip, or gone).</summary>
        Pending? onTip; string onTipHeader; float onTipAt;
        /// <summary>How long the game's tip panel stays up.</summary>
        const float TipSeconds = 5f;

#if DEBUG
        /// <summary>Every pop-up shown, for the game test (header, body, from Coroner). Debug builds only.</summary>
        internal static int Skipped;
        /// <summary>Death pop-ups another tip covered (and that came back).</summary>
        internal static int Covered;
        internal static Notices Instance;
        void Awake() => Instance = this;
        /// <summary>Tests only: a pop-up for this (living) player, as if they had died.</summary>
        internal void TestEnqueue(PlayerControllerB p, string name) => waiting.Add(new Pending { Player = p, Name = name, DiedAt = Time.time });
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

            WatchTip();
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

        /// <summary>5ip (2026-12-11 play night: a pop-up was sent but not seen): the game's tip panel shows one tip at a time, and
        /// any other mod's tip in the next few seconds takes its place. If that happens, the death pop-up comes back once, after the
        /// usual gap. No patch: the panel's title is read each frame while ours should be up.</summary>
        void WatchTip()
        {
            if (onTip == null) return;
            var hud = HUDManager.Instance;
            if (Time.time - onTipAt > TipSeconds || hud == null || hud.tipsPanelHeader == null) { onTip = null; return; }
            if (hud.tipsPanelHeader.text == onTipHeader) return;
            var d = onTip.Value;
            onTip = null;
            Plugin.Log.LogInfo($"Another tip (\"{hud.tipsPanelHeader.text}\") covered {d.Name}'s death pop-up after {Time.time - onTipAt:0.0} s" + (d.Again ? "" : ": showing it again"));
#if DEBUG
            Covered++;
#endif
            if (d.Again || d.Player == null) return;
            d.Again = true;
            waiting.Insert(0, d);
            lastShown = Time.time;   // after the other tip has had its gap
        }

        void Show(Pending d)
        {
            var hud = HUDManager.Instance;
            if (hud == null || d.Player == null) return;
            bool coroner = false;
            string cause = Api.AskCause(d.Player) ?? CoronerBridge.CauseText(d.Player, out coroner);
            string header = d.Name + " died";
            if (Plugin.Style.Value == PopupStyle.Banner && !sorDeadLocal())
                hud.DisplayGlobalNotification(header + ": " + cause);
            else if (sorDeadLocal())
                SpectatorTip.Show(hud, header, cause, Plugin.RedLook.Value);
            else
            {
                hud.DisplayTip(header, cause, Plugin.RedLook.Value, false, "LC_Tip1");
                if (hud.tipsPanelHeader != null && hud.tipsPanelHeader.text == header) { onTip = d; onTipHeader = header; onTipAt = Time.time; }
                else Plugin.Log.LogWarning($"The game didn't show {d.Name}'s death pop-up (another tip had the panel)");
            }
            lastShown = Time.time;
#if DEBUG
            Shown.Add((header, cause, coroner));
#endif
            Api.RaiseShown(d.Player, header, cause);
            Plugin.Log.LogInfo($"Pop-up: {header}: {cause}{(coroner ? "" : " (the game's cause; Coroner had none)")}");
        }
    }
}
