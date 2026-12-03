// Era 5 — Contemporânea & Futuro (fases 401–500). Bíblia §4.5 (rampa industrial → sci-fi, SEM magenta: reservado à
// Entropia), §5.5 (heróis 17–22), §6.2 (chefes, Entropia final), §8.2–8.4 (símbolos controlados, direitos de imagem).
// Gerado por Tools ▸ Chrono ▸ Gerar dados do MVP. Números PROVISÓRIOS, conferidos com o robô (Tools/balance_bot).
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static partial class MvpDataGenerator
    {
        const string E5 = Root + "/E5";

        static readonly GroundStyle[] InvernoRusso =
            { GroundStyle.Meadow, GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Meadow, GroundStyle.Tundra,
              GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Meadow, GroundStyle.Tundra };
        static readonly GroundStyle[] CidadesFabris =
            { GroundStyle.Highland, GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Highland,
              GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Highland };
        static readonly GroundStyle[] LaboratoriosAtomicos =
            { GroundStyle.Desert, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Savanna, GroundStyle.Desert,
              GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] Bunkers =
            { GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Tundra,
              GroundStyle.Highland, GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Highland };
        static readonly GroundStyle[] BaseLunar =   // regolito: o chão "Tundra" é o mais próximo (cinza-claro)
            { GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Tundra,
              GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Tundra };

        /// <summary>Capítulos 41–50. Índice = capítulo − 41.</summary>
        public static readonly ChapterDef[] ChaptersEra5 =
        {
            new ChapterDef(E.Grenadier, E.Rifleman, E.Rifleman, InvernoRusso),           // 41 · Gigante do Inverno Russo (Napoléon)
            new ChapterDef(E.Agent, E.Grenadier, E.Rifleman, InvernoRusso),              // 42 · Tanque Mk I
            new ChapterDef(E.Worker, E.Agent, E.Grenadier, CidadesFabris),               // 43 · Golem Fabril (Marx)
            new ChapterDef(E.CyberSoldier, E.Worker, E.Rifleman, CidadesFabris),         // 44 · Zepelim de Guerra
            new ChapterDef(E.Drone, E.CyberSoldier, E.Agent, LaboratoriosAtomicos),      // 45 · Elemental Atômico (Einstein)
            new ChapterDef(E.Mutant, E.Drone, E.Worker, LaboratoriosAtomicos),           // 46 · Exércitos da Discórdia (Bapu)
            new ChapterDef(E.Tank, E.Mutant, E.Agent, Bunkers),                          // 47 · Submarino Furtivo
            new ChapterDef(E.Zeppelin, E.Tank, E.Drone, Bunkers),                        // 48 · Máquina Cifradora (Turing)
            new ChapterDef(E.DataWraith, E.Zeppelin, E.CyberSoldier, Bunkers),           // 49 · Mainframe Sentinela
            new ChapterDef(E.MechWalker, E.DataWraith, E.Tank, BaseLunar),               // 50 · A Entropia (Commander Neil)
        };

        public static readonly string[] SubBiomesEra5 =
            { "Campos Napoleônicos", "Inverno Russo", "Cidades Fabris", "Cidades Fabris", "Laboratórios Atômicos",
              "Laboratórios Atômicos", "Bunkers de Criptografia", "Bunkers de Criptografia", "Data Center Sentinela", "Base Lunar" };

        static void BuildEra5(CampaignSO campaign, EraBiomeThemeSO era1Theme, LevelLayoutSO[] layouts)
        {
            var theme = BuildThemeAt(E5, "THM_E5_Bunker", 5, era1Theme, "#22E3F2", "#4A5B70", "#7C8A99", "#1E2228",
                                     "#E8F4FF", 1.0f, "#33404F",
                                     new[] { "Campos Napoleônicos e Inverno Russo", "Cidades Fabris", "Laboratórios Atômicos", "Bunkers de Criptografia", "Data Center Sentinela", "Base Lunar" },
                                     new[] { 41, 43, 45, 47, 49, 50 }, new[] { 42, 44, 46, 48, 49, 50 });
            var enemies = BuildEnemiesEra5();
            var bosses = BuildBossesEra5(enemies);
            HeroDataSO[] heroes = { BuildNapoleon(), BuildMarx(), BuildEinstein(), BuildBapu(), BuildTuring(), BuildNeil() };
            BuildEraLevels(campaign, E5, "ERA_5_Contemporary", 5, theme, layouts, ChaptersEra5, enemies, bosses, heroes, oddBossHeroes: true);
            for (int h = 0; h < heroes.Length; h++) campaign.Heroes[16 + h] = heroes[h];
        }

        // ---------------- Inimigos ----------------
        static Dictionary<E, EnemyDataSO> BuildEnemiesEra5()
        {
            var d = new Dictionary<E, EnemyDataSO>();
            d[E.Rifleman] = Enemy("CRP_E5_Rifleman", 501, 80f, 5f, 0f, 2.2f, 10f, E5);            // base, tropa leve
            d[E.Rifleman].Traits = EnemyTraits.Light;
            d[E.Grenadier] = Enemy("CRP_E5_Grenadier", 502, 140f, 10f, 0f, 2.7f, 20f, E5);        // rápido (cap. 41)
            d[E.Agent] = Enemy("CRP_E5_Agent", 503, 120f, 0f, 20f, 2.3f, 10f, E5);                // camuflado (cap. 42)
            d[E.Agent].Traits = EnemyTraits.Camo;
            d[E.Worker] = Enemy("CRP_E5_Worker", 505, 60f, 10f, 0f, 2.3f, 10f, E5);               // operário-autômato: regenera, em bando (cap. 43)
            d[E.Worker].Traits = EnemyTraits.Regen | EnemyTraits.Light;
            d[E.Worker].GoldOverride = 2;
            d[E.CyberSoldier] = Enemy("CRP_E5_CyberSoldier", 507, 240f, 40f, 0f, 1.4f, 40f, E5);  // escudo de energia (cap. 44)
            d[E.CyberSoldier].Traits = EnemyTraits.Shield | EnemyTraits.Armored;
            d[E.Drone] = Enemy("CRP_E5_Drone", 504, 80f, 10f, 0f, 2.6f, 10f, E5);                 // voador rápido (cap. 45)
            d[E.Drone].Traits = EnemyTraits.Flying;
            d[E.Mutant] = Enemy("CRP_E5_Mutant", 506, 260f, 0f, 40f, 1.5f, 40f, E5);              // regenera, resiste à magia (cap. 46)
            d[E.Mutant].Traits = EnemyTraits.Regen | EnemyTraits.MagicResist;
            d[E.DataWraith] = Enemy("CRP_E5_DataWraith", 511, 100f, 0f, 30f, 2.2f, 5f, E5);       // camuflado E voador (cap. 49)
            d[E.DataWraith].Traits = EnemyTraits.Camo | EnemyTraits.Flying;
            // Camadas: tanque reforçado → 3 soldados cibernéticos; zepelim (voador) → 4 drones; mech → 2 tanques.
            d[E.Tank] = Layered(Enemy("CRP_E5_Tank", 508, 550f, 60f, 0f, 0.7f, 150f, E5), d[E.CyberSoldier], 3);
            d[E.Tank].Traits = EnemyTraits.Fortified | EnemyTraits.Armored;
            d[E.Tank].LeakWeight = 2;
            d[E.Tank].GoldOverride = 40;
            d[E.Zeppelin] = Layered(Enemy("CRP_E5_Zeppelin", 509, 1300f, 20f, 0f, 0.5f, 200f, E5), d[E.Drone], 4);
            d[E.Zeppelin].Traits = EnemyTraits.Flying;
            d[E.Zeppelin].LeakWeight = 3;
            d[E.MechWalker] = Layered(Enemy("CRP_E5_MechWalker", 510, 1800f, 60f, 20f, 0.45f, 200f, E5), d[E.Tank], 2);
            d[E.MechWalker].LeakWeight = 3;
            return d;
        }

        // Vidas dos chefes já com −30% do robô de balanceamento (30/11), além do ChapterBossHpTune.
        // ---------------- Chefes 410–500 (Bíblia §6.2) ----------------
        static BossDataSO[] BuildBossesEra5(Dictionary<E, EnemyDataSO> e) => new[]
        {
            BossAt(E5, "BOS_410_WinterGiant", 10410, "Gigante do Inverno Russo", 2200f, 40f, 20f, 0.45f, EnemyTraits.None,
                   StunEvery(8f, 2.5f), Summon(0.5f, e[E.Grenadier], 6)),
            BossAt(E5, "BOS_420_TankMkI", 10420, "Tanque Mk I", 2700f, 150f, 10f, 0.4f, EnemyTraits.Armored,
                   SummonHere(0.5f, e[E.Rifleman], 8)),
            BossAt(E5, "BOS_430_FactoryGolem", 10430, "Golem Fabril", 2700f, 50f, 20f, 0.45f, EnemyTraits.Armored,
                   SummonHere(0.8f, e[E.Worker], 8), SummonHere(0.6f, e[E.Worker], 8), SummonHere(0.4f, e[E.Worker], 8), SummonHere(0.2f, e[E.Worker], 8)),
            BossAt(E5, "BOS_440_WarZeppelin", 10440, "Zepelim de Guerra", 2500f, 30f, 10f, 0.4f, EnemyTraits.Flying,
                   SummonHere(0.66f, e[E.CyberSoldier], 4), SummonHere(0.33f, e[E.CyberSoldier], 4)),
            BossAt(E5, "BOS_450_AtomicElemental", 10450, "Elemental Atômico", 2900f, 20f, 60f, 0.45f, EnemyTraits.MagicResist,
                   ShieldAt(0.66f, 0.25f), StunEvery(9f, 2f, 0.5f), RegenBelow(0.33f, 4f, 0.02f)),
            BossAt(E5, "BOS_460_DiscordArmies", 10460, "Exércitos da Discórdia", 3100f, 30f, 30f, 0.5f, EnemyTraits.None,   // os escudos bastam (robô)
                   ShieldAt(0.75f, 0.2f), ShieldAt(0.5f, 0.2f), ShieldAt(0.25f, 0.2f), Summon(0.5f, e[E.Mutant], 4)),
            BossAt(E5, "BOS_470_StealthSub", 10470, "Submarino Furtivo", 2800f, 60f, 20f, 0.5f, EnemyTraits.Camo | EnemyTraits.Armored,
                   DashEvery(8f, 6f), SummonHere(0.5f, e[E.Agent], 6)),
            BossAt(E5, "BOS_480_CipherMachine", 10480, "Máquina Cifradora Colossal", 3100f, 50f, 50f, 0.4f, EnemyTraits.Armored,
                   StunEvery(6f, 1.5f), ShieldAt(0.5f, 0.3f)),
            BossAt(E5, "BOS_490_SentinelMainframe", 10490, "Mainframe Criptografado Sentinela", 3400f, 40f, 40f, 0.4f, EnemyTraits.Camo,
                   ShieldAt(0.8f, 0.2f), ShieldAt(0.6f, 0.2f), ShieldAt(0.4f, 0.2f), ShieldAt(0.2f, 0.2f)),
            // A Entropia: 5 fases, uma por era — pisão que congela (Pré-História), escudo (Antiguidade), salto (Idade Média),
            // regeneração (Moderna) e desembarque de mechs (Contemporânea).
            BossAt(E5, "BOS_500_Entropy", 10500, "A Entropia, Devoradora do Tempo", 6300f, 60f, 60f, 0.35f, EnemyTraits.None,
                   StunEvery(10f, 2f, 0.9f), ShieldAt(0.75f, 0.3f), DashEvery(9f, 5f, 0.6f), RegenBelow(0.4f, 4f, 0.015f), SummonHere(0.2f, e[E.MechWalker], 1)),
        };

        // ---------------- Heróis 17–22 (Bíblia §5.5) ----------------
        /// <summary>Napoléon — Grande Bateria Imperial (CD 24 s): explosão em área, +50% contra blindados e chefes.</summary>
        static HeroDataSO BuildNapoleon() => HeroAt(E5, "HER_17_Napoleon", 17, 5, 410, 340, 1400f, 30f, 10f, DamageType.Physical, 55f, 1.2f, 1, 30f,
            SkillAt(E5, "SKL_17_GrandBattery", 17, 24f, SkillTargeting.Point, 4.5f, 0f,
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 220f, BossMultiplier = 1.5f },
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 110f, BossMultiplier = 1f, RequiresTraits = EnemyTraits.Armored }),
            SensitivityFlags.CulturalReview);

        /// <summary>
        /// Marx — União Proletária (CD 30 s): tira 15% da vida atual de todos (chefes 8%) e vira escudo do Núcleo (+5 vidas).
        /// (Bíblia: 25%/10% a cada 26 s; no robô ele vencia tudo sozinho.)
        /// Bíblia §5.5/§8.2: livro + engrenagem, NUNCA foice e martelo.
        /// </summary>
        static HeroDataSO BuildMarx() => HeroAt(E5, "HER_18_Marx", 18, 5, 430, 320, 1200f, 20f, 30f, DamageType.Magical, 40f, 1.2f, 1, 30f,
            SkillAt(E5, "SKL_18_ProletarianUnion", 18, 30f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.HpDrain, Magnitude = 0.15f, BossMultiplier = 0.08f, WholeMap = 1 },
                new SkillEffect { Type = EffectType.CoreShield, Magnitude = 5f }),
            SensitivityFlags.ControlledSymbols | SensitivityFlags.CulturalReview);

        /// <summary>Einstein — Dilatação Temporal & E=mc² (CD 30 s): −90% de velocidade por 6 s (chefes −50%) e dano absoluto.</summary>
        static HeroDataSO BuildEinstein() => HeroAt(E5, "HER_19_Einstein", 19, 5, 450, 340, 1100f, 15f, 40f, DamageType.Magical, 45f, 1.1f, 1, 30f,
            SkillAt(E5, "SKL_19_TimeDilation", 19, 30f, SkillTargeting.Point, 5f, 0f,
                new SkillEffect { Type = EffectType.Slow, Magnitude = 0.9f, Duration = 6f, BossMultiplier = 0.55f },
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.True, Magnitude = 60f, Duration = 6f, BossMultiplier = 1f }),
            SensitivityFlags.PersonalityRights);

        /// <summary>Bapu — Resistência Pacífica (CD 24 s): na zona, inimigos param por 5 s; chefes só desaceleram. Não causa dano.</summary>
        static HeroDataSO BuildBapu() => HeroAt(E5, "HER_20_Bapu", 20, 5, 460, 280, 1000f, 10f, 30f, DamageType.Magical, 0f, 1.0f, 1, 30f,
            SkillAt(E5, "SKL_20_PeacefulResistance", 20, 24f, SkillTargeting.Point, 4.5f, 0f,
                new SkillEffect { Type = EffectType.Confuse, Magnitude = 0f, Duration = 5f, BossMultiplier = 0f }),
            SensitivityFlags.PersonalityRights | SensitivityFlags.CulturalReview | SensitivityFlags.NoMeleeCombat);

        /// <summary>Turing — Overclock Algorítmico (CD 30 s): todos os campeões e heróis acertam crítico por 8 s.</summary>
        static HeroDataSO BuildTuring() => HeroAt(E5, "HER_21_Turing", 21, 5, 480, 320, 1100f, 15f, 30f, DamageType.Magical, 45f, 1.0f, 1, 30f,
            SkillAt(E5, "SKL_21_AlgorithmicOverclock", 21, 30f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.CritBuff, Magnitude = 1f, Duration = 8f }),
            SensitivityFlags.PersonalityRights);

        /// <summary>Commander Neil — Um Pequeno Passo (CD 26 s): todos os inimigos no ar por 3 s (chefes 1,5 s). Resgatado no fim.</summary>
        static HeroDataSO BuildNeil() => HeroAt(E5, "HER_22_Neil", 22, 5, 500, 340, 1500f, 30f, 30f, DamageType.Physical, 50f, 1.1f, 1, 80f,
            SkillAt(E5, "SKL_22_OneSmallStep", 22, 26f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.Knockup, Duration = 3f, BossMultiplier = 0.33f, WholeMap = 1 },
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 80f, BossMultiplier = 1f, WholeMap = 1 }),
            SensitivityFlags.PersonalityRights);
    }
}
