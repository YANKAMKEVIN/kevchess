using System;
using System.IO;
using System.Linq;
using KevChess.Game.Theme;
using NUnit.Framework;

namespace KevChess.Tests.Theme
{
    /// <summary>Identité « feuille de partie de club » : palette imposée, contrastes WCAG, vocabulaire, police, formes, pendule.</summary>
    public class ClubThemeTests
    {
        // ------------------------------------------------------------------ palette

        [Test]
        public void Palette_is_exactly_the_four_colours_of_the_art_direction()
        {
            CollectionAssert.AreEqual(new[] { "#1E3B2C", "#EFE6D2", "#111111", "#B5452C" }, ClubPalette.Colors.Select(c => c.Hex).ToArray());
        }

        [Test]
        public void Hex_round_trips()
        {
            Assert.AreEqual(ClubPalette.Brick, Rgb.FromHex("b5452c"));
            Assert.AreEqual("#1E3B2C", Rgb.FromHex("#1E3B2C").Hex);
            Assert.Throws<FormatException>(() => Rgb.FromHex("#FFF"));
            Assert.Throws<ArgumentNullException>(() => Rgb.FromHex(null));
        }

        [Test]
        public void Contrast_matches_the_wcag_reference_values()
        {
            Assert.AreEqual(21.0, ClubPalette.Contrast(new Rgb(0, 0, 0), new Rgb(255, 255, 255)), 0.01);
            Assert.AreEqual(1.0, ClubPalette.Contrast(ClubPalette.Felt, ClubPalette.Felt), 1e-9);
            Assert.AreEqual(ClubPalette.Contrast(ClubPalette.Ink, ClubPalette.Paper), ClubPalette.Contrast(ClubPalette.Paper, ClubPalette.Ink), 1e-12);
        }

        [Test]
        public void Derived_tones_are_mixes_of_the_palette_not_new_hues()
        {
            Assert.AreEqual(ClubPalette.Brick.Mix(ClubPalette.Ink, 0.20), ClubPalette.BrickDeep);
            Assert.AreEqual(ClubPalette.Ink.Mix(ClubPalette.Paper, 0.30), ClubPalette.InkSoft);
            Assert.AreEqual(ClubPalette.Paper.Mix(ClubPalette.Felt, 0.30), ClubPalette.PaperSoft);
            Assert.AreEqual(ClubPalette.Brick.Mix(ClubPalette.Paper, 0.50), ClubPalette.BrickLight);
            // Le bois est une brique assombrie : rouge dominant, plus sombre que la brique.
            Assert.That(ClubPalette.Wood.R, Is.GreaterThan(ClubPalette.Wood.G));
            Assert.That(ClubPalette.Wood.Luminance, Is.LessThan(ClubPalette.Brick.Luminance));
        }

        static readonly ClubSurfaceKind[] AllSurfaces = (ClubSurfaceKind[])Enum.GetValues(typeof(ClubSurfaceKind));
        static readonly ClubTone[] AllTones = (ClubTone[])Enum.GetValues(typeof(ClubTone));

        [Test]
        public void Every_text_role_reaches_body_contrast_on_every_surface()
        {
            foreach (var surface in AllSurfaces)
                foreach (var tone in AllTones)
                {
                    double c = ClubPalette.Contrast(ClubPalette.TextOn(surface, tone), ClubPalette.Fill(surface));
                    Assert.That(c, Is.GreaterThanOrEqualTo(ClubPalette.BodyContrast), surface + " / " + tone + " : " + c.ToString("0.00"));
                }
        }

        [Test]
        public void Pure_brick_is_kept_for_strokes_not_for_text()
        {
            // 4,4:1 sur le papier : sous le seuil du texte courant, d'où la brique profonde pour écrire.
            Assert.That(ClubPalette.Contrast(ClubPalette.Brick, ClubPalette.Paper), Is.LessThan(ClubPalette.BodyContrast));
            Assert.That(ClubPalette.Contrast(ClubPalette.BrickDeep, ClubPalette.Paper), Is.GreaterThanOrEqualTo(ClubPalette.BodyContrast));
            foreach (var surface in AllSurfaces)
                foreach (var tone in AllTones)
                    Assert.AreNotEqual(ClubPalette.Brick, ClubPalette.TextOn(surface, tone), surface + " / " + tone);
        }

