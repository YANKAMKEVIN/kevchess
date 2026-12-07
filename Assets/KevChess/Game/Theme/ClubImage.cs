using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Pictogramme de l'identité « club » : comme <see cref="ClubText"/>, il prend l'encre de la surface qui le porte
    /// (encre sur une fiche de papier, crème sur une fiche encrée ou sur le feutre).
    /// </summary>
    public sealed class ClubImage : Image
    {
        Color requested = Color.white;
        bool hasRequest;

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

        public void Reink()
        {
            if (hasRequest) base.color = Resolve(requested);
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            Reink();
        }

        Color Resolve(Color c) => ClubTheme.TextOn(ClubSurface.Under(transform), ClubPalette.ToneOf(c.r, c.g, c.b), c.a);
    }
}
