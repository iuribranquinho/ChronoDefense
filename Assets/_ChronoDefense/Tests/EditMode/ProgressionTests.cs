// Progresso da conta: XP/nível, prêmios de vitória, baú diário, resgate de herói e conquistas.
// O perfil roda só em memória (PlayerProfile.UseForTests): os testes não mexem no PlayerPrefs.
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using NUnit.Framework;
using UnityEngine;

namespace ChronoDefense.Tests
{
    public class ProgressionTests
    {
        LevelDataSO _l1, _l10;

        [SetUp]
        public void SetUp()
        {
            PlayerProfile.UseForTests(new ProfileData());
            _l1 = ScriptableObject.CreateInstance<LevelDataSO>();
            _l1.name = "LVL_TEST_01";
            _l1.GlobalIndex = 1;
            _l10 = ScriptableObject.CreateInstance<LevelDataSO>();
            _l10.name = "LVL_TEST_10";
            _l10.GlobalIndex = 10;
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_l1);
            UnityEngine.Object.DestroyImmediate(_l10);
            PlayerProfile.UseForTests(new ProfileData());
        }

        [Test]
        public void XpCurve_GrowsBy40PerLevel()
        {
            Assert.AreEqual(100, ProgressionRules.XpToNext(1));
            Assert.AreEqual(140, ProgressionRules.XpToNext(2));
            Assert.AreEqual(460, ProgressionRules.XpToNext(10));
        }

        [Test]
        public void AddXp_LevelsUpSeveralTimes_AndPaysGold()
        {
            int levels = PlayerProfile.AddXp(100 + 140 + 10, out int gold);
            Assert.AreEqual(2, levels);
            Assert.AreEqual(3, PlayerProfile.Data.Level);
            Assert.AreEqual(10, PlayerProfile.Data.Xp);
            Assert.AreEqual(2 * ProgressionRules.LevelUpGold, gold);
            Assert.AreEqual(gold, PlayerProfile.Data.Gold);
        }

        [Test]
        public void Victory_FirstWinPaysFull_ReplayPaysQuarter()
        {
            MatchReward first = PlayerProfile.RecordResult(_l1, true, 3);
            Assert.IsTrue(first.FirstWin);
            Assert.AreEqual(Mathf.RoundToInt(22 * 1.5f), first.Gold);   // base 22, 3★ = 150%
            MatchReward replay = PlayerProfile.RecordResult(_l1, true, 3);
            Assert.IsFalse(replay.FirstWin);
            Assert.AreEqual(Mathf.RoundToInt(22 * 1.5f * ProgressionRules.ReplayFactor), replay.Gold);
            Assert.AreEqual(3, PlayerProfile.StarsOf(_l1.name));
        }

        [Test]
        public void BossVictory_RescuesKrog_Once()
        {
            Assert.IsFalse(PlayerProfile.IsHeroUnlocked(1));
            MatchReward r = PlayerProfile.RecordResult(_l10, true, 1);
            Assert.AreEqual(1, r.HeroUnlocked);
            Assert.IsTrue(PlayerProfile.IsHeroUnlocked(1));
            Assert.AreEqual(1, PlayerProfile.Data.BossWins);
            Assert.AreEqual(0, PlayerProfile.RecordResult(_l10, true, 1).HeroUnlocked);
        }

        [Test]
        public void Defeat_GivesOnlySomeXp()
        {
            MatchReward r = PlayerProfile.RecordResult(_l1, false, 0);
            Assert.AreEqual(0, r.Gold);
            Assert.Greater(r.Xp, 0);
            Assert.AreEqual(0, PlayerProfile.Data.Wins);
        }

        [Test]
        public void Chest_OncePerUtcDay_CycleOf7_GemsOnDay7()
        {
            var day = new DateTime(2026, 11, 27, 12, 0, 0, DateTimeKind.Utc);
            Assert.IsTrue(PlayerProfile.TryOpenChest(day, out int g1, out int gems1));
            Assert.AreEqual(30, g1);
            Assert.AreEqual(0, gems1);
            Assert.IsFalse(PlayerProfile.TryOpenChest(day.AddHours(11), out _, out _));
            int lastGems = 0;
            for (int i = 1; i < 7; i++) PlayerProfile.TryOpenChest(day.AddDays(i * 2), out _, out lastGems);   // pular dias não zera
            Assert.AreEqual(5, lastGems);
            Assert.AreEqual(7, PlayerProfile.Data.ChestsOpened);
        }

        [Test]
        public void Achievement_ClaimOnlyWhenComplete_AndOnce()
        {
            Achievement first = Achievements.All[0];
            Assert.IsFalse(PlayerProfile.TryClaim(first));
            PlayerProfile.RecordResult(_l1, true, 1);
            int before = PlayerProfile.Data.Gold;
            Assert.IsTrue(PlayerProfile.TryClaim(first));
            Assert.AreEqual(before + first.Gold, PlayerProfile.Data.Gold);
            Assert.IsFalse(PlayerProfile.TryClaim(first));
        }

        [Test]
        public void Roster_Has22Heroes_KrogAt10()
        {
            Assert.AreEqual(22, HeroRoster.All.Length);
            Assert.AreEqual(1, HeroRoster.RescuedAt(10));
            Assert.AreEqual(0, HeroRoster.RescuedAt(11));
            Assert.AreEqual(1, HeroRoster.Get(1).Era);
            Assert.AreEqual(5, HeroRoster.Get(22).Era);
        }

        [Test]
        public void Shop_SellsNoPower_AndBuysCosmeticWithGems()
        {
            foreach (ShopItem item in ShopCatalog.Items)
                Assert.AreNotEqual(0, item.PriceGems + item.PriceGold + item.RealPrice.Length, item.Id + " sem preço");
            ShopItem skin = ShopCatalog.Items[0];
            Assert.IsFalse(ShopCatalog.TryBuyWithCurrency(skin, true));
            PlayerProfile.Data.Gems = skin.PriceGems;
            Assert.IsTrue(ShopCatalog.TryBuyWithCurrency(skin, true));
            Assert.AreEqual(0, PlayerProfile.Data.Gems);
            Assert.IsTrue(ShopCatalog.Owns(skin.Id));
        }
    }
}
