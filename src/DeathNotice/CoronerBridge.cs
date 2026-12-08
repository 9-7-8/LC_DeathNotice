using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using GameNetcodeStuff;

namespace DeathNoticeMod
{
    /// <summary>The cause of death text. With Coroner installed, it's Coroner's own text for that player's cause (the same
    /// lines its end-of-day report picks from, so modded monsters and Coroner add-ons are covered, in Coroner's language). Coroner
    /// shares each cause with every player a moment after the death, which is why the pop-up waits a little. Without Coroner,
    /// a plain line from the game's own cause of death. Only <see cref="FromCoroner"/> touches Coroner's types.</summary>
    internal static class CoronerBridge
    {
        internal const string Guid = "com.elitemastereric.coroner";
        internal static bool Present => Chainloader.PluginInfos.ContainsKey(Guid);

        internal static string CauseText(PlayerControllerB player, out bool fromCoroner)
        {
            fromCoroner = false;
            if (Present)
            {
                try
                {
                    string s = FromCoroner(player);
                    if (!string.IsNullOrWhiteSpace(s)) { fromCoroner = true; return s.Trim(); }
                }
                catch (Exception e) { Plugin.Log.LogWarning("Couldn't read Coroner's cause of death, using the game's: " + e.Message); }
            }
            return Vanilla(player.causeOfDeath);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static string FromCoroner(PlayerControllerB player)
        {
            var cause = Coroner.API.GetCauseOfDeath(player);
            if (!cause.HasValue) return null;
            // Coroner picks one of several lines at random; seeding with the day's map seed and the player makes every
            // player's screen pick the same line for the same death.
            int seed = (StartOfRound.Instance != null ? StartOfRound.Instance.randomMapSeed : 0) * 31 + (int)player.playerClientId;
            return Coroner.API.StringifyCauseOfDeath(cause.Value, new System.Random(seed));
        }

        internal static string Vanilla(CauseOfDeath c)
        {
            switch (c)
            {
                case CauseOfDeath.Bludgeoning: return "Was beaten to death.";
                case CauseOfDeath.Gravity: return "Fell to their death.";
                case CauseOfDeath.Blast: return "Was caught in an explosion.";
                case CauseOfDeath.Strangulation: return "Was strangled.";
                case CauseOfDeath.Suffocation: return "Suffocated.";
                case CauseOfDeath.Mauling: return "Was mauled.";
                case CauseOfDeath.Gunshots: return "Was shot.";
                case CauseOfDeath.Crushing: return "Was crushed.";
                case CauseOfDeath.Drowning: return "Drowned.";
                case CauseOfDeath.Abandoned: return "Was left behind.";
                case CauseOfDeath.Electrocution: return "Was electrocuted.";
                case CauseOfDeath.Kicking: return "Was kicked to death.";
                case CauseOfDeath.Burning: return "Burned to death.";
                case CauseOfDeath.Stabbing: return "Was stabbed.";
                case CauseOfDeath.Fan: return "Was caught in a fan.";
                case CauseOfDeath.Inertia: return "Hit something too hard.";
                case CauseOfDeath.Snipping: return "Was snipped.";
                case CauseOfDeath.Scratching: return "Was scratched to death.";
                default: return "Died. Nobody knows how.";
            }
        }
    }
}
