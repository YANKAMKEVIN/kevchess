using System;
using System.Collections.Generic;
using System.IO;

namespace KevChess.Tests.Theme
{
    /// <summary>
    /// Lecture minimale de la table <c>cmap</c> d'une police TrueType (sous-table Unicode BMP, format 4) : ensemble des
    /// caractères qui ont un glyphe. Sert à vérifier que les textes en police de titre n'emploient que des glyphes présents.
    /// </summary>
    static class TrueTypeCmap
    {
        public static HashSet<int> CodePoints(string path)
        {
            byte[] f = File.ReadAllBytes(path);
            int numTables = U16(f, 4);
            int cmap = -1;
            for (int i = 0; i < numTables; i++)
            {
                int rec = 12 + i * 16;
                if (f[rec] == 'c' && f[rec + 1] == 'm' && f[rec + 2] == 'a' && f[rec + 3] == 'p') { cmap = (int)U32(f, rec + 8); break; }
            }
            if (cmap < 0) throw new InvalidDataException("table cmap absente : " + path);

            int sub = -1;
            int count = U16(f, cmap + 2);
            for (int i = 0; i < count; i++)
            {
                int rec = cmap + 4 + i * 8;
                int platform = U16(f, rec), encoding = U16(f, rec + 2);
                int offset = (int)U32(f, rec + 4);
                if (U16(f, cmap + offset) != 4) continue;
                if ((platform == 3 && encoding == 1) || platform == 0) { sub = cmap + offset; break; }
            }
            if (sub < 0) throw new InvalidDataException("sous-table cmap de format 4 absente : " + path);

            var set = new HashSet<int>();
            int segX2 = U16(f, sub + 6);
            int ends = sub + 14, starts = ends + segX2 + 2, deltas = starts + segX2, ranges = deltas + segX2;
            for (int s = 0; s < segX2 / 2; s++)
            {
                int end = U16(f, ends + s * 2), start = U16(f, starts + s * 2);
                short delta = (short)U16(f, deltas + s * 2);
                int rangeOffset = U16(f, ranges + s * 2);
                for (int c = start; c <= end && c != 0xFFFF; c++)
                {
                    int glyph;
                    if (rangeOffset == 0) glyph = (c + delta) & 0xFFFF;
                    else
                    {
                        int at = ranges + s * 2 + rangeOffset + (c - start) * 2;
                        glyph = U16(f, at);
                        if (glyph != 0) glyph = (glyph + delta) & 0xFFFF;
                    }
                    if (glyph != 0) set.Add(c);
                }
            }
            return set;
        }

        static int U16(byte[] b, int at) => (b[at] << 8) | b[at + 1];
        static uint U32(byte[] b, int at) => (uint)((b[at] << 24) | (b[at + 1] << 16) | (b[at + 2] << 8) | b[at + 3]);
    }
}
