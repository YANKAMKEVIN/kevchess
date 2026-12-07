namespace KevChess.Game.Theme
{
    /// <summary>
    /// Vocabulaire de l'interface « feuille de partie de club » : le verbe de l'action principale (« Ouvrir », comme on
    /// ouvre une partie, jamais « Jouer »), les en-têtes de la feuille et les mots du club. Tout texte en police de titre
    /// n'emploie que des glyphes d'Old Standard TT (<see cref="DisplayGlyphs"/>, vérifiés dans la police embarquée).
    /// C# pur : vérifié par <c>ClubThemeTests</c>.
    /// </summary>
    public static class ClubVocabulary
    {
        /// <summary>Verbe de l'action principale.</summary>
        public const string Verb = "Ouvrir";
        /// <summary>Action principale complète : lancer une nouvelle partie.</summary>
        public const string OpenGame = "Ouvrir la partie";
        /// <summary>Reprendre une partie en cours ou sauvegardée.</summary>
        public const string ResumeGame = "Reprendre la partie";
        /// <summary>Revenir à la partie en cours depuis l'écran titre.</summary>
        public const string BackToBoard = "Retour à l'échiquier";

        /// <summary>En-tête de lettre du club, au-dessus du nom du jeu.</summary>
        public const string ClubLine = "CERCLE D'ÉCHECS";
        public const string GameName = "KevChess";
        /// <summary>Ligne sous le nom, en italique.</summary>
        public const string Motto = "Échecs en trois dimensions · fondé en 2026";
        /// <summary>En-tête de la feuille de partie de l'écran titre.</summary>
        public const string SheetTitle = "FEUILLE DE PARTIE";
        public const string WhiteColumn = "Blancs";
        public const string BlackColumn = "Noirs";

        public const string VersusAI = "Contre l'IA";
        public const string LocalGame = "Partie à deux";
        public const string Legends = "Légendes";
        public const string Puzzles = "Puzzles";
        public const string Settings = "Réglages";
        public const string Quit = "Quitter";
        public const string Back = "Retour";
        public const string Close = "Fermer";

        /// <summary>Titre de la fenêtre des actions de partie : la pendule est arrêtée tant qu'elle est ouverte.</summary>
        public const string PauseTitle = "Pendule arrêtée";
        /// <summary>Rejouer contre le même adversaire.</summary>
        public const string Rematch = "Revanche";
        public const string ToClub = "Salle du club";
        /// <summary>Mention au bas de la feuille de résultat.</summary>
        public const string Signature = "Signature des joueurs";

        /// <summary>Résultat écrit sur la feuille, en notation de tournoi.</summary>
        public static string ResultMark(bool draw, bool whiteWins) => draw ? "½ – ½" : whiteWins ? "1 – 0" : "0 – 1";

        static readonly string[] Months =
        {
            "janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre",
        };

        /// <summary>Date écrite sur la feuille de partie : « 7 décembre 2026 » (« 1er » le premier du mois).</summary>
        public static string SheetDate(System.DateTime date) =>
            (date.Day == 1 ? "1er" : date.Day.ToString()) + " " + Months[date.Month - 1] + " " + date.Year;

        /// <summary>Repère d'un puzzle résolu, écrit dans la marge de la liste.</summary>
        public const string Solved = "résolu";

        /// <summary>Boutons de la revue : début, coup précédent, coup suivant, fin.</summary>
        public const string ReviewFirst = "|←", ReviewPrev = "←", ReviewNext = "→", ReviewLast = "→|";

        /// <summary>Tous les libellés de bouton (pour les tests de longueur et de glyphes).</summary>
        public static readonly string[] ButtonLabels =
        {
            OpenGame, ResumeGame, BackToBoard, VersusAI, LocalGame, Legends, Puzzles, Settings, Quit, Back, Close, Rematch, ToClub,
        };

        /// <summary>Tous les textes affichés en police de titre.</summary>
        public static readonly string[] DisplayTexts =
        {
            OpenGame, ResumeGame, BackToBoard, ClubLine, GameName, Motto, SheetTitle, WhiteColumn, BlackColumn, VersusAI, LocalGame,
            Legends, Puzzles, Settings, Quit, Back, Close, PauseTitle, Rematch, ToClub, Signature,
            ResultMark(true, false), ResultMark(false, true), ResultMark(false, false), Solved, ReviewFirst, ReviewPrev, ReviewNext,
            ReviewLast, SheetDate(new System.DateTime(2026, 8, 15)), SheetDate(new System.DateTime(2026, 2, 1)),
        };

        /// <summary>Longueur maximale d'un libellé de bouton (tient sur une fiche de demi-largeur en corps 40).</summary>
        public const int MaxButtonLength = 20;

        /// <summary>
        /// Glyphes vérifiés dans les trois graisses embarquées d'Old Standard TT (voir
        /// <c>Resources/Fonts/OldStandard-OFL.txt</c>) : tout texte en police de titre doit s'y limiter.
        /// </summary>
        public const string DisplayGlyphs =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "ÀÂÄÆÇÈÉÊËÎÏÔÖŒÙÛÜŸàâäæçèéêëîïôöœùûüÿ«»’‘“”…–·×½±°←→‹›•\u00A0";
    }
}
