// Os 22 heróis históricos e a fase em que cada um é resgatado (Bíblia §2.3 e §5). Usado pelo Salão dos Heróis
// e pelo resgate no fim da partida. Os dados de combate continuam no HeroDataSO (GDD §6).
using ChronoDefense.Data;

namespace ChronoDefense.Core
{
    public sealed class HeroInfo
    {
        public readonly int Id;
        public readonly string Name;
        public readonly string Title;
        public readonly int RescueLevel;
        /// <summary>Figura histórica, contexto e papel em combate (Bíblia §5), usados nas Crônicas.</summary>
        public readonly string RealName, Context, Role;
        public int Era => BalanceFormulas.EraOf(RescueLevel);

        public HeroInfo(int id, string name, string title, int rescueLevel, string realName = "", string context = "", string role = "")
        {
            Id = id;
            Name = name;
            Title = title;
            RescueLevel = rescueLevel;
            RealName = realName;
            Context = context;
            Role = role;
        }
    }

    public static class HeroRoster
    {
        public static readonly string[] EraNames = { "", "Pré-História", "Antiguidade", "Idade Média", "Idade Moderna", "Contemporânea & Futuro" };
        public static readonly string[] EraSummaries =
        {
            "",
            "Da caça em grupo e do domínio do fogo às primeiras plantações e cidades.",
            "Reis, leis escritas, filósofos e impérios que moldaram o mundo antigo.",
            "Reinos, cavaleiros e grandes conquistas entre a queda de Roma e o Renascimento.",
            "Navegações, invenções e revoluções que abriram o mundo moderno.",
            "Ciência, máquinas, ideias e a corrida até a Lua.",
        };
        public static readonly HeroInfo[] All =
        {
            new HeroInfo(1, "Krog", "o Primordial", 10,
                "Caçadores-Coletores", "A Revolução Cognitiva: linguagem para a caça em grupo e o domínio do fogo.", "Dano contínuo em área (queimadura)."),
            new HeroInfo(2, "Gara", "a Guardiã do Neolítico", 60,
                "Primeiros Agricultores", "A Revolução Agrícola no Crescente Fértil, o sedentarismo e as ferramentas de pedra polida.", "Controle (atordoamento) e dano perfurante."),
            new HeroInfo(3, "Hammur-Abi", "o Juiz Supremo", 110,
                "Hamurabi", "Rei da Babilônia e autor de um dos primeiros códigos de leis escritos, baseado no princípio de reciprocidade (\"olho por olho\").", "Reflexão de dano / anti-chefe."),
            new HeroInfo(4, "Trino Socrático", "os Filósofos", 130,
                "Sócrates, Platão e Aristóteles", "Os fundadores da filosofia ocidental, da lógica formal e das bases do pensamento científico.", "Controle de multidão (confusão)."),
            new HeroInfo(5, "Alexandros", "o Conquistador Solar", 150,
                "Alexandre, o Grande", "O jovem rei da Macedônia que criou um dos maiores impérios da Antiguidade e espalhou a cultura helenística.", "Empurrão em massa (knockback) e perfuração de armadura."),
            new HeroInfo(6, "Imperator Julius", "o César", 170,
                "Júlio César", "General e estadista romano; conquistou a Gália e abriu caminho para a transição da República ao Império.", "Bombardeio de área e redução de armadura."),
            new HeroInfo(7, "Yeshua", "o Redentor Radiante", 190,
                "Jesus de Nazaré", "Figura central do cristianismo, com influência profunda na ética e na cultura do Ocidente.", "Suporte (cura da base) e anti-mortos-vivos."),
            new HeroInfo(8, "Al-Mu'allim", "o Unificador", 220,
                "Maomé", "Profeta fundador do Islã; unificou as tribos da Península Arábica no século VII.", "Controle global (redução de velocidade e precisão)."),
            new HeroInfo(9, "Karolus", "o Paladino Imperial", 240,
                "Carlos Magno", "Imperador dos francos, unificador da Europa Ocidental e patrono do Renascimento Carolíngio. Os \"Doze Paladinos\" vêm da tradição lendária (A Canção de Rolando).", "Atordoamento em área e dano físico crítico."),
            new HeroInfo(10, "Temüjin", "o Flagelo das Estepes", 260,
                "Gengis Khan", "Fundador do Império Mongol, o maior império terrestre contínuo da história, conhecido pela arquearia montada.", "Dano em cadeia e sangramento ao longo da rota."),
            new HeroInfo(11, "Jehanne", "a Donzela de Fogo", 280,
                "Joana d'Arc", "Heroína nacional francesa e figura militar central da Guerra dos Cem Anos.", "Suporte (buff de velocidade de ataque das torres) e dano sagrado."),
            new HeroInfo(12, "Gutenberg", "o Mestre dos Tipos", 310,
                "Johannes Gutenberg", "Inventor da prensa de tipos móveis no Ocidente (c. 1440), que tornou o conhecimento muito mais acessível.", "Debuff (vulnerabilidade) e dano físico."),
            new HeroInfo(13, "Almirante Colombo", "o Desbravador", 330,
                "Cristóvão Colombo", "Navegador cuja frota chegou às Américas em 1492, marco da Era dos Descobrimentos.", "Lentidão em massa e dano de longo alcance."),
            new HeroInfo(14, "Leonardo", "o Polímata Arcano", 350,
                "Leonardo da Vinci", "Símbolo do Renascimento; mestre da arte, da anatomia e da engenharia, autor de projetos militares visionários.", "Invocador (torreta temporária e bombardeio aéreo)."),
            new HeroInfo(15, "Lutero", "o Martelo da Reforma", 370,
                "Martinho Lutero", "Líder da Reforma Protestante; suas 95 Teses (Wittenberg, 1517) redesenharam o cenário religioso e político europeu.", "Quebra de defesas (escudos, armaduras e imunidades)."),
            new HeroInfo(16, "Sir Newton", "o Lorde Gravitacional", 390,
                "Isaac Newton", "Formulou as leis do movimento e a Lei da Gravitação Universal e foi um dos criadores do cálculo; também estudou a decomposição da luz em prismas.", "Agrupamento (puxa os inimigos) e dano proporcional à massa."),
            new HeroInfo(17, "Napoléon", "o Grande Artilheiro", 410,
                "Napoleão Bonaparte", "Imperador dos franceses; revolucionou o uso concentrado da artilharia e redesenhou a Europa no século XIX.", "Dano explosivo em área / anti-chefe blindado."),
            new HeroInfo(18, "Marx", "o Arquiteto do Proletariado", 430,
                "Karl Marx", "Filósofo, sociólogo e economista; teórico do socialismo científico e da análise da história pela luta de classes.", "Drenagem de vida e escudo para a base."),
            new HeroInfo(19, "Prof. Einstein", "o Mestre Quântico", 450,
                "Albert Einstein", "Físico teórico criador das teorias da Relatividade Restrita e Geral, pilares da física moderna.", "Lentidão extrema seguida de explosão."),
            new HeroInfo(20, "Bapu", "o Bastião da Paz", 460,
                "Mahatma Gandhi", "Líder da independência da Índia pela não violência (Ahimsa) e pela desobediência civil.", "Pacificação (impede ataques e congela a marcha). Não causa dano direto, coerente com a figura."),
            new HeroInfo(21, "Turing", "o Decodificador", 480,
                "Alan Turing", "Matemático britânico, pioneiro da ciência da computação e da inteligência artificial; teve papel decisivo na quebra das cifras Enigma na Segunda Guerra Mundial.", "Buff global de acerto crítico."),
            new HeroInfo(22, "Commander Neil", "o Pioneiro Lunar", 500,
                "Neil Armstrong", "Comandante da Apollo 11 e primeiro ser humano a pisar na Lua (1969), durante a Corrida Espacial.", "Lançamento ao ar (knockup) em massa."),
        };

        /// <summary>Id do herói libertado ao vencer a fase global <paramref name="globalLevel"/>; 0 se nenhum.</summary>
        public static int RescuedAt(int globalLevel)
        {
            foreach (HeroInfo h in All) if (h.RescueLevel == globalLevel) return h.Id;
            return 0;
        }

        public static HeroInfo Get(int id)
        {
            foreach (HeroInfo h in All) if (h.Id == id) return h;
            return null;
        }
    }
}
