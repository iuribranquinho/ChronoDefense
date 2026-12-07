// Quarta rodada do clone do BTD6: poderes de uso único, inimigos reforçados e recorde de tempo.
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class PowerTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";

        [SetUp] public void SetUp() => PlayerProfile.UseForTests(new ProfileData());
        [TearDown] public void TearDown() => PlayerProfile.UseForTests(new ProfileData());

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
        public void NewProfile_GetsOneOfEach_AndCanBuy()
        {
            for (int i = 0; i < Powers.Count; i++) Assert.AreEqual(1, PlayerProfile.PowerCount((PowerId)i));
            PlayerProfile.Data.Gold = Powers.Price(PowerId.StoneRain);
            Assert.IsTrue(PlayerProfile.TryBuyPower(PowerId.StoneRain));
            Assert.AreEqual(2, PlayerProfile.PowerCount(PowerId.StoneRain));
            Assert.IsFalse(PlayerProfile.TryBuyPower(PowerId.StoneRain), "sem ouro");
        }

        [Test]
        public void Bonfire_Palisade_AndCooldown()
        {
            var sim = Load(1, MatchRules.Default);
            try
            {
                int gold = sim.Gold, lives = sim.Lives;
                Assert.IsTrue(sim.UsePower(PowerId.Bonfire));
                Assert.AreEqual(gold + Powers.BonfireGold(0), sim.Gold);
                Assert.IsFalse(sim.UsePower(PowerId.Palisade), "recarga de 3 s");
                for (int i = 0; i < (int)(Powers.Cooldown * CombatSimulation.TickRate) + 2; i++) sim.Step();
                Assert.IsTrue(sim.UsePower(PowerId.Palisade));
                Assert.AreEqual(lives + Powers.PalisadeLives, sim.Lives);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void StoneRain_HurtsEveryone()
        {
            var sim = Load(1, MatchRules.Default);
            try
            {
                sim.StartNextWave(false);
                for (int i = 0; i < 30 * 8; i++) sim.Step();
                Assume.That(sim.Creeps.ActiveCount > 0);
                float before = 0f;
                for (int i = 0; i < sim.Creeps.Capacity; i++) if (sim.Creeps.Active[i] != 0) before += sim.Creeps.Items[i].Hp;
                Assert.IsTrue(sim.UsePower(PowerId.StoneRain));
                float after = 0f;
                for (int i = 0; i < sim.Creeps.Capacity; i++) if (sim.Creeps.Active[i] != 0) after += System.Math.Max(0f, sim.Creeps.Items[i].Hp);
                Assert.Less(after, before);
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void PureChallenge_HasNoPowers_ImpossibleHasNoPalisade()
        {
            var pure = Load(1, MatchRules.For(Difficulty.Impossible, GameMode.PureChallenge));
            var imp = Load(1, MatchRules.For(Difficulty.Impossible, GameMode.Standard));
            try
            {
                Assert.IsFalse(pure.CanUsePower(PowerId.Bonfire));
                Assert.IsFalse(imp.CanUsePower(PowerId.Palisade));
                Assert.IsTrue(imp.CanUsePower(PowerId.Bonfire));
            }
            finally { pure.Dispose(); imp.Dispose(); }
        }

        [Test]
        public void BestTime_KeepsTheFastest()
        {
            Assert.IsTrue(PlayerProfile.SubmitTime("LVL_X", 300f));
            Assert.IsFalse(PlayerProfile.SubmitTime("LVL_X", 320f));
            Assert.IsTrue(PlayerProfile.SubmitTime("LVL_X", 250f));
            Assert.AreEqual(250f, PlayerProfile.BestTime("LVL_X"));
        }

        [Test]
        public void Fortified_DoublesHp()
        {
            // o Rinoceronte Couraçado entra no fim das fases a partir da 6; o balanceamento de 03/12 mudou quais.
            // Procura a primeira fase da Era 1 que tenha o reforçado e o inimigo comum 103 juntos.
            for (int level = 6; level <= 100; level++)
            {
                var sim = Load(level, MatchRules.Default);
                try
                {
                    int armored = -1, plain = -1;
                    for (int i = 0; i < sim.EnemyTypes.Length; i++)
                    {
                        if (sim.EnemyTypes[i].HasTrait(EnemyTraits.Fortified)) armored = i;
                        else if (sim.EnemyTypes[i].Id == 103) plain = i;
                    }
                    if (armored < 0 || plain < 0) continue;
                    sim.StartNextWave(false);
                    int a = sim.Spawn(armored, sim.LairPos), b = sim.Spawn(plain, sim.LairPos);
                    Assume.That(a >= 0 && b >= 0);
                    Assert.AreEqual(sim.Creeps.Items[b].MaxHp * 2f, sim.Creeps.Items[a].MaxHp, 1e-3f);
                    return;
                }
                finally { sim.Dispose(); }
            }
            Assume.That(false, "nenhuma fase da Era 1 com inimigo reforçado: rode Tools ▸ Chrono ▸ Gerar dados do MVP");
        }
    }
}
