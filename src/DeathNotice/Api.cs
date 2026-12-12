using System;
using GameNetcodeStuff;

namespace DeathNoticeMod
{
    /// <summary>For other mods (QUEUE 5hr, her standard 2026-12-08). Supply your own cause-of-death text for deaths your mod
    /// causes, and hear each pop-up. Main thread only. Best effort stability: documented, may still change before 1.0. Safe to
    /// find by reflection ("DeathNoticeMod.Api"). Since 0.2.0.</summary>
    public static class Api
    {
        /// <summary>Asked first for each pop-up's cause line: return your text for a death your mod caused, or null to let
        /// Death Notice use Coroner's cause (or the game's). Several mods can add one; the first non-empty answer wins.
        /// A listener that throws is skipped.</summary>
        public static event Func<PlayerControllerB, string> CauseFor;

        /// <summary>Raised when a pop-up shows: the player who died, the title ("Name died") and the cause line.</summary>
        public static event Action<PlayerControllerB, string, string> Shown;

        internal static string AskCause(PlayerControllerB p)
        {
            if (CauseFor == null || p == null) return null;
            foreach (Func<PlayerControllerB, string> f in CauseFor.GetInvocationList())
            {
                try { var s = f(p); if (!string.IsNullOrWhiteSpace(s)) return s.Trim(); }
                catch (Exception e) { Plugin.Log.LogWarning("Another mod's cause of death failed: " + e.Message); }
            }
            return null;
        }

        internal static void RaiseShown(PlayerControllerB p, string header, string cause)
        {
            if (Shown == null) return;
            foreach (Action<PlayerControllerB, string, string> a in Shown.GetInvocationList())
                try { a(p, header, cause); } catch (Exception e) { Plugin.Log.LogWarning("Another mod's Shown listener failed: " + e.Message); }
        }
    }
}
