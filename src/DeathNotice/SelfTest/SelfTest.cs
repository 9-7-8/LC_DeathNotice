using System;
using System.Collections;
using System.IO;
using System.Linq;
using BepInEx;
using UnityEngine;

namespace DeathNoticeMod
{
    /// <summary>Debug builds only (never in a release): with --deathnotice-test on the command line, watches the pop-ups
    /// Death Notice shows during Modpack Builder's smoke test (which kills the player after landing; in a LAN run both
    /// players die). For each pop-up: checks the game's tip panel (or banner) really holds its text, logs it, and saves a
    /// picture of the screen a moment later (BepInEx/deathnotice-N.png). Lines start "DN FACT" / "DN PASS" / "DN FAIL".</summary>
    internal static class SelfTest
    {
        internal static void Start(GameObject host)
        {
            if (!Environment.GetCommandLineArgs().Contains("--deathnotice-test")) return;
            host.AddComponent<Runner>();
            if (Environment.GetCommandLineArgs().Contains("--dn-need-translator")) Plugin.NeedTranslator.Value = true;   // a new save has none
            Plugin.Log.LogInfo($"DN FACT test = on, NeedsSignalTranslator={Plugin.NeedTranslator.Value}");
        }

        /// <summary>Each parent up to the canvas: name, active, CanvasGroup alpha, Animator, so a hidden HUD part shows.</summary>
        static string Chain(Transform t)
        {
            var parts = new System.Collections.Generic.List<string>();
            for (; t != null; t = t.parent)
            {
                var cg = t.GetComponent<CanvasGroup>();
                var an = t.GetComponent<Animator>();
                parts.Add($"{t.name}[{(t.gameObject.activeSelf ? "on" : "OFF")}{(cg != null ? $" a={cg.alpha:0.00}" : "")}{(an != null ? " anim" : "")} s={t.localScale.x:0.00}]");
            }
            return string.Join(" < ", parts);
        }

        static bool me0() => StartOfRound.Instance?.localPlayerController != null && StartOfRound.Instance.localPlayerController.isPlayerDead;

        class Runner : MonoBehaviour
        {
            int checkedCount, skippedSeen;
            bool entryLogged, bought, reportedOwned;

            void Update()
            {
                if (checkedCount < Notices.Shown.Count) StartCoroutine(Check(checkedCount++));
                if (!entryLogged && StartOfRound.Instance?.unlockablesList != null && StartOfRound.Instance.localPlayerController != null)
                {
                    entryLogged = true;
                    bool found = Notices.TranslatorEntry(out bool owned);
                    Plugin.Log.LogInfo($"DN FACT translator_entry = found {found}, owned {owned}, HasTranslator {Notices.HasTranslator()}");
                    Plugin.Log.LogInfo($"DN {(found ? "PASS" : "FAIL")} translator_entry_found");
                }
                if (!bought && Environment.GetCommandLineArgs().Contains("--dn-buy-translator") && entryLogged)
                {
                    var sor = StartOfRound.Instance;
                    var term = FindObjectOfType<Terminal>();
                    if (sor != null && sor.IsServer && term != null)
                    {
                        bought = true;
                        int id = sor.unlockablesList.unlockables.FindIndex(u => u.unlockableName.Trim().Equals("Signal translator", StringComparison.OrdinalIgnoreCase));
                        sor.BuyShipUnlockableServerRpc(id, term.groupCredits);   // the host buys it (no cost, test only)
                        Plugin.Log.LogInfo($"DN FACT bought_translator = unlockable {id}");
                    }
                }
                if (!reportedOwned && Environment.GetCommandLineArgs().Contains("--dn-buy-translator") && Notices.HasTranslator())
                {
                    reportedOwned = true;
                    Plugin.Log.LogInfo("DN FACT has_translator = True");
                }
                if (skippedSeen < Notices.Skipped)
                {
                    skippedSeen = Notices.Skipped;
                    Plugin.Log.LogInfo($"DN {(Plugin.NeedTranslator.Value && !Notices.HasTranslator() ? "PASS" : "FAIL")} locked_without_translator (skipped {skippedSeen}, shown {Notices.Shown.Count})");
                }
            }

            IEnumerator Check(int n)
            {
                var (header, body, coroner) = Notices.Shown[n];
                yield return null;
                var hud = HUDManager.Instance;
                bool onScreen;
                if (me0() && SpectatorTip.Last != null)
                {
                    var texts = SpectatorTip.Last.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(x => x.text).ToList();
                    onScreen = texts.Contains(header) && texts.Contains(body);
                    Plugin.Log.LogInfo($"DN FACT popup{n + 1}_spectator_chain = {Chain(SpectatorTip.Last.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).First(x => x.text == header).transform)}");
                }
                else if (Plugin.Style.Value == PopupStyle.Banner)
                    onScreen = hud != null && hud.globalNotificationText.text == header + ": " + body;
                else
                    onScreen = hud != null && hud.tipsPanelHeader.text == header && hud.tipsPanelBody.text == body;
                var me = StartOfRound.Instance?.localPlayerController;
                Plugin.Log.LogInfo($"DN FACT popup{n + 1} = {header} | {body} | coroner={coroner} | local player dead={me != null && me.isPlayerDead}");
                Plugin.Log.LogInfo($"DN {(onScreen ? "PASS" : "FAIL")} popup{n + 1}_on_screen");
                Plugin.Log.LogInfo($"DN {(coroner ? "PASS" : "FAIL")} popup{n + 1}_coroner_cause");
                if (hud != null)
                {
                    Plugin.Log.LogInfo($"DN FACT popup{n + 1}_tip_chain = {Chain(hud.tipsPanelHeader.transform)}");
                    Plugin.Log.LogInfo($"DN FACT popup{n + 1}_banner_chain = {Chain(hud.globalNotificationText.transform)}");
                }
                yield return new WaitForSecondsRealtime(0.8f);
                string file = Path.Combine(Paths.BepInExRootPath, $"deathnotice-{n + 1}.png");
                ScreenCapture.CaptureScreenshot(file);
                Plugin.Log.LogInfo($"DN FACT picture{n + 1} = {Path.GetFileName(file)}");
            }
        }
    }
}
