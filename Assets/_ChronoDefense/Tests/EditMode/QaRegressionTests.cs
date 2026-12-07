// Regressões dos bugs achados na varredura de QA de 03/12 (replica/BUGS.md). Cada teste falhava antes da correção.
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using NUnit.Framework;
using UnityEditor;

namespace ChronoDefense.Tests
{
    public class QaRegressionTests
    {
        const string CampaignPath = "Assets/_ChronoDefense/Data/Campaign.asset";

        static CombatSimulation Load(int level, out LevelDataSO data)
        {
            var campaign = AssetDatabase.LoadAssetAtPath<CampaignSO>(CampaignPath);
            data = AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format("Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset", level));
            Assume.That(campaign != null && data != null, "rode Tools ▸ Chrono ▸ Gerar dados do MVP");
            var sim = new CombatSimulation();
            sim.Load(data, campaign.Towers, new[] { campaign.Heroes[0] });
            return sim;
        }

        /// <summary>BUG-P02: o bônus de adiantar a onda entrava na foto da onda; salvar/continuar repetia o bônus.</summary>
        [Test]
        public void EarlyCallBonus_IsNotInTheWaveSnapshot()
        {
            var sim = Load(3, out _);
            try
            {
                int before = sim.Gold;
                Assert.Greater(sim.EarlyCallBonus, 0);
                Assert.IsTrue(sim.StartNextWave(true));
                Assert.Greater(sim.Gold, before, "adiantar dá bônus");
                var save = new SavedMatch();
                Assert.IsTrue(sim.CaptureSave(save));
                Assert.AreEqual(before, save.Gold, "a foto da onda é do ouro antes do bônus");
            }
            finally { sim.Dispose(); }
        }

        /// <summary>BUG-P05: o tempo de jogo zerava ao continuar uma partida salva (recorde falso).</summary>
        [Test]
        public void SavedMatch_KeepsPlayTime()
        {
            var sim = Load(3, out LevelDataSO data);
            int ticks;
            var save = new SavedMatch();
            try
            {
                for (int i = 0; i < 200; i++) sim.Step();   // tempo antes da 1ª onda também conta
                int atWaveStart = sim.TickCount;
                sim.StartNextWave(false);
                for (int i = 0; i < 300; i++) sim.Step();
                Assert.IsTrue(sim.CaptureSave(save));
                ticks = save.Ticks;
                Assert.AreEqual(atWaveStart, ticks, "durante a onda, guarda o tempo do começo dela");
                Assert.Greater(ticks, 0);
            }
            finally { sim.Dispose(); }
            var again = Load(3, out _);
            try
            {
                Assert.IsTrue(again.RestoreSave(save));
                Assert.AreEqual(ticks, again.TickCount);
            }
            finally { again.Dispose(); }
        }

        /// <summary>BUG-M05: a semana da Odisseia mudava em 01/01/2027 (sexta) e pagava o prêmio de novo.</summary>
        [Test]
        public void OdysseyWeek_FollowsIsoWeeks()
        {
            string w = OdysseyCatalog.WeekKey(new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc));
            Assert.AreEqual("2026-W53", w);
            Assert.AreEqual(w, OdysseyCatalog.WeekKey(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc)));
            Assert.AreEqual(w, OdysseyCatalog.WeekKey(new DateTime(2027, 1, 3, 23, 0, 0, DateTimeKind.Utc)));
            Assert.AreEqual("2027-W01", OdysseyCatalog.WeekKey(new DateTime(2027, 1, 4, 0, 0, 0, DateTimeKind.Utc)));
            Assert.AreEqual("2026-W01", OdysseyCatalog.WeekKey(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
            Assert.AreEqual("2026-W49", OdysseyCatalog.WeekKey(new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc)));
        }

        /// <summary>BUG-M01: "Apagar progresso" deixava o estoque de poderes vazio (janela Poderes e partida quebravam).</summary>
        [Test]
        public void ResetAll_KeepsAValidProfile()
        {
            PlayerProfile.ResetAll();
            Assert.AreEqual(Powers.Count, PlayerProfile.Data.PowerStock.Length);
            Assert.IsNotNull(PlayerProfile.Data.WonLevels);
            Assert.AreEqual(1, PlayerProfile.Data.Level);
        }

        /// <summary>BUG-M12: baú aberto com o relógio adiantado ficava trancado até aquela data.</summary>
        [Test]
        public void Chest_OpensAfterClockGoesBack()
        {
            PlayerProfile.ResetAll();
            var today = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            Assert.IsTrue(PlayerProfile.TryOpenChest(today.AddDays(10), out _, out _));   // relógio adiantado
            Assert.IsTrue(PlayerProfile.CanOpenChest(today), "voltou o relógio: pode abrir");
            Assert.IsTrue(PlayerProfile.TryOpenChest(today, out _, out _));
            Assert.IsFalse(PlayerProfile.CanOpenChest(today.AddHours(2)), "uma vez por dia");
            PlayerProfile.ResetAll();
        }
    }
}
