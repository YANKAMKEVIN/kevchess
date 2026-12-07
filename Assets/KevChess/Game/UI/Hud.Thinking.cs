using KevChess.Core;
using KevChess.Core.Ux;
using KevChess.Game.Match;
using UnityEngine;

namespace KevChess.Game.UI
{
    /// <summary>Pendule de l'IA vivante pendant sa réflexion : son cadran respire, puis tressaute quand le coup part.</summary>
    public sealed partial class Hud
    {
        readonly RectTransform[] cardDials = new RectTransform[2];
        float aiMoveAt = -10f;
        PieceColor aiMoveColor;

        void RegisterCardFx(PieceColor color, RectTransform dial) => cardDials[(int)color] = dial;

        /// <summary>Coup posé : s'il vient de l'IA, son cadran tressaute.</summary>
        void NoteAIMove()
        {
            if (match.Settings.Mode != MatchMode.VersusAI || match.Game.Moves.Count == 0) return;
            var mover = Piece.Opposite(match.Game.SideToMove);
            if (match.Settings.IsHuman(mover)) return;
            aiMoveAt = Time.unscaledTime;
            aiMoveColor = mover;
        }

        void UpdateThinkingGlow()
        {
            bool thinking = !reviewing && match.Settings.Mode == MatchMode.VersusAI && match.IsAIThinking && !match.Game.IsOver;
            var aiColor = Piece.Opposite(match.Settings.HumanColor);
            float now = Time.unscaledTime;
            for (int i = 0; i < 2; i++)
            {
                if (cardDials[i] == null) continue;
                bool active = thinking && i == (int)aiColor;
                float flash = (int)aiMoveColor == i ? ThinkingGlow.Flash(now - aiMoveAt) : 0f;
                float scale = active ? 1f + (ThinkingGlow.DotScale(now) - 1f) * 0.5f : 1f + 0.12f * flash;
                // Rien à écrire au repos : l'échelle ne change que pendant la réflexion ou juste après le coup.
                if (Mathf.Abs(cardDials[i].localScale.x - scale) > 0.0005f) cardDials[i].localScale = Vector3.one * scale;
            }
        }
    }
}
