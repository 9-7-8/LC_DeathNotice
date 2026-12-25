using TMPro;
using UnityEngine;

namespace DeathNoticeMod
{
    /// <summary>While you're dead the game fades out the whole in-game HUD (IngamePlayerHUD's alpha goes to 0), the tip panel
    /// with it, so a normal tip never shows to a spectator. This shows a copy of the game's own tip panel (same look, same
    /// animation) placed where the real one is, but under the part of the HUD that stays visible while spectating (where
    /// "(Spectating: name)" is written). Each copy removes itself after a few seconds.</summary>
    internal static class SpectatorTip
    {
        /// <summary>How long a copy stays before it removes itself: the tip animation and a little more.</summary>
        const float CopyLifeSeconds = 7f;

#if DEBUG
        internal static GameObject Last;   // for the game test
#endif

        internal static void Show(HUDManager hud, string header, string body, bool warning)
        {
            Transform container = hud.tipsPanelAnimator.transform.parent;   // HintPanelContainer
            Transform visible = hud.spectatingPlayerText.transform.parent;
            var copy = Object.Instantiate(container.gameObject, visible, true);
            copy.name = "DeathNoticeSpectatorTip";
            copy.transform.SetAsLastSibling();
            Set(copy.transform, container, hud.tipsPanelHeader.transform, header);
            Set(copy.transform, container, hud.tipsPanelBody.transform, body);
            var anim = copy.transform.Find(PathFrom(container, hud.tipsPanelAnimator.transform))?.GetComponent<Animator>();
            if (anim != null) anim.SetTrigger(warning ? "TriggerWarning" : "TriggerHint");
            RoundManager.PlayRandomClip(hud.UIAudio, warning ? hud.warningSFX : hud.tipsSFX, randomize: false);
            Object.Destroy(copy, CopyLifeSeconds);
#if DEBUG
            Last = copy;
#endif
        }

        static void Set(Transform copyRoot, Transform originalRoot, Transform originalText, string text)
        {
            var t = copyRoot.Find(PathFrom(originalRoot, originalText))?.GetComponent<TextMeshProUGUI>();
            if (t != null) t.text = text;
        }

        static string PathFrom(Transform root, Transform t)
        {
            string path = t.name;
            for (var p = t.parent; p != null && p != root; p = p.parent) path = p.name + "/" + path;
            return path;
        }
    }
}
