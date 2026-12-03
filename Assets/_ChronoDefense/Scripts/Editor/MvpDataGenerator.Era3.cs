// Era 3 — Idade Média (fases 201–300). Bíblia §4.3 (tema e sub-biomas), §5.3 (heróis 8–11), §6.2 (chefes), §8 (sensibilidade).
// Gerado junto com as Eras 1 e 2 por Tools ▸ Chrono ▸ Gerar dados do MVP. Números PROVISÓRIOS, conferidos com o robô de
// balanceamento (Tools/balance_bot). A vida já é multiplicada pela era (EraHpFactor = 1,75² × 1,5) e o dano das torres
// pela potência da era (EraPower = 1,75²).
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static partial class MvpDataGenerator
    {
        const string E3 = Root + "/E3";

        // ---------------- Sub-biomas (Bíblia §4.3) ----------------
        static readonly GroundStyle[] CostasVikings =
            { GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Meadow,
              GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Tundra };
        static readonly GroundStyle[] RotasDoDeserto =
            { GroundStyle.Desert, GroundStyle.Savanna, GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Savanna,
              GroundStyle.Desert, GroundStyle.Savanna, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] FlorestasFrancas =
            { GroundStyle.Forest, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Forest,
              GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Forest };
        static readonly GroundStyle[] EstepesMongois =
            { GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Meadow, GroundStyle.Savanna, GroundStyle.Highland,
              GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Savanna };
        static readonly GroundStyle[] CercoAoCastelo =
            { GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Meadow,
              GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Meadow, GroundStyle.Highland };
        static readonly GroundStyle[] Constantinopla =
            { GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Desert, GroundStyle.Highland, GroundStyle.Meadow,
              GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Highland };

        /// <summary>Capítulos 21–30. Índice = capítulo − 21.</summary>
        public static readonly ChapterDef[] ChaptersEra3 =
        {
            new ChapterDef(E.Berserker, E.Raider, E.Raider, CostasVikings),            // 21 · Drakkar Viking
            new ChapterDef(E.DuneRaider, E.Berserker, E.Raider, CostasVikings),        // 22 · Saqueadores das Dunas (Al-Mu'allim)
            new ChapterDef(E.Crow, E.DuneRaider, E.Berserker, RotasDoDeserto),         // 23 · Cavaleiros Negros
            new ChapterDef(E.ManAtArms, E.Crow, E.Raider, FlorestasFrancas),           // 24 · Muralha de Escudos Saxã (Karolus)
            new ChapterDef(E.Knight, E.ManAtArms, E.Crow, FlorestasFrancas),           // 25 · Clã Shinobi
            new ChapterDef(E.HorseArcher, E.Knight, E.Archer, EstepesMongois),         // 26 · Fortaleza Jin (Temüjin)
            new ChapterDef(E.PlagueRat, E.HorseArcher, E.ManAtArms, EstepesMongois),   // 27 · Ratos da Peste Negra
            new ChapterDef(E.SiegeRam, E.Archer, E.PlagueRat, CercoAoCastelo),         // 28 · Arqueiros de Longo Alcance (Jehanne)
            new ChapterDef(E.SiegeTower, E.SiegeRam, E.Archer, CercoAoCastelo),        // 29 · Trabuco Colossal
            new ChapterDef(E.Shinobi, E.SiegeTower, E.Knight, Constantinopla),         // 30 · A Grande Bombarda
        };

        public static readonly string[] SubBiomesEra3 =
            { "Costas Vikings", "Costas Vikings", "Rotas do Deserto", "Florestas Francas", "Florestas Francas",
              "Estepes Mongóis", "Estepes Mongóis", "Cerco ao Castelo", "Cerco ao Castelo", "Muralhas de Constantinopla" };

        static void BuildEra3(CampaignSO campaign, EraBiomeThemeSO era1Theme, LevelLayoutSO[] layouts)
        {
            var theme = BuildThemeEra3(era1Theme);
            var enemies = BuildEnemiesEra3();
            var bosses = BuildBossesEra3(enemies);
            HeroDataSO[] heroes = { BuildAlMuallim(), BuildKarolus(), BuildTemujin(), BuildJehanne() };

            var era = GetOrCreate<EraSO>($"{E3}/ERA_3_MiddleAges.asset");
            era.Id = 3;
            era.EraIndex = 3;
            era.Theme = theme;
            if (era.Levels == null || era.Levels.Length != BalanceFormulas.LevelsPerEra)
                era.Levels = new LevelDataSO[BalanceFormulas.LevelsPerEra];

            for (int L = 201; L <= 300; L++)
            {
                int c = BalanceFormulas.ChapterOf(L), p = BalanceFormulas.ChapterPosition(L);
                int k = c - 21;
                ChapterDef ch = ChaptersEra3[k];
                bool bossLevel = p == 10;
                var level = GetOrCreate<LevelDataSO>($"{E3}/Levels/LVL_{L:000}.asset");
                level.GlobalIndex = L;
                level.Era = era;
                level.Layout = layouts[LayoutFor(L)];
                level.Biome = ch.Biomes[p - 1];
                level.Boss = bossLevel ? bosses[k] : null;
                level.Waves = bossLevel ? BuildChapterBossWaves(L, ch, enemies, bosses[k]) : BuildChapterWaves(L, ch, enemies);
                level.StartGoldOverride = -1;
                level.Lives = 20;
                // heróis nos chefes pares (Bíblia §2.2): 220, 240, 260, 280
                level.UnlocksHero = bossLevel && c % 2 == 0 && c <= 28 ? heroes[(c - 22) / 2] : null;
                level.Rewards = default;
                EditorUtility.SetDirty(level);
                era.Levels[L - 201] = level;
            }
            EditorUtility.SetDirty(era);

            campaign.Eras[2] = era;
            for (int h = 0; h < heroes.Length; h++) campaign.Heroes[7 + h] = heroes[h];
        }

        // ---------------- Tema (Bíblia §4.3) ----------------
        static EraBiomeThemeSO BuildThemeEra3(EraBiomeThemeSO era1)
        {
            var t = GetOrCreate<EraBiomeThemeSO>($"{E3}/THM_E3_Castle.asset");
            t.Id = 3;
            t.EraIndex = 3;
            t.AccentRune = Hex("#1F8A5B");          // esmeralda
            t.AmbientSky = Hex("#7F8FA6");
            t.AmbientEquator = Hex("#A7B3A0");
            t.AmbientGround = Hex("#3A3A2E");
            t.ShadowTint = t.AmbientSky * 0.6f; t.ShadowTint.a = 1f;
            t.CorruptionTint = Hex("#3B1E54");
            t.MainLightColor = Hex("#E6ECFF");
            t.MainLightIntensity = 1.0f;             // dia nublado
            t.MainLightEuler = new Vector3(45f, 135f, 0f);
            t.FogColor = Hex("#8E9AA8");             // névoa de floresta
            t.FogStart = 35f;
            t.FogEnd = 85f;
            if (t.TowerSkins == null || t.TowerSkins.Length != 4) t.TowerSkins = new TowerSkin[4];
            for (int i = 0; i < 4; i++) t.TowerSkins[i].Archetype = (TowerArchetype)i;
            CopyModelLinks(era1, t);
            if (t.Props == null || t.Props.Length == 0)
                t.Props = new[]
                {
                    new PropSet { SubBiomeName = "Costas Vikings", FirstChapter = 21, LastChapter = 22, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Rotas do Deserto", FirstChapter = 23, LastChapter = 23, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Florestas Francas", FirstChapter = 24, LastChapter = 25, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Estepes Mongóis", FirstChapter = 26, LastChapter = 27, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Cerco ao Castelo", FirstChapter = 28, LastChapter = 29, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Muralhas de Constantinopla", FirstChapter = 30, LastChapter = 30, Entries = new WeightedProp[0] },
                };
            EditorUtility.SetDirty(t);
            return t;
        }

        // ---------------- Inimigos da Idade Média ----------------
        static Dictionary<E, EnemyDataSO> BuildEnemiesEra3()
        {
            var d = new Dictionary<E, EnemyDataSO>();
            // Base: saqueador viking. Tropa leve.
            d[E.Raider] = Enemy("CRP_E3_Raider", 301, 75f, 5f, 0f, 2.2f, 10f, E3);
            d[E.Raider].Traits = EnemyTraits.Light;
            // Berserker: rápido e sem armadura (cap. 21)
            d[E.Berserker] = Enemy("CRP_E3_Berserker", 302, 130f, 0f, 0f, 2.8f, 20f, E3);
            // Saqueador das dunas: camuflado na areia (cap. 22)
            d[E.DuneRaider] = Enemy("CRP_E3_DuneRaider", 303, 110f, 10f, 0f, 2.3f, 10f, E3);
            d[E.DuneRaider].Traits = EnemyTraits.Camo | EnemyTraits.Light;
            // Corvo de guerra: voador frágil em bando (cap. 23)
            d[E.Crow] = Enemy("CRP_E3_Crow", 312, 60f, 0f, 0f, 2.4f, 5f, E3);
            d[E.Crow].Traits = EnemyTraits.Flying;
            // Soldado franco: escudo e cota de malha (cap. 24)
            d[E.ManAtArms] = Enemy("CRP_E3_ManAtArms", 304, 240f, 35f, 0f, 1.2f, 40f, E3);
            d[E.ManAtArms].Traits = EnemyTraits.Shield | EnemyTraits.Armored;
            // Cavaleiro: blindado E rápido (cap. 25)
            d[E.Knight] = Enemy("CRP_E3_Knight", 305, 340f, 60f, 0f, 2.0f, 80f, E3);
            d[E.Knight].Traits = EnemyTraits.Armored;
            // Arqueiro montado mongol: muito rápido (cap. 26)
            d[E.HorseArcher] = Enemy("CRP_E3_HorseArcher", 306, 140f, 10f, 10f, 3.0f, 30f, E3);
            // Arqueiro de longo alcance: resistente à magia (cap. 26–29)
            d[E.Archer] = Enemy("CRP_E3_Archer", 308, 160f, 10f, 30f, 1.6f, 20f, E3);
            d[E.Archer].Traits = EnemyTraits.MagicResist;
            // Rato da peste: frágil, regenera, vem aos montes (cap. 27)
            d[E.PlagueRat] = Enemy("CRP_E3_PlagueRat", 307, 35f, 0f, 0f, 2.6f, 5f, E3);
            d[E.PlagueRat].Traits = EnemyTraits.Regen | EnemyTraits.Light;
            d[E.PlagueRat].GoldOverride = 1;
            // Shinobi: camuflado e rápido (cap. 30)
            d[E.Shinobi] = Enemy("CRP_E3_Shinobi", 310, 150f, 10f, 20f, 2.6f, 10f, E3);
            d[E.Shinobi].Traits = EnemyTraits.Camo;
            // Camadas (BTD6): o aríete reforçado solta 3 soldados francos; a torre de cerco (o "dirigível" da era) solta
            // 2 aríetes, que soltam soldados.
            d[E.SiegeRam] = Layered(Enemy("CRP_E3_SiegeRam", 309, 600f, 70f, 0f, 0.6f, 120f, E3), d[E.ManAtArms], 3);
            d[E.SiegeRam].Traits = EnemyTraits.Fortified | EnemyTraits.Armored;
            d[E.SiegeRam].LeakWeight = 2;
            d[E.SiegeRam].GoldOverride = 40;
            d[E.SiegeTower] = Layered(Enemy("CRP_E3_SiegeTower", 311, 1800f, 40f, 0f, 0.5f, 200f, E3), d[E.SiegeRam], 2);
            d[E.SiegeTower].LeakWeight = 3;
            return d;
        }

        // ---------------- Chefes 210–300 (Bíblia §6.2) ----------------
        // Vidas já com −50% do robô de balanceamento (30/11), além do ChapterBossHpTune comum a todos os chefes.
        static BossDataSO[] BuildBossesEra3(Dictionary<E, EnemyDataSO> e) => new[]
        {
            BossAt(E3, "BOS_210_Drakkar", 10210, "Drakkar Viking", 1900f, 30f, 0f, 0.6f, EnemyTraits.None,
                   SummonHere(0.75f, e[E.Raider], 6), SummonHere(0.5f, e[E.Berserker], 4), SummonHere(0.25f, e[E.Raider], 8)),
            BossAt(E3, "BOS_220_DuneRaiders", 10220, "Saqueadores das Dunas", 1700f, 20f, 0f, 0.75f, EnemyTraits.Camo,
                   Summon(0.66f, e[E.DuneRaider], 6), Summon(0.33f, e[E.DuneRaider], 6)),
            BossAt(E3, "BOS_230_BlackKnights", 10230, "Cavaleiros Negros", 2200f, 90f, 0f, 0.6f, EnemyTraits.Armored,
                   Summon(0.5f, e[E.Knight], 2)),
            BossAt(E3, "BOS_240_SaxonShieldWall", 10240, "Muralha de Escudos Saxã", 2200f, 50f, 0f, 0.45f, EnemyTraits.Shield,
                   ShieldAt(0.75f, 0.3f), ShieldAt(0.5f, 0.3f), ShieldAt(0.25f, 0.3f)),
            BossAt(E3, "BOS_250_ShinobiClan", 10250, "Clã Shinobi", 1900f, 10f, 20f, 0.65f, EnemyTraits.Camo,
                   DashEvery(8f, 3f), Summon(0.5f, e[E.Shinobi], 4)),   // robô: com salto de 5 m a cada 6 s cruzava o mapa em 90 s
            BossAt(E3, "BOS_260_JinFortress", 10260, "Fortaleza Jin & Bestas de Cerco", 2700f, 60f, 20f, 0.4f, EnemyTraits.Armored,
                   StunEvery(9f, 2f), Summon(0.66f, e[E.SiegeRam], 1), Summon(0.33f, e[E.SiegeRam], 1)),
            BossAt(E3, "BOS_270_PlagueRats", 10270, "Ratos da Peste Negra", 1900f, 0f, 0f, 0.7f, EnemyTraits.Regen,
                   Summon(0.8f, e[E.PlagueRat], 15), Summon(0.6f, e[E.PlagueRat], 15), Summon(0.4f, e[E.PlagueRat], 15), Summon(0.2f, e[E.PlagueRat], 15)),
            BossAt(E3, "BOS_280_Longbowmen", 10280, "Arqueiros de Longo Alcance", 2000f, 20f, 40f, 0.55f, EnemyTraits.MagicResist,
                   StunEvery(7f, 1.5f), Summon(0.5f, e[E.Archer], 6)),
            BossAt(E3, "BOS_290_Trebuchet", 10290, "Trabuco Colossal", 3100f, 50f, 20f, 0.35f, EnemyTraits.Armored,
                   StunEvery(8f, 3f, 0.9f), ShieldAt(0.5f, 0.25f)),
            BossAt(E3, "BOS_300_GreatBombard", 10300, "A Grande Bombarda de Constantinopla", 4800f, 60f, 30f, 0.35f, EnemyTraits.Armored,
                   StunEvery(10f, 2.5f), ShieldAt(0.66f, 0.3f), SummonHere(0.5f, e[E.SiegeTower], 1), ShieldAt(0.33f, 0.3f)),
        };

        static BossPhase SummonHere(float at, EnemyDataSO who, int n) => new BossPhase { HpThreshold = at, Action = BossAction.SummonHere, SummonType = who, SummonCount = n };
        static BossPhase DashEvery(float every, float meters, float at = 1f) => new BossPhase { HpThreshold = at, Action = BossAction.Dash, Interval = every, Value = meters };

        // ---------------- Heróis 8–11 (Bíblia §5.3) ----------------
        static SkillDataSO Skill3(string file, int id, float cooldown, SkillTargeting targeting, float radius, float duration, params SkillEffect[] fx)
        {
            var s = GetOrCreate<SkillDataSO>($"{E3}/Heroes/{file}.asset");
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

        static HeroDataSO Hero3(string file, int id, int unlockLevel, int cost, float hp, float armor, float mr,
                                DamageType type, float damage, float interval, int hits, float mass, SkillDataSO skill,
                                SensitivityFlags sensitivity = SensitivityFlags.None)
        {
            var h = GetOrCreate<HeroDataSO>($"{E3}/Heroes/{file}.asset");
            h.Id = id;
            h.Era = 3;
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

        /// <summary>
        /// Al-Mu'allim — Tempestade Unificadora do Deserto (CD 30 s, mapa inteiro): por 4 s os inimigos param (chefes: −50%)
        /// e sofrem erosão. ⚠ Bíblia §8.1: representação anicônica (rosto nunca modelado), sem humor, sem combate corpo a corpo;
        /// consultoria cultural recomendada e Ponto em Aberto nº 2 (avaliar substituição) ainda em aberto.
        /// </summary>
        static HeroDataSO BuildAlMuallim() => Hero3("HER_08_AlMuallim", 8, 220, 300, 1100f, 15f, 30f, DamageType.Magical, 30f, 1.2f, 1, 30f,
            Skill3("SKL_08_UnifyingSandstorm", 8, 30f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.Confuse, Magnitude = 15f, Duration = 4f, BossMultiplier = 0f, WholeMap = 1 }),
            SensitivityFlags.Aniconic | SensitivityFlags.NoMeleeCombat | SensitivityFlags.NoHumor | SensitivityFlags.CulturalReview);

        /// <summary>Karolus — Carga dos Doze Paladinos (CD 20 s): golpe crítico em área e atordoamento de 3,5 s.</summary>
        static HeroDataSO BuildKarolus() => Hero3("HER_09_Karolus", 9, 240, 320, 1700f, 45f, 10f, DamageType.Physical, 60f, 1.2f, 1, 80f,
            Skill3("SKL_09_PaladinsCharge", 9, 20f, SkillTargeting.Point, 4f, 0f,
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 200f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Stun, DamageType = DamageType.Physical, Duration = 3.5f, BossMultiplier = 0.5f }));

        /// <summary>
        /// Temüjin — Horda dos Arqueiros Nômades (CD 18 s): flechas em chamas nos 6 inimigos mais adiantados do mapa
        /// (1 alvo + 5 saltos) e sangramento por 5 s.
        /// </summary>
        static HeroDataSO BuildTemujin() => Hero3("HER_10_Temujin", 10, 260, 320, 1300f, 25f, 10f, DamageType.Physical, 40f, 0.9f, 2, 80f,
            Skill3("SKL_10_NomadArcherHorde", 10, 18f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 160f, BossMultiplier = 1f, MaxTargets = 6, WholeMap = 1 },
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.True, Magnitude = 35f, Duration = 5f, BossMultiplier = 1f, MaxTargets = 6, WholeMap = 1 }));

        /// <summary>
        /// Jehanne — Estandarte da Fúria Divina (CD 22 s): por 8 s os campeões no raio atacam 100% mais rápido e o chão em
        /// volta queima com chamas sagradas.
        /// </summary>
        static HeroDataSO BuildJehanne() => Hero3("HER_11_Jehanne", 11, 280, 300, 1300f, 35f, 20f, DamageType.Magical, 35f, 1.0f, 1, 30f,
            Skill3("SKL_11_DivineFuryBanner", 11, 22f, SkillTargeting.Point, 5f, 8f,
                new SkillEffect { Type = EffectType.AttackSpeedBuff, Magnitude = 1f, Duration = 8f },
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.Magical, Magnitude = 35f, Duration = 8f, TickInterval = 0.5f, BossMultiplier = 1f }));
    }
}
