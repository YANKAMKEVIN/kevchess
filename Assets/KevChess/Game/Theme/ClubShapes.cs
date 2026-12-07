using System;

namespace KevChess.Game.Theme
{
    /// <summary>Formes de l'identité « club », dessinées une fois en mémoire puis converties en sprites par <c>ClubTheme</c>.</summary>
    public enum ClubShape
    {
        /// <summary>Fiche de papier à coin corné et marge brique (bouton ordinaire).</summary>
        FichePaper,
        /// <summary>Même fiche, encrée (bouton choisi).</summary>
        FicheInk,
        /// <summary>Même fiche, brique (action principale).</summary>
        FicheBrick,
        /// <summary>Tapis de feutre vert cerclé de bois (cartes des fenêtres, barres du HUD).</summary>
        FeltFramed,
        /// <summary>Feutre nu, sans cadre (bulles et messages posés sur le jeu).</summary>
        Felt,
        /// <summary>Boîtier de bois de la pendule.</summary>
        Wood,
        /// <summary>Feuille de papier (feuille de partie, cadrans posés à plat).</summary>
        Sheet,
        /// <summary>Cadran rond de la pendule : papier, couronne d'encre, douze index.</summary>
        Dial,
        /// <summary>Drapeau de la pendule (triangle brique).</summary>
        Flag,
        /// <summary>Pion rond de papier cerclé d'encre (curseurs, interrupteurs).</summary>
        Disc,
    }

    /// <summary>
    /// Dessin des formes en pixels RGBA (ligne 0 en bas, comme une texture Unity), sans dépendance au moteur. Le feutre et
    /// le bois ont un grain déterministe (même image à chaque lancement). C# pur : vérifié par <c>ClubThemeTests</c>.
    /// </summary>
    public static class ClubShapes
    {
        /// <summary>Taille (carrée) du dessin de chaque forme, en pixels.</summary>
        public static int SizeOf(ClubShape shape)
        {
            switch (shape)
            {
                case ClubShape.Dial: return 128;
                case ClubShape.Disc: return 64;
                case ClubShape.Flag: return 32;
                case ClubShape.FeltFramed: case ClubShape.Felt: case ClubShape.Wood: return 128;
                default: return 96;
            }
        }

        /// <summary>Bords 9-slice (gauche, bas, droite, haut) de la forme, en pixels ; zéro pour les formes non étirées.</summary>
        public static int Border(ClubShape shape)
        {
            switch (shape)
            {
                case ClubShape.FichePaper: case ClubShape.FicheInk: case ClubShape.FicheBrick: return 30;
                case ClubShape.FeltFramed: return 30;
                case ClubShape.Felt: case ClubShape.Wood: return 18;
                case ClubShape.Sheet: return 24;
                default: return 0;
            }
        }

        /// <summary>Côté du coin corné des fiches, en pixels du dessin.</summary>
        public const int DogEar = 22;
        /// <summary>Position (x) et largeur de la marge brique des fiches.</summary>
        public const int MarginX = 12, MarginWidth = 4;
        /// <summary>Épaisseur du cadre de bois des tapis.</summary>
        public const int FrameWidth = 12;

        /// <summary>Pixels RGBA (4 octets par pixel, ligne 0 en bas) de la forme.</summary>
        public static byte[] Rasterize(ClubShape shape)
        {
            int n = SizeOf(shape);
            var px = new byte[n * n * 4];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Pixel(shape, x, y, n, out Rgb c, out double a);
                    int i = (y * n + x) * 4;
                    px[i] = c.R; px[i + 1] = c.G; px[i + 2] = c.B;
                    px[i + 3] = (byte)Math.Round(Math.Max(0, Math.Min(1, a)) * 255);
                }
            return px;
        }

