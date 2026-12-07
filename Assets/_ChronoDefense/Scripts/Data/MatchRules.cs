// Dificuldades e modos de jogo no estilo do Bloons TD 6 (replica/recon.md, S04/S05).
// Médio · Padrão = as regras do GDD sem mudança (todos os fatores 1): o balanceamento atual continua valendo.
// Struct blittable, só números: copiado para a simulação no carregamento e lido no tick sem alocar.
// Os nomes e descrições (strings) são só para o menu e o HUD, fora do hot loop.
namespace ChronoDefense.Data
{
    public enum Difficulty : byte
    {
        Easy = 0,        // Fácil
        Medium = 1,      // Médio
        Hard = 2,        // Difícil
        Impossible = 3,  // Impossível (1 vida)
    }

    public enum GameMode : byte
    {
        Standard = 0,      // Padrão
        PrimitiveOnly = 1, // Fácil: só Caçador e Catapulta
        Deflation = 2,     // Fácil: ouro fixo no começo, sem renda
        MysticOnly = 3,    // Médio: só Xamã e Guardião
        Avalanche = 4,     // Médio: ondas sem intervalo
        HalfCash = 5,      // Difícil: toda a renda pela metade
        DoubleHp = 6,      // Difícil: inimigos com o dobro de vida
        PureChallenge = 7, // Impossível: sem continuar, sem vender, sem renda de onda
    }

    [System.Serializable]
    public struct MatchRules
    {
        public const int ModeCount = 8;
        public const uint AllArchetypes = 0xF;

        public Difficulty Difficulty;
        public GameMode Mode;

        // Partida
        public float LivesFactor;        // × vidas da fase
        public bool OneLife;             // Impossível: sempre 1 vida
        public float CostFactor;         // × preço de campeões, heróis e melhorias
        public float SpeedFactor;        // × velocidade dos inimigos
        public float HpFactor;           // × vida dos inimigos (chefe incluso)
        public float Alpha;              // crescimento de vida por onda (GDD §8.3)
        public float StartGoldFactor;    // × ouro inicial
        public float IncomeFactor;       // × ouro por abate e por onda
        public float IntermissionFactor; // × intervalo entre ondas (0 = a próxima vem na hora)
        public bool NoKillGold, NoWaveGold, NoEarlyBonus, NoSell, NoContinue;
        public bool NoKnowledge;         // Desafio Puro: o Saber Ancestral não vale (como o CHIMPS)
        public bool NoPowers;            // Desafio Puro: sem poderes de uso único
        public uint AllowedArchetypes;   // bit = (1 << TowerArchetype)

        // Missões (Quests do BTD6); 0/false = sem a regra
        public int MaxTowers;            // máximo de campeões em campo
        public bool NoHero;              // herói proibido
        public int StartGoldFixed;       // ouro inicial fixo (antes do Saber Ancestral)
        public int StartLivesFixed;      // vidas fixas (Odisseia: vêm da ilha anterior)
        public bool HasCrew;             // Odisseia: no máximo N campeões de cada tipo
        public int CrewMarksman, CrewLauncher, CrewAlchemist, CrewGuard;
        public bool Special;             // missão/odisseia: não dá medalha da dificuldade

        public int CrewFor(TowerArchetype a) =>
            a == TowerArchetype.Marksman ? CrewMarksman : a == TowerArchetype.Launcher ? CrewLauncher
            : a == TowerArchetype.Alchemist ? CrewAlchemist : CrewGuard;

        // Conta
        public float RewardFactor;       // × Ouro do Tempo e XP da vitória (BTD6: 75/125/200/300)

        public static MatchRules Default => For(Difficulty.Medium, GameMode.Standard);

        public bool AllowsArchetype(TowerArchetype a) => (AllowedArchetypes & (1u << (int)a)) != 0;

        public int Lives(int baseLives) => OneLife ? 1 : System.Math.Max(1, Round(baseLives * LivesFactor));
        public int Cost(int baseCost) => System.Math.Max(0, Round(baseCost * CostFactor));
        public int StartGold(int baseGold) => System.Math.Max(0, Round(baseGold * StartGoldFactor));
        public int KillGold(int baseGold) => NoKillGold ? 0 : Round(baseGold * IncomeFactor);
        public int WaveGold(int baseGold) => NoWaveGold ? 0 : Round(baseGold * IncomeFactor);

        static int Round(float v) => (int)System.Math.Floor(v + 0.5f);

