// Era 3 — Idade Média (fases 201–300), heróis 8–11 e as mecânicas novas de chefe (salto e desembarque, 30/11).
// Depende de Tools ▸ Chrono ▸ Gerar dados do MVP (que agora gera as Eras 1 a 3).
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class Era3MiddleAgesTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E3/Levels/LVL_{0:000}.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static LevelDataSO Level(int l) => AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, l));
        static CampaignSO Campaign => AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);

        static CombatSimulation Load(int l, int heroId)
        {
            CampaignSO campaign = Campaign;
            LevelDataSO data = Level(l);
            Assume.That(campaign != null && data != null && campaign.Heroes[heroId - 1] != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[heroId - 1] });
            sim.Gold = 5000;
            Assume.That(sim.SummonHero(0, 0) >= 0, "herói em campo");
            return sim;
        }

        static int TypeOf(CombatSimulation sim, int enemyId)
        {
            for (int i = 0; i < sim.EnemyTypes.Length; i++)
                if (sim.EnemyTypes[i] != null && sim.EnemyTypes[i].Id == enemyId) return i;
            return -1;
        }

        static int BossType(CombatSimulation sim)
        {
            for (int i = 0; i < sim.EnemyTypes.Length; i++) if (sim.EnemyTypes[i] is BossDataSO) return i;
            return -1;
        }

        [Test]
        public void AllHundredLevels_Exist_AndAreLinkedAsEraThree()
        {
            Assume.That(Level(300) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            CampaignSO c = Campaign;
            Assert.IsNotNull(c.Eras[2], "Campaign.Eras[2] (Idade Média)");
            for (int l = 201; l <= 300; l++)
            {
                LevelDataSO lv = Level(l);
                Assert.IsNotNull(lv, "fase " + l);
                Assert.AreEqual(l, lv.GlobalIndex);
                Assert.AreSame(lv, c.Eras[2].Levels[l - 201]);
                Assert.AreEqual(l % 10 == 0, lv.Boss != null, "chefe só na fase 10 de cada capítulo (fase " + l + ")");
                foreach (WaveDataSO w in lv.Waves)
                {
                    int units = 0;
                    foreach (SpawnGroup g in w.Groups) units += g.Count * EnemyCatalog.UnitsPerSpawn(g.Enemy);
                    Assert.LessOrEqual(units, CombatSimulation.HardCreepCap, "onda grande demais na fase " + l);
                }
            }
        }

        [Test]
        public void HeroesEightToEleven_AreRescuedOnTheEvenBosses()
        {
            Assume.That(Level(300) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            int[] rescue = { 220, 240, 260, 280 };
            for (int k = 0; k < rescue.Length; k++)
            {
                HeroDataSO h = Campaign.Heroes[7 + k];
                Assert.IsNotNull(h, "herói " + (8 + k));
                Assert.AreEqual(8 + k, h.Id);
                Assert.AreSame(h, Level(rescue[k]).UnlocksHero, "fase " + rescue[k]);
                Assert.AreEqual(8 + k, ChronoDefense.Core.HeroRoster.RescuedAt(rescue[k]));
            }
            Assert.IsTrue((Campaign.Heroes[7].Sensitivity & SensitivityFlags.Aniconic) != 0, "Al-Mu'allim: anicônico (Bíblia §8.1)");
        }

        [Test]
        public void TemujinHorde_BleedsOnlyTheSixLeadingEnemies()
        {
            var sim = Load(270, 10);
            try
            {
                int archer = TypeOf(sim, 306);
                Assume.That(archer >= 0, "a fase 270 tem arqueiros montados");
                var ids = new int[9];
                for (int i = 0; i < ids.Length; i++) ids[i] = sim.Spawn(archer, sim.LairPos + new float2(0.3f * i, 0f));
                for (int t = 0; t < 20; t++) sim.Step();
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                int bleeding = 0;
                foreach (int i in ids) if (i >= 0 && sim.Creeps.Items[i].DotTimer > 0f) bleeding++;
                Assert.AreEqual(6, bleeding, "1 alvo + 5 saltos");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void JehanneBanner_HastesNearbyChampions()
        {
            var sim = Load(290, 11);
            try
            {
                int tower = -1;
                for (int k = 1; k < sim.SpotCount && tower < 0; k++)
                    if (sim.PedestalUnit[k] < 0) tower = sim.BuildTower(k, 0);
                Assume.That(tower >= 0, "campeão construído");
                Assert.IsTrue(sim.CastHeroSkill(0, sim.Units[tower].Pos));
                Assert.Greater(sim.Units[tower].AttackSpeedTimer, 7f);
                Assert.GreaterOrEqual(sim.Units[tower].AttackSpeedBonus, 1f, "+100% de velocidade de ataque");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void ShinobiClan_DashesForward()
        {
            var sim = Load(250, 9);
            try
            {
                int b = sim.Spawn(BossType(sim), sim.LairPos);
                for (int t = 0; t < 30; t++) sim.Step();
                float p0 = sim.Creeps.Items[b].Progress;
                for (int t = 0; t < 30 * 9; t++) sim.Step();
                float walked = p0 - sim.Creeps.Items[b].Progress;
                Assert.Greater(walked, sim.Creeps.Items[b].Speed * 9f + 2f, "salto de 3 m a cada 8 s");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Drakkar_LandsTroopsWhereItIs()
        {
            var sim = Load(210, 9);
            try
            {
                int b = sim.Spawn(BossType(sim), sim.LairPos);
                for (int t = 0; t < 30 * 8; t++) sim.Step();
                CreepState c = sim.Creeps.Items[b];
                c.Hp = c.MaxHp * 0.7f;
                sim.Creeps.Items[b] = c;
                sim.Step();
                float2 at = sim.Creeps.Items[b].Pos;
                int near = 0;
                for (int i = 0; i < sim.Creeps.Capacity; i++)
                    if (i != b && sim.Creeps.Active[i] != 0 && math.distance(sim.Creeps.Items[i].Pos, at) < 3f) near++;
                Assert.GreaterOrEqual(near, 5, "saqueadores desembarcam no meio da rota");
            }
            finally { sim.Dispose(); }
        }
    }
}
