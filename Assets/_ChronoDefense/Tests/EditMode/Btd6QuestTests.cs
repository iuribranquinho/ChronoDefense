// Quinta rodada do clone do BTD6: missões com história (Quests) e Odisseia (Odyssey).
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class QuestTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";

        [SetUp] public void SetUp() { PlayerProfile.UseForTests(new ProfileData()); GameSession.ClearSpecialModes(); }
        [TearDown] public void TearDown() { PlayerProfile.UseForTests(new ProfileData()); GameSession.ClearSpecialModes(); }

        static CombatSimulation Load(int level, MatchRules rules)
        {
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>("Assets/_ChronoDefense/Data/Campaign.asset");
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, level));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation { Rules = rules };
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            return sim;
        }

        [Test]
        public void Quests_UnlockInOrder_AndPayOnce()
        {
            QuestDef q1 = Quests.All[0], q2 = Quests.All[1];
            Assert.IsTrue(PlayerProfile.IsQuestUnlocked(q1.Id));
            Assert.IsFalse(PlayerProfile.IsQuestUnlocked(q2.Id));
            Assert.IsTrue(PlayerProfile.TryCompleteQuest(q1));
            Assert.AreEqual(q1.RewardGold, PlayerProfile.Data.Gold);
            Assert.IsFalse(PlayerProfile.TryCompleteQuest(q1), "prêmio só uma vez");
            Assert.IsTrue(PlayerProfile.IsQuestUnlocked(q2.Id));
        }

        [Test]
        public void Quest_Rules_ApplyAndGiveNoMedal()
        {
            MatchRules r = Quests.All[0].Rules;   // O Primeiro Fogo: só Xamã, sem herói
            Assert.IsTrue(r.Special && r.NoHero);
            Assert.IsTrue(r.AllowsArchetype(TowerArchetype.Alchemist));
            Assert.IsFalse(r.AllowsArchetype(TowerArchetype.Marksman));
            var level = UnityEngine.ScriptableObject.CreateInstance<LevelDataSO>();
            level.name = "LVL_QUEST_TEST";
            try
            {
                MatchReward reward = PlayerProfile.RecordResult(level, true, 3, r);
                Assert.IsFalse(reward.NewMedal);
                Assert.AreEqual(0, PlayerProfile.MedalCount(level.name));
            }
            finally { UnityEngine.Object.DestroyImmediate(level); }
        }

        [Test]
        public void TwoHunters_LimitsTowers_AndForbidsHero()
        {
            QuestDef q = Quests.Find("q2_cacadores");
            var sim = Load(q.LevelIndex + 1, q.Rules);
            try
            {
                sim.Gold = 10000;
                Assume.That(sim.SpotCount >= 3);
                Assert.GreaterOrEqual(sim.BuildTower(0, 0), 0);
                Assert.GreaterOrEqual(sim.BuildTower(1, 0), 0);
                Assert.IsTrue(sim.TowerLimitReached);
                Assert.Less(sim.BuildTower(2, 0), 0, "terceiro campeão não entra");
                Assert.IsFalse(sim.CanSummonHero(0, 2));
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Mammoth_FixedStartGold()
        {
            QuestDef q = Quests.Find("q5_mamute");
            var sim = Load(q.LevelIndex + 1, q.Rules);
            try { Assert.AreEqual(600, sim.Gold); }
            finally { sim.Dispose(); }
        }

        [Test]
        public void SessionRules_FollowTheActiveQuest()
        {
            GameSession.QuestId = "q1_fogo";
            Assert.IsTrue(GameSession.CurrentRules.NoHero);
            GameSession.ClearSpecialModes();
            Assert.IsFalse(GameSession.CurrentRules.NoHero);
        }
    }

    public class OdysseyTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";

        [SetUp] public void SetUp() { PlayerProfile.UseForTests(new ProfileData()); GameSession.ClearSpecialModes(); }
        [TearDown] public void TearDown() { PlayerProfile.UseForTests(new ProfileData()); GameSession.ClearSpecialModes(); }

        [Test]
        public void Week_GivesThreeIncreasingIslands_AndACrew()
        {
            for (int w = 0; w < 30; w++)
            {
                OdysseyDef d = OdysseyCatalog.For(new DateTime(2026, 1, 5, 12, 0, 0, DateTimeKind.Utc).AddDays(7 * w));
                Assert.Less(d.Island0, d.Island1);
                Assert.Less(d.Island1, d.Island2);
                Assert.That(d.Island2, Is.InRange(0, 9));
                Assert.Greater(d.CrewMarksman + d.CrewLauncher + d.CrewAlchemist + d.CrewGuard, 3);
            }
            OdysseyDef a = OdysseyCatalog.For(new DateTime(2026, 11, 30, 1, 0, 0, DateTimeKind.Utc));
            OdysseyDef b = OdysseyCatalog.For(new DateTime(2026, 12, 6, 23, 0, 0, DateTimeKind.Utc));
            Assert.AreEqual(a.WeekKey, b.WeekKey, "mesma semana (seg–dom)");
            Assert.AreEqual(a.Island1, b.Island1);
        }

        [Test]
        public void Crew_LimitsEachChampion_AndLivesCarryOver()
        {
            OdysseyDef d = OdysseyCatalog.For(new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc));
            MatchRules r = d.RulesFor(7);
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>("Assets/_ChronoDefense/Data/Campaign.asset");
            var data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, d.Island0 + 1));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation { Rules = r };
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            try
            {
                Assert.AreEqual(7, sim.Lives, "vidas vêm da ilha anterior");
                Assert.IsTrue(r.NoContinue && r.Special);
                int marksman = -1;
                for (int i = 0; i < campaign.Towers.Length; i++) if (campaign.Towers[i].Archetype == TowerArchetype.Marksman) marksman = i;
                Assume.That(marksman >= 0);
                sim.Gold = 100000;
                int placed = 0;
                for (int spot = 0; spot < sim.SpotCount; spot++) if (sim.BuildTower(spot, marksman) >= 0) placed++;
                Assert.AreEqual(Math.Min(d.CrewMarksman, sim.SpotCount), placed);
                Assert.AreEqual(0, sim.CrewLeft(TowerArchetype.Marksman));
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Completion_PaysOncePerWeek()
        {
            Assert.IsTrue(PlayerProfile.TryCompleteOdyssey("2026-W49", 300, 8));
            Assert.IsFalse(PlayerProfile.TryCompleteOdyssey("2026-W49", 300, 8));
            Assert.IsTrue(PlayerProfile.OdysseyDone("2026-W49"));
        }

        [Test]
        public void SessionRules_FollowTheOdyssey()
        {
            OdysseyDef d = OdysseyCatalog.For(DateTime.UtcNow);
            GameSession.Odyssey = new OdysseyRun { Def = d, Island = 1, Lives = 12 };
            MatchRules r = GameSession.CurrentRules;
            Assert.IsTrue(r.HasCrew);
            Assert.AreEqual(12, r.StartLivesFixed);
        }
    }
}
