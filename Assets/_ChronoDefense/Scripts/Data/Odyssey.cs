// Odisseia (o "Odyssey" do BTD6): 3 fases seguidas ("ilhas") com uma tripulação limitada de campeões e as vidas
// passando de uma ilha para a outra. Muda toda semana (sorteio pela semana, igual para todos, sem servidor).
// Perder qualquer ilha encerra a odisseia; vencer as 3 dá o prêmio uma vez por semana.
namespace ChronoDefense.Data
{
    public struct OdysseyDef
    {
        public string WeekKey;          // "aaaa-Wss"
        public int Island0, Island1, Island2;   // índices de fase (0..9) na Era 1
        public int CrewMarksman, CrewLauncher, CrewAlchemist, CrewGuard;
        public int StartLives;
        public int RewardGold, RewardGems;

        public const int IslandCount = 3;

        public int IslandLevel(int island) => island == 0 ? Island0 : island == 1 ? Island1 : Island2;

        public int Crew(TowerArchetype a) =>
            a == TowerArchetype.Marksman ? CrewMarksman : a == TowerArchetype.Launcher ? CrewLauncher
            : a == TowerArchetype.Alchemist ? CrewAlchemist : CrewGuard;

        /// <summary>Regras de uma ilha: Médio, tripulação, sem continuar, vidas que vêm da ilha anterior.</summary>
        public MatchRules RulesFor(int lives)
        {
            MatchRules r = MatchRules.For(Difficulty.Medium, GameMode.Standard);
            r.HasCrew = true;
            r.CrewMarksman = CrewMarksman; r.CrewLauncher = CrewLauncher; r.CrewAlchemist = CrewAlchemist; r.CrewGuard = CrewGuard;
            r.AllowedArchetypes = 0;
            for (int a = 0; a < 4; a++) if (Crew((TowerArchetype)a) > 0) r.AllowedArchetypes |= 1u << a;
            r.StartLivesFixed = lives > 0 ? lives : StartLives;
            r.NoContinue = true;
            r.Special = true;
            return r;
        }

        public string CrewText =>
            CrewMarksman + " Caçador · " + CrewLauncher + " Catapulta · " + CrewAlchemist + " Xamã · " + CrewGuard + " Acampamento";
    }

    public static class OdysseyCatalog
    {
        public static string WeekKey(System.DateTime utc)
        {
            // Semana ISO 8601 (segunda a domingo; o ano é o da quinta-feira da semana). Antes usava utc.Year com o
            // número da semana: 01–03/01/2027 viravam "2027-W53" e a Odisseia trocava e pagava de novo (QA 03/12).
            System.DateTime d = utc.Date;
            System.DateTime thursday = d.AddDays(3 - ((int)d.DayOfWeek + 6) % 7);
            int week = (thursday.DayOfYear - 1) / 7 + 1;
            return thursday.Year + "-W" + week.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static OdysseyDef For(System.DateTime utc)
        {
            string key = WeekKey(utc);
            uint h = 2166136261u;
            for (int i = 0; i < key.Length; i++) { h ^= key[i]; h *= 16777619u; }
            h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15;
            // 3 fases diferentes e em ordem crescente (a última é a mais difícil); a fase 10 (chefe) pode fechar a semana
            int a = (int)(h % 4u);                       // 0..3
            int b = a + 1 + (int)((h >> 4) % 3u);        // +1..3
            int c = b + 1 + (int)((h >> 8) % 3u);        // +1..3 → no máx. 9
            int crewSeed = (int)(h >> 12);
            var d = new OdysseyDef
            {
                WeekKey = key, Island0 = a, Island1 = b, Island2 = c > 9 ? 9 : c,
                CrewMarksman = 2 + (crewSeed & 1),
                CrewLauncher = 1 + ((crewSeed >> 1) & 1),
                CrewAlchemist = 1 + ((crewSeed >> 2) & 1),
                CrewGuard = (crewSeed >> 3) & 1,
                StartLives = 25,
                RewardGold = 300, RewardGems = 8,
            };
            return d;
        }
    }
}
