using System;

namespace KevChess.Game.Theme
{
    /// <summary>Couleur sRGB 8 bits, sans dépendance au moteur (testée hors Unity).</summary>
    public readonly struct Rgb : IEquatable<Rgb>
    {
        public readonly byte R, G, B;

        public Rgb(byte r, byte g, byte b) { R = r; G = g; B = b; }

        /// <summary>Lit « #RRGGBB » ou « RRGGBB ».</summary>
        public static Rgb FromHex(string hex)
        {
            if (hex == null) throw new ArgumentNullException(nameof(hex));
            string h = hex.StartsWith("#", StringComparison.Ordinal) ? hex.Substring(1) : hex;
            if (h.Length != 6) throw new FormatException("Couleur attendue au format #RRGGBB : " + hex);
            return new Rgb(Convert.ToByte(h.Substring(0, 2), 16), Convert.ToByte(h.Substring(2, 2), 16), Convert.ToByte(h.Substring(4, 2), 16));
        }

        public string Hex => "#" + R.ToString("X2") + G.ToString("X2") + B.ToString("X2");

        /// <summary>Luminance relative WCAG 2.1 (0 = noir, 1 = blanc).</summary>
        public double Luminance => 0.2126 * Linear(R) + 0.7152 * Linear(G) + 0.0722 * Linear(B);

        static double Linear(byte c)
        {
            double s = c / 255.0;
            return s <= 0.04045 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }

        /// <summary>Mélange linéaire en sRGB (t = 0 : this, t = 1 : other), arrondi à l'octet.</summary>
        public Rgb Mix(Rgb other, double t)
        {
            t = t < 0 ? 0 : t > 1 ? 1 : t;
            return new Rgb(Lerp(R, other.R, t), Lerp(G, other.G, t), Lerp(B, other.B, t));
        }

        static byte Lerp(byte a, byte b, double t) => (byte)Math.Round(a + (b - a) * t);

        public bool Equals(Rgb o) => R == o.R && G == o.G && B == o.B;
        public override bool Equals(object obj) => obj is Rgb o && Equals(o);
        public override int GetHashCode() => (R << 16) | (G << 8) | B;
        public override string ToString() => Hex;
    }

    /// <summary>Matière d'une surface de l'interface : décide de sa couleur et de celle de l'encre posée dessus.</summary>
    public enum ClubSurfaceKind
    {
        /// <summary>Feutre vert du tapis de jeu (cartes des fenêtres, barres du HUD).</summary>
        Felt,
        /// <summary>Papier crème de la feuille de partie (fiches, feuilles, cadrans).</summary>
        Paper,
        /// <summary>Bois du cadre et du boîtier de la pendule.</summary>
        Wood,
        /// <summary>Fiche choisie : encrée (sélection).</summary>
        Ink,
        /// <summary>Fiche de l'action principale : brique.</summary>
        Brick,
    }

    /// <summary>Rôle d'un texte ou d'un pictogramme : l'encre exacte dépend de la surface qui le porte.</summary>
    public enum ClubTone
    {
        /// <summary>Texte courant.</summary>
        Body,
        /// <summary>Texte secondaire, plus discret.</summary>
        Soft,
        /// <summary>Mise en avant (titres, coup en cours, camp).</summary>
        Accent,
        /// <summary>Alerte (échec, pendule qui tombe, erreur).</summary>
        Alert,
    }

    /// <summary>
    /// Palette « feuille de partie de club d'échecs » : feutre vert, papier crème, encre noire et brique, rien d'autre.
    /// Les nuances (bois, encre diluée, brique profonde…) sont des mélanges de ces quatre couleurs, pas des teintes
    /// nouvelles. Lisibilité (WCAG 2.1) : tout texte à 4,5:1 minimum sur la surface qui le porte. La brique pure
    /// (4,4:1 sur le papier) est réservée aux traits (marge, soulignés, drapeau) ; le texte brique utilise
    /// <see cref="BrickDeep"/>. C# pur (aucune dépendance à Unity) : vérifié par <c>ClubThemeTests</c>.
    /// </summary>
    public static class ClubPalette
    {
        public static readonly Rgb Felt = Rgb.FromHex("#1E3B2C");
        public static readonly Rgb Paper = Rgb.FromHex("#EFE6D2");
        public static readonly Rgb Ink = Rgb.FromHex("#111111");
        public static readonly Rgb Brick = Rgb.FromHex("#B5452C");

        /// <summary>Les quatre couleurs de la direction artistique, dans l'ordre feutre, papier, encre, brique.</summary>
        public static readonly Rgb[] Colors = { Felt, Paper, Ink, Brick };

