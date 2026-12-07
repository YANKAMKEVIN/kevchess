using System;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Mécanique de la pendule d'échecs dessinée dans l'interface : aiguille des minutes qui monte vers midi et soulève le
    /// drapeau, trotteuse qui avance d'un cran par seconde avec un petit rebond d'échappement (le mouvement signature au
    /// repos). Angles en degrés dans le sens horaire depuis midi. C# pur : vérifié par <c>ClubThemeTests</c>.
    /// </summary>
    public static class ClockDial
    {
        /// <summary>Durée du rebond de la trotteuse après chaque cran, en secondes.</summary>
        public const double ReboundSeconds = 0.16;
        /// <summary>Amplitude du rebond, en degrés (un cran vaut 6°).</summary>
        public const double ReboundDegrees = 2.4;
        /// <summary>Le drapeau commence à se soulever sous ce temps restant (secondes).</summary>
        public const double FlagLiftSeconds = 10.0;
        /// <summary>Inclinaison du drapeau baissé (au repos) et levé, en degrés.</summary>
        public const double FlagRestDegrees = -58.0, FlagUpDegrees = 0.0;

        /// <summary>Angle de l'aiguille des minutes : midi quand le temps est écoulé, un tour pour une heure.</summary>
        public static double MinuteAngle(double remainingSeconds)
        {
            double t = Math.Max(0, remainingSeconds);
            return Normalize(-t / 10.0);
        }

        /// <summary>Cran courant de la trotteuse : nombre de secondes entières restantes (arrondi supérieur).</summary>
        public static long Tick(double remainingSeconds) => (long)Math.Ceiling(Math.Max(0, remainingSeconds));

        /// <summary>Angle de la trotteuse, calé sur un cran entier (elle saute d'une seconde à l'autre, sans glisser).</summary>
        public static double SecondAngle(double remainingSeconds) => Normalize(-Tick(remainingSeconds) * 6.0);

        /// <summary>Trotteuse d'une horloge qui avance (écran titre) : un cran par seconde écoulée.</summary>
        public static double SecondAngleElapsed(double elapsedSeconds) => Normalize(Math.Floor(Math.Max(0, elapsedSeconds)) * 6.0);

        /// <summary>
        /// Rebond d'échappement ajouté à la trotteuse <paramref name="sinceTick"/> secondes après un cran : elle dépasse un
        /// peu puis revient (une demi-sinusoïde amortie), puis reste immobile jusqu'au cran suivant.
        /// </summary>
        public static double Rebound(double sinceTick)
        {
            if (sinceTick <= 0 || sinceTick >= ReboundSeconds) return 0;
            double u = sinceTick / ReboundSeconds;
            return ReboundDegrees * Math.Sin(Math.PI * u) * (1 - u);
        }

        /// <summary>Inclinaison du drapeau : baissé au repos, soulevé par l'aiguille dans les dernières secondes.</summary>
        public static double FlagAngle(double remainingSeconds)
        {
            double t = Math.Max(0, remainingSeconds);
            if (t >= FlagLiftSeconds) return FlagRestDegrees;
            double lift = 1 - t / FlagLiftSeconds;
            return FlagRestDegrees + (FlagUpDegrees - FlagRestDegrees) * lift;
        }

        /// <summary>Le drapeau est tombé : temps écoulé.</summary>
        public static bool FlagFallen(double remainingSeconds) => remainingSeconds <= 0;

        static double Normalize(double degrees)
        {
            double a = degrees % 360.0;
            if (a < 0) a += 360.0;
            return a == 360.0 ? 0 : a;
        }
    }
}
