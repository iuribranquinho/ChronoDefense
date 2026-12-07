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

    /// <summary>Loja (07/12): herói com Gemas e passe de 60 dias.</summary>
    public class StoreTests
    {
        [Test]
        public void Hero_BuysWithGems_OnlyPlayableEras()
        {
            PlayerProfile.UseForTests(new ProfileData { Gems = StoreRules.HeroGemPrice });
            HeroInfo era1 = null, later = null;
            foreach (HeroInfo h in HeroRoster.All)
            {
                if (era1 == null && h.Era == 1 && !PlayerProfile.IsHeroUnlocked(h.Id)) era1 = h;
                if (later == null && h.Era > StoreRules.HeroBuyMaxEra) later = h;
            }
            Assume.That(era1 != null);
            if (later != null) Assert.IsFalse(PlayerProfile.CanBuyHero(later), "era ainda sem fases não vende herói");
            Assert.IsTrue(PlayerProfile.TryBuyHero(era1));
            Assert.IsTrue(PlayerProfile.IsHeroUnlocked(era1.Id));
            Assert.AreEqual(0, PlayerProfile.Data.Gems);
            Assert.IsFalse(PlayerProfile.TryBuyHero(era1), "não compra duas vezes");
        }

        [Test]
        public void Pass_Lasts60Days_AndStacks()
        {
            PlayerProfile.UseForTests(new ProfileData());
            var day0 = new System.DateTime(2027, 1, 1, 12, 0, 0, System.DateTimeKind.Utc);
            Assert.IsFalse(PlayerProfile.PassActive(day0));
            PlayerProfile.ActivatePass(day0);
            Assert.IsTrue(PlayerProfile.PassActive(day0.AddDays(59)));
            Assert.IsFalse(PlayerProfile.PassActive(day0.AddDays(60)));
            PlayerProfile.ActivatePass(day0.AddDays(10));
            Assert.IsTrue(PlayerProfile.PassActive(day0.AddDays(119)), "comprar de novo soma 60 dias");
            Assert.Greater(StoreRules.PassRewardBonus(Difficulty.Impossible), StoreRules.PassRewardBonus(Difficulty.Easy));
        }
    }

    /// <summary>07/12: marcos de nível de todos os heróis.</summary>
    public class HeroMilestoneTests
    {
        [Test]
        public void EveryHero_HasFiveMilestones_WithOneEraAura()
        {
            for (int id = 1; id <= 22; id++)
            {
                HeroMilestone[] ms = HeroMilestones.For(id);
                Assert.AreEqual(5, ms.Length, "herói " + id);
                int auras = 0, last = 0;
                foreach (HeroMilestone m in ms)
                {
                    Assert.Greater(m.Level, last, "herói " + id + ": níveis em ordem");
                    Assert.LessOrEqual(m.Level, HeroLeveling.MaxLevel);
                    Assert.IsNotEmpty(HeroMilestones.Text(m), "herói " + id + ": texto");
                    last = m.Level;
                    if (m.IsAura && m.Level == 15) auras++;
                }
                Assert.GreaterOrEqual(auras, 1, "herói " + id + ": aura no nível 15");
            }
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

        /// <summary>Tambores da Tribo (06/12): Krog nível 15 acelera 30% os campeões, mas só numa fase da era dele.</summary>
        [TestCase(1, true)]
        [TestCase(2, false)]
        public void Krog15_HastesChampions_OnlyInHisEra(int heroEra, bool expectHaste)
        {
            CampaignSO campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, 1));
            Assume.That(campaign != null && data != null && campaign.Heroes[0].Id == HeroLeveling.KrogId);
            HeroDataSO krog = Object.Instantiate(campaign.Heroes[0]);
            krog.Era = heroEra;   // era 2 simula um herói de outra era numa fase da Era 1
            var sim = new CombatSimulation();
            try
            {
                sim.Load(data, campaign.Towers, new[] { krog });
                sim.InfiniteLives = true;
                sim.Gold = 100000;
                int tower = sim.BuildTower(0, 0);
                Assume.That(tower >= 0 && sim.SummonHero(0, 1) >= 0);
                float before = sim.Units[tower].Interval;
                sim.GainHeroXp(0, HeroLeveling.CumulativeXp(HeroLeveling.KrogHasteLevel));
                Assume.That(sim.HeroLevel[0] >= HeroLeveling.KrogHasteLevel);
                sim.Step();
                Assert.AreEqual(expectHaste, sim.EraHaste);
                float expected = expectHaste ? before / HeroLeveling.KrogHaste : before;
                Assert.AreEqual(expected, sim.Units[tower].Interval, 1e-4f);
                Assert.Greater(sim.Units[sim.HeroUnit[0]].Payload.DotDps, 0f, "nível 3+: a lança queima");
            }
            finally { sim.Dispose(); Object.DestroyImmediate(krog); }
        }

        /// <summary>Comprar nível (07/12): ouro da fase vai até o 20; moeda da conta para no 10.</summary>
        [Test]
        public void HeroLevel_BuyWithGold_AndMetaCapAt10()
        {
            var sim = Load(1, out _);
            try
            {
                sim.Gold = 1000000;
                Assert.IsFalse(sim.CanBuyHeroLevel(0), "herói fora do campo não treina");
                Assume.That(sim.SummonHero(0, 0) >= 0);
                int gold = sim.Gold, cost = sim.HeroLevelGoldCost(0);
                Assert.Greater(cost, 0);
                Assert.IsTrue(sim.BuyHeroLevel(0));
                Assert.AreEqual(2, sim.HeroLevel[0]);
                Assert.AreEqual(gold - cost, sim.Gold);
                while (sim.GrantHeroLevel(0)) { }
                Assert.AreEqual(HeroLeveling.MetaLevelCap, sim.HeroLevel[0], "Ouro do Tempo/Gemas param no 10");
                while (sim.BuyHeroLevel(0)) { }
                Assert.AreEqual(HeroLeveling.MaxLevel, sim.HeroLevel[0], "ouro da fase vai até o 20");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void HeroLevel_PricesAreProportional()
        {
            Assert.AreEqual(3, HeroLeveling.TimeGoldCost(30), "nível 2 é barato");
            Assert.AreEqual(27, HeroLeveling.TimeGoldCost(270));
            Assert.AreEqual(1, HeroLeveling.GemCost(30));
            Assert.AreEqual(6, HeroLeveling.GemCost(270));
            int gems = 0;
            for (int l = 1; l < HeroLeveling.MetaLevelCap; l++) gems += HeroLeveling.GemCost(HeroLeveling.CumulativeXp(l + 1) - HeroLeveling.CumulativeXp(l));
            Assert.AreEqual(31, gems, "do 1 ao 10 ≈ R$ 3 (um décimo de herói)");
            Assert.AreEqual(30, HeroLeveling.XpToNextLevel(0));
            Assert.AreEqual(0, HeroLeveling.XpToNextLevel(int.MaxValue / 2));
        }

        /// <summary>07/12: abate com participação do herói dá XP na hora, no meio da onda.</summary>
        [Test]
        public void HeroKill_GivesXpDuringWave()
        {
            var sim = Load(1, out _);
            try
            {
                sim.InfiniteLives = true;
                Assume.That(sim.SummonHero(0, 0) >= 0);
                sim.StartNextWave(false);
                int idx = sim.Spawn(0, sim.LairPos);
                Assume.That(idx >= 0);
                int before = sim.HeroXp[0];
                for (int k = 0; k < 200 && sim.HeroXp[0] == before; k++)
                {
                    int i = sim.Spawn(0, sim.LairPos);
                    if (i < 0) break;
                    CreepState c = sim.Creeps.Items[i];
                    c.HeroHits = 1;
                    c.Hp = 0f;
                    c.Flags = CreepFlags.Dead;
                    sim.Creeps.Items[i] = c;
                    sim.Step();
                }
                Assert.Greater(sim.HeroXp[0], before, "o herói ganha XP pelo abate");
                Assert.AreEqual(SimPhase.WaveActive, sim.Phase, "ainda no meio da onda");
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
                int goldAtWave2 = sim.Gold;           // foto do começo da onda 2: antes do bônus de adiantar (QA 03/12)
                sim.StartNextWave(true);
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