        /// <summary>Bois du cadre et de la pendule : brique assombrie d'encre (noyer).</summary>
        public static readonly Rgb Wood = Brick.Mix(Ink, 0.58);
        /// <summary>Veine claire du bois.</summary>
        public static readonly Rgb WoodGrain = Brick.Mix(Ink, 0.38);
        /// <summary>Feutre dans l'ombre (fibres, ombres portées sur le tapis).</summary>
        public static readonly Rgb FeltDeep = Felt.Mix(Ink, 0.35);
        /// <summary>Papier ombré (réglure, coin corné des fiches).</summary>
        public static readonly Rgb PaperShade = Paper.Mix(Ink, 0.12);
        /// <summary>Brique profonde : texte brique sur papier et fond de l'action principale.</summary>
        public static readonly Rgb BrickDeep = Brick.Mix(Ink, 0.20);
        /// <summary>Brique éclaircie de crème : alerte écrite sur le feutre ou le bois.</summary>
        public static readonly Rgb BrickLight = Brick.Mix(Paper, 0.50);
        /// <summary>Encre diluée : texte secondaire sur papier.</summary>
        public static readonly Rgb InkSoft = Ink.Mix(Paper, 0.30);
        /// <summary>Crème voilée de feutre : texte secondaire sur feutre, bois ou encre.</summary>
        public static readonly Rgb PaperSoft = Paper.Mix(Felt, 0.30);

        /// <summary>Seuil WCAG du texte courant, appliqué à tout texte de l'interface.</summary>
        public const double BodyContrast = 4.5;

        /// <summary>Rapport de contraste WCAG 2.1 entre deux couleurs (1 à 21).</summary>
        public static double Contrast(Rgb a, Rgb b)
        {
            double la = a.Luminance, lb = b.Luminance;
            double hi = Math.Max(la, lb), lo = Math.Min(la, lb);
            return (hi + 0.05) / (lo + 0.05);
        }

        /// <summary>Couleur de fond d'une surface.</summary>
        public static Rgb Fill(ClubSurfaceKind surface)
        {
            switch (surface)
            {
                case ClubSurfaceKind.Paper: return Paper;
                case ClubSurfaceKind.Wood: return Wood;
                case ClubSurfaceKind.Ink: return Ink;
                case ClubSurfaceKind.Brick: return BrickDeep;
                default: return Felt;
            }
        }

        /// <summary>Vrai pour les surfaces claires (on y écrit à l'encre).</summary>
        public static bool IsLight(ClubSurfaceKind surface) => surface == ClubSurfaceKind.Paper;

        /// <summary>Encre d'un rôle de texte sur une surface.</summary>
        public static Rgb TextOn(ClubSurfaceKind surface, ClubTone tone)
        {
            if (IsLight(surface))
            {
                switch (tone)
                {
                    case ClubTone.Soft: return InkSoft;
                    case ClubTone.Accent: case ClubTone.Alert: return BrickDeep;
                    default: return Ink;
                }
            }
            switch (tone)
            {
                // Sur l'aplat brique, le crème voilé tomberait sous le seuil : le secondaire y reste crème plein.
                case ClubTone.Soft: return surface == ClubSurfaceKind.Brick ? Paper : PaperSoft;
                // Sur l'aplat brique, l'alerte reste crème : la brique éclaircie s'y confondrait.
                case ClubTone.Alert: return surface == ClubSurfaceKind.Brick ? Paper : BrickLight;
                default: return Paper;
            }
        }

        /// <summary>
        /// Rôle le plus proche d'une couleur de l'ancienne interface néon : rouges et oranges = alerte, cyans, magentas et
        /// dorés vifs = mise en avant, gris bleutés moyens = secondaire, le reste = texte courant. Permet de garder les
        /// appels existants (<c>UIKit.Label(…, UIKit.Cyan)</c>) tout en n'écrivant qu'avec les encres de la palette.
        /// </summary>
        public static ClubTone ToneOf(double r, double g, double b)
        {
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            double sat = max <= 0 ? 0 : (max - min) / max;
            if (sat >= 0.45 && max >= 0.5)
            {
                double hue = Hue(r, g, b, max, min);
                if (hue < 38 || hue >= 340) return ClubTone.Alert;
                return ClubTone.Accent;
            }
            double lum = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            if (lum < 0.80 && lum > 0.2) return ClubTone.Soft;
            return ClubTone.Body;
        }

        static double Hue(double r, double g, double b, double max, double min)
        {
            double d = max - min;
            if (d <= 0) return 0;
            double h;
            if (max == r) h = 60 * (((g - b) / d) % 6);
            else if (max == g) h = 60 * ((b - r) / d + 2);
            else h = 60 * ((r - g) / d + 4);
            return h < 0 ? h + 360 : h;
        }

        /// <summary>
        /// Surface d'une ancienne couleur de fond (<c>UIKit.Panel</c>) : les verres sombres deviennent du feutre, les aplats
        /// d'accent de l'encre (sélection), les aplats clairs du papier.
        /// </summary>
        public static ClubSurfaceKind SurfaceOf(double r, double g, double b)
        {
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            if (max < 0.30) return ClubSurfaceKind.Felt;
            double sat = (max - min) / max;
            if (sat >= 0.45) return ClubSurfaceKind.Ink;
            double lum = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            return lum >= 0.6 ? ClubSurfaceKind.Paper : ClubSurfaceKind.Felt;
        }
    }
}
