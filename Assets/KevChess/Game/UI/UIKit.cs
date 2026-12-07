using System;
using System.Collections.Generic;
using KevChess.Core.Ux;
using KevChess.Game.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.UI
{
    /// <summary>
    /// Fabriques d'éléments uGUI à l'identité « feuille de partie de club » (module <c>Game/Theme</c>) : fiches de papier à
    /// coin corné pour les boutons, tapis de feutre cerclé de bois pour les fenêtres, encre et brique pour le texte.
    /// Les anciennes couleurs (Cyan, Magenta…) restent comme des <b>rôles</b> : elles sont relues par <see cref="ClubText"/>
    /// et écrites avec l'encre de la surface qui porte le texte.
    /// </summary>
    public static class UIKit
    {
        // Rôles hérités de l'interface néon : seule leur teinte compte (voir ClubPalette.ToneOf).
        /// <summary>Rôle « mise en avant » (camp des Blancs, titres).</summary>
        public static readonly Color Cyan = new Color(0.30f, 0.92f, 1f);
        /// <summary>Rôle « mise en avant » (camp des Noirs, actions fortes).</summary>
        public static readonly Color Magenta = new Color(1f, 0.30f, 0.85f);
        /// <summary>Ancien verre sombre : devient du feutre.</summary>
        public static readonly Color Glass = new Color(0.05f, 0.06f, 0.12f, 0.78f);
        public static readonly Color GlassStrong = new Color(0.04f, 0.04f, 0.09f, 0.92f);
        /// <summary>Rôle « texte courant ».</summary>
        public static readonly Color Text = new Color(0.90f, 0.95f, 1f);
        /// <summary>Rôle « texte secondaire ».</summary>
        public static readonly Color TextDim = new Color(0.62f, 0.68f, 0.82f);
        /// <summary>Rôle « alerte ».</summary>
        public static readonly Color Danger = new Color(1f, 0.32f, 0.38f);

        static Sprite glow;
        static readonly Dictionary<IconKind, Sprite> icons = new Dictionary<IconKind, Sprite>();

        /// <summary>Police courante (Old Standard TT romain).</summary>
        public static Font Font => ClubTheme.Regular;

        /// <summary>Halo doux (étincelles de victoire, repères de courbe).</summary>
        public static Sprite Glow => glow != null ? glow : (glow = MakeGlow(64));

        static Sprite MakeGlow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f, v = (y + 0.5f) / size * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>Pictogramme blanc (teinté par Image.color), dessiné une fois depuis Core.Ux.IconShapes.</summary>
        public static Sprite Icon(IconKind kind)
        {
            if (icons.TryGetValue(kind, out var cached) && cached != null) return cached;
            const int size = 96;
            var alpha = IconShapes.Rasterize(kind, size);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, alpha[i]);
            tex.SetPixels32(px);
            tex.Apply(false, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            icons[kind] = sprite;
            return sprite;
        }

        /// <summary>Fiche à pictogramme au-dessus d'un libellé court.</summary>
        public static Button IconButton(string name, Transform parent, IconKind icon, string text, Action onClick, Color? accent = null, int fontSize = 28)
        {
            var b = Button(name, parent, text, onClick, accent, fontSize);
            var label = (Text)b.transform.Find("Label").GetComponent<Text>();
            label.alignment = TextAnchor.LowerCenter;
            ClubTheme.SetStyle(label, FontStyle.Normal);
            Stretch(label.rectTransform, 22, 10, 10, 4);

            var iconRt = Rect("Icon", b.transform);
            var img = iconRt.gameObject.AddComponent<ClubImage>();
            img.sprite = Icon(icon);
            img.color = Text;
            img.raycastTarget = false;
            img.preserveAspect = true;
            Anchor(iconRt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(6, -16), new Vector2(54, 54));
            return b;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static RectTransform Anchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>
        /// Surface d'interface. L'ancienne couleur de fond choisit la matière (<see cref="ClubPalette.SurfaceOf"/>) :
        /// verres sombres → feutre (cerclé de bois si <paramref name="outline"/>), aplats d'accent → encre, aplats clairs →
        /// papier. Le liseré néon n'existe plus : le cadre de bois le remplace.
        /// </summary>
        public static Image Panel(string name, Transform parent, Color color, bool outline = true, Color? outlineColor = null)
        {
            var kind = ClubPalette.SurfaceOf(color.r, color.g, color.b);
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.type = Image.Type.Sliced;
            switch (kind)
            {
                case ClubSurfaceKind.Felt:
                    img.sprite = ClubTheme.Get(outline ? ClubShape.FeltFramed : ClubShape.Felt);
                    img.color = new Color(1f, 1f, 1f, Mathf.Max(color.a, 0.94f));
                    break;
                case ClubSurfaceKind.Paper:
                    img.sprite = ClubTheme.Get(ClubShape.Sheet);
                    img.color = new Color(1f, 1f, 1f, color.a);
                    break;
                default:
                    img.sprite = ClubTheme.White;
                    img.color = ClubTheme.ToColor(ClubPalette.Ink, color.a);
                    break;
            }
            ClubSurface.Mark(rt.gameObject, kind);
            return img;
        }

        /// <summary>Tapis de feutre cerclé de bois (carte de fenêtre, barre du HUD).</summary>
        public static Image Felt(string name, Transform parent, bool framed = true)
        {
            var img = Rect(name, parent).gameObject.AddComponent<Image>();
            img.sprite = ClubTheme.Get(framed ? ClubShape.FeltFramed : ClubShape.Felt);
            img.type = Image.Type.Sliced;
            ClubSurface.Mark(img.gameObject, ClubSurfaceKind.Felt);
            return img;
        }

        /// <summary>Feuille de papier (feuille de partie, feuille de résultat).</summary>
        public static Image Sheet(string name, Transform parent)
        {
            var img = Rect(name, parent).gameObject.AddComponent<Image>();
            img.sprite = ClubTheme.Get(ClubShape.Sheet);
            img.type = Image.Type.Sliced;
            ClubSurface.Mark(img.gameObject, ClubSurfaceKind.Paper);
            return img;
        }

        /// <summary>Filet horizontal (réglure de la feuille, soulignés) ; couleur de la palette.</summary>
        public static Image Rule(string name, Transform parent, Color color, float thickness = 2f)
        {
            var img = Rect(name, parent).gameObject.AddComponent<Image>();
            img.sprite = ClubTheme.White;
            img.color = color;
            img.raycastTarget = false;
            img.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var rt = img.rectTransform;
            rt.sizeDelta = new Vector2(0, thickness);
            return img;
        }

        public static Text Label(string name, Transform parent, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<ClubText>();
            ClubTheme.SetStyle(t, style);
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>
        /// Fiche : rectangle de papier à coin corné, marge brique, libellé en Old Standard gras. L'accent n'est plus une
        /// couleur de liseré : la fiche choisie s'encre (<see cref="Select"/>), l'action principale est brique (<see cref="Primary"/>).
        /// </summary>
        public static Button Button(string name, Transform parent, string text, Action onClick, Color? accent = null, int fontSize = 40)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = ClubTheme.Get(ClubShape.FichePaper);
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            ClubSurface.Mark(rt.gameObject, ClubSurfaceKind.Paper);
            var btn = rt.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.97f, 0.96f, 0.93f);
            colors.pressedColor = new Color(0.80f, 0.76f, 0.70f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
            colors.fadeDuration = 0.06f;
            btn.colors = colors;
            btn.targetGraphic = img;
            var label = Label("Label", img.transform, text, fontSize, Text, TextAnchor.MiddleCenter, FontStyle.Bold);
            // Marge de gauche plus large : le libellé ne touche ni la règle brique ni le coin corné.
            Stretch(label.rectTransform, 30, 4, 22, 4);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 18;
            label.resizeTextMaxSize = fontSize;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        /// <summary>Fiche choisie (encrée, libellé crème) ou ordinaire (papier, libellé à l'encre).</summary>
        public static void Select(Button b, bool on) => SetFiche(b, on ? ClubSurfaceKind.Ink : ClubSurfaceKind.Paper);

        /// <summary>Fiche de l'action principale : brique, libellé crème.</summary>
        public static void Primary(Button b) => SetFiche(b, ClubSurfaceKind.Brick);

        static void SetFiche(Button b, ClubSurfaceKind kind)
        {
            var img = (Image)b.targetGraphic;
            img.sprite = ClubTheme.Get(ClubTheme.FicheOf(kind));
            // SetKind (et non Mark) : les libellés et pictogrammes déjà posés sont réencrés.
            if (!b.TryGetComponent<ClubSurface>(out var surface)) surface = ClubSurface.Mark(b.gameObject, ClubSurfaceKind.Paper);
            surface.SetKind(kind);
        }

        /// <summary>Ligne de réglage : libellé à gauche, interrupteur (glissière et pion) à droite. Toucher la ligne bascule.</summary>
        public static Button SwitchRow(string name, Transform parent, string title, Action onClick)
        {
            var b = Row(name, parent, title, onClick);
            var track = Rect("Track", b.transform);
            var ti = track.gameObject.AddComponent<Image>();
            ti.sprite = ClubTheme.White;
            ti.raycastTarget = false;
            Anchor(track, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30, 0), new Vector2(112, 52));
            var knob = Rect("Knob", track);
            var ki = knob.gameObject.AddComponent<Image>();
            ki.sprite = ClubTheme.Get(ClubShape.Disc);
            ki.raycastTarget = false;
            Anchor(knob, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28, 0), new Vector2(46, 46));
            SetSwitch(b, false, Cyan);
            return b;
        }

        /// <summary>Met l'interrupteur d'une SwitchRow à oui (glissière brique, pion à droite) ou non (glissière ombrée, pion à gauche).</summary>
        public static void SetSwitch(Button row, bool on, Color accent)
        {
            var track = row.transform.Find("Track");
            if (track == null) return;
            track.GetComponent<Image>().color = on ? ClubTheme.ToColor(ClubPalette.BrickDeep) : ClubTheme.ToColor(ClubPalette.InkSoft);
            var knob = (RectTransform)track.Find("Knob");
            knob.GetComponent<Image>().color = Color.white;
            knob.anchorMin = knob.anchorMax = new Vector2(on ? 1f : 0f, 0.5f);
            knob.anchoredPosition = new Vector2(on ? -28f : 28f, 0f);
        }

        /// <summary>Ligne de réglage à valeur : libellé à gauche, valeur écrite à la main (italique brique) à droite.</summary>
        public static Button ValueRow(string name, Transform parent, string title, Action onClick)
        {
            var b = Row(name, parent, title, onClick);
            Stretch(b.transform.Find("Label").GetComponent<RectTransform>(), 36, 4, 460, 4);
            var value = Label("Value", b.transform, "", 32, Cyan, TextAnchor.MiddleRight, FontStyle.Italic);
            Anchor(value.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-34, 0), new Vector2(420, 80));
            value.resizeTextForBestFit = true;
            value.resizeTextMinSize = 18;
            value.resizeTextMaxSize = 32;
            return b;
        }

        public static void SetRowValue(Button row, string value)
        {
            var t = row.transform.Find("Value");
            if (t != null) t.GetComponent<Text>().text = value;
        }

        static Button Row(string name, Transform parent, string title, Action onClick)
        {
            var b = Button(name, parent, title, onClick, TextDim, 34);
            var label = b.transform.Find("Label").GetComponent<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            ClubTheme.SetStyle(label, FontStyle.Normal);
            Stretch(label.rectTransform, 36, 4, 200, 4);
            return b;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        public static VerticalLayoutGroup VStack(RectTransform rt, float spacing, int padding = 0)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.childAlignment = TextAnchor.MiddleCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HStack(RectTransform rt, float spacing, int padding = 0)
        {
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = new RectOffset(padding, padding, padding, padding);
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            return h;
        }

        /// <summary>
        /// Liste défilante verticale (masquée) ; renvoie le conteneur où ajouter les lignes.
        /// Le parent la dimensionne (LayoutElement flexible ou ancrage).
        /// </summary>
        public static RectTransform ScrollList(string name, Transform parent, float spacing, out ScrollRect scroll)
        {
            var view = Rect(name, parent);
            var bg = view.gameObject.AddComponent<Image>();
            bg.sprite = ClubTheme.White;
            bg.color = ClubTheme.ToColor(ClubPalette.FeltDeep, 0.55f); // creux du tapis ; capte aussi le glisser
            view.gameObject.AddComponent<RectMask2D>();

            var content = Rect("Content", view);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var v = VStack(content, spacing, 8);
            v.childAlignment = TextAnchor.UpperCenter;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            return content;
        }

        /// <summary>Barre de progression : réglure de papier remplie de brique ; renvoie le remplissage (anchorMax.x = avancement).</summary>
        public static RectTransform ProgressBar(string name, Transform parent, Color accent)
        {
            var back = Rect(name, parent).gameObject.AddComponent<Image>();
            back.sprite = ClubTheme.Get(ClubShape.Sheet);
            back.type = Image.Type.Sliced;
            back.raycastTarget = false;
            var fillRt = Rect("Fill", back.transform);
            var fill = fillRt.gameObject.AddComponent<Image>();
            fill.sprite = ClubTheme.White;
            fill.color = ClubTheme.Brick;
            fill.raycastTarget = false;
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.offsetMin = new Vector2(5, 5);
            fillRt.offsetMax = new Vector2(-5, -5);
            return fillRt;
        }

        public static LayoutElement Size(Component c, float preferredHeight = -1, float preferredWidth = -1, float flexibleWidth = -1)
        {
            // Pas de « ?? » sur un objet Unity : GetComponent peut renvoyer un faux null dans l'éditeur.
            if (!c.TryGetComponent<LayoutElement>(out var le)) le = c.gameObject.AddComponent<LayoutElement>();
            if (preferredHeight >= 0) { le.preferredHeight = preferredHeight; le.minHeight = preferredHeight; }
            if (preferredWidth >= 0) le.preferredWidth = preferredWidth;
            if (flexibleWidth >= 0) le.flexibleWidth = flexibleWidth;
            return le;
        }
    }
}
