using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace DeathNoticeMod
{
    internal enum PopupStyle { Tip, Banner }

    /// <summary>Death Notice: when anyone in the crew dies, everyone gets the game's own tip pop-up saying who died and how,
    /// with Coroner's cause of death text. Client-side: each player who has it sees the pop-ups.</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(CoronerBridge.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(LethalConfigSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(LobbyCompat.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.deathnotice", Name = "Death Notice", Version = "0.1.1";
        internal const string Description = "A pop-up when anyone in the crew dies: who died and how, with Coroner's cause of death.";
        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled, ShowOwnDeath, NeedTranslator, RedLook;
        internal static ConfigEntry<PopupStyle> Style;
        internal static ConfigEntry<float> Delay, Gap;

        internal static bool On => Enabled == null || Enabled.Value;

        void Awake()
        {
            Log = Logger;
            Enabled = Config.Bind("General", "Enabled", true,
                "Show a pop-up when anyone in the crew dies: who died and how.");
            ShowOwnDeath = Config.Bind("General", "ShowOwnDeath", true,
                "Show the pop-up for your own death too, so you learn how you died before the end-of-day report.");
            NeedTranslator = Config.Bind("General", "NeedsSignalTranslator", false,
                "Off: the pop-ups always show. On: they only show once the crew owns the Signal Translator (bought from the store and not packed away in storage), as if the ship's transmitter reports the death.");
            Style = Config.Bind("Look", "Style", PopupStyle.Tip,
                "Tip: the game's tip pop-up at the bottom right, the name as its title and the cause under it. Banner: the game's one-line notice at the bottom of the screen (like \"New creature data sent to terminal!\").");
            RedLook = Config.Bind("Look", "RedWarningLook", true,
                "Tip style only: use the game's red warning look and sound. Off: the plain tip look and its softer sound.");
            Delay = Config.Bind("Timing", "DelaySeconds", 1.5f, new ConfigDescription(
                "How long after a death the pop-up shows. Coroner shares the cause with everyone a moment after the death; much shorter and the pop-up may show the game's plainer cause instead.",
                new AcceptableValueRange<float>(0.5f, 10f)));
            Gap = Config.Bind("Timing", "SecondsBetweenPopups", 4f, new ConfigDescription(
                "When several people die close together, the pop-ups come one after another, this many seconds apart.",
                new AcceptableValueRange<float>(1f, 10f)));

            LethalConfigSupport.TryRegister(Config, Description, Logger,
                "General/Enabled", "General/ShowOwnDeath", "General/NeedsSignalTranslator", "Look/Style", "Look/RedWarningLook", "Timing/DelaySeconds", "Timing/SecondsBetweenPopups");
            LobbyCompat.TryRegister(Logger);

            var go = new GameObject("DeathNotice") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<Notices>();
#if DEBUG
            SelfTest.Start(go);
#endif
            Log.LogInfo($"{Name} {Version} loaded ({(CoronerBridge.Present ? "with Coroner's causes" : "Coroner not installed: the game's own causes")}){(On ? "" : "; it's turned off in the settings")}");
        }
    }
}
