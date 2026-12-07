using System.Collections.Generic;
using UnityEngine;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Ressources de l'identité « feuille de partie de club » côté Unity : polices Old Standard TT (romain, gras, italique
    /// « manuscrite » pour la notation), sprites des matières (fiches, feutre, bois, feuille, cadran, drapeau) dessinés une
    /// fois depuis <see cref="ClubShapes"/>, et conversion des couleurs de <see cref="ClubPalette"/>.
    /// </summary>
    public static class ClubTheme
    {
        static Font regular, bold, italic, fallback;
        static Sprite white;
        static readonly Dictionary<ClubShape, Sprite> sprites = new Dictionary<ClubShape, Sprite>();

        /// <summary>Couleur Unity d'une couleur de la palette.</summary>
        public static Color ToColor(Rgb c, float alpha = 1f) => new Color(c.R / 255f, c.G / 255f, c.B / 255f, alpha);

        public static Color Felt => ToColor(ClubPalette.Felt);
        public static Color Paper => ToColor(ClubPalette.Paper);
        public static Color Ink => ToColor(ClubPalette.Ink);
        public static Color Brick => ToColor(ClubPalette.Brick);

        /// <summary>Encre d'un rôle de texte sur une surface, en couleur Unity.</summary>
        public static Color TextOn(ClubSurfaceKind surface, ClubTone tone, float alpha = 1f) => ToColor(ClubPalette.TextOn(surface, tone), alpha);

        /// <summary>Old Standard TT romain (texte courant, libellés).</summary>
        public static Font Regular => regular != null ? regular : (regular = Load("Fonts/OldStandard-Regular"));
        /// <summary>Old Standard TT gras (titres, fiches, pendule).</summary>
        public static Font Bold => bold != null ? bold : (bold = Load("Fonts/OldStandard-Bold"));
        /// <summary>Old Standard TT italique : l'écriture de la feuille de partie (notation des coups).</summary>
        public static Font Script => italic != null ? italic : (italic = Load("Fonts/OldStandard-Italic"));

        /// <summary>Police d'un style : le gras et l'italique sont de vraies graisses, pas des effets.</summary>
        public static Font For(FontStyle style)
        {
            switch (style)
            {
                case FontStyle.Bold: case FontStyle.BoldAndItalic: return Bold;
                case FontStyle.Italic: return Script;
                default: return Regular;
            }
        }

        /// <summary>Applique une police et un style d'un coup (sans gras synthétique par-dessus la vraie graisse).</summary>
        public static void SetStyle(UnityEngine.UI.Text text, FontStyle style)
        {
            text.font = For(style);
            text.fontStyle = FontStyle.Normal;
        }

        static Font Load(string path)
        {
            var f = Resources.Load<Font>(path);
            if (f != null) return f;
            Debug.LogWarning("[KevChess] Police introuvable : " + path);
            return fallback != null ? fallback : (fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        }

        /// <summary>Sprite blanc 4×4 (traits, aiguilles, filets), teinté par Image.color.</summary>
        public static Sprite White
        {
            get
            {
                if (white != null) return white;
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var px = new Color32[16];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(px);
                tex.Apply(false, true);
                white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
                return white;
            }
        }

        /// <summary>Sprite d'une forme, dessiné à la première demande puis gardé (aucun coût par image).</summary>
        public static Sprite Get(ClubShape shape)
        {
            if (sprites.TryGetValue(shape, out var cached) && cached != null) return cached;
            int n = ClubShapes.SizeOf(shape);
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "Club" + shape,
            };
            tex.LoadRawTextureData(ClubShapes.Rasterize(shape));
            tex.Apply(false, true);
            float b = ClubShapes.Border(shape);
            var sprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
            sprites[shape] = sprite;
            return sprite;
        }

        /// <summary>Forme de fiche d'une surface (papier ordinaire, encre choisie, brique principale).</summary>
        public static ClubShape FicheOf(ClubSurfaceKind kind) =>
            kind == ClubSurfaceKind.Ink ? ClubShape.FicheInk : kind == ClubSurfaceKind.Brick ? ClubShape.FicheBrick : ClubShape.FichePaper;
    }
}
