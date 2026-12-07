// Marcos de nível dos 22 heróis (07/12). Como os heróis do BTD6: além dos +% de todo nível, nos níveis 3, 7, 10, 15
// e 20 cada herói ganha algo novo, combinando com o papel dele (Bíblia §5). O nível 15 é sempre uma aura que fortalece
// os campeões DA ERA DO HERÓI, e só numa fase dessa era. Tudo em dados: a simulação lê esta tabela (zero GC) e o
// Salão dos Heróis e o aviso de "subiu de nível" montam o texto a partir dela.
namespace ChronoDefense.Data
{
    public enum MilestoneKind : byte
    {
        Burn,          // ataque deixa queimadura/sangramento: A = fração do dano por segundo, B = segundos
        Slow,          // ataque deixa lento: A = fração, B = segundos
        Stun,          // ataque atordoa: A = segundos
        ArmorPierce,   // ignora A da armadura/resistência
        Splash,        // atinge quem está colado no alvo: A = raio (m)
        Knockback,     // empurra A metros
        Camo,          // enxerga camuflados
        AttackSpeed,   // o próprio herói ataca A mais rápido
        Range,         // o próprio herói alcança A mais longe
        SkillPower,    // habilidade causa A a mais (multiplica)
        SkillCooldown, // recarga da habilidade A menor (multiplica)
        AuraHaste,     // campeões da era atacam A mais rápido
        AuraDamage,    // campeões da era causam A a mais de dano
        AuraRange,     // campeões da era alcançam A mais longe
    }

    public struct HeroMilestone
    {
        public byte Level;
        public MilestoneKind Kind;
        public float A, B;
        public HeroMilestone(int level, MilestoneKind kind, float a = 0f, float b = 0f) { Level = (byte)level; Kind = kind; A = a; B = b; }
        public bool IsAura => Kind == MilestoneKind.AuraHaste || Kind == MilestoneKind.AuraDamage || Kind == MilestoneKind.AuraRange;
    }

    public static class HeroMilestones
    {
        static HeroMilestone M(int l, MilestoneKind k, float a = 0f, float b = 0f) => new HeroMilestone(l, k, a, b);
        const MilestoneKind Burn = MilestoneKind.Burn, Slow = MilestoneKind.Slow, Stun = MilestoneKind.Stun,
            Pierce = MilestoneKind.ArmorPierce, Splash = MilestoneKind.Splash, Push = MilestoneKind.Knockback,
            Camo = MilestoneKind.Camo, Speed = MilestoneKind.AttackSpeed, Reach = MilestoneKind.Range,
            Power = MilestoneKind.SkillPower, Cool = MilestoneKind.SkillCooldown,
            Haste = MilestoneKind.AuraHaste, Might = MilestoneKind.AuraDamage, Far = MilestoneKind.AuraRange;

        static readonly HeroMilestone[] None = new HeroMilestone[0];

