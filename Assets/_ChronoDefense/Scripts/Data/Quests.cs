// Missões com história (as "Quests" do BTD6): uma fase com regras especiais, uma história curta antes e depois,
// e um prêmio na primeira vitória. Abrem em sequência. Tema: a tribo do Krog na Pré-História (Bíblia, Era 1).
// Dados fixos em código (poucos e com texto): fáceis de revisar; as regras viram um MatchRules no carregamento.
namespace ChronoDefense.Data
{
    public sealed class QuestDef
    {
        public readonly string Id, Title, Intro, Outro, RuleText;
        public readonly int LevelIndex;             // 0..9 na Era 1
        public readonly Difficulty Difficulty;
        public readonly GameMode Mode;
        public readonly uint AllowedArchetypes;     // 0 = os do modo
        public readonly int MaxTowers;              // 0 = sem limite
        public readonly bool NoHero;
        public readonly int StartGold;              // 0 = o normal da fase
        public readonly int RewardGold, RewardGems;

        public QuestDef(string id, string title, string intro, string outro, string ruleText, int levelIndex, Difficulty d, GameMode m,
                        uint allowed, int maxTowers, bool noHero, int startGold, int gold, int gems)
        {
            Id = id; Title = title; Intro = intro; Outro = outro; RuleText = ruleText; LevelIndex = levelIndex;
            Difficulty = d; Mode = m; AllowedArchetypes = allowed; MaxTowers = maxTowers; NoHero = noHero; StartGold = startGold;
            RewardGold = gold; RewardGems = gems;
        }

        /// <summary>Regras da missão por cima das da dificuldade/modo.</summary>
        public MatchRules Rules
        {
            get
            {
                MatchRules r = MatchRules.For(Difficulty, Mode);
                if (AllowedArchetypes != 0) r.AllowedArchetypes = AllowedArchetypes;
                r.MaxTowers = MaxTowers;
                r.NoHero = NoHero;
                r.StartGoldFixed = StartGold;
                r.Special = true;
                return r;
            }
        }
    }

    public static class Quests
    {
        const uint Marksman = 1u << (int)TowerArchetype.Marksman, Launcher = 1u << (int)TowerArchetype.Launcher;
        const uint Alchemist = 1u << (int)TowerArchetype.Alchemist, Guard = 1u << (int)TowerArchetype.Guard;

        public static readonly QuestDef[] All =
        {
            new QuestDef("q1_fogo", "O Primeiro Fogo",
                "A noite caiu e os lobos rondam a aldeia. A velha Xamã guarda a única brasa da tribo. Só o fogo vai mantê-los longe até o amanhecer.",
                "As chamas seguraram a noite inteira. A tribo aprendeu: quem guarda o fogo, guarda a vida.",
                "Só Xamã · sem herói", 0, Difficulty.Easy, GameMode.Standard, Alchemist, 0, true, 0, 120, 3),
            new QuestDef("q2_cacadores", "Dois Caçadores",
                "Os melhores caçadores saíram atrás da manada. Na aldeia ficaram só dois. Escolha bem onde eles vão ficar.",
                "Dois bastaram. Quando a manada voltou, encontrou a aldeia de pé e os caçadores contando histórias.",
                "No máximo 2 campeões · sem herói", 2, Difficulty.Medium, GameMode.Standard, 0, 2, true, 0, 180, 4),
            new QuestDef("q3_palicada", "A Paliçada",
                "Os tigres-dentes-de-sabre aprenderam o caminho até os celeiros. A tribo ergue estacas e manda os guardiões segurarem a passagem.",
                "As estacas e os guardiões aguentaram. Daquele dia em diante, toda aldeia teve a sua paliçada.",
                "Só Acampamento e Caçador", 4, Difficulty.Medium, GameMode.Standard, Guard | Marksman, 0, false, 0, 220, 5),
            new QuestDef("q4_migracao", "A Grande Migração",
                "O inverno empurra todos os bichos para o sul de uma vez. Não vai haver descanso entre as levas.",
                "A migração passou. A tribo contou as marcas na pedra: nenhum bicho atravessou a aldeia.",
                "Médio · Avalanche (sem intervalo entre ondas)", 6, Difficulty.Medium, GameMode.Avalanche, 0, 0, false, 0, 260, 6),
            new QuestDef("q5_mamute", "O Rugido do Mamute",
                "O Mamute-Lanudo Alfa tomou a caverna do Krog. Sem as artes da magia, só lanças e pedras podem trazê-lo de volta.",
                "O rugido calou. Krog voltou para a sua caverna, e a tribo pintou a caçada na parede para nunca esquecer.",
                "Só Caçador e Catapulta · 600 de ouro inicial", 9, Difficulty.Medium, GameMode.Standard, Marksman | Launcher, 0, false, 600, 400, 10),
        };

        public static QuestDef Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < All.Length; i++) if (All[i].Id == id) return All[i];
            return null;
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].Id == id) return i;
            return -1;
        }
    }
}
