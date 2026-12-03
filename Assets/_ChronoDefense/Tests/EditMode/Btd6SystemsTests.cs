// Segunda rodada do clone do BTD6: herói que sobe de nível, inimigos com camadas e partida salva.
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Tests
{
    public class HeroLevelingTests
    {
        [Test]
        public void XpCurve_ReachesAbout7AfterTenWaves_And20IsTheCap()
        {
            int xp = 0;
            for (int w = 1; w <= 10; w++) xp += HeroLeveling.WaveXp(w);
            Assert.AreEqual(7, HeroLeveling.LevelForXp(xp));
            Assert.AreEqual(1, HeroLeveling.LevelForXp(0));
            Assert.AreEqual(HeroLeveling.MaxLevel, HeroLeveling.LevelForXp(int.MaxValue / 2));
        }

        [Test]
        public void Factors_GrowWithLevel()
        {
            Assert.AreEqual(1f, HeroLeveling.DamageFactor(1));
            Assert.Greater(HeroLeveling.DamageFactor(10), HeroLeveling.DamageFactor(5));
            Assert.Less(HeroLeveling.IntervalFactor(20), 1f);
            Assert.AreEqual(HeroLeveling.DamageFactor(20), HeroLeveling.DamageFactor(99), "teto no nível 20");
        }
    }

    public class EnemyLayerTests
    {
        EnemyDataSO _wolf, _alpha, _a, _b;

        [SetUp]
        public void SetUp()
        {
            _wolf = ScriptableObject.CreateInstance<EnemyDataSO>();
            _alpha = ScriptableObject.CreateInstance<EnemyDataSO>();
            _alpha.Child = _wolf;
            _alpha.ChildCount = 3;
            _a = ScriptableObject.CreateInstance<EnemyDataSO>();
            _b = ScriptableObject.CreateInstance<EnemyDataSO>();
            _a.Child = _b; _a.ChildCount = 1;
            _b.Child = _a; _b.ChildCount = 1;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_wolf);
            Object.DestroyImmediate(_alpha);
            Object.DestroyImmediate(_a);
            Object.DestroyImmediate(_b);
        }

        [Test]
        public void Layers_CountUnitsAndLives()
        {
            Assert.AreEqual(4, EnemyCatalog.UnitsPerSpawn(_alpha));
            Assert.AreEqual(4, EnemyCatalog.LeakWeightTotal(_alpha), "vazar o alfa custa ele + 3 lobos");
            Assert.IsFalse(EnemyCatalog.HasLayerCycle(_alpha));
            Assert.IsTrue(EnemyCatalog.HasLayerCycle(_a), "A → B → A é dado errado");
        }

        [Test]
        public void Catalog_IncludesChildren()
        {
            var wave = ScriptableObject.CreateInstance<WaveDataSO>();
            wave.Groups = new[] { new SpawnGroup { Enemy = _alpha, Count = 2 } };
            var level = ScriptableObject.CreateInstance<LevelDataSO>();
            level.Waves = new[] { wave };
            try
            {
                EnemyDataSO[] cat = EnemyCatalog.Collect(level);
                Assert.AreEqual(2, cat.Length);
                Assert.AreSame(_alpha, cat[0]);
                Assert.AreSame(_wolf, cat[1]);
            }
            finally
            {
                Object.DestroyImmediate(level);
                Object.DestroyImmediate(wave);
            }
        }
    }

    public class Btd6SimulationTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static CombatSimulation Load(int level, out CampaignSO campaign)
        {
            campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, level));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            return sim;
        }

        static void ClearWave(CombatSimulation sim)
        {
            for (int i = 0; i < 30 * 300 && sim.Phase == SimPhase.WaveActive; i++) sim.Step();
        }

        [Test]
        public void Hero_LevelsUpAtWaveEnd_AndHitsHarder()
        {
            var sim = Load(1, out _);
            try
            {
                sim.InfiniteLives = true;
                Assume.That(sim.SummonHero(0, 0) >= 0);
                int unit = sim.HeroUnit[0];
                float dmg1 = sim.Units[unit].Payload.Damage;
                Assert.AreEqual(1, sim.HeroLevel[0]);
                for (int w = 0; w < 3; w++) { sim.StartNextWave(true); ClearWave(sim); }
                Assert.Greater(sim.HeroLevel[0], 1, "3 ondas em campo dão nível");
                Assert.Greater(sim.Units[unit].Payload.Damage, dmg1);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void HeroOffField_GetsNoXp()
        {
            var sim = Load(1, out _);
            try
            {
                sim.InfiniteLives = true;
                sim.StartNextWave(true);
                ClearWave(sim);
                Assert.AreEqual(0, sim.HeroXp[0]);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Save_RoundTrips_TowersGoldAndWave()
        {
            var sim = Load(1, out _);
            var save = new SavedMatch();
            try
            {
                sim.InfiniteLives = true;
                sim.Gold = 5000;
                int slot = sim.BuildTower(0, 0);
                Assume.That(slot >= 0);
                Assume.That(sim.Upgrade(slot, 0));
                sim.StartNextWave(true);
                ClearWave(sim);
                sim.StartNextWave(true);              // grava a foto do começo da onda 2
                int goldAtWave2 = sim.Gold;
                for (int i = 0; i < 30; i++) sim.Step();
                Assert.IsTrue(sim.CaptureSave(save));
                Assert.AreEqual(1, save.Wave, "durante a onda, salva o começo dela");
                Assert.AreEqual(goldAtWave2, save.Gold);
                Assert.AreEqual(1, save.Units.Count);
                Assert.AreEqual(1, save.Units[0].A);
            }
            finally { sim.Dispose(); }

            var again = Load(1, out _);
            try
            {
                Assert.IsTrue(again.RestoreSave(save));
                Assert.AreEqual(1, again.WaveNumber);
                Assert.AreEqual(save.Gold, again.Gold);
                int towers = 0;
                for (int i = 0; i < CombatSimulation.MaxUnits; i++)
                    if (again.Units[i].Active != 0 && again.Units[i].Kind == UnitKind.Tower) { towers++; Assert.AreEqual(1, again.Upgrades[i].A); }
                Assert.AreEqual(1, towers);
                Assert.IsTrue(again.StartNextWave(false));
                Assert.AreEqual(2, again.WaveNumber);
            }
            finally { again.Dispose(); }
        }

        [Test]
        public void LayeredEnemy_SplitsOnDeath()
        {
            // Fase 2+ tem Lobos Alfa nas últimas ondas (Gerar dados do MVP de novo depois de 29/11)
            var sim = Load(2, out _);
            try
            {
                int alpha = -1;
                for (int i = 0; i < sim.EnemyTypes.Length; i++) if (sim.EnemyTypes[i].ChildCount > 0) alpha = i;
                Assume.That(alpha >= 0, "rode Tools ▸ Chrono ▸ Gerar dados do MVP para criar o Lobo Alfa");
                sim.StartNextWave(false);
                int idx = sim.Spawn(alpha, sim.LairPos + new float2(0f, 0f));
                Assume.That(idx >= 0);
                int before = sim.Creeps.ActiveCount;
                CreepState c = sim.Creeps.Items[idx];
                c.Hp = 0f;
                c.Flags = CreepFlags.Dead;
                sim.Creeps.Items[idx] = c;
                sim.Step();
                Assert.GreaterOrEqual(sim.Creeps.ActiveCount, before - 1 + sim.EnemyTypes[alpha].ChildCount - 1,
                    "o alfa some e os lobos aparecem");
            }
            finally { sim.Dispose(); }
        }
    }
}