        [Test]
        public void Strokes_and_controls_stay_visible_at_three_to_one()
        {
            // Composants non textuels (WCAG 1.4.11) : marge brique sur papier, glissière, poussoir, cadran sur le bois.
            Assert.That(ClubPalette.Contrast(ClubPalette.Brick, ClubPalette.Paper), Is.GreaterThanOrEqualTo(3.0));
            Assert.That(ClubPalette.Contrast(ClubPalette.InkSoft, ClubPalette.Paper), Is.GreaterThanOrEqualTo(3.0));
            Assert.That(ClubPalette.Contrast(ClubPalette.Paper, ClubPalette.Wood), Is.GreaterThanOrEqualTo(3.0));
            Assert.That(ClubPalette.Contrast(ClubPalette.Paper, ClubPalette.Felt), Is.GreaterThanOrEqualTo(3.0));
        }

        [Test]
        public void Light_surfaces_take_ink_and_dark_surfaces_take_cream()
        {
            Assert.AreEqual(ClubPalette.Ink, ClubPalette.TextOn(ClubSurfaceKind.Paper, ClubTone.Body));
            Assert.AreEqual(ClubPalette.Paper, ClubPalette.TextOn(ClubSurfaceKind.Felt, ClubTone.Body));
            Assert.AreEqual(ClubPalette.Paper, ClubPalette.TextOn(ClubSurfaceKind.Ink, ClubTone.Body));
            Assert.AreEqual(ClubPalette.Paper, ClubPalette.TextOn(ClubSurfaceKind.Brick, ClubTone.Body));
            Assert.AreEqual(ClubPalette.Paper, ClubPalette.TextOn(ClubSurfaceKind.Wood, ClubTone.Body));
            Assert.AreEqual(ClubPalette.BrickDeep, ClubPalette.TextOn(ClubSurfaceKind.Paper, ClubTone.Accent));
        }

        [TestCase(0.90, 0.95, 1.00, ClubTone.Body)]    // UIKit.Text
        [TestCase(0.62, 0.68, 0.82, ClubTone.Soft)]    // UIKit.TextDim
        [TestCase(0.30, 0.92, 1.00, ClubTone.Accent)]  // UIKit.Cyan
        [TestCase(1.00, 0.30, 0.85, ClubTone.Accent)]  // UIKit.Magenta
        [TestCase(1.00, 0.82, 0.35, ClubTone.Accent)]  // doré des Légendes
        [TestCase(1.00, 0.32, 0.38, ClubTone.Alert)]   // UIKit.Danger
        [TestCase(1.00, 0.62, 0.25, ClubTone.Alert)]   // orange de la revue
        [TestCase(1.00, 1.00, 1.00, ClubTone.Body)]    // blanc
        public void Legacy_text_colours_map_to_a_role(double r, double g, double b, ClubTone expected)
        {
            Assert.AreEqual(expected, ClubPalette.ToneOf(r, g, b));
        }

        [TestCase(0.05, 0.06, 0.12, ClubSurfaceKind.Felt)]  // UIKit.Glass
        [TestCase(0.03, 0.03, 0.07, ClubSurfaceKind.Felt)]  // carte de fenêtre
        [TestCase(0.08, 0.10, 0.20, ClubSurfaceKind.Felt)]  // fond de bouton
        [TestCase(0.30, 0.92, 1.00, ClubSurfaceKind.Ink)]   // aplat d'accent
        [TestCase(0.90, 0.95, 1.00, ClubSurfaceKind.Paper)] // aplat clair
        public void Legacy_fills_map_to_a_material(double r, double g, double b, ClubSurfaceKind expected)
        {
            Assert.AreEqual(expected, ClubPalette.SurfaceOf(r, g, b));
        }

        // ------------------------------------------------------------------ vocabulaire

        [Test]
        public void The_main_verb_is_open_never_play()
        {
            Assert.AreEqual("Ouvrir", ClubVocabulary.Verb);
            StringAssert.StartsWith(ClubVocabulary.Verb, ClubVocabulary.OpenGame);
            foreach (string label in ClubVocabulary.DisplayTexts)
                StringAssert.DoesNotContain("jouer", label.ToLowerInvariant());
        }

