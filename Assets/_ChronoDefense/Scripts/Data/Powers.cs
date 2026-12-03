// Poderes de uso único (os "Powers" do BTD6, com tema da Pré-História). Comprados com Ouro do Tempo no menu,
// usados durante a partida pelos botões do HUD. Desligados no Desafio Puro (como no CHIMPS).
namespace ChronoDefense.Data
{
    public enum PowerId : byte
    {
        StoneRain = 0,   // Chuva de Pedras: dano em todos os inimigos da tela
        FrostAge = 1,    // Era do Gelo: todos ficam lentos por alguns segundos
        Bonfire = 2,     // Fogueira do Clã: ouro na hora
        WarDrums = 3,    // Tambores de Guerra: campeões atacam mais rápido por um tempo
        Palisade = 4,    // Paliçada: + vidas (não vale no Impossível)
    }

    public static class Powers
    {
        public const int Count = 5;
        public const float Cooldown = 3f;          // s de jogo entre dois poderes (evita gastar dois sem querer)

        public const float StoneRainDamage = 160f;  // × P(e), dano verdadeiro
        public const float StoneRainBossMul = 0.25f;
        public const float FrostSlow = 0.6f, FrostDuration = 6f;
        public const int BonfireBase = 120, BonfirePerWave = 15;
        public const float DrumsBonus = 0.35f, DrumsDuration = 15f;
        public const int PalisadeLives = 10;

        static readonly string[] Names = { "Chuva de Pedras", "Era do Gelo", "Fogueira do Clã", "Tambores de Guerra", "Paliçada" };
        static readonly string[] ShortNames = { "Pedras", "Gelo", "Fogueira", "Tambores", "Paliçada" };
        static readonly string[] Descriptions =
        {
            "Pedras caem em todos os inimigos da tela (chefe sofre menos).",
            "Todos os inimigos ficam 60% mais lentos por 6 s.",
            "Ouro na hora: 120 + 15 por onda.",
            "Campeões atacam 35% mais rápido por 15 s.",
            "+10 vidas (não vale no Impossível).",
        };
        static readonly int[] Prices = { 60, 40, 50, 50, 40 };   // Ouro do Tempo

        public static string Name(PowerId p) => Names[(int)p];
        public static string ShortName(PowerId p) => ShortNames[(int)p];
        public static string Description(PowerId p) => Descriptions[(int)p];
        public static int Price(PowerId p) => Prices[(int)p];
        public static int BonfireGold(int wave) => BonfireBase + BonfirePerWave * (wave < 1 ? 1 : wave);
    }
}
