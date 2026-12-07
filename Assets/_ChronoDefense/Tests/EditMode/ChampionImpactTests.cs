// Impacto visível dos projéteis dos campeões (02/12): a simulação avisa a apresentação (GameEventType.ProjectileImpact)
// quando a pedra da Catapulta (dano em área) ou o orbe do Xamã batem no chão. Escrito na sessão autônoma de 03/12.
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class ChampionImpactTests
    {
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_001.asset";
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static CombatSimulation Load(out CampaignSO campaign, out LevelDataSO data)
        {
            campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(LevelPath);
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            sim.InfiniteLives = true;
            sim.AutoStartWaves = false;
            sim.Gold = 100000;
            return sim;
        }

        static int DefIndex(CampaignSO c, TowerArchetype a)
        {
            for (int i = 0; i < c.Towers.Length; i++)
                if (c.Towers[i] != null && c.Towers[i].Archetype == a) return i;
            return -1;
        }

        /// <summary>Põe uma unidade do tipo pedido no começo do caminho, mantém inimigos na frente e conta os impactos.</summary>
        static int CountImpacts(TowerArchetype archetype, out float maxRadius, out int wrongArchetype)
        {
            maxRadius = 0f;
            wrongArchetype = 0;
            var sim = Load(out CampaignSO campaign, out LevelDataSO level);
            try
            {
                int def = DefIndex(campaign, archetype);
                Assume.That(def >= 0, "campanha sem unidade " + archetype);
                UnityEngine.Vector3[] path = level.Layout.PathPolyline;
                UnityEngine.Vector3 a = path[1], b = path[2];
                float2 onPath = new float2(a.x, a.z) + math.normalizesafe(new float2(b.x - a.x, b.z - a.z)) * 4f;
                float2 dir = math.normalizesafe(new float2(b.x - a.x, b.z - a.z));
                float2 side = new float2(-dir.y, dir.x) * 3.2f;
                Assert.GreaterOrEqual(sim.PlaceTowerFree(onPath + side, def, new UpgradeState()), 0, "não conseguiu colocar a unidade");
                sim.StartNextWave(false);

                int impacts = 0;
                for (int step = 0; step < 30 * 20; step++)
                {
                    if (sim.Creeps.ActiveCount < 3) sim.Spawn(0, onPath);
                    sim.Step();
                    for (int e = 0; e < sim.Events.Count; e++)
                    {
                        GameEvent ev = sim.Events[e];
                        if (ev.Type != GameEventType.ProjectileImpact) continue;
                        impacts++;
                        if (ev.Value > maxRadius) maxRadius = ev.Value;
                        if (ev.A != (int)archetype) wrongArchetype++;
                    }
                    sim.Events.Clear();
                }
                return impacts;
            }
            finally { sim.Dispose(); }
        }

        [Test]
        public void Launcher_StoneHitsGround_WithSplashRadius()
        {
            int impacts = CountImpacts(TowerArchetype.Launcher, out float radius, out int wrong);
            Assert.Greater(impacts, 0, "a pedra da Catapulta não gerou impacto no chão");
            Assert.Greater(radius, 0f, "impacto sem o raio da área de dano");
            Assert.AreEqual(0, wrong, "impacto com arquétipo errado");
        }

        [Test]
        public void Marksman_SingleTarget_HasNoGroundImpact()
        {
            int impacts = CountImpacts(TowerArchetype.Marksman, out _, out _);
            Assert.AreEqual(0, impacts, "o Caçador (alvo único) não deve marcar o chão");
        }

        [Test]
        public void EventBuffer_MapsPlanePositionToXZ()
        {
            var buffer = new GameEventBuffer(4);
            buffer.Push(GameEventType.ProjectileImpact, (int)TowerArchetype.Launcher, 0, new float2(3f, -7f), 1.5f);
            GameEvent e = buffer[0];
            Assert.AreEqual(3f, e.Position.x);
            Assert.AreEqual(0f, e.Position.y);
            Assert.AreEqual(-7f, e.Position.z);
            Assert.AreEqual(1.5f, e.Value);
        }
    }
}
