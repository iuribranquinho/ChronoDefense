// Eras 4 (Idade Moderna, 301–400) e 5 (Contemporânea & Futuro, 401–500), heróis 12–22 e os efeitos novos (30/11).
// Depende de Tools ▸ Chrono ▸ Gerar dados do MVP (que agora gera as 5 eras).
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class Era4And5Tests
    {
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";
        static CampaignSO Campaign => AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);

        static LevelDataSO Level(int l)
        {
            CampaignSO c = Campaign;
            int era = BalanceFormulas.EraOf(l);
            return c == null || c.Eras == null || c.Eras[era - 1] == null ? null : c.Eras[era - 1].Levels[BalanceFormulas.LevelInEra(l) - 1];
        }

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

        static int GroundType(CombatSimulation sim)
        {
            for (int i = 0; i < sim.EnemyTypes.Length; i++)
            {
                EnemyDataSO e = sim.EnemyTypes[i];
                if (e != null && !(e is BossDataSO) && !e.HasTrait(EnemyTraits.Flying) && e.Child == null) return i;
            }
            return -1;
        }

        [Test]
        public void AllFiveHundredLevels_Exist_WithBossEveryTen_AndWavesUnderTheCap()
        {
            Assume.That(Level(500) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            for (int l = 301; l <= 500; l++)
            {
                LevelDataSO lv = Level(l);
                Assert.IsNotNull(lv, "fase " + l);
                Assert.AreEqual(l, lv.GlobalIndex);
                Assert.AreEqual(l % 10 == 0, lv.Boss != null, "chefe só na fase 10 de cada capítulo (fase " + l + ")");
                foreach (WaveDataSO w in lv.Waves)
                {
                    int units = 0;
                    foreach (SpawnGroup g in w.Groups) units += g.Count * EnemyCatalog.UnitsPerSpawn(g.Enemy);
                    Assert.LessOrEqual(units, CombatSimulation.HardCreepCap, "onda grande demais na fase " + l);
                }
            }
            Assert.AreEqual("A Entropia, Devoradora do Tempo", Level(500).Boss.Title);
        }

        [Test]
        public void AllTwentyTwoHeroes_HaveData_AndTheRightRescueLevel()
        {
            Assume.That(Level(500) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            CampaignSO c = Campaign;
            for (int id = 1; id <= 22; id++)
            {
                HeroDataSO h = c.Heroes[id - 1];
                Assert.IsNotNull(h, "herói " + id);
                Assert.AreEqual(id, h.Id);
                Assert.IsNotNull(h.Skill, "habilidade do herói " + id);
                Assert.AreEqual(id, ChronoDefense.Core.HeroRoster.RescuedAt(h.UnlockLevel), "HeroRoster × HeroDataSO do herói " + id);
                if (id > 1) Assert.AreSame(h, Level(h.UnlockLevel).UnlocksHero, "a fase " + h.UnlockLevel + " liberta o herói " + id);
            }
            Assert.AreEqual(0f, c.Heroes[19].AttackDamage, "Bapu não causa dano (Bíblia §5.5)");
            Assert.IsTrue((c.Heroes[17].Sensitivity & SensitivityFlags.ControlledSymbols) != 0, "Marx: símbolos controlados (§8.2)");
        }

        [Test]
        public void MarxUnion_DrainsCurrentHp_AndShieldsTheCore()
        {
            var sim = Load(440, 18);
            try
            {
                int t = GroundType(sim);
                Assume.That(t >= 0);
                int a = sim.Spawn(t, sim.LairPos + new float2(20f, 0f));
                float hp = sim.Creeps.Items[a].Hp;
                int lives = sim.Lives;
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                Assert.LessOrEqual(sim.Creeps.Items[a].Hp, hp * 0.86f, "tira 15% da vida atual");
                Assert.AreEqual(lives + 5, sim.Lives, "escudo do Núcleo: +5 vidas além das iniciais");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void TuringOverclock_GivesGuaranteedCrits()
        {
            var sim = Load(490, 21);
            try
            {
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                bool any = false;
                for (int u = 0; u < sim.Units.Length; u++) if (sim.Units[u].Active != 0 && sim.Units[u].CritTimer > 7f) any = true;
                Assert.IsTrue(any, "100% de críticos por 8 s");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void HarborKraken_GrabsAChampion()
        {
            var sim = Load(320, 12);
            try
            {
                int tower = -1;
                for (int k = 1; k < sim.SpotCount && tower < 0; k++) if (sim.PedestalUnit[k] < 0) tower = sim.BuildTower(k, 0);
                Assume.That(tower >= 0);
                int boss = -1;
                for (int i = 0; i < sim.EnemyTypes.Length; i++) if (sim.EnemyTypes[i] is BossDataSO) boss = i;
                sim.Spawn(boss, sim.LairPos);
                bool frozen = false;
                for (int t = 0; t < 30 * 15 && !frozen; t++)
                {
                    sim.Step();
                    for (int u = 0; u < sim.Units.Length; u++) if (sim.Units[u].Active != 0 && sim.Units[u].DisabledTimer > 0f) frozen = true;
                }
                Assert.IsTrue(frozen, "tentáculo prende um campeão");
            }
            finally { sim.Dispose(); }
        }
    }
}
