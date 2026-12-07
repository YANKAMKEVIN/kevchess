using KevChess.Core;
using KevChess.Core.Ux;
using KevChess.Game.Audio;
using KevChess.Game.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.UI
{
    /// <summary>Conseils de la première partie (jouer un coup, tourner la vue, recentrer), notés sur un carton de feutre.</summary>
    public sealed partial class Hud
    {
        BoardTips tips;
        GameObject tipsBubble;
        Text tipsText, tipsCounter;

        void BuildTips()
        {
            tips = new BoardTips(GamePrefs.TipsStep);

            var bubble = UIKit.Felt("Tips", hudGroup.transform);
            tipsBubble = bubble.gameObject;
            UIKit.Anchor(bubble.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 340), new Vector2(980, 196));
            // Note de marge : filet brique vertical, comme sur la feuille de partie.
            var margin = UIKit.Rule("Margin", bubble.transform, ClubTheme.Brick, 5);
            UIKit.Anchor(margin.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34, 0), new Vector2(5, 132));

            tipsCounter = UIKit.Label("Counter", bubble.transform, "", 28, UIKit.TextDim, TextAnchor.UpperLeft, FontStyle.Italic);
            UIKit.Stretch(tipsCounter.rectTransform, 58, 130, 220, 20);
            tipsText = UIKit.Label("Text", bubble.transform, "", 34, UIKit.Text, TextAnchor.MiddleLeft);
            UIKit.Stretch(tipsText.rectTransform, 58, 20, 220, 58);
            tipsText.resizeTextForBestFit = true;
            tipsText.resizeTextMinSize = 22;
            tipsText.resizeTextMaxSize = 34;

            var skip = UIKit.Button("Skip", bubble.transform, "Passer", () =>
            {
                sfx.Play(Sfx.Click);
                tips.Skip();
                SaveTips();
            }, UIKit.TextDim, 30);
            UIKit.Anchor((RectTransform)skip.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-26, 0), new Vector2(180, ClubMetrics.Button));
            tipsBubble.SetActive(false);
        }

        void SaveTips() => GamePrefs.TipsStep = tips.Step;

        /// <summary>Glissement de caméra (pixels), pour la bulle « tourner la vue ».</summary>
        public void NotifyCameraOrbited(Vector2 pixelDelta)
        {
            if (tips != null && tips.OnOrbit(pixelDelta.magnitude)) SaveTips();
        }

        void NotifyTipGesture(BoardGesture gesture)
        {
            if (tips != null && tips.OnGesture(gesture)) SaveTips();
        }

        /// <summary>Réglages : rejoue les bulles depuis la première.</summary>
        void RestartTips()
        {
            tips.Restart();
            SaveTips();
        }

        void UpdateTips()
        {
            bool show = tips.Active && match.Game != null && !match.Game.IsOver && !reviewing && !IsBlockingOverlayOpen;
            if (tipsBubble.activeSelf != show) tipsBubble.SetActive(show);
            if (!show) return;
            tipsText.text = tips.Text;
            tipsCounter.text = "Conseil " + tips.Counter;
        }
    }
}
