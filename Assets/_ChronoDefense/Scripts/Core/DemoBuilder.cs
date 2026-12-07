// Monta uma defesa de demonstração numa fase (Bloco 5, 03/12): usado pelo MarketingDirector para gravar vídeos e
// tirar as capturas da loja sem jogador. Usa o caminho normal do jogo (AcquireSpot → BuildTower → Upgrade →
// SummonHero), então a apresentação recebe os mesmos eventos de uma partida de verdade (modelos 3D, sons).
// Não roda em partidas normais; testado fora do Unity (Tools/balance_bot/editmode_tests.sh, DemoBuilderTests).
using ChronoDefense.Data;
using ChronoDefense.Systems;
using UnityEngine;

namespace ChronoDefense.Core
{
    public static class DemoBuilder
    {
        /// <summary>
        /// Constrói até <paramref name="towers"/> campeões nos pontos sugeridos do mapa (alternando os tipos
        /// permitidos), melhora cada um até <paramref name="tier"/> no 1º caminho e 2 no 2º (respeitando a trava da
        /// fase) e coloca o herói, se houver. Dá ouro de sobra antes. Devolve quantos campeões construiu.
        /// </summary>
        public static int Build(CombatSimulation sim, Vector3[] suggestedSpots, int towers, int tier, bool hero = true)
        {
            if (sim == null || suggestedSpots == null || sim.TowerDefs == null || sim.TowerDefs.Length == 0) return 0;
            sim.Gold = 1000000;
            int built = 0, def = 0, s = 0;
            for (; s < suggestedSpots.Length && built < towers; s++)
            {
                int defIndex = NextAllowed(sim, ref def);
                if (defIndex < 0) break;
                int spot = sim.AcquireSpot(suggestedSpots[s]);
                if (spot < 0) continue;
                int slot = sim.BuildTower(spot, defIndex);
                if (slot < 0) continue;
                built++;
                for (int k = 0; k < tier; k++) if (!sim.Upgrade(slot, 0)) break;
                for (int k = 0; k < 2; k++) if (!sim.Upgrade(slot, 1)) break;
            }
            if (hero && sim.HeroUnit != null && sim.HeroUnit.Length > 0 && sim.HeroUnit[0] < 0)
            {
                for (; s < suggestedSpots.Length; s++)
                {
                    int spot = sim.AcquireSpot(suggestedSpots[s]);
                    if (spot >= 0 && sim.SummonHero(0, spot) >= 0) break;
                }
            }
            return built;
        }

        /// <summary>Próximo tipo de campeão permitido pelas regras da fase (gira entre os tipos).</summary>
        static int NextAllowed(CombatSimulation sim, ref int cursor)
        {
            int n = sim.TowerDefs.Length;
            for (int tries = 0; tries < n; tries++)
            {
                int d = cursor % n;
                cursor++;
                if (sim.TowerDefs[d] != null && sim.IsArchetypeAllowed(sim.TowerDefs[d]) && sim.CanAddTower(d)) return d;
            }
            return -1;
        }
    }
}
