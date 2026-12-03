// Estado entre cenas: fase escolhida no menu e melhor resultado (estrelas) de cada fase.
// Estrelas ficam em PlayerPrefs até existir o save completo (GDD §15, M5).
using ChronoDefense.Data;
using UnityEngine;

namespace ChronoDefense.Core
{
    public static class GameSession
    {
        public const string MenuScene = "MainMenu";
        public const string GameplayScene = "Gameplay";

        /// <summary>Fase escolhida no menu; null = usa a fase configurada na cena Gameplay (testes, editor).</summary>
        public static LevelDataSO SelectedLevel;

        /// <summary>Dificuldade e modo escolhidos no menu (estilo BTD6). Padrão: Médio · Padrão (= regras do GDD).</summary>
        public static Difficulty SelectedDifficulty = Difficulty.Medium;
        public static GameMode SelectedMode = GameMode.Standard;

        /// <summary>Regras da próxima partida (lidas pelo GameBootstrap antes do Load).</summary>
        public static MatchRules CurrentRules
        {
            get
            {
                if (Odyssey != null) return Odyssey.Def.RulesFor(Odyssey.Lives);
                QuestDef quest = ActiveQuest;
                return quest != null ? quest.Rules : MatchRules.For(SelectedDifficulty, SelectedMode);
            }
        }

        /// <summary>Missão com história em jogo (id); null = partida normal.</summary>
        public static string QuestId;
        public static QuestDef ActiveQuest => Quests.Find(QuestId);

        /// <summary>Odisseia em andamento (ilha atual e vidas que sobraram); null = partida normal.</summary>
        public static OdysseyRun Odyssey;

        /// <summary>Partida normal: limpa missão, desafio do dia e odisseia.</summary>
        public static void ClearSpecialModes()
        {
            QuestId = null;
            DailyKey = null;
            Odyssey = null;
        }


        /// <summary>Partida salva a retomar na próxima carga da cena Gameplay (null = partida nova).</summary>
        public static SavedMatch ResumeSave;

        /// <summary>Dia (aaaammdd) do Desafio do Dia em jogo; null = partida normal.</summary>
        public static string DailyKey;

        public const string StarsKeyPrefix = "ChronoDefense.Stars.";
        static string Key(LevelDataSO level) => StarsKeyPrefix + level.name;

        public static int BestStars(LevelDataSO level) => level != null ? PlayerPrefs.GetInt(Key(level), 0) : 0;

        /// <summary>Apaga o melhor resultado da fase (Configurações ▸ Apagar progresso).</summary>
        public static void ClearStars(LevelDataSO level)
        {
            if (level != null) PlayerPrefs.DeleteKey(Key(level));
        }

        /// <summary>Guarda só se for melhor que o anterior (chamado uma vez, no fim da partida).</summary>
        public static void SaveStars(LevelDataSO level, int stars)
        {
            if (level == null || stars <= BestStars(level)) return;
            PlayerPrefs.SetInt(Key(level), stars);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Odisseia em andamento: definição da semana, ilha atual (0..2) e vidas que sobraram.</summary>
    public sealed class OdysseyRun
    {
        public OdysseyDef Def;
        public int Island;
        public int Lives;
    }
}