        static void Pixel(ClubShape shape, int x, int y, int n, out Rgb c, out double a)
        {
            switch (shape)
            {
                case ClubShape.FichePaper: Fiche(ClubPalette.Paper, x, y, n, out c, out a); return;
                case ClubShape.FicheInk: Fiche(ClubPalette.Ink, x, y, n, out c, out a); return;
                case ClubShape.FicheBrick: Fiche(ClubPalette.BrickDeep, x, y, n, out c, out a); return;
                case ClubShape.FeltFramed: FeltFramed(x, y, n, out c, out a); return;
                case ClubShape.Felt: c = FeltAt(x, y); a = RoundedCorner(x, y, n, 6); return;
                case ClubShape.Wood: c = WoodAt(x, y); a = RoundedCorner(x, y, n, 10); return;
                case ClubShape.Sheet: Sheet(x, y, n, out c, out a); return;
                case ClubShape.Dial: Dial(x, y, n, out c, out a); return;
                case ClubShape.Flag: Flag(x, y, n, out c, out a); return;
                case ClubShape.Disc: Disc(x, y, n, out c, out a); return;
                default: c = ClubPalette.Paper; a = 1; return;
            }
        }

        // ------------------------------------------------------------------ fiche

        static void Fiche(Rgb fill, int x, int y, int n, out Rgb c, out double a)
        {
            // Ombre portée de 3 px en bas à droite : la fiche est posée sur la table.
            const int shadow = 3;
            int size = n - shadow;
            int cx = x, cy = y - shadow; // coordonnées dans la fiche (sans l'ombre)
            bool inCard = cx < size && cy >= 0;
            if (!inCard)
            {
                // Ombre : décalée de 3 px vers la droite et le bas, sauf sous le coin corné.
                int sx = x - shadow, sy = y;
                bool under = sx >= 0 && sy < size && (size - 1 - sx) + (size - 1 - sy) >= DogEar;
                c = ClubPalette.Ink;
                a = under ? 0.28 : 0;
                return;
            }
            int fromRight = size - 1 - cx, fromTop = size - 1 - cy;
            int sum = fromRight + fromTop;
            if (sum < DogEar)
            {
                // Coin découpé : transparent (le rabat est replié vers l'intérieur).
                c = ClubPalette.Ink;
                a = 0;
                return;
            }
            c = fill;
            a = 1;
            // Marge brique verticale (règle de la feuille de partie) ; sur l'aplat brique, un filet crème.
            if (cx >= MarginX && cx < MarginX + MarginWidth) c = fill.Equals(ClubPalette.BrickDeep) ? ClubPalette.Paper.Mix(fill, 0.35) : ClubPalette.Brick;
            // Rabat du coin corné : triangle ombré contre la découpe, arête d'encre sur la diagonale.
            if (fromRight < DogEar && fromTop < DogEar && sum < 2 * DogEar - DogEar / 2)
                c = sum <= DogEar + 1 ? ClubPalette.Ink.Mix(fill, 0.25) : ClubPalette.PaperShade.Mix(fill, fill.Equals(ClubPalette.Paper) ? 0.0 : 0.55);
            // Filet d'encre très fin sur le pourtour (le papier se détache du papier).
            if (cx == 0 || cy == 0 || cx == size - 1 || cy == size - 1) c = c.Mix(ClubPalette.Ink, 0.35);
        }

        // ------------------------------------------------------------------ feutre et bois

