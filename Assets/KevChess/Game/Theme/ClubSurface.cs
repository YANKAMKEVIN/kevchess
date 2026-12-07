using UnityEngine;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Marque la matière d'un élément d'interface (feutre, papier, bois, fiche encrée ou brique). Les textes et pictogrammes
    /// de l'identité (<see cref="ClubText"/>, <see cref="ClubImage"/>) prennent l'encre de la surface la plus proche ;
    /// changer la matière (fiche choisie) les réencre une fois, sans travail par image.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ClubSurface : MonoBehaviour
    {
        [SerializeField] ClubSurfaceKind kind;

        public ClubSurfaceKind Kind => kind;

        public static ClubSurface Mark(GameObject go, ClubSurfaceKind kind)
        {
            if (!go.TryGetComponent<ClubSurface>(out var s)) s = go.AddComponent<ClubSurface>();
            s.kind = kind;
            return s;
        }

        /// <summary>Change la matière et réencre les textes et pictogrammes qu'elle porte.</summary>
        public void SetKind(ClubSurfaceKind value)
        {
            if (kind == value) return;
            kind = value;
            foreach (var t in GetComponentsInChildren<ClubText>(true)) t.Reink();
            foreach (var i in GetComponentsInChildren<ClubImage>(true)) i.Reink();
        }

        /// <summary>Matière de la surface la plus proche au-dessus de <paramref name="t"/> (feutre à défaut : le jeu en fond).</summary>
        public static ClubSurfaceKind Under(Transform t)
        {
            for (var p = t; p != null; p = p.parent)
                if (p.TryGetComponent<ClubSurface>(out var s)) return s.kind;
            return ClubSurfaceKind.Felt;
        }
    }
}
