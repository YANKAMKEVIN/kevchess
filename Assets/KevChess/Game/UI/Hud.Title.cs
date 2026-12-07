using System;
using System.Collections.Generic;
using KevChess.Game.Audio;
using KevChess.Game.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.UI
{
    /// <summary>
    /// Écran titre « club d'échecs » : en-tête de lettre du cercle en haut à gauche, pendule du club en haut à droite (sa
    /// trotteuse avance d'un cran par seconde, le mouvement au repos), plateau qui tourne au milieu, et la feuille de partie
    /// en bas : l'action principale (« Ouvrir la partie ») puis les modes écrits à la main dans les colonnes Blancs et Noirs.
    /// </summary>
    public sealed partial class Hud
    {
        const float MenuDriftDegreesPerSecond = 7f;
        const float SheetTilt = -1.2f;
        Button playAIButton;

        void BuildMenu()
        {
            menuOverlay = UIKit.Rect("Menu", transform).gameObject;
            var root = (RectTransform)menuOverlay.transform;
            UIKit.Stretch(root);
            var dim = menuOverlay.AddComponent<Image>();
            dim.sprite = ClubTheme.White;
            dim.color = ClubTheme.ToColor(ClubPalette.FeltDeep, 0.30f);
            menuOverlay.AddComponent<CanvasGroup>();
            menuOverlay.SetActive(false);

            BuildLetterhead(root);
            BuildEmblem(root);
            BuildScoreSheet(root);
        }

        /// <summary>En-tête de lettre du cercle, aligné à gauche (pas d'affiche centrée).</summary>
        void BuildLetterhead(RectTransform root)
        {
            var head = UIKit.Rect("Letterhead", root);
            UIKit.Anchor(head, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60, -86), new Vector2(660, 300));
            var club = UIKit.Label("Club", head, ClubVocabulary.ClubLine, 34, UIKit.TextDim, TextAnchor.UpperLeft);
            UIKit.Anchor(club.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4, 0), new Vector2(660, 46));
            var name = UIKit.Label("Title", head, ClubVocabulary.GameName, 132, UIKit.Text, TextAnchor.UpperLeft, FontStyle.Bold);
            UIKit.Anchor(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0, -40), new Vector2(660, 160));
            name.gameObject.AddComponent<Shadow>().effectColor = ClubTheme.ToColor(ClubPalette.Ink, 0.6f);
            var rule = UIKit.Rule("Rule", head, ClubTheme.Brick, 8);
            UIKit.Anchor(rule.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6, -204), new Vector2(380, 8));
            var motto = UIKit.Label("Motto", head, ClubVocabulary.Motto, 34, UIKit.TextDim, TextAnchor.UpperLeft, FontStyle.Italic);
            UIKit.Anchor(motto.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6, -224), new Vector2(660, 50));
        }

        /// <summary>Pendule du club, posée en haut à droite : sa trotteuse avance seule (mouvement signature au repos).</summary>
        void BuildEmblem(RectTransform root)
        {
            var box = UIKit.Rect("Emblem", root);
            UIKit.Anchor(box, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-44, -112), new Vector2(316, 150));
            var clock = ClubPendulum.Build(box, "", "", 20, 20);
            clock.SetTimed(true);
            clock.White.Name.gameObject.SetActive(false);
            clock.Black.Name.gameObject.SetActive(false);
            clock.SetRunning(0);
            clock.SetFace(0, 330, 90);
            clock.SetFace(1, 300, 210);
            clock.FreeRun = true;
        }

        /// <summary>Feuille de partie : en-tête, action principale, puis une ligne par paire de modes (colonnes Blancs / Noirs).</summary>
        void BuildScoreSheet(RectTransform root)
        {
            var sheet = UIKit.Sheet("Card", root);
            var card = sheet.rectTransform;
            UIKit.Anchor(card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 44), new Vector2(980, 760));
            card.localRotation = Quaternion.Euler(0, 0, SheetTilt);
            var stack = UIKit.VStack(card, 0, 0);
            stack.padding = new RectOffset(40, 40, 28, 34);
            FitHeight(card);

            // En-tête : titre de la feuille à gauche, date du jour à droite.
            var header = UIKit.Rect("Header", card);
            UIKit.Size(header.gameObject.AddComponent<LayoutElement>(), 58);
            var title = UIKit.Label("Title", header, ClubVocabulary.SheetTitle, 30, UIKit.Text, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIKit.Stretch(title.rectTransform);
            var date = UIKit.Label("Date", header, ClubVocabulary.SheetDate(DateTime.Now), 30, UIKit.TextDim, TextAnchor.MiddleRight, FontStyle.Italic);
            UIKit.Stretch(date.rectTransform);
            var headRule = UIKit.Rule("Rule", header, ClubTheme.Ink, 3);
            Bottom(headRule.rectTransform, 0);

            Spacer(card, 18);
            // Action principale : Retour à l'échiquier, Reprendre la partie, ou à défaut Ouvrir la partie (contre l'IA).
            continueButton = PrimaryFiche(card, "Continue", ClubVocabulary.BackToBoard, () => ShowMenu(false));
            resumeButton = PrimaryFiche(card, "Resume", ClubVocabulary.ResumeGame, () => { if (match.ResumeSaved()) ShowMenu(false); });
            playAIButton = PrimaryFiche(card, "PlayAI", ClubVocabulary.OpenGame, OpenAISetup);
            Spacer(card, 14);

            // En-têtes de colonnes de la feuille : N°, Blancs, Noirs.
            var cols = SheetRow(card, "Columns", 52, out var noCol, out var whiteCol, out var blackCol);
            UIKit.Stretch(UIKit.Label("No", noCol, "N°", 28, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold).rectTransform);
            UIKit.Stretch(UIKit.Label("White", whiteCol, ClubVocabulary.WhiteColumn, 28, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold).rectTransform);
            UIKit.Stretch(UIKit.Label("Black", blackCol, ClubVocabulary.BlackColumn, 28, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold).rectTransform);
            _ = cols;

            var entries = new List<(string name, string text, Action action)>
            {
                ("Local", ClubVocabulary.LocalGame, OpenLocalSetup),
                ("VsAI", ClubVocabulary.VersusAI, OpenAISetup),
                ("Legends", ClubVocabulary.Legends, () => { Show(menuOverlay, false); LegendsRequested?.Invoke(); }),
                ("Puzzles", ClubVocabulary.Puzzles, OpenPuzzleList),
                ("Settings", ClubVocabulary.Settings, OpenSettings),
            };
            if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
                entries.Add(("Quit", ClubVocabulary.Quit, Application.Quit));
            // Les lignes de modes, regroupées (chemins stables pour la recette automatique : Menu/Card/Modes/RowN/…).
            var modes = UIKit.Rect("Modes", card);
            UIKit.VStack(modes, 0);
            UIKit.Size(modes.gameObject.AddComponent<LayoutElement>(), (entries.Count + 1) / 2 * ClubMetrics.Row);
            for (int i = 0; i < entries.Count; i += 2)
            {
                SheetRow(modes, "Row" + i / 2, ClubMetrics.Row, out var no, out var white, out var black);
                UIKit.Stretch(UIKit.Label("No", no, (i / 2 + 1).ToString(), 34, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Italic).rectTransform);
                SheetCell(white, entries[i]);
                if (i + 1 < entries.Count) SheetCell(black, entries[i + 1]);
            }
        }

        Button PrimaryFiche(RectTransform card, string name, string text, Action action)
        {
            var b = UIKit.Button(name, card, text, () => { sfx.Play(Sfx.Click); action(); }, null, 50);
            UIKit.Size(b, ClubMetrics.Primary);
            UIKit.Primary(b);
            return b;
        }

        /// <summary>Ligne réglée de la feuille : marge du numéro (filet brique), colonnes Blancs et Noirs séparées d'un filet.</summary>
        static RectTransform SheetRow(RectTransform card, string name, float height, out RectTransform no, out RectTransform white, out RectTransform black)
        {
            var row = UIKit.Rect(name, card);
            UIKit.Size(row.gameObject.AddComponent<LayoutElement>(), height);
            const float noWidth = 96f;
            no = UIKit.Rect("NoCell", row);
            no.anchorMin = new Vector2(0f, 0f);
            no.anchorMax = new Vector2(0f, 1f);
            no.pivot = new Vector2(0f, 0.5f);
            no.offsetMin = Vector2.zero;
            no.offsetMax = new Vector2(noWidth, 0);
            white = UIKit.Rect("WhiteCell", row);
            white.anchorMin = new Vector2(0f, 0f);
            white.anchorMax = new Vector2(0.5f, 1f);
            white.offsetMin = new Vector2(noWidth, 0);
            white.offsetMax = new Vector2(noWidth / 2, 0);
            black = UIKit.Rect("BlackCell", row);
            black.anchorMin = new Vector2(0.5f, 0f);
            black.anchorMax = new Vector2(1f, 1f);
            black.offsetMin = new Vector2(noWidth / 2, 0);
            black.offsetMax = Vector2.zero;

            Bottom(UIKit.Rule("Rule", row, ClubTheme.ToColor(ClubPalette.InkSoft), 2).rectTransform, 0);
            Vertical(UIKit.Rule("Margin", row, ClubTheme.Brick, 4).rectTransform, noWidth);
            Vertical(UIKit.Rule("Split", row, ClubTheme.ToColor(ClubPalette.InkSoft), 2).rectTransform, -1);
            return row;
        }

        /// <summary>Case de la feuille : le mode est écrit à la main ; la case entière se touche (et s'assombrit sous le doigt).</summary>
        void SheetCell(RectTransform cell, (string name, string text, Action action) e)
        {
            var img = cell.gameObject.AddComponent<Image>();
            img.sprite = ClubTheme.White;
            img.color = ClubTheme.Paper;
            var b = cell.gameObject.AddComponent<Button>();
            var colors = b.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.97f, 0.96f, 0.93f);
            colors.pressedColor = new Color(0.82f, 0.78f, 0.72f);
            colors.fadeDuration = 0.06f;
            b.colors = colors;
            b.targetGraphic = img;
            b.name = e.name;
            var label = UIKit.Label("Label", cell, e.text, 44, UIKit.Text, TextAnchor.MiddleCenter, FontStyle.Italic);
            UIKit.Stretch(label.rectTransform, 10, 4, 10, 4);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 24;
            label.resizeTextMaxSize = 44;
            var action = e.action;
            b.onClick.AddListener(() => { sfx.Play(Sfx.Click); action(); });
        }

        static void Spacer(RectTransform parent, float height) =>
            UIKit.Size(UIKit.Rect("Space", parent).gameObject.AddComponent<LayoutElement>(), height);

        static void Bottom(RectTransform rule, float y)
        {
            rule.anchorMin = new Vector2(0f, 0f);
            rule.anchorMax = new Vector2(1f, 0f);
            rule.pivot = new Vector2(0.5f, 0f);
            rule.anchoredPosition = new Vector2(0, y);
            rule.sizeDelta = new Vector2(0, rule.sizeDelta.y);
        }

        /// <summary>Filet vertical à <paramref name="x"/> px du bord gauche (négatif : au milieu de la ligne).</summary>
        static void Vertical(RectTransform rule, float x)
        {
            float t = rule.sizeDelta.y;
            rule.anchorMin = new Vector2(x < 0 ? 0.5f : 0f, 0f);
            rule.anchorMax = new Vector2(x < 0 ? 0.5f : 0f, 1f);
            rule.pivot = new Vector2(0.5f, 0.5f);
            rule.anchoredPosition = new Vector2(x < 0 ? 48f : x, 0);
            rule.sizeDelta = new Vector2(t, 0);
        }
    }
}
