// Números da monetização (07/12, decisão do Iuri). Tudo num lugar só para ajustar sem caçar pelo código.
//  · 1 Gema ≈ R$ 0,10 (pacote base: 100 Gemas = R$ 9,90; pacotes maiores dão bônus)
//  · Herói liberado na hora: 300 Gemas (≈ R$ 30). Todo herói continua saindo de graça no resgate da campanha.
//  · Passe: +20% de XP do herói na partida e bônus no prêmio da vitória, maior quanto mais difícil.
//    Nada disso vale no Desafio do Dia, na Odisseia nem nas missões (modos em que o pessoal compara resultado).
using ChronoDefense.Data;

namespace ChronoDefense.Core
{
    public static class StoreRules
    {
        public const int HeroGemPrice = 300;
        /// <summary>Só vende heróis de eras já jogáveis (ninguém paga por herói sem fase/modelo). Subir ao lançar cada era.</summary>
        public const int HeroBuyMaxEra = 1;

        public const int PassDays = 60;
        public const float PassHeroXp = 1.2f;

        /// <summary>Bônus do passe no Ouro do Tempo e no XP da vitória: Fácil +10%, Médio +15%, Difícil +20%, Impossível +25%.</summary>
        public static float PassRewardBonus(Difficulty d) =>
            d == Difficulty.Easy ? 0.10f : d == Difficulty.Medium ? 0.15f : d == Difficulty.Hard ? 0.20f : 0.25f;
    }
}
