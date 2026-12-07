// Escopo da versão publicada (Bloco 6, 03/12): o teste fechado da Google Play leva só a Era 1 (fases 1–100).
// As Eras 2–5 existem nos dados, mas ficam trancadas com "Em breve" até os modelos 3D ficarem prontos.
// Para testar as outras eras no Editor, mude MaxPlayableEra para 5 (não esquecer de voltar antes do AAB de loja).
using ChronoDefense.Data;

namespace ChronoDefense.Core
{
    public static class ReleaseScope
    {
        /// <summary>Última era jogável nesta versão (1 = só a Pré-História).</summary>
        public const int MaxPlayableEra = 1;

        public static bool IsLevelPlayable(int globalLevel) => BalanceFormulas.EraOf(globalLevel) <= MaxPlayableEra;

        /// <summary>Capítulo 1..50 (10 fases cada).</summary>
        public static bool IsChapterPlayable(int chapter) => IsLevelPlayable((chapter - 1) * 10 + 1);
    }
}