        /// <summary>Índice = id do herói (1..22).</summary>
        static readonly HeroMilestone[][] Table =
        {
            None,
            // 1 Krog — fogo e caça em grupo
            new[] { M(3, Burn, 0.3f, 2f), M(7, Splash, 0.9f), M(10, Camo), M(15, Haste, 0.30f), M(20, Power, 0.5f) },
            // 2 Gara — controle e dano perfurante
            new[] { M(3, Slow, 0.25f, 1.5f), M(7, Pierce, 0.25f), M(10, Camo), M(15, Might, 0.20f), M(20, Cool, 0.3f) },
            // 3 Hammur-Abi — justiça e anti-chefe
            new[] { M(3, Pierce, 0.25f), M(7, Stun, 0.3f), M(10, Camo), M(15, Far, 0.15f), M(20, Power, 0.5f) },
            // 4 Trino Socrático — confusão
            new[] { M(3, Slow, 0.2f, 1.5f), M(7, Reach, 0.15f), M(10, Camo), M(15, Haste, 0.20f), M(20, Cool, 0.3f) },
            // 5 Alexandros — empurrão e perfuração
            new[] { M(3, Push, 0.6f), M(7, Pierce, 0.3f), M(10, Camo), M(15, Might, 0.20f), M(20, Power, 0.5f) },
            // 6 Imperator Julius — bombardeio e redução de armadura
            new[] { M(3, Splash, 1.0f), M(7, Pierce, 0.25f), M(10, Camo), M(15, Haste, 0.20f), M(20, Power, 0.5f) },
            // 7 Yeshua — suporte
            new[] { M(3, Speed, 0.2f), M(7, Reach, 0.15f), M(10, Camo), M(15, Might, 0.15f), M(20, Cool, 0.3f) },
            // 8 Al-Mu'allim — controle global
            new[] { M(3, Slow, 0.2f, 2f), M(7, Reach, 0.15f), M(10, Camo), M(15, Far, 0.15f), M(20, Cool, 0.3f) },
            // 9 Karolus — atordoamento e crítico
            new[] { M(3, Stun, 0.3f), M(7, Splash, 0.8f), M(10, Camo), M(15, Might, 0.20f), M(20, Power, 0.5f) },
            // 10 Temüjin — sangramento e arquearia
            new[] { M(3, Burn, 0.3f, 3f), M(7, Speed, 0.2f), M(10, Camo), M(15, Haste, 0.25f), M(20, Power, 0.5f) },
            // 11 Jehanne — fogo sagrado e velocidade
            new[] { M(3, Burn, 0.25f, 2f), M(7, Speed, 0.2f), M(10, Camo), M(15, Haste, 0.30f), M(20, Cool, 0.3f) },
            // 12 Gutenberg — vulnerabilidade
            new[] { M(3, Pierce, 0.3f), M(7, Splash, 0.8f), M(10, Camo), M(15, Might, 0.20f), M(20, Power, 0.5f) },
            // 13 Almirante Colombo — longo alcance e lentidão
            new[] { M(3, Reach, 0.2f), M(7, Slow, 0.2f, 1.5f), M(10, Camo), M(15, Far, 0.20f), M(20, Cool, 0.3f) },
            // 14 Leonardo — engenhocas
            new[] { M(3, Splash, 1.0f), M(7, Speed, 0.2f), M(10, Camo), M(15, Might, 0.20f), M(20, Power, 0.5f) },
            // 15 Lutero — quebra de defesas
            new[] { M(3, Pierce, 0.35f), M(7, Stun, 0.25f), M(10, Camo), M(15, Might, 0.20f), M(20, Power, 0.5f) },
            // 16 Sir Newton — gravidade
            new[] { M(3, Slow, 0.25f, 1.5f), M(7, Splash, 0.9f), M(10, Camo), M(15, Far, 0.15f), M(20, Power, 0.5f) },
            // 17 Napoléon — explosões e anti-blindado
            new[] { M(3, Splash, 1.1f), M(7, Pierce, 0.3f), M(10, Camo), M(15, Might, 0.25f), M(20, Power, 0.5f) },
            // 18 Marx — drenagem e escudo
            new[] { M(3, Burn, 0.25f, 3f), M(7, Reach, 0.15f), M(10, Camo), M(15, Haste, 0.20f), M(20, Cool, 0.3f) },
            // 19 Prof. Einstein — lentidão extrema
            new[] { M(3, Slow, 0.3f, 2f), M(7, Splash, 0.9f), M(10, Camo), M(15, Far, 0.20f), M(20, Power, 0.5f) },
            // 20 Bapu — pacificação (sem dano direto: tudo na habilidade e nos aliados)
            new[] { M(3, Power, 0.25f), M(7, Cool, 0.2f), M(10, Far, 0.10f), M(15, Haste, 0.20f), M(20, Power, 0.5f) },
            // 21 Turing — crítico global
            new[] { M(3, Speed, 0.2f), M(7, Pierce, 0.25f), M(10, Camo), M(15, Might, 0.25f), M(20, Cool, 0.3f) },
            // 22 Commander Neil — lançamento ao ar
            new[] { M(3, Push, 0.5f), M(7, Stun, 0.3f), M(10, Camo), M(15, Haste, 0.20f), M(20, Power, 0.5f) },
        };

        public static HeroMilestone[] For(int heroId) => heroId > 0 && heroId < Table.Length ? Table[heroId] : None;

