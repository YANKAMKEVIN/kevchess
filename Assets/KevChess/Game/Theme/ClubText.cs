using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Texte de l'identité « club » : la couleur demandée par le code (anciennes couleurs néon comprises) est lue comme un
    /// rôle (<see cref="ClubPalette.ToneOf"/>) puis écrite avec l'encre de ce rôle sur la surface qui porte le texte. La
    /// transparence demandée est gardée (fondus, pulsations). Coût : seulement quand la couleur change.
    /// </summary>
    public sealed class ClubText : Text
    {
        Color requested = Color.white;
        bool hasRequest;
        ClubTone? forced;
        bool surfaceKnown;
        ClubSurfaceKind surface;

        public override Color color
        {
            get => base.color;
            set
            {
                requested = value;
                hasRequest = true;
                base.color = Resolve(value);
            }
        }

        /// <summary>Fixe le rôle du texte (au lieu de le déduire de la couleur demandée).</summary>
        public void SetTone(ClubTone tone, float alpha = 1f)
        {
            forced = tone;
            requested = new Color(1f, 1f, 1f, alpha);
            hasRequest = true;
            base.color = Resolve(requested);
        }

        /// <summary>Réécrit le texte avec l'encre de sa surface (après un changement de matière).</summary>
        public void Reink()
        {
            surfaceKnown = false;
            if (hasRequest) base.color = Resolve(requested);
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            Reink();
        }

        Color Resolve(Color c)
        {
            if (!surfaceKnown)
            {
                surface = ClubSurface.Under(transform);
                surfaceKnown = true;
            }
            var tone = forced ?? ClubPalette.ToneOf(c.r, c.g, c.b);
            return ClubTheme.TextOn(surface, tone, c.a);
        }
    }
}
