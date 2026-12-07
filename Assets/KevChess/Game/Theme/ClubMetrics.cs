using System;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Mesures de l'interface en pixels du canvas de référence (1080 de large en portrait). La cible tactile minimale vaut
    /// 48 pt sur un téléphone de 393 pt de large (iPhone 15, Galaxy S24 en affichage standard), soit 132 px de référence.
    /// C# pur : vérifié par <c>ClubThemeTests</c>.
    /// </summary>
    public static class ClubMetrics
    {
        /// <summary>Largeur du canvas de référence en portrait.</summary>
        public const float ReferenceWidth = 1080f;
        /// <summary>Largeur (en points) du téléphone de référence pour la cible tactile.</summary>
        public const float ReferencePhonePoints = 393f;
        /// <summary>Cible tactile minimale demandée, en points.</summary>
        public const float MinTouchPoints = 48f;

        /// <summary>Cible tactile minimale en pixels de référence (arrondie au pixel supérieur).</summary>
        public static readonly float MinTouch = (float)Math.Ceiling(MinTouchPoints * ReferenceWidth / ReferencePhonePoints);

        /// <summary>Hauteur d'une fiche (bouton) ordinaire.</summary>
        public const float Button = 132f;
        /// <summary>Hauteur d'une ligne de réglage ou de liste.</summary>
        public const float Row = 132f;
        /// <summary>Hauteur de la fiche de l'action principale.</summary>
        public const float Primary = 148f;
        /// <summary>Hauteur de la barre d'actions du HUD (fiches de 132 + marges).</summary>
        public const float BottomBar = 160f;
        /// <summary>Hauteur du boîtier de la pendule en haut du HUD.</summary>
        public const float Pendulum = 176f;
        /// <summary>Largeur de la marge brique des fiches.</summary>
        public const float MarginRule = 5f;

        /// <summary>Toutes les hauteurs de cibles tactiles déclarées (pour les tests).</summary>
        public static readonly float[] TouchHeights = { Button, Row, Primary, BottomBar - 2 * 14f };

        /// <summary>Points réels d'une taille de référence sur un écran de <paramref name="screenPoints"/> pt de large.</summary>
        public static float ToPoints(float referencePixels, float screenPoints) => referencePixels * screenPoints / ReferenceWidth;
    }
}
