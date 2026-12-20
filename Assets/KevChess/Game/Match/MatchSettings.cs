using System;
using System.Collections.Generic;
using KevChess.Core;
using UnityEngine;

namespace KevChess.Game.Match
{
    public enum MatchMode { LocalTwoPlayers, VersusAI, Puzzle }

    public enum AILevel { Beginner = 0, Easy = 1, Medium = 2, Strong = 3, Master = 4 }

    [Serializable]
    public sealed class MatchSettings
    {
        public MatchMode Mode = MatchMode.LocalTwoPlayers;
        public PieceColor HumanColor = PieceColor.White;
        public AILevel Level = AILevel.Medium;
        // Cadence en secondes (0 = sans limite). Absente des anciennes sauvegardes : elles restent sans limite.
        public int ClockBase;
        public int ClockIncrement;
        /// <summary>Identifiant du puzzle joué (mode Puzzle seulement).</summary>
        public string PuzzleId;

        public TimeControl Clock
        {
            get => new TimeControl(ClockBase, ClockIncrement);
            set { ClockBase = value.BaseSeconds; ClockIncrement = value.IncrementSeconds; }
        }

        public bool IsHuman(PieceColor color) => Mode == MatchMode.LocalTwoPlayers || color == HumanColor;

        public static string LevelName(AILevel level)
        {
            switch (level)
            {
                case AILevel.Beginner: return "Débutant";
                case AILevel.Easy: return "Facile";
                case AILevel.Medium: return "Moyen";
                case AILevel.Strong: return "Fort";
                default: return "Maître";
            }
        }
    }

    /// <summary>Adaptateur PlayerPrefs pour <see cref="SaveSlot"/>.</summary>
    public sealed class PlayerPrefsStore : IKeyValueStore
    {
        public bool Has(string key) => PlayerPrefs.HasKey(key);
        public string Get(string key) => PlayerPrefs.GetString(key);
        public void Set(string key, string value) => PlayerPrefs.SetString(key, value);
        public void Delete(string key) => PlayerPrefs.DeleteKey(key);
        public void Flush() => PlayerPrefs.Save();
    }

    /// <summary>Sauvegarde de la partie en cours (réglages + coups UCI) dans PlayerPrefs.</summary>
    [Serializable]
    public sealed class SavedMatch
    {
        static readonly SaveSlot Slot = new SaveSlot(new PlayerPrefsStore(), "kevchess.save");

        public MatchSettings Settings = new MatchSettings();
        public string StartFen = Position.StartFen;
        public List<string> UciMoves = new List<string>();
        // Temps restants de la pendule ; HasClock est faux dans les sauvegardes d'avant l'horloge.
        public bool HasClock;
        public double RemainingWhite;
        public double RemainingBlack;

        public static void Store(MatchSettings settings, ChessGame game, ChessClock clock = null)
        {
            if (settings.Mode == MatchMode.Puzzle) return; // un puzzle n'écrase jamais la partie sauvegardée
            var save = new SavedMatch { Settings = settings, StartFen = game.StartFen };
            foreach (var m in game.Moves) save.UciMoves.Add(m.ToUci());
            if (clock != null && !clock.IsUnlimited)
            {
                save.HasClock = true;
                save.RemainingWhite = clock.RemainingWhite;
                save.RemainingBlack = clock.RemainingBlack;
            }
            Slot.Write(JsonUtility.ToJson(save));
        }

        public static SavedMatch Load()
        {
            SavedMatch loaded = null;
            // La copie de secours prend le relais si la sauvegarde principale est corrompue ou ne se rejoue pas.
            string json = Slot.Read(p =>
            {
                try { loaded = JsonUtility.FromJson<SavedMatch>(p); return loaded != null && loaded.Rebuild() != null; }
                catch (Exception) { return false; }
            });
            return json == null ? null : loaded;
        }

        public static void Clear()
        {
            Slot.Clear();
        }

        /// <summary>Pendule de la partie reprise : temps sauvegardés, ou temps de base pour une ancienne sauvegarde.</summary>
        public ChessClock RebuildClock()
        {
            var clock = new ChessClock(Settings.Clock);
            if (HasClock && !clock.IsUnlimited)
            {
                clock.RemainingWhite = Math.Max(0.5, RemainingWhite);
                clock.RemainingBlack = Math.Max(0.5, RemainingBlack);
            }
            return clock;
        }

        /// <summary>Rejoue la partie sauvegardée ; null si elle est corrompue.</summary>
        public ChessGame Rebuild()
        {
            try
            {
                var game = new ChessGame(StartFen);
                foreach (var uci in UciMoves)
                {
                    var m = Notation.Parse(game.Position, uci);
                    if (m.IsNull || !game.TryMakeMove(m)) return null;
                }
                return game;
            }
            catch (Exception)
            {
                return null; // sauvegarde corrompue : on repart d'une partie neuve
            }
        }
    }
}
