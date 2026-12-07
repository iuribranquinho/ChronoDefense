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

        /// <summary>XP de referência da onda w: 20 + 8w (ondas mais altas ensinam mais).</summary>
        public static int WaveXp(int wave) => 20 + 8 * (wave < 1 ? 1 : wave);

        // 07/12: o herói sobe de nível no meio da onda. Metade do XP da onda vem das abates em que ele participou
        // (dividida por inimigo, entregue na hora da morte); a outra metade, por estar em campo, no fim da onda.
        // Total igual ao de antes para quem participa de tudo; quem fica de fora ganha só a metade de presença.
        public const float KillXpShare = 0.5f;
        /// <summary>Chefe vale este tanto de XP da onda, além da parte normal (abate grande).</summary>
        public const float BossKillXpShare = 0.25f;

        /// <summary>XP de presença no fim da onda (a parte que não vem dos abates).</summary>
        public static int WaveEndXp(int wave) => (int)System.Math.Round(WaveXp(wave) * (1f - KillXpShare));

        /// <summary>XP de um abate: a parte de abates da onda dividida pelos inimigos dela (fração acumula).</summary>
        public static float KillXp(int wave, int unitsInWave) => WaveXp(wave) * KillXpShare / (unitsInWave < 1 ? 1 : unitsInWave);

        /// <summary>Dano do ataque: +8% por nível (nível 20 = ×2,52).</summary>
        public static float DamageFactor(int level) => 1f + 0.08f * (Clamp(level) - 1);

        /// <summary>Intervalo entre ataques: −1,5% por nível (nível 20 = ×0,715).</summary>
        public static float IntervalFactor(int level) => 1f - 0.015f * (Clamp(level) - 1);

        /// <summary>Alcance: +2% por nível.</summary>
        public static float RangeFactor(int level) => 1f + 0.02f * (Clamp(level) - 1);

        /// <summary>Dano da habilidade: +6% por nível. A recarga não muda (GDD §6.2).</summary>
        public static float SkillFactor(int level) => 1f + 0.06f * (Clamp(level) - 1);

        // ---------------------------------------------------------------- marcos do Krog (06/12)
        // Como os heróis do BTD6: em certos níveis ele ganha algo novo, além dos +% de cada nível.
        //  3: a lança incendeia o alvo (queimadura)      7: a lança atinge quem está colado no alvo (área pequena)
        // 10: enxerga camuflados                        15: Tambores da Tribo — campeões DA ERA DELE atacam 30% mais rápido
        // 20: a Caça Coordenada de Fogo causa +50%
        public const int KrogId = 1;
        public const int KrogBurnLevel = 3, KrogSplashLevel = 7, KrogCamoLevel = 10, KrogHasteLevel = 15, KrogSkillLevel = 20;
        /// <summary>Queimadura da lança: DPS = fração do dano do ataque, por KrogBurnSeconds.</summary>
        public const float KrogBurnFraction = 0.3f, KrogBurnSeconds = 2f;
        public const float KrogSplashRadius = 0.9f;
        /// <summary>Tambores da Tribo: velocidade de ataque ×1,3 (intervalo ÷1,3) só nos campeões da era do Krog.</summary>
        public const float KrogHaste = 1.3f;
        public const float KrogSkillBonus = 1.5f;

        // ---------------------------------------------------------------- comprar nível (07/12)
        // Três moedas, mesmo preço em XP (o que falta para o próximo nível), cada uma com sua taxa:
        //  · ouro da fase: 4 por XP (×dificuldade) — qualquer nível até o 20, como no BTD6
        //  · Ouro do Tempo: 1 a cada 10 XP (mín. 3)  · Gemas: 1 a cada 50 XP (mín. 1) — do 1 ao 10 ≈ 31 Gemas ≈ R$ 3
        // Anti pay-to-win: moedas da conta só levam até o nível 10 (o 11–20 só jogando ou com ouro da fase),
        // e ficam desligadas no Desafio do Dia e na Odisseia. Vale só para a partida (o nível não fica na conta).
        public const int GoldPerXp = 4;
        public const int MetaLevelCap = 10;

        /// <summary>XP que falta para o próximo nível (0 no nível máximo).</summary>
        public static int XpToNextLevel(int xp)
        {
            int level = LevelForXp(xp);
            return level >= MaxLevel ? 0 : CumulativeXp(level + 1) - xp;
        }

        public static int TimeGoldCost(int xpGap) => xpGap <= 0 ? 0 : (xpGap + 9) / 10 < 3 ? 3 : (xpGap + 9) / 10;
        public static int GemCost(int xpGap) => xpGap <= 0 ? 0 : (xpGap + 49) / 50 < 1 ? 1 : (xpGap + 49) / 50;

        static int Clamp(int level) => level < 1 ? 1 : level > MaxLevel ? MaxLevel : level;
    }
}
