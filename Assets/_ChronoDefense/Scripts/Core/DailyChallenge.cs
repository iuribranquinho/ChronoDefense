// Desafio do Dia (estilo BTD6): uma fase, dificuldade e modo sorteados pela data (UTC), iguais para todos os
// jogadores no mesmo dia, sem servidor. Vencer paga um bônus uma vez por dia. Função pura da data: testável.
using System;
using ChronoDefense.Data;

namespace ChronoDefense.Core
{
    public struct DailyInfo
    {
        public string DayKey;          // "aaaammdd"
        public int LevelIndex;         // 0..9 na Era 1
        public Difficulty Difficulty;
        public GameMode Mode;
        public int Gold, Gems;         // bônus da vitória
    }

    public static class DailyChallenge
    {
        public const int LevelsInPool = 10;

        // cultura invariante: em aparelhos com calendário tailandês/árabe a chave mudava e o desafio "igual para todos" não era (QA 03/12)
        public static string DayKey(DateTime utc) => utc.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

        public static DailyInfo For(DateTime utc)
        {
            string key = DayKey(utc);
            uint h = Hash(key);
            // Médio ou Difícil (nunca Fácil, raramente Impossível: domingo)
            Difficulty d = utc.DayOfWeek == DayOfWeek.Sunday ? Difficulty.Impossible : (h & 1) == 0 ? Difficulty.Medium : Difficulty.Hard;
            GameMode[] modes = MatchRules.ModesFor(d);
            GameMode m = modes[(int)((h >> 8) % (uint)modes.Length)];
            int level = (int)((h >> 16) % LevelsInPool);
            bool hard = d != Difficulty.Medium;
            return new DailyInfo
            {
                DayKey = key, LevelIndex = level, Difficulty = d, Mode = m,
                Gold = hard ? 150 : 100, Gems = hard ? 5 : 3,
            };
        }

        /// <summary>FNV-1a: estável entre plataformas (string.GetHashCode não é).</summary>
        static uint Hash(string s)
        {
            uint h = 2166136261u;
            for (int i = 0; i < s.Length; i++) { h ^= s[i]; h *= 16777619u; }
            h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15;
            return h;
        }
    }
}