        static void FeltFramed(int x, int y, int n, out Rgb c, out double a)
        {
            a = RoundedCorner(x, y, n, 8);
            int edge = Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y));
            if (edge < FrameWidth)
            {
                c = WoodAt(x + y * 3, edge * 7 + (x < FrameWidth || x >= n - FrameWidth ? y : x));
                // Arête claire du bois côté intérieur, filet crème incrusté juste après.
                if (edge == FrameWidth - 1) c = ClubPalette.WoodGrain.Mix(ClubPalette.Paper, 0.15);
                if (edge == 0) c = c.Mix(ClubPalette.Ink, 0.4);
                return;
            }
            if (edge == FrameWidth || edge == FrameWidth + 1) { c = ClubPalette.FeltDeep; return; }
            c = FeltAt(x, y);
        }

        /// <summary>Feutre : vert de la palette, fibres claires et sombres très discrètes (± 4 %).</summary>
        public static Rgb FeltAt(int x, int y)
        {
            uint h = Hash((uint)x, (uint)y);
            double t = (h & 0xFF) / 255.0;
            if (t > 0.93) return ClubPalette.Felt.Mix(ClubPalette.Paper, 0.05);
            if (t < 0.10) return ClubPalette.Felt.Mix(ClubPalette.FeltDeep, 0.6);
            return ClubPalette.Felt;
        }

        /// <summary>Bois : veines ondulées entre le noyer et sa veine claire.</summary>
        public static Rgb WoodAt(int x, int y)
        {
            double wave = Math.Sin(y * 0.21 + Math.Sin(x * 0.045) * 2.2) * 0.5 + 0.5;
            double fine = ((Hash((uint)(x / 3), (uint)y) & 0xFF) / 255.0) * 0.18;
            return ClubPalette.Wood.Mix(ClubPalette.WoodGrain, Math.Min(1, wave * 0.55 + fine));
        }

        // ------------------------------------------------------------------ feuille, cadran, drapeau

        static void Sheet(int x, int y, int n, out Rgb c, out double a)
        {
            a = 1;
            int edge = Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y));
            c = ClubPalette.Paper;
            if (edge == 0) c = ClubPalette.Paper.Mix(ClubPalette.Ink, 0.45);
            else if (edge < 4) c = ClubPalette.Paper.Mix(ClubPalette.PaperShade, 0.5);
        }

        static void Dial(int x, int y, int n, out Rgb c, out double a)
        {
            double cx = (n - 1) / 2.0, r = n / 2.0 - 1;
            double dx = x - cx, dy = y - cx, d = Math.Sqrt(dx * dx + dy * dy);
            a = Math.Max(0, Math.Min(1, r - d + 0.5));
            c = ClubPalette.Paper;
            double ring = r - d;
            if (ring < 7) { c = ClubPalette.Ink; return; }        // couronne d'encre
            if (ring < 9) { c = ClubPalette.PaperShade; return; } // filet ombré
            // Douze index, plus longs à midi, trois, six et neuf heures.
            double ang = Math.Atan2(dx, dy) * 180 / Math.PI; // 0 à midi, sens horaire
            if (ang < 0) ang += 360;
            double toIndex = Math.Abs(((ang + 15) % 30) - 15);
            bool major = Math.Abs(((ang + 45) % 90) - 45) < 3.2;
            double len = major ? 20 : 13;
            if (ring < 9 + len && toIndex * Math.PI / 180 * d < (major ? 3.0 : 1.6)) c = ClubPalette.Ink;
        }

        static void Disc(int x, int y, int n, out Rgb c, out double a)
        {
            double cx = (n - 1) / 2.0, r = n / 2.0 - 1;
            double dx = x - cx, dy = y - cx, d = Math.Sqrt(dx * dx + dy * dy);
            a = Math.Max(0, Math.Min(1, r - d + 0.5));
            c = r - d < 4 ? ClubPalette.Ink : ClubPalette.Paper;
        }

        static void Flag(int x, int y, int n, out Rgb c, out double a)
        {
            // Triangle rectangle : hampe à gauche, pointe à droite, en haut du dessin.
            c = ClubPalette.Brick;
            double u = x / (double)(n - 1), v = y / (double)(n - 1);
            a = (u <= 1 - Math.Abs(v - 0.7) / 0.3 && v >= 0.4) || (x < 3) ? 1 : 0;
            if (x < 3) c = ClubPalette.Ink;
        }

        static double RoundedCorner(int x, int y, int n, int radius)
        {
            double dx = Math.Max(radius - x - 0.5, x + 0.5 - (n - radius));
            double dy = Math.Max(radius - y - 0.5, y + 0.5 - (n - radius));
            dx = Math.Max(dx, 0); dy = Math.Max(dy, 0);
            double d = Math.Sqrt(dx * dx + dy * dy) - radius;
            return Math.Max(0, Math.Min(1, 0.5 - d));
        }

        static uint Hash(uint x, uint y)
        {
            uint h = x * 374761393u + y * 668265263u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return h ^ (h >> 16);
        }
    }
}