        [Test]
        public void Button_labels_fit_their_fiches()
        {
            foreach (string label in ClubVocabulary.ButtonLabels)
                Assert.That(label.Length, Is.LessThanOrEqualTo(ClubVocabulary.MaxButtonLength), label);
        }

        [Test]
        public void Display_texts_use_only_glyphs_of_the_title_font()
        {
            foreach (string text in ClubVocabulary.DisplayTexts)
                foreach (char c in text)
                    Assert.That(ClubVocabulary.DisplayGlyphs.IndexOf(c), Is.GreaterThanOrEqualTo(0),
                        "glyphe non déclaré : « " + c + " » dans « " + text + " »");
        }

        [Test]
        public void French_accents_are_declared()
        {
            foreach (char c in "ÀÂÇÉÈÊËÎÏÔŒÙÛÜàâçéèêëîïôœùûü«»’…")
                Assert.That(ClubVocabulary.DisplayGlyphs.IndexOf(c), Is.GreaterThanOrEqualTo(0), c.ToString());
        }

        [Test]
        public void No_em_dash_in_visible_texts()
        {
            foreach (string text in ClubVocabulary.DisplayTexts)
                StringAssert.DoesNotContain("—", text);
        }

        [Test]
        public void Results_are_written_in_tournament_notation()
        {
            Assert.AreEqual("1 – 0", ClubVocabulary.ResultMark(false, true));
            Assert.AreEqual("0 – 1", ClubVocabulary.ResultMark(false, false));
            Assert.AreEqual("½ – ½", ClubVocabulary.ResultMark(true, false));
        }

        [Test]
        public void The_sheet_date_is_written_in_french()
        {
            Assert.AreEqual("7 décembre 2026", ClubVocabulary.SheetDate(new DateTime(2026, 12, 7)));
            Assert.AreEqual("1er août 2027", ClubVocabulary.SheetDate(new DateTime(2027, 8, 1)));
            Assert.AreEqual("29 février 2028", ClubVocabulary.SheetDate(new DateTime(2028, 2, 29)));
        }

        // ------------------------------------------------------------------ police embarquée

