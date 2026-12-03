// Era 2 — Antiguidade (fases 101–200), heróis 3–7 e os efeitos de habilidade novos (30/11).
// Depende de Tools ▸ Chrono ▸ Gerar dados do MVP (que agora gera as Eras 1 e 2).
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class Era2AntiquityTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E2/Levels/LVL_{0:000}.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static LevelDataSO Level(int l) => AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, l));
        static CampaignSO Campaign => AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);

        static CombatSimulation Load(int l, int heroId)
        {
            CampaignSO campaign = Campaign;
            LevelDataSO data = l <= 100
                ? AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format("Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset", l))
                : Level(l);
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

        static bool Alive(CombatSimulation sim, int idx) =>
            sim.Creeps.Active[idx] != 0 && (sim.Creeps.Items[idx].Flags & CreepFlags.Alive) != 0;

        [Test]
        public void AllHundredLevels_Exist_AndAreLinkedAsEraTwo()
        {
            Assume.That(Level(200) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            CampaignSO c = Campaign;
            Assert.IsNotNull(c.Eras[1], "Campaign.Eras[1] (Antiguidade)");
            Assert.AreEqual(2, c.Eras[1].EraIndex);
            for (int l = 101; l <= 200; l++)
            {
                LevelDataSO lv = Level(l);
                Assert.IsNotNull(lv, "fase " + l);
                Assert.AreEqual(l, lv.GlobalIndex);
                Assert.AreSame(lv, c.Eras[1].Levels[l - 101], "posição na era da fase " + l);
                Assert.IsNotNull(lv.Layout, "layout da fase " + l);
                Assert.Greater(lv.Waves.Length, 0, "ondas da fase " + l);
                Assert.AreEqual(l % 10 == 0, lv.Boss != null, "chefe só na fase 10 de cada capítulo (fase " + l + ")");
            }
        }

        [Test]
        public void Bosses_HaveTitles_AndTheBibleMechanics()
        {
            Assume.That(Level(200) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            Assert.IsTrue(Level(110).Boss.HasTrait(EnemyTraits.Flying), "Lamassu: voo baixo");
            Assert.GreaterOrEqual(Level(140).Boss.MagicResist, 80f, "Esfinge: alta resistência mágica");
            Assert.IsTrue(Level(180).Boss.HasTrait(EnemyTraits.Flying), "Revoada de Harpias: voadora");
            Assert.IsTrue(Level(190).Boss.HasTrait(EnemyTraits.Undead), "Legião das Sombras: morta-viva");
            bool regen = false, stun = false;
            foreach (BossPhase p in Level(130).Boss.Phases) regen |= p.Action == BossAction.Regen;
            foreach (BossPhase p in Level(150).Boss.Phases) stun |= p.Action == BossAction.StunTowers;
            Assert.IsTrue(regen, "Hidra regenera as cabeças");
            Assert.IsTrue(stun, "Dario III atordoa campeões");
            for (int c = 11; c <= 20; c++) Assert.IsFalse(string.IsNullOrEmpty(Level(c * 10).Boss.Title), "título do chefe " + c * 10);
        }

        [Test]
        public void HeroesThreeToSeven_AreRescuedOnTheOddBosses()
        {
            Assume.That(Level(200) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            CampaignSO c = Campaign;
            int[] rescue = { 110, 130, 150, 170, 190 };
            for (int k = 0; k < rescue.Length; k++)
            {
                HeroDataSO h = c.Heroes[2 + k];
                Assert.IsNotNull(h, "herói " + (3 + k));
                Assert.AreEqual(3 + k, h.Id);
                Assert.AreEqual(rescue[k], h.UnlockLevel);
                Assert.IsNotNull(h.Skill, "habilidade do herói " + (3 + k));
                Assert.AreSame(h, Level(rescue[k]).UnlocksHero, "fase " + rescue[k] + " liberta o herói " + (3 + k));
                Assert.AreEqual(3 + k, ChronoDefense.Core.HeroRoster.RescuedAt(rescue[k]), "tabela do HeroRoster");
            }
            Assert.AreEqual(0f, c.Heroes[6].AttackDamage, "Yeshua não ataca (Bíblia §8)");
        }

        [Test]
        public void WaveBudget_StaysUnderTheCreepCap()
        {
            Assume.That(Level(200) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            for (int l = 101; l <= 200; l++)
                foreach (WaveDataSO w in Level(l).Waves)
                {
                    int units = 0;
                    foreach (SpawnGroup g in w.Groups) units += g.Count * EnemyCatalog.UnitsPerSpawn(g.Enemy);
                    Assert.LessOrEqual(units, CombatSimulation.HardCreepCap, "onda grande demais na fase " + l);
                }
        }

        [Test]
        public void GaraStun_HitsOnlyTheFiveLeadingEnemies()
        {
            var sim = Load(60, 2);
            try
            {
                int wolf = TypeOf(sim, 101);
                Assume.That(wolf >= 0);
                float2 at = sim.LairPos;
                var spawned = new int[8];
                for (int i = 0; i < spawned.Length; i++) spawned[i] = sim.Spawn(wolf, at + new float2(0.1f * i, 0f));
                Assert.IsTrue(sim.CastHeroSkill(0, at));
                int stunned = 0;
                foreach (int idx in spawned) if (idx >= 0 && sim.Creeps.Items[idx].StunTimer > 0f) stunned++;
                Assert.AreEqual(5, stunned, "Raízes do Sedentarismo: os primeiros 5");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void YeshuaPurification_DissolvesUndead_AndHealsTheCore()
        {
            var sim = Load(130, 7);
            try
            {
                int mummy = TypeOf(sim, 204), spear = TypeOf(sim, 201);
                Assume.That(mummy >= 0 && spear >= 0, "a fase 130 tem múmias e lanceiros");
                int m = sim.Spawn(mummy, sim.LairPos);
                int s = sim.Spawn(spear, sim.LairPos);
                sim.Lives = sim.StartLives - 8;
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                Assert.IsFalse(Alive(sim, m), "múmia dissolvida");
                Assert.IsTrue(Alive(sim, s), "lanceiro (vivo) não é afetado");
                Assert.AreEqual(sim.StartLives - 3, sim.Lives, "+5 vidas no Núcleo");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void JuliusVeniVidiVici_ErasesLightTroops()
        {
            var sim = Load(170, 6);
            try
            {
                int gaul = TypeOf(sim, 207);
                Assume.That(gaul >= 0, "a fase 170 tem gauleses");
                int g = sim.Spawn(gaul, sim.LairPos);
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                Assert.IsFalse(Alive(sim, g), "tropa leve eliminada na hora");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void TrinoDilemma_StopsTroops_ButOnlySlowsBosses()
        {
            var sim = Load(130, 4);
            try
            {
                int spear = TypeOf(sim, 201), boss = -1;
                for (int i = 0; i < sim.EnemyTypes.Length; i++) if (sim.EnemyTypes[i] is BossDataSO) boss = i;
                Assume.That(spear >= 0 && boss >= 0);
                int s = sim.Spawn(spear, sim.LairPos);
                int b = sim.Spawn(boss, sim.LairPos);
                Assert.IsTrue(sim.CastHeroSkill(0, sim.LairPos));
                Assert.Greater(sim.Creeps.Items[s].StunTimer, 0f, "lanceiro confuso (parado)");
                Assert.AreEqual(0f, sim.Creeps.Items[b].StunTimer, 1e-4f, "chefe não para");
                Assert.Greater(sim.Creeps.Items[b].SlowPct, 0f, "chefe fica lento");
            }
            finally { sim.Dispose(); }
        }
    }
}
