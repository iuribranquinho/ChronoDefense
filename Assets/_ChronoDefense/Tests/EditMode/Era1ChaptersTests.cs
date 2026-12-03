// Capítulos 2–10 da Era 1 (fases 11–100): dados gerados, chefes novos e melhorias T1–T5 de todos os campeões.
// Depende de Tools ▸ Chrono ▸ Gerar dados do MVP (que agora gera a Era 1 inteira).
using ChronoDefense.Data;
using ChronoDefense.Editor;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class Era1ChaptersTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static LevelDataSO Level(int l) => AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, l));

        static CombatSimulation Load(int l, out CampaignSO campaign)
        {
            campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            LevelDataSO data = Level(l);
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            return sim;
        }

        [Test]
        public void AllHundredLevels_Exist_WithBossEveryTen()
        {
            Assume.That(Level(100) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            for (int l = 1; l <= 100; l++)
            {
                LevelDataSO lv = Level(l);
                Assert.IsNotNull(lv, "fase " + l);
                Assert.AreEqual(l, lv.GlobalIndex);
                Assert.IsNotNull(lv.Layout, "layout da fase " + l);
                Assert.Greater(lv.Waves.Length, 0, "ondas da fase " + l);
                Assert.AreEqual(l % 10 == 0, lv.Boss != null, "chefe só na fase 10 de cada capítulo (fase " + l + ")");
                foreach (WaveDataSO w in lv.Waves) Assert.IsNotNull(w, "onda nula na fase " + l);
            }
        }

        [Test]
        public void Bosses_HaveTitles_AndTheBibleMechanics()
        {
            Assume.That(Level(100) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            Assert.IsTrue(Level(20).Boss.HasTrait(EnemyTraits.Camo), "Matilha Dente-de-Sabre: camuflagem");
            Assert.IsTrue(Level(50).Boss.HasTrait(EnemyTraits.Flying), "Terror Alado: voador");
            bool regen = false, stun = false;
            foreach (BossPhase p in Level(30).Boss.Phases) regen |= p.Action == BossAction.Regen;
            foreach (BossPhase p in Level(40).Boss.Phases) stun |= p.Action == BossAction.StunTowers;
            Assert.IsTrue(regen, "Urso-das-Cavernas regenera");
            Assert.IsTrue(stun, "Rinoceronte-Lanudo atordoa campeões");
            for (int c = 2; c <= 10; c++) Assert.IsFalse(string.IsNullOrEmpty(Level(c * 10).Boss.Title), "título do chefe " + c * 10);
        }

        [Test]
        public void EveryChampion_HasAllFiveTiers()
        {
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            Assume.That(campaign != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            foreach (TowerDataSO t in campaign.Towers)
                for (int path = 0; path < 3; path++)
                    for (int tier = 0; tier < 5; tier++)
                    {
                        UpgradeTier u = t.Paths[path].Tiers[tier];
                        bool hasSomething = (u.Modifiers != null && u.Modifiers.Length > 0) || (u.OnHitEffects != null && u.OnHitEffects.Length > 0);
                        Assert.IsTrue(hasSomething, $"{t.name} caminho {path + 1} nível {tier + 1} está vazio");
                    }
        }

        [Test]
        public void CaveBear_Regenerates()
        {
            var sim = Load(30, out _);
            try
            {
                sim.InfiniteLives = true;
                sim.StartNextWave(false);
                int boss = -1;
                for (int i = 0; i < sim.EnemyTypes.Length; i++) if (sim.EnemyTypes[i] is BossDataSO) boss = i;
                Assume.That(boss >= 0);
                int idx = sim.Spawn(boss, sim.LairPos);
                Assume.That(idx >= 0);
                CreepState c = sim.Creeps.Items[idx];
                c.Hp = c.MaxHp * 0.3f;
                sim.Creeps.Items[idx] = c;
                float before = c.Hp;
                for (int t = 0; t < 30 * 6; t++) sim.Step();
                if (sim.Creeps.Active[idx] != 0) Assert.Greater(sim.Creeps.Items[idx].Hp, before, "hiberna e recupera vida");
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void WaveBudget_StaysUnderTheCreepCap()
        {
            Assume.That(Level(100) != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            for (int l = 11; l <= 100; l++)
                foreach (WaveDataSO w in Level(l).Waves)
                {
                    int units = 0;
                    foreach (SpawnGroup g in w.Groups) units += g.Count * EnemyCatalog.UnitsPerSpawn(g.Enemy);
                    Assert.LessOrEqual(units, CombatSimulation.HardCreepCap, "onda grande demais na fase " + l);
                }
        }

        [Test]
        public void Threat_CountsLayers()
        {
            var wolf = UnityEngine.ScriptableObject.CreateInstance<EnemyDataSO>();
            var alpha = UnityEngine.ScriptableObject.CreateInstance<EnemyDataSO>();
            try
            {
                wolf.BaseHp = 70f;
                alpha.BaseHp = 70f;
                wolf.Speed = alpha.Speed = 2.2f;   // velocidade de referência (a ameaça também pesa a velocidade)
                alpha.Child = wolf;
                alpha.ChildCount = 3;
                Assert.AreEqual(1f, MvpDataGenerator.Threat(wolf), 1e-3f);
                Assert.AreEqual(4f, MvpDataGenerator.Threat(alpha), 1e-3f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(wolf);
                UnityEngine.Object.DestroyImmediate(alpha);
            }
        }
    }
}
