// Números da progressão da conta (GDD §1.4). Funções puras: testáveis e ajustáveis num lugar só.
using ChronoDefense.Data;
using UnityEngine;

namespace ChronoDefense.Core
{
    public static class ProgressionRules
    {
        /// <summary>Repetir uma fase já vencida paga 25% (o BTD6 paga 20%): incentiva avançar sem punir o replay.</summary>
        public const float ReplayFactor = 0.25f;
        public const float BossFactor = 2.5f;
        public const int LevelUpGold = 25;

        /// <summary>XP para passar do nível n para o n+1: 100, 140, 180…</summary>
        public static int XpToNext(int level) => 100 + 40 * (Mathf.Max(1, level) - 1);

        /// <summary>Ouro base da fase: 20 + 2 por fase da Era (fase 1 = 22, fase 9 = 38); chefe ×2,5.</summary>
        public static int BaseGold(LevelDataSO level)
        {
            if (level.Rewards.AccountGold > 0) return level.Rewards.AccountGold;   // valor fixo no SO, se houver
            float g = 20 + 2 * level.LevelInEra;
            if (level.IsBossLevel) g *= BossFactor;
            return Mathf.RoundToInt(g);
        }

        /// <summary>XP base da fase: 50 + 5 por fase da Era; chefe ×2,5.</summary>
        public static int BaseXp(LevelDataSO level)
        {
            if (level.Rewards.AccountXp > 0) return level.Rewards.AccountXp;
            float x = 50 + 5 * level.LevelInEra;
            if (level.IsBossLevel) x *= BossFactor;
            return Mathf.RoundToInt(x);
        }

        /// <summary>Estrelas multiplicam: 1★ = 100%, 2★ = 125%, 3★ = 150%. Repetição paga 25%.</summary>
        public static float StarFactor(int stars) => 1f + 0.25f * (Mathf.Clamp(stars, 1, 3) - 1);

        public static int VictoryGold(LevelDataSO level, int stars, bool firstWin) =>
            Mathf.RoundToInt(BaseGold(level) * StarFactor(stars) * (firstWin ? 1f : ReplayFactor));

        public static int VictoryXp(LevelDataSO level, int stars, bool firstWin) =>
            Mathf.RoundToInt(BaseXp(level) * StarFactor(stars) * (firstWin ? 1f : ReplayFactor * 2f));

        /// <summary>Derrota ainda dá 20% do XP base: ninguém sai de mãos vazias.</summary>
        public static int DefeatXp(LevelDataSO level) => Mathf.RoundToInt(BaseXp(level) * 0.2f);

        /// <summary>Continuar depois de perder (BTD6 cobra Monkey Money): 30, 60, 90… Ouro do Tempo na mesma partida.</summary>
        public static int ContinueCost(int continuesUsed) => 30 * (Mathf.Max(0, continuesUsed) + 1);

        /// <summary>Baú diário em ciclo de 7 dias: 30, 40, 50, 60, 70, 80 de ouro e, no 7º, 100 de ouro + 5 gemas.</summary>
        public static void ChestReward(int chestsOpenedBefore, out int gold, out int gems)
        {
            int day = chestsOpenedBefore % 7;   // 0..6
            gold = day < 6 ? 30 + 10 * day : 100;
            gems = day == 6 ? 5 : 0;
        }
    }
}
