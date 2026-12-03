// Herói que sobe de nível durante a partida (estilo BTD6, replica/recon.md: Heroi nível 1-20).
// Ganha XP no fim de cada onda enquanto está em campo; cada nível melhora dano, cadência, alcance e a habilidade.
// Funções puras, sem alocação: chamadas no tick (fim de onda) e nos testes.
namespace ChronoDefense.Data
{
    public static class HeroLeveling
    {
        public const int MaxLevel = 20;

        /// <summary>XP total para chegar ao nível L: 0, 30, 90, 180… (15·(L−1)·L). Nível 10 ≈ fim de uma fase de 10 ondas.</summary>
        public static int CumulativeXp(int level)
        {
            if (level <= 1) return 0;
            if (level > MaxLevel) level = MaxLevel;
            return 15 * (level - 1) * level;
        }

        public static int LevelForXp(int xp)
        {
            int level = 1;
            while (level < MaxLevel && xp >= CumulativeXp(level + 1)) level++;
            return level;
        }

        /// <summary>XP ganho no fim da onda w: 20 + 8w (ondas mais altas ensinam mais).</summary>
        public static int WaveXp(int wave) => 20 + 8 * (wave < 1 ? 1 : wave);

        /// <summary>Dano do ataque: +8% por nível (nível 20 = ×2,52).</summary>
        public static float DamageFactor(int level) => 1f + 0.08f * (Clamp(level) - 1);

        /// <summary>Intervalo entre ataques: −1,5% por nível (nível 20 = ×0,715).</summary>
        public static float IntervalFactor(int level) => 1f - 0.015f * (Clamp(level) - 1);

        /// <summary>Alcance: +2% por nível.</summary>
        public static float RangeFactor(int level) => 1f + 0.02f * (Clamp(level) - 1);

        /// <summary>Dano da habilidade: +6% por nível. A recarga não muda (GDD §6.2).</summary>
        public static float SkillFactor(int level) => 1f + 0.06f * (Clamp(level) - 1);

        static int Clamp(int level) => level < 1 ? 1 : level > MaxLevel ? MaxLevel : level;
    }
}
