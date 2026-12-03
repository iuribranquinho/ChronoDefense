// Dificuldades, modos, medalhas, Modo Livre e Continuar (estilo BTD6, replica/recon.md).
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Tests
{
    public class MatchRulesTests
    {
        [Test]
        public void MediumStandard_IsTheGddUnchanged()
        {
            MatchRules r = MatchRules.Default;
            Assert.AreEqual(Difficulty.Medium, r.Difficulty);
            Assert.AreEqual(GameMode.Standard, r.Mode);
            Assert.AreEqual(20, r.Lives(20));
            Assert.AreEqual(100, r.Cost(100));
            Assert.AreEqual(300, r.StartGold(300));
            Assert.AreEqual(7, r.KillGold(7));
            Assert.AreEqual(BalanceFormulas.AlphaNormal, r.Alpha);
            Assert.AreEqual(1f, r.RewardFactor);
            for (int a = 0; a < 4; a++) Assert.IsTrue(r.AllowsArchetype((TowerArchetype)a));
        }

        [Test]
        public void Difficulties_FollowBtd6Shape()
        {
            Assert.AreEqual(85, MatchRules.For(Difficulty.Easy, GameMode.Standard).Cost(100));
            Assert.AreEqual(108, MatchRules.For(Difficulty.Hard, GameMode.Standard).Cost(100));
            Assert.AreEqual(120, MatchRules.For(Difficulty.Impossible, GameMode.Standard).Cost(100));
            Assert.AreEqual(30, MatchRules.For(Difficulty.Easy, GameMode.Standard).Lives(20));
            Assert.AreEqual(10, MatchRules.For(Difficulty.Hard, GameMode.Standard).Lives(20));
            Assert.AreEqual(1, MatchRules.For(Difficulty.Impossible, GameMode.Standard).Lives(20));
            Assert.Less(MatchRules.For(Difficulty.Easy, GameMode.Standard).RewardFactor, 1f);
            Assert.Greater(MatchRules.For(Difficulty.Impossible, GameMode.Standard).RewardFactor,
                           MatchRules.For(Difficulty.Hard, GameMode.Standard).RewardFactor);
        }

        [Test]
        public void Modes_ApplyTheirRules()
        {
            MatchRules prim = MatchRules.For(Difficulty.Easy, GameMode.PrimitiveOnly);
            Assert.IsTrue(prim.AllowsArchetype(TowerArchetype.Marksman));
            Assert.IsFalse(prim.AllowsArchetype(TowerArchetype.Alchemist));
            MatchRules defl = MatchRules.For(Difficulty.Easy, GameMode.Deflation);
            Assert.AreEqual(0, defl.KillGold(10));
            Assert.AreEqual(0, defl.WaveGold(100));
            Assert.Greater(defl.StartGold(300), 300);
            Assert.AreEqual(0f, MatchRules.For(Difficulty.Medium, GameMode.Avalanche).IntermissionFactor);
            Assert.AreEqual(2f, MatchRules.For(Difficulty.Hard, GameMode.DoubleHp).HpFactor);
            MatchRules pure = MatchRules.For(Difficulty.Impossible, GameMode.PureChallenge);
            Assert.IsTrue(pure.NoSell && pure.NoContinue && pure.NoWaveGold);
        }

        [Test]
        public void ModeOfAnotherDifficulty_FallsBackToStandard()
        {
            Assert.AreEqual(GameMode.Standard, MatchRules.For(Difficulty.Easy, GameMode.PureChallenge).Mode);
            foreach (Difficulty d in System.Enum.GetValues(typeof(Difficulty)))
                Assert.AreEqual(GameMode.Standard, MatchRules.ModesFor(d)[0]);
        }
    }

    public class MedalTests
    {
        LevelDataSO _l1;

        [SetUp]
        public void SetUp()
        {
            PlayerProfile.UseForTests(new ProfileData());
            _l1 = ScriptableObject.CreateInstance<LevelDataSO>();
            _l1.name = "LVL_TEST_MEDAL";
            _l1.GlobalIndex = 1;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_l1);
            PlayerProfile.UseForTests(new ProfileData());
        }

        [Test]
        public void Unlocks_FollowBtd6()
        {
            string id = _l1.name;
            Assert.IsTrue(PlayerProfile.IsModeUnlocked(id, Difficulty.Easy, GameMode.Standard));
            Assert.IsTrue(PlayerProfile.IsModeUnlocked(id, Difficulty.Hard, GameMode.Standard));
            Assert.IsFalse(PlayerProfile.IsModeUnlocked(id, Difficulty.Easy, GameMode.Deflation));
            Assert.IsFalse(PlayerProfile.IsModeUnlocked(id, Difficulty.Impossible, GameMode.Standard));

            PlayerProfile.RecordResult(_l1, true, 3, MatchRules.For(Difficulty.Hard, GameMode.Standard));
            Assert.IsTrue(PlayerProfile.IsModeUnlocked(id, Difficulty.Hard, GameMode.DoubleHp));
            Assert.IsTrue(PlayerProfile.IsModeUnlocked(id, Difficulty.Impossible, GameMode.Standard));
            Assert.IsFalse(PlayerProfile.IsModeUnlocked(id, Difficulty.Impossible, GameMode.PureChallenge));
        }

        [Test]
        public void EachCombination_PaysFullOnce_AndHarderPaysMore()
        {
            MatchReward medium = PlayerProfile.RecordResult(_l1, true, 3, MatchRules.Default);
            Assert.IsTrue(medium.NewMedal);
            MatchReward again = PlayerProfile.RecordResult(_l1, true, 3, MatchRules.Default);
            Assert.IsFalse(again.NewMedal);
            Assert.Less(again.Gold, medium.Gold);
            MatchReward hard = PlayerProfile.RecordResult(_l1, true, 3, MatchRules.For(Difficulty.Hard, GameMode.Standard));
            Assert.IsTrue(hard.NewMedal);
            Assert.Greater(hard.Gold, medium.Gold);
            Assert.AreEqual(2, PlayerProfile.MedalCount(_l1.name));
        }

        [Test]
        public void Continue_CostsMoreEachTime_AndNeedsGold()
        {
            Assert.Less(ProgressionRules.ContinueCost(0), ProgressionRules.ContinueCost(1));
            PlayerProfile.Data.Gold = ProgressionRules.ContinueCost(0);
            Assert.IsTrue(PlayerProfile.TryPayContinue(0));
            Assert.AreEqual(0, PlayerProfile.Data.Gold);
            Assert.IsFalse(PlayerProfile.TryPayContinue(1));
        }
    }

    public class MatchRulesSimulationTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static CombatSimulation Load(int level, MatchRules rules, out CampaignSO campaign)
        {
            campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, level));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation { Rules = rules };
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            return sim;
        }

        [Test]
        public void Hard_ChangesLivesAndPrices()
        {
            var sim = Load(1, MatchRules.For(Difficulty.Hard, GameMode.Standard), out var campaign);
            try
            {
                Assert.AreEqual(10, sim.Lives);
                Assert.AreEqual(Mathf.RoundToInt(campaign.Towers[0].BaseCost * 1.08f), sim.TowerCost(0));
                Assert.AreEqual(BalanceFormulas.AlphaHard, sim.Alpha);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Deflation_PaysNothingForKills()
        {
            var sim = Load(1, MatchRules.For(Difficulty.Easy, GameMode.Deflation), out _);
            try
            {
                sim.Gold = 100000;
                for (int p = 0; p < sim.SpotCount; p++) sim.BuildTower(p, 0);
                int before = sim.Gold;
                sim.StartNextWave(false);
                for (int i = 0; i < 30 * 90 && sim.Phase == SimPhase.WaveActive; i++) sim.Step();
                Assert.AreEqual(before, sim.Gold, "Deflação: sem ouro por abate nem por onda");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void FreePlay_GoesPastTheLastWave()
        {
            var sim = Load(1, MatchRules.Default, out _);
            try
            {
                sim.InfiniteLives = true;
                for (int w = 0; w < sim.WaveCount; w++)
                {
                    Assert.IsTrue(sim.StartNextWave(true));
                    for (int i = 0; i < 30 * 300 && sim.Phase == SimPhase.WaveActive; i++) sim.Step();
                }
                Assert.AreEqual(SimPhase.Won, sim.Phase);
                Assert.IsFalse(sim.StartNextWave(true), "sem Modo Livre, acabou");
                Assert.IsTrue(sim.EnterFreePlay());
                Assert.IsTrue(sim.StartNextWave(true));
                Assert.AreEqual(sim.WaveCount + 1, sim.WaveNumber);
                Assert.AreEqual(SimPhase.WaveActive, sim.Phase);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Continue_RestoresLives()
        {
            var sim = Load(1, MatchRules.For(Difficulty.Impossible, GameMode.Standard), out _);
            try
            {
                sim.StartNextWave(false);
                for (int i = 0; i < 30 * 90 && sim.Phase != SimPhase.Lost; i++) sim.Step();
                Assert.AreEqual(SimPhase.Lost, sim.Phase, "1 vida e nenhuma torre: perde");
                Assert.IsTrue(sim.CanContinue);
                Assert.IsTrue(sim.Continue());
                Assert.AreEqual(sim.StartLives, sim.Lives);
                Assert.AreEqual(1, sim.Continues);
                Assert.IsTrue(sim.IsPlaying);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void PureChallenge_ForbidsSellingAndContinuing()
        {
            var sim = Load(1, MatchRules.For(Difficulty.Impossible, GameMode.PureChallenge), out _);
            try
            {
                Assert.IsFalse(sim.SellAllowed);
                sim.Gold = 10000;
                int slot = sim.BuildTower(0, 0);
                Assume.That(slot >= 0);
                int gold = sim.Gold;
                sim.Sell(slot);
                Assert.AreEqual(gold, sim.Gold, "não vende");
                sim.StartNextWave(false);
                for (int i = 0; i < 30 * 90 && sim.Phase != SimPhase.Lost; i++) sim.Step();
                if (sim.Phase == SimPhase.Lost) Assert.IsFalse(sim.CanContinue);
            }
            finally { sim.Dispose(); }
        }
    }
}