        /// <summary>Frase do marco ("a lança incendeia o alvo…"), para o Salão e o aviso de nível.</summary>
        public static string Text(in HeroMilestone m)
        {
            string pct = Pct(m.A);
            switch (m.Kind)
            {
                case MilestoneKind.Burn: return "o ataque deixa queimadura: " + pct + " do dano por segundo por " + Num(m.B) + " s";
                case MilestoneKind.Slow: return "o ataque deixa o alvo " + pct + " mais lento por " + Num(m.B) + " s";
                case MilestoneKind.Stun: return "o ataque atordoa por " + Num(m.A) + " s";
                case MilestoneKind.ArmorPierce: return "ignora " + pct + " da armadura e da resistência";
                case MilestoneKind.Splash: return "o ataque atinge também quem está colado no alvo";
                case MilestoneKind.Knockback: return "o ataque empurra os inimigos para trás";
                case MilestoneKind.Camo: return "enxerga inimigos camuflados";
                case MilestoneKind.AttackSpeed: return "ataca " + pct + " mais rápido";
                case MilestoneKind.Range: return "alcance " + pct + " maior";
                case MilestoneKind.SkillPower: return "habilidade " + pct + " mais forte";
                case MilestoneKind.SkillCooldown: return "habilidade recarrega " + pct + " mais rápido";
                case MilestoneKind.AuraHaste: return "campeões da era dele atacam " + pct + " mais rápido";
                case MilestoneKind.AuraDamage: return "campeões da era dele causam " + pct + " a mais de dano";
                case MilestoneKind.AuraRange: return "campeões da era dele alcançam " + pct + " mais longe";
                default: return "";
            }
        }

        static string Pct(float v) => ((int)System.Math.Round(v * 100f)) + "%";
        static string Num(float v) => v.ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
    }

    /// <summary>Jeito de atacar de cada herói (07/12): define projétil ou golpe, o som e o efeito do acerto.</summary>
    public enum HeroAttackStyle : byte { Throw, Melee, Magic, Arrow, Gun, Cannon }

    public static class HeroAttacks
    {
        // índice = id do herói (1..22)
        static readonly HeroAttackStyle[] Styles =
        {
            HeroAttackStyle.Throw,
            HeroAttackStyle.Throw,   // 1 Krog — lança
            HeroAttackStyle.Melee,   // 2 Gara — foice de sílex, corte em arco
            HeroAttackStyle.Melee,   // 3 Hammur-Abi — estela
            HeroAttackStyle.Magic,   // 4 Trino Socrático
            HeroAttackStyle.Melee,   // 5 Alexandros — sarissa
            HeroAttackStyle.Melee,   // 6 Julius — gládio
            HeroAttackStyle.Magic,   // 7 Yeshua
            HeroAttackStyle.Magic,   // 8 Al-Mu'allim
            HeroAttackStyle.Melee,   // 9 Karolus — espada
            HeroAttackStyle.Arrow,   // 10 Temüjin — arco montado
            HeroAttackStyle.Melee,   // 11 Jehanne — espada e estandarte
            HeroAttackStyle.Throw,   // 12 Gutenberg — tipos de chumbo
            HeroAttackStyle.Gun,     // 13 Colombo — bacamarte
            HeroAttackStyle.Gun,     // 14 Leonardo — engenhoca
            HeroAttackStyle.Magic,   // 15 Lutero
            HeroAttackStyle.Magic,   // 16 Newton
            HeroAttackStyle.Cannon,  // 17 Napoléon
            HeroAttackStyle.Magic,   // 18 Marx
            HeroAttackStyle.Magic,   // 19 Einstein
            HeroAttackStyle.Magic,   // 20 Bapu
            HeroAttackStyle.Magic,   // 21 Turing
            HeroAttackStyle.Gun,     // 22 Commander Neil
        };

        public static HeroAttackStyle Style(int heroId) => heroId > 0 && heroId < Styles.Length ? Styles[heroId] : HeroAttackStyle.Throw;

        /// <summary>Golpe corpo a corpo: acerta na hora (sem projétil) e pega quem está colado no alvo (raio, m).</summary>
        public const float MeleeArc = 0.8f;
    }
}
