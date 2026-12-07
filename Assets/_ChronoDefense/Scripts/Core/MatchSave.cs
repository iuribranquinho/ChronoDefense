// Partida salva (estilo BTD6: sair no meio e voltar depois no começo da mesma onda).
// A simulação guarda, sem alocar, uma foto do começo de cada onda (CombatSimulation.CaptureSave); este arquivo só
// grava/lê essa foto em JSON no PlayerPrefs. Gravado ao pausar o app, ao sair ou ao ir para o menu pela pausa:
// nunca no tick nem no fim de onda (regra zero-GC do Claude.md).
using System;
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEngine;

namespace ChronoDefense.Core
{
    [Serializable]
    public sealed class SavedMatch
    {
        public int Version = 1;
        public string Level;
        public int Difficulty, Mode;
        public int Wave;              // ondas já vencidas: retoma na Wave + 1
        public int Gold, Lives, LivesLost, Continues;
        public bool FreePlay;
        public string QuestId = "";   // missão com história em jogo ("" = partida normal)
        public string DailyKey = "";  // Desafio do Dia em jogo ("" = não é o desafio) — QA 03/12
        public int Ticks;             // tempo de jogo já corrido (recorde de tempo continua certo) — QA 03/12
        public List<SavedUnit> Units = new List<SavedUnit>();
        public int[] HeroXp = new int[0];
        public long SavedAtUtcTicks;

        public MatchRules Rules => Quests.Find(QuestId) != null ? Quests.Find(QuestId).Rules : MatchRules.For((Difficulty)Difficulty, (GameMode)Mode);

        /// <summary>"Médio · Padrão" ou "Missão: título" (menu).</summary>
        public string Label => Quests.Find(QuestId) != null ? "Missão: " + Quests.Find(QuestId).Title : Rules.Label;
    }

    [Serializable]
    public struct SavedUnit
    {
        public byte Kind;             // Systems.UnitKind
        public int DefIndex;          // torre: índice em Campaign.Towers · herói: índice no loadout
        public float X, Z;
        public byte A, B, C;          // UpgradeState
        public int Spent;
        public byte Priority;
    }

    public static class MatchSave
    {
        public const string Key = "ChronoDefense.Match.v1";

        public static bool TryLoad(out SavedMatch save)
        {
            save = null;
            string json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json)) return false;
            try { save = JsonUtility.FromJson<SavedMatch>(json); }
            catch (Exception e) { Debug.LogWarning("[Save] Partida salva inválida, descartada: " + e.Message); }
            if (save == null || string.IsNullOrEmpty(save.Level)) { save = null; return false; }
            if (save.Units == null) save.Units = new List<SavedUnit>();
            if (save.HeroXp == null) save.HeroXp = new int[0];
            return true;
        }

        /// <summary>A partida salva desta fase, se houver.</summary>
        public static bool TryLoadFor(LevelDataSO level, out SavedMatch save)
        {
            if (level != null && TryLoad(out save) && save.Level == level.name) return true;
            save = null;
            return false;
        }

        public static void Write(SavedMatch save)
        {
            if (save == null) return;
            save.SavedAtUtcTicks = DateTime.UtcNow.Ticks;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            if (!PlayerPrefs.HasKey(Key)) return;
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
