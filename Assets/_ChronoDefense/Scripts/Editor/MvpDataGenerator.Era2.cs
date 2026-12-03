// Era 2 — Antiguidade (fases 101–200). Bíblia §4.2 (tema e sub-biomas), §5.2 (heróis 3–7), §6.2 (chefes).
// Gerado junto com a Era 1 por Tools ▸ Chrono ▸ Gerar dados do MVP. Números PROVISÓRIOS: calibrar jogando.
// A vida dos inimigos e chefes já é multiplicada pela era (BalanceFormulas.EraHpFactor = 1,75 × 1,25) e o dano das
// torres pela potência da era (EraPower = 1,75): os valores-base abaixo ficam na mesma escala dos da Era 1.
using System.Collections.Generic;
using ChronoDefense.Core;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static partial class MvpDataGenerator
    {
        const string E2 = Root + "/E2";

        // ---------------- Sub-biomas (Bíblia §4.2): o chão procedural mais próximo de cada um ----------------
        static readonly GroundStyle[] Mesopotamia =
            { GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Meadow,
              GroundStyle.Savanna, GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] Egito =   // dunas e as margens férteis do Nilo
            { GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert, GroundStyle.Desert,
              GroundStyle.Meadow, GroundStyle.Desert, GroundStyle.Savanna, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] Grecia =  // mármore, oliveiras e encostas rochosas
            { GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Meadow,
              GroundStyle.Forest, GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Highland };
        static readonly GroundStyle[] Roma =    // estradas pavimentadas entre campos e bosques
            { GroundStyle.Meadow, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Savanna,
              GroundStyle.Forest, GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Meadow };
        static readonly GroundStyle[] Rodes =   // ilha: rocha, praia de areia e o porto do Colosso
            { GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Highland, GroundStyle.Desert,
              GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Highland };

        /// <summary>Capítulos 11–20. Índice = capítulo − 11. Cada um apresenta um inimigo e termina num chefe.</summary>
        public static readonly ChapterDef[] ChaptersEra2 =
        {
            new ChapterDef(E.Chariot, E.Spearman, E.Spearman, Mesopotamia),   // 11 · Lamassu Corrompido (Hammur-Abi)
            new ChapterDef(E.Scorpion, E.Chariot, E.Spearman, Mesopotamia),   // 12 · Escorpião-Rei & Múmias
            new ChapterDef(E.Mummy, E.Scorpion, E.Chariot, Egito),            // 13 · Hidra de Lerna (Trino Socrático)
            new ChapterDef(E.WarElephant, E.Mummy, E.Spearman, Egito),        // 14 · Esfinge
            new ChapterDef(E.Hoplite, E.Chariot, E.Scorpion, Grecia),         // 15 · Dario III & Elefantes (Alexandros)
            new ChapterDef(E.Harpy, E.Hoplite, E.WarElephant, Grecia),        // 16 · Elefantes de Aníbal
            new ChapterDef(E.Gaul, E.Hoplite, E.Harpy, Roma),                 // 17 · Hordas Gaulesas (Julius)
            new ChapterDef(E.Legionary, E.Gaul, E.Harpy, Roma),               // 18 · Revoada de Harpias
            new ChapterDef(E.Shade, E.Gaul, E.Spearman, Roma),                // 19 · Legião das Sombras (Yeshua); tropas leves: vez do Julius
            new ChapterDef(E.Testudo, E.Gaul, E.WarElephant, Rodes),          // 20 · Colosso de Rodes Corrompido
        };

        public static readonly string[] SubBiomesEra2 =
            { "Mesopotâmia", "Mesopotâmia", "Templos do Egito", "Templos do Egito", "Grécia", "Grécia",
              "Roma", "Roma", "Roma", "Colosso de Rodes" };

        /// <summary>Monta tema, inimigos, chefes, heróis 3–7 e as fases 101–200, e liga tudo à campanha.</summary>
        static void BuildEra2(CampaignSO campaign, EraBiomeThemeSO era1Theme, LevelLayoutSO[] layouts)
        {
            var theme = BuildThemeEra2(era1Theme);
            var enemies = BuildEnemiesEra2();
            var bosses = BuildBossesEra2(enemies);
            HeroDataSO[] heroes = { BuildHammurabi(), BuildTrino(), BuildAlexandros(), BuildJulius(), BuildYeshua() };

            var era = GetOrCreate<EraSO>($"{E2}/ERA_2_Antiquity.asset");
            era.Id = 2;
            era.EraIndex = 2;
            era.Theme = theme;
            if (era.Levels == null || era.Levels.Length != BalanceFormulas.LevelsPerEra)
                era.Levels = new LevelDataSO[BalanceFormulas.LevelsPerEra];

            for (int L = 101; L <= 200; L++)
            {
                int c = BalanceFormulas.ChapterOf(L), p = BalanceFormulas.ChapterPosition(L);
                int k = c - 11;
                ChapterDef ch = ChaptersEra2[k];
                bool bossLevel = p == 10;
                var level = GetOrCreate<LevelDataSO>($"{E2}/Levels/LVL_{L:000}.asset");
                level.GlobalIndex = L;
                level.Era = era;
                level.Layout = layouts[LayoutFor(L)];
                level.Biome = ch.Biomes[p - 1];
                level.Boss = bossLevel ? bosses[k] : null;
                level.Waves = bossLevel ? BuildChapterBossWaves(L, ch, enemies, bosses[k]) : BuildChapterWaves(L, ch, enemies);
                level.StartGoldOverride = -1;
                level.Lives = 20;
                // heróis resgatados nos chefes ímpares (Bíblia §2.2): 110, 130, 150, 170, 190
                level.UnlocksHero = bossLevel && (c % 2 == 1) ? heroes[(c - 11) / 2] : null;
                level.Rewards = default;
                EditorUtility.SetDirty(level);
                era.Levels[L - 101] = level;
            }
            EditorUtility.SetDirty(era);

            campaign.Eras[1] = era;
            for (int h = 0; h < heroes.Length; h++) campaign.Heroes[2 + h] = heroes[h];
        }

        // ---------------- Tema (Bíblia §4.2) ----------------
        static EraBiomeThemeSO BuildThemeEra2(EraBiomeThemeSO era1)
        {
            var t = GetOrCreate<EraBiomeThemeSO>($"{E2}/THM_E2_Desert.asset");
            t.Id = 2;
            t.EraIndex = 2;
            t.AccentRune = Hex("#2E4A9E");          // lápis-lazúli
            t.AmbientSky = Hex("#9FC4E8");
            t.AmbientEquator = Hex("#F0D9A8");
            t.AmbientGround = Hex("#8A6A40");
            t.ShadowTint = t.AmbientSky * 0.6f; t.ShadowTint.a = 1f;
            t.CorruptionTint = Hex("#3B1E54");
            t.MainLightColor = Hex("#FFE8B8");
            t.MainLightIntensity = 1.3f;             // sol forte
            t.MainLightEuler = new Vector3(62f, 135f, 0f);   // meio-dia: sombras curtas
            t.FogColor = Hex("#F2DDB0");             // poeira dourada
            t.FogStart = 40f;
            t.FogEnd = 90f;
            if (t.TowerSkins == null || t.TowerSkins.Length != 4) t.TowerSkins = new TowerSkin[4];
            for (int i = 0; i < 4; i++) t.TowerSkins[i].Archetype = (TowerArchetype)i;
            CopyModelLinks(era1, t);
            if (t.Props == null || t.Props.Length == 0)
                t.Props = new[]
                {
                    new PropSet { SubBiomeName = "Mesopotâmia", FirstChapter = 11, LastChapter = 12, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Templos do Egito", FirstChapter = 13, LastChapter = 14, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Grécia", FirstChapter = 15, LastChapter = 16, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Roma", FirstChapter = 17, LastChapter = 19, Entries = new WeightedProp[0] },
                    new PropSet { SubBiomeName = "Colosso de Rodes", FirstChapter = 20, LastChapter = 20, Entries = new WeightedProp[0] },
                };
            EditorUtility.SetDirty(t);
            return t;
        }

        /// <summary>
        /// Até a Era 2 ganhar torres, pedestal e núcleo próprios, usa os modelos da Era 1 (só preenche o que está vazio).
        /// A caverna do Krog (Portal) não vem junto: não faz sentido no deserto.
        /// </summary>
        public static void CopyModelLinks(EraBiomeThemeSO from, EraBiomeThemeSO to)
        {
            if (from == null || to == null) return;
            if (!Valid(to.Pedestal)) to.Pedestal = from.Pedestal;
            if (!Valid(to.Core)) to.Core = from.Core;
            if (from.TowerSkins != null)
                for (int i = 0; i < to.TowerSkins.Length && i < from.TowerSkins.Length; i++)
                    if (!Valid(to.TowerSkins[i].BaseL1)) to.TowerSkins[i].BaseL1 = from.TowerSkins[i].BaseL1;
        }

        static bool Valid(UnityEngine.AddressableAssets.AssetReferenceGameObject r) => r != null && r.RuntimeKeyIsValid();

        // ---------------- Inimigos da Antiguidade (Bíblia §6.1) ----------------
        static Dictionary<E, EnemyDataSO> BuildEnemiesEra2()
        {
            var d = new Dictionary<E, EnemyDataSO>();
            // Base: o "lobo" da Antiguidade. Tropa leve: o Veni, Vidi, Vici do Julius elimina na hora.
            d[E.Spearman] = Enemy("CRP_E2_Spearman", 201, 70f, 5f, 0f, 2.2f, 10f, E2);
            d[E.Spearman].Traits = EnemyTraits.Light;
            // Carro de guerra assírio: rápido e com um pouco de armadura (cap. 11)
            d[E.Chariot] = Enemy("CRP_E2_Chariot", 202, 150f, 15f, 0f, 2.9f, 40f, E2);
            // Escorpião gigante: enterra-se na areia (camuflado), carapaça dura (cap. 12)
            d[E.Scorpion] = Enemy("CRP_E2_Scorpion", 203, 130f, 30f, 0f, 1.8f, 20f, E2);
            d[E.Scorpion].Traits = EnemyTraits.Camo | EnemyTraits.Armored;
            // Múmia do templo: morto-vivo que regenera (cap. 13). Yeshua dissolve.
            d[E.Mummy] = Enemy("CRP_E2_Mummy", 204, 240f, 0f, 20f, 1.2f, 30f, E2);
            d[E.Mummy].Traits = EnemyTraits.Undead | EnemyTraits.Regen;
            // Hoplita: falange com escudo de bronze (cap. 15)
            d[E.Hoplite] = Enemy("CRP_E2_Hoplite", 205, 260f, 50f, 0f, 1.1f, 40f, E2);
            d[E.Hoplite].Traits = EnemyTraits.Shield | EnemyTraits.Armored;
            // Harpia: voadora (cap. 16)
            d[E.Harpy] = Enemy("CRP_E2_Harpy", 206, 110f, 0f, 15f, 2.1f, 20f, E2);
            d[E.Harpy].Traits = EnemyTraits.Flying;
            // Guerreiro gaulês: rápido, em bandos (cap. 17). Tropa leve.
            d[E.Gaul] = Enemy("CRP_E2_Gaul", 207, 85f, 0f, 0f, 3.0f, 10f, E2);
            d[E.Gaul].Traits = EnemyTraits.Light;
            // Legionário: armadura segmentada (cap. 18)
            d[E.Legionary] = Enemy("CRP_E2_Legionary", 208, 320f, 45f, 0f, 1.2f, 40f, E2);
            d[E.Legionary].Traits = EnemyTraits.Armored;
            // Sombra do Vale: camuflada, morta-viva e das Sombras (cap. 19). Yeshua dissolve.
            d[E.Shade] = Enemy("CRP_E2_Shade", 211, 120f, 0f, 20f, 1.45f, 10f, E2);   // robô: 150 / 1,6 m/s vazava inteira no cap. 19
            d[E.Shade].Traits = EnemyTraits.Camo | EnemyTraits.Undead | EnemyTraits.Shadow;
            // Camadas (BTD6): o Elefante de Guerra é o "dirigível" da Antiguidade — ao cair, solta 2 carros de guerra.
            d[E.WarElephant] = Layered(Enemy("CRP_E2_WarElephant", 210, 1500f, 30f, 0f, 0.6f, 200f, E2), d[E.Chariot], 2);
            d[E.WarElephant].LeakWeight = 2;
            // Testudo (tartaruga romana): reforçada, solta 4 legionários quando o casco de escudos quebra (cap. 20)
            d[E.Testudo] = Layered(Enemy("CRP_E2_Testudo", 209, 500f, 60f, 0f, 0.8f, 120f, E2), d[E.Legionary], 4);
            d[E.Testudo].Traits = EnemyTraits.Fortified | EnemyTraits.Armored;
            d[E.Testudo].LeakWeight = 2;
            d[E.Testudo].GoldOverride = 40;
            return d;
        }

        // ---------------- Chefes 110–200 (Bíblia §6.2) ----------------
        // Vidas já com -25% do robô de balanceamento (30/11), além do ChapterBossHpTune comum a todos os chefes.
        static BossDataSO[] BuildBossesEra2(Dictionary<E, EnemyDataSO> e) => new[]
        {
            BossAt(E2, "BOS_110_Lamassu", 10110, "Lamassu Corrompido", 2900f, 30f, 20f, 0.65f, EnemyTraits.Flying,
                   ShieldAt(0.66f, 0.3f), ShieldAt(0.33f, 0.3f)),
            BossAt(E2, "BOS_120_ScorpionKing", 10120, "Escorpião-Rei & Múmias do Templo", 3200f, 50f, 0f, 0.6f, EnemyTraits.None,
                   Summon(0.75f, e[E.Mummy], 4), Summon(0.5f, e[E.Scorpion], 4), Summon(0.25f, e[E.Mummy], 4)),
            BossAt(E2, "BOS_130_Hydra", 10130, "Hidra de Lerna", 4400f, 20f, 0f, 0.5f, EnemyTraits.None,
                   RegenBelow(1f, 3f, 0.02f), RegenBelow(0.5f, 3f, 0.02f)),   // as cabeças voltam: mais rápido depois da metade
            BossAt(E2, "BOS_140_Sphinx", 10140, "Esfinge", 4200f, 20f, 85f, 0.55f, EnemyTraits.MagicResist,
                   ShieldAt(0.5f, 0.25f)),
            BossAt(E2, "BOS_150_DariusIII", 10150, "Dario III & Elefantes de Guerra", 4800f, 60f, 0f, 0.5f, EnemyTraits.Armored,
                   StunEvery(10f, 2f), Summon(0.66f, e[E.WarElephant], 1), Summon(0.33f, e[E.WarElephant], 1)),
            BossAt(E2, "BOS_160_HannibalElephants", 10160, "Elefantes de Aníbal", 4900f, 40f, 0f, 0.75f, EnemyTraits.None,
                   Summon(0.75f, e[E.Chariot], 4), Summon(0.5f, e[E.WarElephant], 1), Summon(0.25f, e[E.Chariot], 4)),
            BossAt(E2, "BOS_170_GaulHordes", 10170, "Hordas Gaulesas", 4200f, 10f, 0f, 0.7f, EnemyTraits.None,
                   Summon(0.8f, e[E.Gaul], 12), Summon(0.6f, e[E.Gaul], 12), Summon(0.4f, e[E.Gaul], 12), Summon(0.2f, e[E.Gaul], 12)),
            BossAt(E2, "BOS_180_HarpyFlock", 10180, "Revoada de Harpias", 3800f, 0f, 30f, 0.9f, EnemyTraits.Flying,
                   Summon(0.75f, e[E.Harpy], 6), Summon(0.5f, e[E.Harpy], 6), Summon(0.25f, e[E.Harpy], 6)),
            BossAt(E2, "BOS_190_ShadowLegion", 10190, "Legião das Sombras do Vale", 5100f, 40f, 0f, 0.55f, EnemyTraits.Undead | EnemyTraits.Shadow,
                   ShieldAt(0.66f, 0.3f), Summon(0.5f, e[E.Shade], 6), ShieldAt(0.33f, 0.3f)),
            BossAt(E2, "BOS_200_ColossusRhodes", 10200, "Colosso de Rodes Corrompido", 8500f, 50f, 30f, 0.35f, EnemyTraits.None,
                   StunEvery(10f, 2.5f), Summon(0.66f, e[E.Testudo], 1), RegenBelow(0.33f, 5f, 0.015f), Summon(0.33f, e[E.Legionary], 4)),   // robô: 2 testudos + 6 legionários derrubavam o Núcleo
        };

        // ---------------- Heróis 3–7 (Bíblia §5.2) ----------------
        static SkillDataSO Skill(string file, int id, float cooldown, SkillTargeting targeting, float radius, float duration, params SkillEffect[] fx)
        {
            var s = GetOrCreate<SkillDataSO>($"{E2}/Heroes/{file}.asset");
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

        static HeroDataSO Hero(string file, int id, int unlockLevel, int cost, float hp, float armor, float mr,
                               DamageType type, float damage, float interval, int hits, float mass, SkillDataSO skill,
                               SensitivityFlags sensitivity = SensitivityFlags.None)
        {
            var h = GetOrCreate<HeroDataSO>($"{E2}/Heroes/{file}.asset");
            h.Id = id;
            h.Era = 2;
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
        /// Hammur-Abi — Código Retributivo (CD 20 s). PROV: a reciprocidade vira "quem está no setor marcado sofre +60% de
        /// dano por 6 s, e a onda inteira leva um golpe de dano verdadeiro". A devolução exata de 200% do dano causado
        /// pelos inimigos fica para quando inimigos atacarem torres (Era 3+).
        /// </summary>
        static HeroDataSO BuildHammurabi() => Hero("HER_03_Hammurabi", 3, 110, 260, 1100f, 25f, 10f, DamageType.Magical, 40f, 1.3f, 1, 30f,
            Skill("SKL_03_RetributiveCode", 3, 20f, SkillTargeting.Point, 3f, 6f,
                new SkillEffect { Type = EffectType.Vulnerability, Magnitude = 0.6f, Duration = 6f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.True, Magnitude = 60f, BossMultiplier = 1f, WholeMap = 1 }));

        /// <summary>Trino Socrático — Dilema Socrático (CD 18 s): confusos por 5 s (param e brigam); chefes só ficam lentos.</summary>
        static HeroDataSO BuildTrino() => Hero("HER_04_TrinoSocratico", 4, 130, 280, 1000f, 10f, 25f, DamageType.Magical, 22f, 1.1f, 3, 30f,
            Skill("SKL_04_SocraticDilemma", 4, 18f, SkillTargeting.Point, 3.5f, 0f,
                new SkillEffect { Type = EffectType.Confuse, Magnitude = 12f, Duration = 5f, BossMultiplier = 0f }));

        /// <summary>Alexandros — Falange de Sarissas (CD 22 s): empurra 8 m (chefes 2 m) e tira 50% da armadura física por 6 s.</summary>
        static HeroDataSO BuildAlexandros() => Hero("HER_05_Alexandros", 5, 150, 300, 1400f, 35f, 0f, DamageType.Physical, 55f, 1.1f, 1, 80f,
            Skill("SKL_05_SarissaPhalanx", 5, 22f, SkillTargeting.Point, 4f, 0f,
                new SkillEffect { Type = EffectType.Knockback, Magnitude = 8f, BossMultiplier = 0.25f },
                new SkillEffect { Type = EffectType.Shred, DamageType = DamageType.Physical, Magnitude = 0.5f, Duration = 6f, BossMultiplier = 1f }));

        /// <summary>Julius — Veni, Vidi, Vici (CD 20 s): tropas leves somem, bombardeio na zona e -40% de armadura por 8 s.</summary>
        static HeroDataSO BuildJulius() => Hero("HER_06_Julius", 6, 170, 300, 1200f, 30f, 0f, DamageType.Physical, 40f, 1.0f, 1, 30f,
            Skill("SKL_06_VeniVidiVici", 6, 20f, SkillTargeting.Point, 3.5f, 0f,
                new SkillEffect { Type = EffectType.Execute, RequiresTraits = EnemyTraits.Light, Magnitude = 0f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Damage, DamageType = DamageType.Physical, Magnitude = 150f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.Shred, DamageType = DamageType.Physical, Magnitude = 0.4f, Duration = 8f, BossMultiplier = 1f }));

        /// <summary>
        /// Yeshua — Purificação Radiante (CD 25 s, mapa inteiro): dissolve mortos-vivos e sombras (chefes perdem 30% da vida
        /// máxima) e devolve 5 vidas ao Núcleo. Sem ataque básico: papel só protetor (Bíblia §8, revisão obrigatória).
        /// </summary>
        static HeroDataSO BuildYeshua() => Hero("HER_07_Yeshua", 7, 190, 280, 1000f, 20f, 20f, DamageType.Magical, 0f, 1.0f, 1, 30f,
            Skill("SKL_07_RadiantPurification", 7, 25f, SkillTargeting.Global, 0f, 0f,
                new SkillEffect { Type = EffectType.Execute, RequiresTraits = EnemyTraits.Undead | EnemyTraits.Shadow, Magnitude = 0.3f, BossMultiplier = 1f },
                new SkillEffect { Type = EffectType.HealCore, Magnitude = 5f }),
            SensitivityFlags.CulturalReview | SensitivityFlags.NoMeleeCombat | SensitivityFlags.NoHumor);
    }
}
