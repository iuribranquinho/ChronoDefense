// Terceira rodada do clone do BTD6: Saber Ancestral (melhorias permanentes) e Desafio do Dia.
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class KnowledgeTests
    {
        [SetUp] public void SetUp() => PlayerProfile.UseForTests(new ProfileData());
        [TearDown] public void TearDown() => PlayerProfile.UseForTests(new ProfileData());

        [Test]
        public void Points_ComeFromAccountLevel_AndRespectPrerequisites()
        {
            KnowledgeNode first = KnowledgeTree.Find("caca_lancas"), second = KnowledgeTree.Find("caca_olho");
            Assert.AreEqual(0, PlayerProfile.KnowledgePoints());
            PlayerProfile.Data.Level = 4;
            Assert.AreEqual(3, PlayerProfile.KnowledgePoints());
            Assert.IsFalse(PlayerProfile.CanBuyKnowledge(second), "precisa do anterior");
            Assert.IsTrue(PlayerProfile.TryBuyKnowledge(first));
            Assert.IsTrue(PlayerProfile.TryBuyKnowledge(second));
            Assert.AreEqual(1, PlayerProfile.KnowledgePoints());
            PlayerProfile.ResetKnowledge();
            Assert.AreEqual(3, PlayerProfile.KnowledgePoints());
        }

        [Test]
        public void Tree_IsConsistent()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (KnowledgeNode n in KnowledgeTree.All)
            {
                Assert.IsTrue(ids.Add(n.Id), "id repetido: " + n.Id);
                if (!string.IsNullOrEmpty(n.Requires)) Assert.IsNotNull(KnowledgeTree.Find(n.Requires), n.Id);
                Assert.Greater(n.Cost, 0);
            }
        }

        [Test]
        public void Bonuses_ReachTheSimulation()
        {
            const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_001.asset";
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>("Assets/_ChronoDefense/Data/Campaign.asset");
            var level = AssetDatabase.LoadAssetAtPath<LevelDataSO>(LevelPath);
            Assume.That(campaign != null && level != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            KnowledgeBonuses b = KnowledgeBonuses.None;
            b.StartGold = 60;
            b.ExtraLives = 3;
            b.PriceFactor = 0.9f;
            var sim = new CombatSimulation { Knowledge = b };
            var plain = new CombatSimulation();
            try
            {
                sim.Load(level, campaign.Towers, new[] { campaign.Heroes[0] });
                plain.Load(level, campaign.Towers, new[] { campaign.Heroes[0] });
                Assert.AreEqual(plain.Gold + 60, sim.Gold);
                Assert.AreEqual(plain.Lives + 3, sim.Lives);
                Assert.Less(sim.TowerCost(0), plain.TowerCost(0));
            }
            finally { sim.Dispose(); plain.Dispose(); }
        }
    }

    public class DailyChallengeTests
    {
        [SetUp] public void SetUp() => PlayerProfile.UseForTests(new ProfileData());
        [TearDown] public void TearDown() => PlayerProfile.UseForTests(new ProfileData());

        [Test]
        public void SameDay_SameChallenge_ValidMode()
        {
            DailyInfo a = DailyChallenge.For(new DateTime(2026, 11, 29, 1, 0, 0, DateTimeKind.Utc));
            DailyInfo b = DailyChallenge.For(new DateTime(2026, 11, 29, 23, 0, 0, DateTimeKind.Utc));
            Assert.AreEqual(a.DayKey, b.DayKey);
            Assert.AreEqual(a.LevelIndex, b.LevelIndex);
            Assert.AreEqual(a.Mode, b.Mode);
            Assert.IsTrue(MatchRules.IsModeOf(a.Difficulty, a.Mode));
            Assert.That(a.LevelIndex, Is.InRange(0, DailyChallenge.LevelsInPool - 1));
        }

        [Test]
        public void Bonus_PaysOncePerDay()
        {
            Assert.IsTrue(PlayerProfile.TryClaimDaily("20261129", 100, 3));
            Assert.IsFalse(PlayerProfile.TryClaimDaily("20261129", 100, 3));
            Assert.AreEqual(100, PlayerProfile.Data.Gold);
            Assert.IsTrue(PlayerProfile.TryClaimDaily("20261130", 100, 3));
        }
    }
}
