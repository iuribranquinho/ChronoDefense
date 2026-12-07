// DemoBuilder (Bloco 5): a defesa de demonstração das gravações monta campeões e herói de verdade nas fases da Era 1.
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class DemoBuilderTests
    {
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        [TestCase(4)]
        [TestCase(10)]
        [TestCase(15)]
        [TestCase(33)]
        [TestCase(60)]
        public void BuildsChampionsAndHero(int level)
        {
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format("Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset", level));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            try
            {
                sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
                int built = DemoBuilder.Build(sim, data.Layout.Pedestals, 6, 3);
                Assert.GreaterOrEqual(built, 4, "poucos campeões na fase " + level);
                Assert.AreEqual(built, sim.TowerCount);
                if (sim.HeroesAllowed(false)) Assert.GreaterOrEqual(sim.HeroUnit[0], 0, "herói não entrou");
                // a defesa aguenta as 3 primeiras ondas sem vazar (vídeo bonito, não derrota)
                sim.InfiniteLives = false;
                for (int w = 0; w < 3; w++)
                {
                    sim.StartNextWave(false);
                    for (int t = 0; t < 30 * 90 && sim.Phase == SimPhase.WaveActive; t++) sim.Step();
                }
                Assert.AreNotEqual(SimPhase.Lost, sim.Phase);
            }
            finally { sim.Dispose(); }
        }
    }
}
