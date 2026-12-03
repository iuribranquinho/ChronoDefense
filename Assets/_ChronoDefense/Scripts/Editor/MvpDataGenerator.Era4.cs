// Era 4 — Idade Moderna (fases 301–400). Bíblia §4.4 (tema "Renascimento mecânico"), §5.4 (heróis 12–16), §6.2 (chefes),
// §8 (os Censores são uma facção FICTÍCIA; Lutero sem caricatura de outras confissões).
// Gerado por Tools ▸ Chrono ▸ Gerar dados do MVP. Números PROVISÓRIOS, conferidos com o robô (Tools/balance_bot).
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static partial class MvpDataGenerator
    {
        const string E4 = Root + "/E4";

        static readonly GroundStyle[] OficinasDeMainz =
            { GroundStyle.Meadow, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Highland,
              GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Meadow, GroundStyle.Highland };
        static readonly GroundStyle[] PortosDoAtlantico =
            { GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert, GroundStyle.Savanna, GroundStyle.Meadow,
              GroundStyle.Desert, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] AteliesDeFlorenca =
            { GroundStyle.Meadow, GroundStyle.Savanna, GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Savanna,
              GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Savanna, GroundStyle.Meadow, GroundStyle.Meadow };
        static readonly GroundStyle[] CidadesReformadas =
            { GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Highland,
              GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Forest };
        static readonly GroundStyle[] ObservatoriosEFabricas =
            { GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Meadow,
              GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Highland };

        /// <summary>Capítulos 31–40. Índice = capítulo − 31.</summary>
        public static readonly ChapterDef[] ChaptersEra4 =
        {
            new ChapterDef(E.Censor, E.Pikeman, E.Pikeman, OficinasDeMainz),                  // 31 · Os Censores Encapuzados (Gutenberg)
            new ChapterDef(E.Musketeer, E.Censor, E.Pikeman, OficinasDeMainz),                // 32 · Kraken do Porto
            new ChapterDef(E.Pirate, E.Musketeer, E.Pikeman, PortosDoAtlantico),              // 33 · Serpente da Tempestade (Colombo)
            new ChapterDef(E.Ornithopter, E.Pirate, E.Musketeer, PortosDoAtlantico),          // 34 · Galeões Piratas
            new ChapterDef(E.Homunculus, E.Ornithopter, E.Pirate, AteliesDeFlorenca),         // 35 · Máquinas de Cerco (Leonardo)
            new ChapterDef(E.ClockworkSoldier, E.Homunculus, E.Musketeer, AteliesDeFlorenca), // 36 · Mosqueteiros em Formação
            new ChapterDef(E.BronzeGolem, E.ClockworkSoldier, E.Censor, CidadesReformadas),   // 37 · Golem Dogmático (Lutero)
            new ChapterDef(E.SteamCrawler, E.BronzeGolem, E.Homunculus, CidadesReformadas),   // 38 · Alquimista Corrompido
            new ChapterDef(E.CannonCart, E.SteamCrawler, E.Ornithopter, ObservatoriosEFabricas), // 39 · Autômato Astronômico (Newton)
            new ChapterDef(E.Galleon, E.CannonCart, E.Censor, ObservatoriosEFabricas),        // 40 · Dreadnought Leviatã a Vapor
        };

        public static readonly string[] SubBiomesEra4 =
            { "Oficinas de Mainz", "Oficinas de Mainz", "Portos do Atlântico", "Portos do Atlântico", "Ateliês de Florença",
              "Ateliês de Florença", "Cidades Reformadas", "Cidades Reformadas", "Observatórios", "Fábricas a Vapor" };

        static void BuildEra4(CampaignSO campaign, EraBiomeThemeSO era1Theme, LevelLayoutSO[] layouts)
        {
            var theme = BuildThemeAt(E4, "THM_E4_Workshop", 4, era1Theme, "#C9A646", "#8DA2B8", "#D8BFA0", "#4A3528",
                                     "#FFE2C2", 1.05f, "#C7B9A6", new[] { "Oficinas de Mainz", "Portos do Atlântico", "Ateliês de Florença", "Cidades Reformadas", "Observatórios e Fábricas" },
                                     new[] { 31, 33, 35, 37, 39 }, new[] { 32, 34, 36, 38, 40 });
            var enemies = BuildEnemiesEra4();
            var bosses = BuildBossesEra4(enemies);
            HeroDataSO[] heroes = { BuildGutenberg(), BuildColombo(), BuildLeonardo(), BuildLutero(), BuildNewton() };
            BuildEraLevels(campaign, E4, "ERA_4_Modern", 4, theme, layouts, ChaptersEra4, enemies, bosses, heroes, oddBossHeroes: true);
            for (int h = 0; h < heroes.Length; h++) campaign.Heroes[11 + h] = heroes[h];
        }

        // ---------------- Peças comuns às eras 4 e 5 ----------------
        static EraBiomeThemeSO BuildThemeAt(string folder, string file, int eraIndex, EraBiomeThemeSO era1, string accent,
                                            string sky, string equator, string ground, string light, float intensity, string fog,
                                            string[] subBiomes, int[] first, int[] last)
        {
            var t = GetOrCreate<EraBiomeThemeSO>($"{folder}/{file}.asset");
            t.Id = eraIndex;
            t.EraIndex = eraIndex;
            t.AccentRune = Hex(accent);
            t.AmbientSky = Hex(sky);
            t.AmbientEquator = Hex(equator);
            t.AmbientGround = Hex(ground);
            t.ShadowTint = t.AmbientSky * 0.6f; t.ShadowTint.a = 1f;
            t.CorruptionTint = Hex("#3B1E54");
            t.MainLightColor = Hex(light);
            t.MainLightIntensity = intensity;
            t.MainLightEuler = new Vector3(50f, 135f, 0f);
            t.FogColor = Hex(fog);
            t.FogStart = 40f;
            t.FogEnd = 90f;
            if (t.TowerSkins == null || t.TowerSkins.Length != 4) t.TowerSkins = new TowerSkin[4];
            for (int i = 0; i < 4; i++) t.TowerSkins[i].Archetype = (TowerArchetype)i;
            CopyModelLinks(era1, t);
            if (t.Props == null || t.Props.Length == 0)
            {
                t.Props = new PropSet[subBiomes.Length];
                for (int i = 0; i < subBiomes.Length; i++)
                    t.Props[i] = new PropSet { SubBiomeName = subBiomes[i], FirstChapter = first[i], LastChapter = last[i], Entries = new WeightedProp[0] };
            }
            EditorUtility.SetDirty(t);
            return t;
        }

        /// <summary>As 100 fases de uma era (capítulos de 10, chefe na 10ª), heróis nos chefes pares ou ímpares.</summary>
        static void BuildEraLevels(CampaignSO campaign, string folder, string eraFile, int eraIndex, EraBiomeThemeSO theme,
                                   LevelLayoutSO[] layouts, ChapterDef[] chapters, Dictionary<E, EnemyDataSO> enemies,
                                   BossDataSO[] bosses, HeroDataSO[] heroes, bool oddBossHeroes)
        {
            var era = GetOrCreate<EraSO>($"{folder}/{eraFile}.asset");
            era.Id = eraIndex;
            era.EraIndex = eraIndex;
            era.Theme = theme;
            if (era.Levels == null || era.Levels.Length != BalanceFormulas.LevelsPerEra)
                era.Levels = new LevelDataSO[BalanceFormulas.LevelsPerEra];
            int firstLevel = (eraIndex - 1) * 100 + 1, firstChapter = (eraIndex - 1) * 10 + 1;
            for (int L = firstLevel; L < firstLevel + 100; L++)
            {
                int c = BalanceFormulas.ChapterOf(L), p = BalanceFormulas.ChapterPosition(L);
                int k = c - firstChapter;
                ChapterDef ch = chapters[k];
                bool bossLevel = p == 10;
                var level = GetOrCreate<LevelDataSO>($"{folder}/Levels/LVL_{L:000}.asset");
                level.GlobalIndex = L;
                level.Era = era;
                level.Layout = layouts[LayoutFor(L)];
                level.Biome = ch.Biomes[p - 1];
                level.Boss = bossLevel ? bosses[k] : null;
                level.Waves = bossLevel ? BuildChapterBossWaves(L, ch, enemies, bosses[k]) : BuildChapterWaves(L, ch, enemies);
                level.StartGoldOverride = -1;
                level.Lives = 20;
                HeroDataSO hero = null;
                if (bossLevel)
                    for (int h = 0; h < heroes.Length; h++) if (heroes[h] != null && heroes[h].UnlockLevel == L) hero = heroes[h];
                level.UnlocksHero = hero;
                level.Rewards = default;
                EditorUtility.SetDirty(level);
                era.Levels[L - firstLevel] = level;
            }
            EditorUtility.SetDirty(era);
            campaign.Eras[eraIndex - 1] = era;
        }

        static SkillDataSO SkillAt(string folder, string file, int id, float cooldown, SkillTargeting targeting, float radius, float duration, params SkillEffect[] fx)
        {
            var s = GetOrCreate<SkillDataSO>($"{folder}/Heroes/{file}.asset");
            s.Id = id;
            s.Cooldown = cooldown;
            s.CastTime = 0.3f;
            s.Targeting = targeting;
            s.Radius = radius;
            s.Length = 0f;
            s.Duration = duration;
            s.Effects = fx;
            EditorUtility.SetDirty(s);
            return s;
        }

        static HeroDataSO HeroAt(string folder, string file, int id, int era, int unlockLevel, int cost, float hp, float armor, float mr,
                                 DamageType type, float damage, float interval, int hits, float mass, SkillDataSO skill,
                                 SensitivityFlags sensitivity = SensitivityFlags.None)
        {
            var h = GetOrCreate<HeroDataSO>($"{folder}/Heroes/{file}.asset");
            h.Id = id;
            h.Era = era;
            h.UnlockLevel = unlockLevel;
            h.SummonCost = cost;
            h.MaxHp = hp;
            h.Armor = armor;
            h.MagicResist = mr;
            h.AttackType = type;
            h.AttackDamage = damage;
            h.AttackInterval = interval;
            h.AttackRange = KrogAttackRange;
            h.AttackHits = hits;
            h.GuardRadius = BalanceFormulas.DefaultGuardRadius;
            h.MassClass = mass;
            h.Skill = skill;
            h.Sensitivity = sensitivity;
            EditorUtility.SetDirty(h);
            return h;
        }

        // ---------------- Inimigos da Idade Moderna ----------------
        static Dictionary<E, EnemyDataSO> BuildEnemiesEra4()
        {
            var d = new Dictionary<E, EnemyDataSO>();
            d[E.Pikeman] = Enemy("CRP_E4_Pikeman", 401, 75f, 5f, 0f, 2.2f, 10f, E4);               // base, tropa leve
            d[E.Pikeman].Traits = EnemyTraits.Light;
            d[E.Censor] = Enemy("CRP_E4_Censor", 403, 120f, 0f, 30f, 2.2f, 10f, E4);               // facção fictícia, camuflada (cap. 31)
            d[E.Censor].Traits = EnemyTraits.Camo;
            d[E.Musketeer] = Enemy("CRP_E4_Musketeer", 404, 180f, 25f, 0f, 1.4f, 30f, E4);         // escudo de pavês (cap. 32)
            d[E.Musketeer].Traits = EnemyTraits.Shield;
            d[E.Pirate] = Enemy("CRP_E4_Pirate", 402, 130f, 0f, 0f, 2.8f, 20f, E4);                // rápido (cap. 33)
            d[E.Ornithopter] = Enemy("CRP_E4_Ornithopter", 407, 90f, 10f, 0f, 2.3f, 20f, E4);      // máquina voadora (cap. 34)
            d[E.Ornithopter].Traits = EnemyTraits.Flying;
            d[E.Homunculus] = Enemy("CRP_E4_Homunculus", 406, 50f, 0f, 20f, 2.4f, 5f, E4);         // regenera, em bando (cap. 35)
            d[E.Homunculus].Traits = EnemyTraits.Regen | EnemyTraits.Light;
            d[E.Homunculus].GoldOverride = 2;
            d[E.ClockworkSoldier] = Enemy("CRP_E4_ClockworkSoldier", 405, 300f, 60f, 0f, 1.3f, 50f, E4);   // autômato (cap. 36)
            d[E.ClockworkSoldier].Traits = EnemyTraits.Armored;
            d[E.BronzeGolem] = Enemy("CRP_E4_BronzeGolem", 411, 420f, 40f, 60f, 0.9f, 80f, E4);    // armadura E resistência mágica (cap. 37)
            d[E.BronzeGolem].Traits = EnemyTraits.Armored | EnemyTraits.MagicResist;
            d[E.SteamCrawler] = Enemy("CRP_E4_SteamCrawler", 408, 260f, 50f, 0f, 2.2f, 60f, E4);   // blindado e rápido (cap. 38)
            d[E.SteamCrawler].Traits = EnemyTraits.Armored;
            // Camadas: a carreta de canhão reforçada solta 3 mosqueteiros; o galeão (o "dirigível" da era) solta 2 carretas.
            d[E.CannonCart] = Layered(Enemy("CRP_E4_CannonCart", 409, 550f, 60f, 0f, 0.7f, 120f, E4), d[E.Musketeer], 3);
            d[E.CannonCart].Traits = EnemyTraits.Fortified | EnemyTraits.Armored;
            d[E.CannonCart].LeakWeight = 2;
            d[E.CannonCart].GoldOverride = 40;
            d[E.Galleon] = Layered(Enemy("CRP_E4_Galleon", 410, 1700f, 40f, 0f, 0.5f, 200f, E4), d[E.CannonCart], 2);
            d[E.Galleon].LeakWeight = 3;
            return d;
        }

        // Vidas dos chefes já com −30% do robô de balanceamento (30/11), além do ChapterBossHpTune.
        // ---------------- Chefes 310–400 (Bíblia §6.2) ----------------
        static BossDataSO[] BuildBossesEra4(Dictionary<E, EnemyDataSO> e) => new[]
        {
            BossAt(E4, "BOS_310_Censors", 10310, "Os Censores Encapuzados", 1800f, 20f, 40f, 0.6f, EnemyTraits.Camo,
                   StunEvery(8f, 2f), Summon(0.5f, e[E.Censor], 6)),
            BossAt(E4, "BOS_320_HarborKraken", 10320, "Kraken do Porto", 2200f, 30f, 20f, 0.45f, EnemyTraits.None,
                   new BossPhase { HpThreshold = 1f, Action = BossAction.DisablePedestal, Interval = 7f, Value = 3f },
                   SummonHere(0.5f, e[E.Pirate], 6)),
            BossAt(E4, "BOS_330_StormSerpent", 10330, "Serpente da Tempestade Atlântica", 2000f, 20f, 30f, 0.7f, EnemyTraits.Flying,
                   DashEvery(7f, 5f), ShieldAt(0.5f, 0.25f)),
            BossAt(E4, "BOS_340_PirateGalleons", 10340, "Galeões Piratas", 2700f, 60f, 0f, 0.4f, EnemyTraits.Armored,
                   SummonHere(0.66f, e[E.Pirate], 6), SummonHere(0.33f, e[E.CannonCart], 1)),
            BossAt(E4, "BOS_350_SiegeEngines", 10350, "Máquinas de Cerco Corrompidas", 2900f, 100f, 10f, 0.4f, EnemyTraits.Armored,
                   StunEvery(10f, 2f, 0.66f)),
            BossAt(E4, "BOS_360_MusketeerFormation", 10360, "Mosqueteiros em Formação", 2700f, 40f, 0f, 0.5f, EnemyTraits.Shield,
                   ShieldAt(0.66f, 0.3f), StunEvery(8f, 1.5f), Summon(0.33f, e[E.Musketeer], 6)),
            BossAt(E4, "BOS_370_DogmaticGolem", 10370, "Golem Dogmático", 3200f, 70f, 70f, 0.4f, EnemyTraits.Armored | EnemyTraits.MagicResist,
                   ShieldAt(0.75f, 0.25f), ShieldAt(0.5f, 0.25f), ShieldAt(0.25f, 0.25f)),
            BossAt(E4, "BOS_380_CorruptAlchemist", 10380, "Alquimista Corrompido & Homúnculos", 2500f, 10f, 40f, 0.55f, EnemyTraits.None,   // regenera só pela fase (robô: com o traço Regen também, era invencível)
                   RegenBelow(0.6f, 4f, 0.02f), Summon(0.75f, e[E.Homunculus], 10), Summon(0.4f, e[E.Homunculus], 10)),
            BossAt(E4, "BOS_390_AstroAutomaton", 10390, "Autômato Astronômico", 3500f, 50f, 50f, 0.4f, EnemyTraits.Armored,
                   ShieldAt(0.8f, 0.2f), ShieldAt(0.6f, 0.2f), ShieldAt(0.4f, 0.2f), ShieldAt(0.2f, 0.2f)),
            BossAt(E4, "BOS_400_SteamDreadnought", 10400, "Dreadnought Leviatã a Vapor", 5200f, 150f, 20f, 0.3f, EnemyTraits.Flying | EnemyTraits.Armored,
                   SummonHere(0.66f, e[E.Ornithopter], 4), StunEvery(10f, 2f, 0.5f), SummonHere(0.33f, e[E.Ornithopter], 5)),   // robô: 14 ornitópteros no meio da rota vazavam
        };

        // ---------------- Heróis 12–16 (Bíblia §5.4) ----------------
        /// <summary>Gutenberg — Prensa de Tipos de Chumbo (CD 16 s): esmaga e deixa +40% de dano recebido por 6 s.</summary>
        static HeroDataSO BuildGutenberg() => HeroAt(E4, "HER_12_Gutenberg", 12, 4, 310, 320, 1300f, 30f, 10f, DamageType.Physical, 45f, 1.0f, 1, 30f,
            SkillAt(E4, "SKL_12_LeadTypePress", 12, 16f, SkillTargeting.Point, 3.5f, 0f,
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 150f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Vulnerability, Magnitude = 0.4f, Duration = 6f, BossMultiplier = 1f }));

        /// <summary>Colombo — Salva Lateral das Caravelas (CD 20 s): bombardeio no mapa todo e −70% de velocidade por 5 s.</summary>
        static HeroDataSO BuildColombo() => HeroAt(E4, "HER_13_Colombo", 13, 4, 330, 320, 1200f, 20f, 10f, DamageType.Physical, 50f, 1.3f, 1, 30f,
            SkillAt(E4, "SKL_13_CaravelBroadside", 13, 20f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 70f, BossMultiplier = 1f, WholeMap = 1 },
                new SkillEffect { Type = EffectType.Slow, Magnitude = 0.7f, Duration = 5f, BossMultiplier = 0.5f, WholeMap = 1 }),
            SensitivityFlags.CulturalReview);

        /// <summary>Leonardo — Tanque Giratório & Ornitóptero (CD 25 s): tiro em 360° e óleo incendiário na área por 8 s.
        /// (Robô: com 90 dano/s por 10 s ele vencia tudo sozinho; agora 45 por 8 s.)</summary>
        static HeroDataSO BuildLeonardo() => HeroAt(E4, "HER_14_Leonardo", 14, 4, 350, 340, 1100f, 20f, 30f, DamageType.Magical, 40f, 1.1f, 1, 30f,
            SkillAt(E4, "SKL_14_TankAndOrnithopter", 14, 25f, SkillTargeting.Point, 4f, 8f,
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.Physical, Magnitude = 45f, Duration = 8f, TickInterval = 0.5f, BossMultiplier = 1f }));

        /// <summary>Lutero — Impacto das 95 Teses (CD 22 s): tira escudos e zera armadura e resistência por 8 s.</summary>
        static HeroDataSO BuildLutero() => HeroAt(E4, "HER_15_Lutero", 15, 4, 370, 320, 1500f, 35f, 30f, DamageType.Physical, 55f, 1.3f, 1, 50f,
            SkillAt(E4, "SKL_15_NinetyFiveTheses", 15, 22f, SkillTargeting.Point, 4.5f, 0f,
                new SkillEffect { Type = EffectType.RemoveShield, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Shred, DamageType = DamageType.True, Magnitude = 1f, Duration = 8f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 100f, BossMultiplier = 1f }),   // a onda de choque
            SensitivityFlags.CulturalReview);

        /// <summary>Newton — Singularidade Gravitacional (CD 28 s): puxa até 6 m para o centro e dá dano pela massa.</summary>
        static HeroDataSO BuildNewton() => HeroAt(E4, "HER_16_Newton", 16, 4, 390, 340, 1200f, 20f, 40f, DamageType.Magical, 45f, 1.1f, 1, 30f,
            SkillAt(E4, "SKL_16_GravitySingularity", 16, 28f, SkillTargeting.Point, 6f, 0f,
                new SkillEffect { Type = EffectType.Pull, Magnitude = 6f, BossMultiplier = 0.5f },
                new SkillEffect { Type = EffectType.MassDamage, DamageType = DamageType.Magical, Magnitude = 80f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Stun, Duration = 1f, BossMultiplier = 0.5f }));
    }
}