        static string Fonts(string file)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "Assets", "KevChess"))) dir = dir.Parent;
            Assert.IsNotNull(dir, "racine du dépôt introuvable");
            return Path.Combine(dir.FullName, "Assets", "KevChess", "Resources", "Fonts", file);
        }

        [TestCase("OldStandard-Regular.ttf")]
        [TestCase("OldStandard-Bold.ttf")]
        [TestCase("OldStandard-Italic.ttf")]
        public void Declared_glyphs_really_exist_in_each_embedded_weight(string file)
        {
            var cmap = TrueTypeCmap.CodePoints(Fonts(file));
            foreach (char c in ClubVocabulary.DisplayGlyphs)
                Assert.That(cmap.Contains(c), file + " n'a pas de glyphe pour « " + c + " » (U+" + ((int)c).ToString("X4") + ")");
        }

        [Test]
        public void Title_font_ships_with_its_licence()
        {
            string licence = File.ReadAllText(Fonts("OldStandard-OFL.txt"));
            StringAssert.Contains("SIL Open Font License", licence);
            StringAssert.Contains("Old Standard", licence);
        }

        // ------------------------------------------------------------------ cibles tactiles

        [Test]
        public void Touch_targets_reach_48_points_on_the_reference_phone()
        {
            Assert.AreEqual(132f, ClubMetrics.MinTouch);
            foreach (float h in ClubMetrics.TouchHeights)
                Assert.That(ClubMetrics.ToPoints(h, ClubMetrics.ReferencePhonePoints), Is.GreaterThanOrEqualTo(ClubMetrics.MinTouchPoints - 0.01f), h.ToString());
        }

        // ------------------------------------------------------------------ formes

        static (byte r, byte g, byte b, byte a) At(byte[] px, int n, int x, int y)
        {
            int i = (y * n + x) * 4;
            return (px[i], px[i + 1], px[i + 2], px[i + 3]);
        }

        [Test]
        public void Fiche_has_a_dog_ear_a_brick_margin_and_a_paper_body()
        {
            var px = ClubShapes.Rasterize(ClubShape.FichePaper);
            int n = ClubShapes.SizeOf(ClubShape.FichePaper);
            Assert.AreEqual(0, At(px, n, n - 5, n - 2).a, "coin corné découpé en haut à droite");
            var margin = At(px, n, ClubShapes.MarginX + 1, n / 2);
            Assert.AreEqual((ClubPalette.Brick.R, ClubPalette.Brick.G, ClubPalette.Brick.B), (margin.r, margin.g, margin.b), "marge brique");
            var body = At(px, n, n / 2, n / 2);
            Assert.AreEqual((ClubPalette.Paper.R, ClubPalette.Paper.G, ClubPalette.Paper.B, (byte)255), body, "papier");
            Assert.AreEqual(255, At(px, n, 4, n - 5).a, "coin haut gauche droit, plein");
        }

        [Test]
        public void Ink_and_brick_fiches_share_the_shape()
        {
            var paper = ClubShapes.Rasterize(ClubShape.FichePaper);
            var ink = ClubShapes.Rasterize(ClubShape.FicheInk);
            var brick = ClubShapes.Rasterize(ClubShape.FicheBrick);
            for (int i = 3; i < paper.Length; i += 4)
            {
                Assert.AreEqual(paper[i], ink[i], "alpha encre, pixel " + i / 4);
                Assert.AreEqual(paper[i], brick[i], "alpha brique, pixel " + i / 4);
            }
            int n = ClubShapes.SizeOf(ClubShape.FicheInk);
            var c = At(ink, n, n / 2, n / 2);
            Assert.AreEqual((ClubPalette.Ink.R, ClubPalette.Ink.G, ClubPalette.Ink.B), (c.r, c.g, c.b));
        }

        [Test]
        public void Nine_slice_borders_contain_the_dog_ear_and_the_frame()
        {
            Assert.That(ClubShapes.Border(ClubShape.FichePaper), Is.GreaterThan(ClubShapes.DogEar + 3));
            Assert.That(ClubShapes.Border(ClubShape.FichePaper), Is.GreaterThan(ClubShapes.MarginX + ClubShapes.MarginWidth));
            Assert.That(ClubShapes.Border(ClubShape.FeltFramed), Is.GreaterThan(ClubShapes.FrameWidth + 2));
            foreach (ClubShape s in Enum.GetValues(typeof(ClubShape)))
                Assert.That(ClubShapes.Border(s) * 2, Is.LessThan(ClubShapes.SizeOf(s)), s.ToString());
        }

        [Test]
        public void Felt_and_wood_only_use_palette_mixes()
        {
            var felt = ClubShapes.Rasterize(ClubShape.FeltFramed);
            int n = ClubShapes.SizeOf(ClubShape.FeltFramed);
            var centre = At(felt, n, n / 2, n / 2);
            double d = Math.Abs(centre.r - ClubPalette.Felt.R) + Math.Abs(centre.g - ClubPalette.Felt.G) + Math.Abs(centre.b - ClubPalette.Felt.B);
            Assert.That(d, Is.LessThan(40), "le centre reste du feutre");
            var frame = At(felt, n, n / 2, 4);
            Assert.That(frame.r, Is.GreaterThan(frame.g), "cadre de bois (dominante brique)");
            for (int y = 0; y < n; y += 7)
                for (int x = 0; x < n; x += 7)
                {
                    var p = At(felt, n, x, y);
                    Assert.That(p.b, Is.LessThanOrEqualTo(Math.Max(p.r, p.g) + 2), "aucun bleu néon : " + x + "," + y);
                }
        }

        [Test]
        public void Shapes_are_deterministic()
        {
            foreach (ClubShape s in Enum.GetValues(typeof(ClubShape)))
                CollectionAssert.AreEqual(ClubShapes.Rasterize(s), ClubShapes.Rasterize(s), s.ToString());
        }

        [Test]
        public void Dial_is_a_round_paper_face_with_an_ink_ring()
        {
            var px = ClubShapes.Rasterize(ClubShape.Dial);
            int n = ClubShapes.SizeOf(ClubShape.Dial);
            Assert.AreEqual(0, At(px, n, 1, 1).a, "coin transparent");
            var ring = At(px, n, n / 2, 3);
            Assert.AreEqual((ClubPalette.Ink.R, (byte)255), (ring.r, ring.a), "couronne d'encre");
            var face = At(px, n, n / 2 + 20, n / 2 + 5);
            Assert.AreEqual(ClubPalette.Paper.R, face.r, "papier du cadran");
            var noon = At(px, n, n / 2, n - 14);
            Assert.AreEqual(ClubPalette.Ink.R, noon.r, "index de midi");
        }

        // ------------------------------------------------------------------ pendule

        [Test]
        public void Minute_hand_reaches_noon_when_time_is_up()
        {
            Assert.AreEqual(0.0, ClockDial.MinuteAngle(0), 1e-9);
            Assert.AreEqual(0.0, ClockDial.MinuteAngle(-3), 1e-9);
            Assert.AreEqual(330.0, ClockDial.MinuteAngle(300), 1e-9, "cinq minutes avant midi");
            Assert.AreEqual(0.0, ClockDial.MinuteAngle(3600), 1e-9, "une heure : un tour complet");
        }

        [Test]
        public void Second_hand_moves_in_whole_steps()
        {
            Assert.AreEqual(ClockDial.SecondAngle(12.01), ClockDial.SecondAngle(12.99), 1e-9, "même cran dans la seconde");
            Assert.AreNotEqual(ClockDial.SecondAngle(12.99), ClockDial.SecondAngle(13.01), "cran suivant");
            Assert.AreEqual(6.0, Math.Abs(ClockDial.SecondAngle(12.5) - ClockDial.SecondAngle(13.5)), 1e-9, "un cran vaut 6°");
            Assert.AreEqual(13, ClockDial.Tick(12.2));
            Assert.AreEqual(0, ClockDial.Tick(-1));
        }

        [Test]
        public void Elapsed_second_hand_turns_clockwise_once_a_minute()
        {
            Assert.AreEqual(0.0, ClockDial.SecondAngleElapsed(0.4), 1e-9);
            Assert.AreEqual(6.0, ClockDial.SecondAngleElapsed(1.2), 1e-9);
            Assert.AreEqual(0.0, ClockDial.SecondAngleElapsed(60.0), 1e-9);
        }

        [Test]
        public void Escapement_rebound_is_brief_small_and_settles()
        {
            Assert.AreEqual(0.0, ClockDial.Rebound(0), 1e-9);
            Assert.AreEqual(0.0, ClockDial.Rebound(ClockDial.ReboundSeconds), 1e-9);
            Assert.AreEqual(0.0, ClockDial.Rebound(0.5), 1e-9, "immobile entre deux crans");
            double peak = 0;
            for (double t = 0; t < ClockDial.ReboundSeconds; t += 0.002) peak = Math.Max(peak, ClockDial.Rebound(t));
            Assert.That(peak, Is.GreaterThan(0.5).And.LessThan(6.0), "rebond visible mais inférieur à un cran");
            Assert.That(ClockDial.ReboundSeconds, Is.LessThan(0.25), "moins d'un quart de seconde d'animation par seconde");
        }

        [Test]
        public void Flag_rises_in_the_last_seconds()
        {
            Assert.AreEqual(ClockDial.FlagRestDegrees, ClockDial.FlagAngle(60), 1e-9);
            Assert.AreEqual(ClockDial.FlagRestDegrees, ClockDial.FlagAngle(ClockDial.FlagLiftSeconds), 1e-9);
            Assert.AreEqual(ClockDial.FlagUpDegrees, ClockDial.FlagAngle(0), 1e-9);
            Assert.That(ClockDial.FlagAngle(5), Is.GreaterThan(ClockDial.FlagRestDegrees).And.LessThan(ClockDial.FlagUpDegrees));
            Assert.IsTrue(ClockDial.FlagFallen(0));
            Assert.IsFalse(ClockDial.FlagFallen(0.1));
        }
    }
}