        /// <summary>Regras de uma combinação. Combinação inválida (modo de outra dificuldade) → Padrão daquela dificuldade.</summary>
        public static MatchRules For(Difficulty d, GameMode m)
        {
            if (!IsModeOf(d, m)) m = GameMode.Standard;
            var r = new MatchRules
            {
                Difficulty = d, Mode = m,
                LivesFactor = 1f, CostFactor = 1f, SpeedFactor = 1f, HpFactor = 1f,
                Alpha = BalanceFormulas.AlphaNormal, StartGoldFactor = 1f, IncomeFactor = 1f,
                IntermissionFactor = 1f, AllowedArchetypes = AllArchetypes, RewardFactor = 1f,
            };
            switch (d)
            {
                // Números do BTD6 (preço −15% / +8% / +20%; vidas 200/150/100/1) adaptados às 20 vidas do GDD
                case Difficulty.Easy:
                    r.LivesFactor = 1.5f; r.CostFactor = 0.85f; r.SpeedFactor = 0.9f; r.Alpha = 0.06f; r.RewardFactor = 0.6f;
                    break;
                case Difficulty.Hard:
                    // 03/12 (robô, Era 1): com velocidade ×1,10 e o ouro inicial normal, 12 das 47 derrotas eram nas ondas 1–3
                    // (dois campeões não seguravam a primeira matilha). Com ×1,05 e +10% de ouro inicial: 74/100 e nenhuma
                    // derrota nas 3 primeiras ondas — o Difícil fica difícil nos picos e chefes, não no começo.
                    r.LivesFactor = 0.5f; r.CostFactor = 1.08f; r.SpeedFactor = 1.05f; r.StartGoldFactor = 1.1f;
                    r.Alpha = BalanceFormulas.AlphaHard; r.RewardFactor = 1.6f;
                    break;
                case Difficulty.Impossible:
                    r.OneLife = true; r.CostFactor = 1.2f; r.SpeedFactor = 1.1f; r.Alpha = BalanceFormulas.AlphaHard; r.RewardFactor = 2.4f;
                    break;
            }
            switch (m)
            {
                case GameMode.PrimitiveOnly:
                    r.AllowedArchetypes = Bit(TowerArchetype.Marksman) | Bit(TowerArchetype.Launcher);
                    r.RewardFactor *= 1.2f;
                    break;
                case GameMode.Deflation:
                    r.StartGoldFactor = 6f; r.NoKillGold = r.NoWaveGold = r.NoEarlyBonus = true;
                    r.RewardFactor *= 1.2f;
                    break;
                case GameMode.MysticOnly:
                    r.AllowedArchetypes = Bit(TowerArchetype.Alchemist) | Bit(TowerArchetype.Guard);
                    r.RewardFactor *= 1.2f;
                    break;
                case GameMode.Avalanche:
                    r.IntermissionFactor = 0f; r.NoEarlyBonus = true;
                    r.RewardFactor *= 1.2f;
                    break;
                case GameMode.HalfCash:
                    r.StartGoldFactor = 0.5f; r.IncomeFactor = 0.5f;
                    r.RewardFactor *= 1.25f;
                    break;
                case GameMode.DoubleHp:
                    r.HpFactor = 2f;
                    r.RewardFactor *= 1.25f;
                    break;
                case GameMode.PureChallenge:
                    r.NoWaveGold = r.NoEarlyBonus = r.NoSell = r.NoContinue = r.NoKnowledge = r.NoPowers = true;
                    r.RewardFactor *= 1.25f;
                    break;
            }
            return r;
        }

        static uint Bit(TowerArchetype a) => 1u << (int)a;

        // ------------------------------------------------------------------ catálogo (menu)
        static readonly GameMode[] EasyModes = { GameMode.Standard, GameMode.PrimitiveOnly, GameMode.Deflation };
        static readonly GameMode[] MediumModes = { GameMode.Standard, GameMode.MysticOnly, GameMode.Avalanche };
        static readonly GameMode[] HardModes = { GameMode.Standard, GameMode.HalfCash, GameMode.DoubleHp };
        static readonly GameMode[] ImpossibleModes = { GameMode.Standard, GameMode.PureChallenge };

        /// <summary>Modos de uma dificuldade, na ordem do menu (o primeiro é sempre Padrão).</summary>
        public static GameMode[] ModesFor(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Easy: return EasyModes;
                case Difficulty.Hard: return HardModes;
                case Difficulty.Impossible: return ImpossibleModes;
                default: return MediumModes;
            }
        }

        public static bool IsModeOf(Difficulty d, GameMode m)
        {
            GameMode[] modes = ModesFor(d);
            for (int i = 0; i < modes.Length; i++) if (modes[i] == m) return true;
            return false;
        }

        static readonly string[] DifficultyNames = { "Fácil", "Médio", "Difícil", "Impossível" };
        static readonly string[] ModeNames =
        {
            "Padrão", "Só Primitivos", "Deflação", "Só Místicos", "Avalanche", "Meia Bolsa", "Feras Dobradas", "Desafio Puro",
        };
        static readonly string[] ModeDescriptions =
        {
            "As regras normais da dificuldade.",
            "Só Caçador e Catapulta.",
            "Muito ouro no começo e nenhuma renda depois. Gaste bem!",
            "Só Xamã e Acampamento.",
            "As ondas vêm uma atrás da outra, sem intervalo.",
            "Metade do ouro inicial e de toda a renda.",
            "Todos os inimigos com o dobro de vida.",
            "1 vida, sem continuar, sem vender, sem ouro de fim de onda, sem Saber Ancestral e sem poderes.",
        };

        public static string Name(Difficulty d) => DifficultyNames[(int)d];
        public static string Name(GameMode m) => ModeNames[(int)m];
        public static string Description(GameMode m) => ModeDescriptions[(int)m];

        /// <summary>"Médio · Padrão" (montada uma vez, no carregamento do HUD).</summary>
        public string Label => Name(Difficulty) + " · " + Name(Mode);
    }
}
