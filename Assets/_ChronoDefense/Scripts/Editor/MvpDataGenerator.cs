// Gera os dados do MVP (GDD §15): Era 1, Capítulo 1 (níveis 1–10), chefe Mamute-Lanudo Alfa no Covil do Krog.
// Menu: Tools ▸ Chrono ▸ Gerar dados do MVP. Reexecutável: atualiza os assets existentes
// no lugar (mantém GUIDs e referências).
//
// Origem dos valores:
//  - Exatos do GDD: creeps (§9.2), chefe (§8.4, §9.2), torres (§7.1, §7.3), Krog (§6.2), ondas da Fase 10 (§9.2).
//  - Exatos da Bíblia: paleta e iluminação da Tundra (§4.1), largura de caminho (§3.5).
//  - PROVISÓRIOS (marcados "PROV"): layout, ondas das fases 1–9, intervalos de spawn, ShadowTint,
//    velocidade do Caçador Corrompido. A calibrar no simulador (GDD §14.3).
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static partial class MvpDataGenerator
    {
        const string Root = "Assets/_ChronoDefense/Data";
        const string E1 = Root + "/E1";

        // ---------------- Layouts da Era 1 no modelo "Prado" (GDD §10.7, 27/11) ----------------
        // Plano XZ em metros, +Z = topo da tela. Caminho de 3,5 m, SEM cruzamentos, ≥ 6,5 m entre eixos de trechos
        // vizinhos. Sem bases: o primeiro e o último ponto ficam ≥ 8 m FORA do quadro (inimigos entram por uma
        // borda e saem por outra). Quadro = pontos internos do caminho + 4,5 m (FrameMargin).
        public readonly struct LayoutDef
        {
            public readonly string File, Name;
            public readonly int Id;
            public readonly Vector3[] Path, Spots;
            public LayoutDef(string file, int id, string name, Vector3[] path, Vector3[] spots)
            { File = file; Id = id; Name = name; Path = path; Spots = spots; }
            public Bounds Frame => FrameBounds(Path);
        }

        public static readonly LayoutDef[] Layouts =
        {
            // Vale do Rio (era "Vale Gelado") — fases 1–2, mata: S largo e simples (onboarding)
            new LayoutDef("LAY_E1_A_ValeGelado", 111, "Vale do Rio",
                new[]
                {
                    new Vector3(-36f, 0f, 12f),
                    new Vector3(18f, 0f, 12f),
                    new Vector3(18f, 0f, 0f),
                    new Vector3(-18f, 0f, 0f),
                    new Vector3(-18f, 0f, -12f),
                    new Vector3(36f, 0f, -12f),
                },
                new[] { new Vector3(12.8f, 0f, 6.3f), new Vector3(-12.7f, 0f, -5.7f), new Vector3(14.3f, 0f, -5.2f), new Vector3(7.3f, 0f, -5.2f), new Vector3(5.3f, 0f, 6.8f), new Vector3(-1.7f, 0f, 6.8f), new Vector3(-2.2f, 0f, -5.2f), new Vector3(-9.2f, 0f, 5.3f) }),
            // Trilha dos Lobos — fases 3–4: zigue-zague vertical, entra no topo e sai embaixo
            new LayoutDef("LAY_E1_B_TrilhaDosLobos", 112, "Trilha dos Lobos",
                new[]
                {
                    new Vector3(-18f, 0f, 30f),
                    new Vector3(-18f, 0f, -14f),
                    new Vector3(-9f, 0f, -14f),
                    new Vector3(-9f, 0f, 14f),
                    new Vector3(0f, 0f, 14f),
                    new Vector3(0f, 0f, -14f),
                    new Vector3(9f, 0f, -14f),
                    new Vector3(9f, 0f, 14f),
                    new Vector3(18f, 0f, 14f),
                    new Vector3(18f, 0f, -30f),
                },
                new[] { new Vector3(13.8f, 0f, 7.8f), new Vector3(4.8f, 0f, -7.2f), new Vector3(-4.2f, 0f, 7.8f), new Vector3(-13.2f, 0f, -7.2f), new Vector3(5.8f, 0f, 7.8f), new Vector3(-3.2f, 0f, -8.7f), new Vector3(14.3f, 0f, 0.3f), new Vector3(13.8f, 0f, -6.7f) }),
            // Pedras Erguidas (era "Lago Congelado") — fases 5–6, savana: serpentina com entrada e saída à direita
            new LayoutDef("LAY_E1_C_LagoCongelado", 113, "Pedras Erguidas",
                new[]
                {
                    new Vector3(36f, 0f, 14f),
                    new Vector3(-18f, 0f, 14f),
                    new Vector3(-18f, 0f, 4f),
                    new Vector3(18f, 0f, 4f),
                    new Vector3(18f, 0f, -6f),
                    new Vector3(-18f, 0f, -6f),
                    new Vector3(-18f, 0f, -16f),
                    new Vector3(36f, 0f, -16f),
                },
                new[] { new Vector3(12.3f, 0f, -0.7f), new Vector3(-11.7f, 0f, 9.8f), new Vector3(-11.7f, 0f, -10.2f), new Vector3(15.3f, 0f, 8.8f), new Vector3(15.3f, 0f, -10.7f), new Vector3(8.3f, 0f, 10.3f), new Vector3(8.3f, 0f, -11.2f), new Vector3(5.3f, 0f, 0.3f) }),
            // Desfiladeiro — fases 7–9: o traçado do mapa-modelo "Prado"
            new LayoutDef("LAY_E1_D_Desfiladeiro", 114, "Desfiladeiro",
                new[]
                {
                    new Vector3(-34f, 0f, 4.5f),
                    new Vector3(-13.75f, 0f, 4.5f),
                    new Vector3(-13.75f, 0f, 15.5f),
                    new Vector3(0f, 0f, 15.5f),
                    new Vector3(0f, 0f, -3f),
                    new Vector3(11.25f, 0f, -3f),
                    new Vector3(11.25f, 0f, 8.5f),
                    new Vector3(20.5f, 0f, 8.5f),
                    new Vector3(20.5f, 0f, -9.5f),
                    new Vector3(-19.5f, 0f, -9.5f),
                    new Vector3(-19.5f, 0f, -17f),
                    new Vector3(-3.75f, 0f, -17f),
                    new Vector3(-3.75f, 0f, -30f),
                },
                new[] { new Vector3(16.3f, 0f, 2.3f), new Vector3(-12.7f, 0f, -13.2f), new Vector3(6.3f, 0f, 2.8f), new Vector3(14.3f, 0f, -4.7f), new Vector3(6.8f, 0f, -6.2f), new Vector3(-6.7f, 0f, 11.8f), new Vector3(-5.7f, 0f, -13.2f), new Vector3(-0.2f, 0f, -6.2f) }),
            // Covil do Krog — fase 10 (chefe): serpentina longa, entra à direita e sai à esquerda
            new LayoutDef("LAY_E1_E_CovilDoKrog", 115, "Covil do Krog",
                new[]
                {
                    new Vector3(36f, 0f, 16f),
                    new Vector3(-18f, 0f, 16f),
                    new Vector3(-18f, 0f, 6f),
                    new Vector3(18f, 0f, 6f),
                    new Vector3(18f, 0f, -4f),
                    new Vector3(-18f, 0f, -4f),
                    new Vector3(-18f, 0f, -14f),
                    new Vector3(-36f, 0f, -14f),
                },
                new[] { new Vector3(12.3f, 0f, 1.3f), new Vector3(-11.7f, 0f, 11.8f), new Vector3(15.3f, 0f, 10.8f), new Vector3(8.3f, 0f, 12.3f), new Vector3(5.3f, 0f, 2.3f), new Vector3(1.3f, 0f, 10.3f), new Vector3(-1.7f, 0f, 0.8f), new Vector3(-8.7f, 0f, 1.8f) }),
        };

        /// <summary>Layout de cada fase 1–10 (índice em <see cref="Layouts"/>).</summary>
        public static readonly int[] LevelLayout = { 0, 0, 1, 1, 2, 2, 3, 3, 3, 4 };
        /// <summary>
        /// Bioma de cada fase, seguindo a estrada do mapa da saga (27/11): rio e aldeia em mata fechada (1–4),
        /// quase deserto depois das pedras erguidas (5–7), areia do portão azul (8), planalto rochoso (9) e neve no covil (10).
        /// </summary>
        public static readonly GroundStyle[] LevelBiome =
        {
            GroundStyle.Forest, GroundStyle.Forest, GroundStyle.Forest, GroundStyle.Forest,
            GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Savanna,
            GroundStyle.Desert, GroundStyle.Highland, GroundStyle.Tundra,
        };

        /// <summary>Fase 1 (compatibilidade com testes e ferramentas antigas).</summary>
        public static Vector3[] PathPolyline => Layouts[0].Path;
        public static Vector3[] Pedestals => Layouts[0].Spots;

        public const float PathWidth = 3.5f;         // GDD §10.7: todos os mapas novos
        public const float CommonPathWidth = PathWidth;
        public const float BossPathWidth = PathWidth;
        public const float FrameMargin = 4.5f;       // meia pista + uma unidade
        public const float OffscreenMin = 8f;        // entrada/saída além da borda
        public const float MinSegmentGap = 6.5f;     // entre eixos de trechos não vizinhos
        public const float PedestalRadius = 1.3f;    // = CombatSimulation.FootprintRadius (base da unidade)
        public const float MinEdgeClearance = 0f;    // base inteira fora da pista

        /// <summary>Quadro do mapa: caixa dos pontos internos do caminho + FrameMargin; altura 1 m (sem arte alta).</summary>
        public static Bounds FrameBounds(Vector3[] path)
        {
            var b = new Bounds(path[1], Vector3.zero);
            for (int i = 2; i < path.Length - 1; i++) b.Encapsulate(path[i]);
            b.Expand(new Vector3(2f * FrameMargin, 0f, 2f * FrameMargin));
            b.center = new Vector3(b.center.x, 0.5f, b.center.z);
            b.size = new Vector3(b.size.x, 1f, b.size.z);
            return b;
        }

        /// <summary>Menor distância entre eixos de trechos não vizinhos (detecta cruzamentos: 0).</summary>
        public static float MinGapBetweenSegments(Vector3[] path)
        {
            float best = float.MaxValue;
            for (int i = 0; i < path.Length - 1; i++)
                for (int j = i + 2; j < path.Length - 1; j++)
                    for (int k = 0; k <= 50; k++)
                    {
                        Vector3 p = Vector3.Lerp(path[i], path[i + 1], k / 50f);
                        best = Mathf.Min(best, DistanceToSegment(p, path[j], path[j + 1]));
                    }
            return best;
        }

        public static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector2 pp = new Vector2(p.x, p.z), aa = new Vector2(a.x, a.z), ab = new Vector2(b.x - a.x, b.z - a.z);
            float t = Mathf.Clamp01(Vector2.Dot(pp - aa, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            return Vector2.Distance(pp, aa + ab * t);
        }

        /// <summary>Quanto um ponto está fora do quadro (≤ 0 = dentro).</summary>
        public static float OutsideBy(Bounds frame, Vector3 p) =>
            Mathf.Max(Mathf.Max(frame.min.x - p.x, p.x - frame.max.x), Mathf.Max(frame.min.z - p.z, p.z - frame.max.z));

        /// <summary>Menor folga entre a borda de um pedestal e a borda do caminho.</summary>
        public static float MinPedestalClearance(Vector3[] path, Vector3[] pedestals, float pathWidth)
        {
            float min = float.MaxValue;
            for (int i = 0; i < pedestals.Length; i++)
            {
                Vector2 p = new Vector2(pedestals[i].x, pedestals[i].z);
                for (int s = 0; s < path.Length - 1; s++)
                {
                    Vector2 a = new Vector2(path[s].x, path[s].z), b = new Vector2(path[s + 1].x, path[s + 1].z);
                    Vector2 ab = b - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                    float d = Vector2.Distance(p, a + ab * t) - pathWidth * 0.5f - PedestalRadius;
                    if (d < min) min = d;
                }
            }
            return min;
        }

        /// <summary>
        /// Alcance mínimo de qualquer unidade de pedestal: do centro do pedestal até a borda OPOSTA do caminho
        /// mais próximo (o chão do outro lado da rua), com a largura do caminho de chefe. Neste layout: 6 + 1,75 = 7,75 m.
        /// </summary>
        public static float RequiredReach(Vector3[] path, Vector3[] pedestals, float pathWidth)
        {
            float worst = 0f;
            for (int i = 0; i < pedestals.Length; i++)
            {
                Vector2 p = new Vector2(pedestals[i].x, pedestals[i].z);
                float nearest = float.MaxValue;
                for (int s = 0; s < path.Length - 1; s++)
                {
                    Vector2 a = new Vector2(path[s].x, path[s].z), b = new Vector2(path[s + 1].x, path[s + 1].z);
                    Vector2 ab = b - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                    nearest = Mathf.Min(nearest, Vector2.Distance(p, a + ab * t));
                }
                worst = Mathf.Max(worst, nearest + pathWidth * 0.5f);
            }
            return worst;
        }

        // Alcances base (m). Regra: >= RequiredReach (tudo no pedestal alcança o outro lado do caminho).
        // Antes: Lançador 4,5 · Alquimista 5,0 · Guarda 2,0 · Krog 1,5 (corpo a corpo, alcance real 3,5 pela guarda);
        // depois 6,0 para o layout antigo (5,75 m). Layout atual exige 7,75 m → 8,0.
        public static readonly float[] TowerBaseRange = { 8.0f, 8.0f, 8.0f, 8.0f };   // Atirador, Lançador, Alquimista, Guarda
        public const float KrogAttackRange = 8.0f;                                     // lança arremessada (vira atacante à distância)

        // ---------------- Fase de teste visual "Prado" (26/11, proporções do BTD6) ----------------
        // Caminho de 3,5 m, traçado próprio e SEM cruzamentos (o flow field, GDD §4.3, faria os inimigos
        // cortarem caminho onde a estrada passa por cima dela mesma). Estilo BTD6: sem caverna nem Núcleo; o
        // caminho começa fora da borda esquerda e termina fora da borda de baixo. O quadro (TestBounds) encosta
        // no caminho: 4,5 m além do eixo = meia pista + espaço para uma unidade.
        public static readonly Vector3[] TestPath =
        {
            new Vector3(-34f,    0f,   4.5f),   // fora da tela (entrada pela borda esquerda)
            new Vector3(-13.75f, 0f,   4.5f),
            new Vector3(-13.75f, 0f,  15.5f),
            new Vector3(  0f,    0f,  15.5f),
            new Vector3(  0f,    0f,  -3f),
            new Vector3( 11.25f, 0f,  -3f),
            new Vector3( 11.25f, 0f,   8.5f),
            new Vector3( 20.5f,  0f,   8.5f),
            new Vector3( 20.5f,  0f,  -9.5f),
            new Vector3(-19.5f,  0f,  -9.5f),
            new Vector3(-19.5f,  0f, -17f),
            new Vector3( -3.75f, 0f, -17f),
            new Vector3( -3.75f, 0f, -30f),     // fora da tela (saída pela borda de baixo)
        };
        /// <summary>Pontos sugeridos (invisíveis; o jogador constrói em qualquer chão livre).</summary>
        public static readonly Vector3[] TestSpots =
        {
            new Vector3(-6.9f, 0f, 10f), new Vector3(5.6f, 0f, 3f), new Vector3(15.9f, 0f, 0f),
            new Vector3(-10f, 0f, -13f), new Vector3(-19f, 0f, 11f), new Vector3(6f, 0f, 12f),
        };
        /// <summary>x −24…25 · z −21,5…20 (49 × 41,5 m): eixo do caminho + 4,5 m. Altura 1 m (sem arte alta).</summary>
        public static readonly Bounds TestBounds = new Bounds(new Vector3(0.5f, 0.5f, -0.75f), new Vector3(49f, 1f, 41.5f));
        const string TestLevelPath = E1 + "/Levels/LVL_TEST_Prado.asset";

        [MenuItem("Tools/Chrono/Fase de teste visual (estilo BTD6)")]
        public static void GenerateVisualTest()
        {
            var era = AssetDatabase.LoadAssetAtPath<EraSO>($"{E1}/ERA_1_PreHistory.asset");
            var source = AssetDatabase.LoadAssetAtPath<LevelDataSO>($"{E1}/Levels/LVL_003.asset");
            if (era == null || source == null)
            {
                Generate();
                era = AssetDatabase.LoadAssetAtPath<EraSO>($"{E1}/ERA_1_PreHistory.asset");
                source = AssetDatabase.LoadAssetAtPath<LevelDataSO>($"{E1}/Levels/LVL_003.asset");
            }

            var l = GetOrCreate<LevelLayoutSO>($"{E1}/Layouts/LAY_TEST_Prado.asset");
            l.Id = 900;
            l.DisplayName = "Prado (teste)";
            l.PathPolyline = (Vector3[])TestPath.Clone();
            l.PathWidth = BossPathWidth;
            l.Pedestals = (Vector3[])TestSpots.Clone();
            l.LairPosition = TestPath[0];
            l.CorePosition = TestPath[TestPath.Length - 1];
            l.CameraBounds = TestBounds;
            l.ShowLairAndCore = false;
            l.Ground = GroundStyle.Meadow;       // o "Prado" guarda o acabamento verde do teste
            EditorUtility.SetDirty(l);

            var level = GetOrCreate<LevelDataSO>(TestLevelPath);
            level.GlobalIndex = 31;              // capítulo 4: as 4 torres liberadas para avaliar a loja inteira
            level.Era = era;
            level.Layout = l;
            level.Waves = source.Waves;          // ondas da fase 3 (lobos e tigres)
            level.Boss = null;
            level.StartGoldOverride = 650;       // como o início do BTD6
            level.Lives = 20;                    // padrão do jogo (GDD §1.2); 150 deixava a fase sem risco
            level.UnlocksHero = null;
            level.Rewards = default;
            EditorUtility.SetDirty(level);
            AssetDatabase.SaveAssets();
            UseLevelInOpenScene(level);
        }

        [MenuItem("Tools/Chrono/Voltar para a Fase 10 (chefe)")]
        public static void UseLevel10() => UseLevelInOpenScene(AssetDatabase.LoadAssetAtPath<LevelDataSO>($"{E1}/Levels/LVL_010.asset"));

        static void UseLevelInOpenScene(LevelDataSO level)
        {
            var game = Object.FindAnyObjectByType<ChronoDefense.Core.GameBootstrap>();
            if (game == null || level == null)
            {
                Debug.LogWarning("[MVP] Abra a cena Assets/_ChronoDefense/Scenes/Gameplay.unity e rode o menu de novo.");
                return;
            }
            Undo.RecordObject(game, "Trocar fase");
            game.Level = level;
            EditorUtility.SetDirty(game);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
            Debug.Log($"[MVP] Cena Gameplay agora abre {level.name}. Aperte Play.");
        }

        // ---------------- Ondas da Fase 10 (GDD §9.2, exato) ----------------
        public enum E
        {
            Wolf, Tiger, Rhino, Mammoth, Alpha, Giant, ArmoredRhino, Locust, SnowTiger, TerrorBird, Glyptodon, Hyena,
            // Era 2 — Antiguidade (MvpDataGenerator.Era2.cs)
            Spearman, Chariot, Scorpion, Mummy, Hoplite, Harpy, Gaul, Legionary, Testudo, WarElephant, Shade,
            // Era 3 — Idade Média (MvpDataGenerator.Era3.cs)
            Raider, Berserker, DuneRaider, Crow, ManAtArms, Knight, HorseArcher, PlagueRat, Archer, SiegeRam, SiegeTower, Shinobi,
            // Era 4 — Idade Moderna (MvpDataGenerator.Era4.cs)
            Pikeman, Censor, Musketeer, Pirate, Ornithopter, Homunculus, ClockworkSoldier, BronzeGolem, SteamCrawler, CannonCart, Galleon,
            // Era 5 — Contemporânea & Futuro (MvpDataGenerator.Era5.cs)
            Rifleman, Grenadier, Agent, Drone, Worker, Mutant, CyberSoldier, Tank, Zeppelin, MechWalker, DataWraith,
        }
        public static readonly (E type, int count)[][] Level10Waves =
        {
            new[] { (E.Wolf, 8) },
            new[] { (E.Wolf, 10) },
            new[] { (E.Wolf, 14) },
            new[] { (E.Tiger, 5), (E.Wolf, 6) },
            new[] { (E.Tiger, 7), (E.Wolf, 6) },
            new[] { (E.Tiger, 9) },
            new[] { (E.Rhino, 3), (E.Wolf, 6) },
            new[] { (E.Rhino, 4), (E.Tiger, 4) },
            new[] { (E.Rhino, 6) },
            new[] { (E.Mammoth, 1), (E.Wolf, 6) },
        };

        [MenuItem("Tools/Chrono/Gerar dados do MVP (Era 1 · Cap. 1)")]   // gera a Era 1 inteira (100 fases) desde 29/11
        public static void Generate()
        {
            // Valida os layouts antes de gravar qualquer asset (GDD §10.7)
            float clearance = float.MaxValue, reach = 0f;
            foreach (var def in Layouts)
            {
                Bounds frame = def.Frame;
                float gap = MinGapBetweenSegments(def.Path);
                if (gap < MinSegmentGap) { Debug.LogError($"[MVP] {def.Name}: trechos a {gap:0.00} m (mínimo {MinSegmentGap}). Geração abortada."); return; }
                if (OutsideBy(frame, def.Path[0]) < OffscreenMin || OutsideBy(frame, def.Path[def.Path.Length - 1]) < OffscreenMin)
                { Debug.LogError($"[MVP] {def.Name}: entrada/saída precisam ficar {OffscreenMin} m fora da tela. Geração abortada."); return; }
                clearance = Mathf.Min(clearance, MinPedestalClearance(def.Path, def.Spots, PathWidth));
                reach = Mathf.Max(reach, RequiredReach(def.Path, def.Spots, PathWidth));
            }
            if (clearance < MinEdgeClearance)
            {
                Debug.LogError($"[MVP] Ponto sugerido a {clearance:0.00} m do caminho. Geração abortada.");
                return;
            }
            if (Mathf.Min(KrogAttackRange, Mathf.Min(TowerBaseRange[0], Mathf.Min(TowerBaseRange[1], Mathf.Min(TowerBaseRange[2], TowerBaseRange[3])))) < reach)
            {
                Debug.LogError($"[MVP] Há alcance menor que {reach:0.00} m (outro lado do caminho). Geração abortada.");
                return;
            }

            // Sem StartAssetEditing: dentro do lote, IsValidFolder não enxerga pastas recém-criadas.
            {
                var theme = BuildTheme();
                var enemies = BuildEnemies(out var hunter);
                var mammothBoss = BuildMammothBoss(enemies[E.Wolf]);
                var krogHero = BuildKrogHero();
                var garaHero = BuildGaraHero();
                var towers = BuildTowers();
                var layouts = new LevelLayoutSO[Layouts.Length];
                for (int k = 0; k < Layouts.Length; k++) layouts[k] = BuildLayout(Layouts[k]);

                var era = GetOrCreate<EraSO>($"{E1}/ERA_1_PreHistory.asset");
                era.Id = 1;
                era.EraIndex = 1;
                era.Theme = theme;
                if (era.Levels == null || era.Levels.Length != BalanceFormulas.LevelsPerEra)
                    era.Levels = new LevelDataSO[BalanceFormulas.LevelsPerEra];

                BossDataSO[] chapterBosses = BuildChapterBosses(enemies, mammothBoss);
                for (int L = 11; L <= BalanceFormulas.LevelsPerEra; L++)
                {
                    int c = BalanceFormulas.ChapterOf(L), p = BalanceFormulas.ChapterPosition(L);
                    ChapterDef ch = Chapters[c - 1];
                    bool bossLevel = p == 10;
                    var level = GetOrCreate<LevelDataSO>($"{E1}/Levels/LVL_{L:000}.asset");
                    level.GlobalIndex = L;
                    level.Era = era;
                    level.Layout = layouts[LayoutFor(L)];
                    level.Biome = ch.Biomes[p - 1];
                    level.Boss = bossLevel ? chapterBosses[c - 1] : null;
                    level.Waves = bossLevel ? BuildChapterBossWaves(L, ch, enemies, chapterBosses[c - 1]) : BuildChapterWaves(L, ch, enemies);
                    level.StartGoldOverride = -1;
                    level.Lives = 20;
                    level.UnlocksHero = L == 60 ? garaHero : null;   // vencer a Fera do cap. 6 liberta a Gara (Bíblia §5.1)
                    level.Rewards = default;
                    EditorUtility.SetDirty(level);
                    era.Levels[L - 1] = level;
                }

                for (int L = 1; L <= 10; L++)
                {
                    bool boss = BalanceFormulas.IsBossLevel(L);
                    var level = GetOrCreate<LevelDataSO>($"{E1}/Levels/LVL_{L:000}.asset");
                    level.GlobalIndex = L;
                    level.Era = era;
                    level.Layout = layouts[LevelLayout[L - 1]];
                    level.Biome = LevelBiome[L - 1];
                    level.Waves = boss ? BuildLevel10Waves(enemies, mammothBoss) : BuildCommonWaves(L, enemies);
                    level.Boss = boss ? mammothBoss : null;
                    level.StartGoldOverride = -1;        // G0(l)
                    level.Lives = 20;
                    level.UnlocksHero = boss ? krogHero : null;
                    level.Rewards = default;
                    EditorUtility.SetDirty(level);
                    era.Levels[L - 1] = level;
                }
                EditorUtility.SetDirty(era);

                var campaign = GetOrCreate<CampaignSO>($"{Root}/Campaign.asset");
                if (campaign.Eras == null || campaign.Eras.Length != BalanceFormulas.EraCount)
                    campaign.Eras = new EraSO[BalanceFormulas.EraCount];
                campaign.Eras[0] = era;
                if (campaign.Heroes == null || campaign.Heroes.Length != 22)
                    campaign.Heroes = new HeroDataSO[22];
                campaign.Heroes[0] = krogHero;
                campaign.Heroes[1] = garaHero;   // resgatada na fase 60 (Bíblia §5.1)
                campaign.Towers = towers;
                BuildEra2(campaign, theme, layouts);   // Antiguidade, fases 101–200 (MvpDataGenerator.Era2.cs)
                BuildEra3(campaign, theme, layouts);   // Idade Média, fases 201–300 (MvpDataGenerator.Era3.cs)
                BuildEra4(campaign, theme, layouts);   // Idade Moderna, fases 301–400 (MvpDataGenerator.Era4.cs)
                BuildEra5(campaign, theme, layouts);   // Contemporânea & Futuro, fases 401–500 (MvpDataGenerator.Era5.cs)
                EditorUtility.SetDirty(campaign);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[MVP] Dados das 5 eras (500 fases, 50 chefes, 22 heróis) gerados em {Root}. 5 layouts (sem bases), alcance exigido {reach:0.00} m.");
        }

        // ---------------- Tema (Bíblia §4.1) ----------------
        static EraBiomeThemeSO BuildTheme()
        {
            var t = GetOrCreate<EraBiomeThemeSO>($"{E1}/THM_E1_Tundra.asset");
            t.Id = 1;
            t.EraIndex = 1;
            t.AccentRune = Hex("#6FD3FF");
            t.AmbientSky = Hex("#BFD6E6");
            t.AmbientEquator = Hex("#E6D8C3");
            t.AmbientGround = Hex("#5A4A3E");
            t.ShadowTint = t.AmbientSky * 0.6f; t.ShadowTint.a = 1f;   // PROV: céu da era escurecido (nunca preto)
            t.CorruptionTint = Hex("#3B1E54");
            t.MainLightColor = Hex("#FFF1DC");
            t.MainLightIntensity = 1.1f;
            t.MainLightEuler = new Vector3(50f, 135f, 0f);
            t.FogColor = Hex("#D5E3EC");
            t.FogStart = 40f;
            t.FogEnd = 90f;
            if (t.TowerSkins == null || t.TowerSkins.Length != 4) t.TowerSkins = new TowerSkin[4];
            for (int i = 0; i < 4; i++) t.TowerSkins[i].Archetype = (TowerArchetype)i;
            if (t.Props == null || t.Props.Length == 0)   // não apaga props já curados pelo designer
                t.Props = new[]
                {
                    new PropSet { SubBiomeName = "Tundra Gelada", FirstChapter = 1, LastChapter = 3, Entries = new WeightedProp[0] },
                };
            EditorUtility.SetDirty(t);
            return t;
        }

        // ---------------- Capítulos 2–10 da Era 1 (Bíblia §2.2, §4.1, §6.2 · 29/11) ----------------
        // Cada capítulo apresenta um inimigo novo (fases 1–3), mistura com os anteriores (4–6), tem o pico (7–8),
        // um respiro (9) e o chefe (10). Ondas PROVISÓRIAS: orçamento de "ameaça" por onda, a calibrar jogando.
        public readonly struct ChapterDef
        {
            public readonly E New, SupportA, SupportB;
            public readonly GroundStyle[] Biomes;   // fases 1..10
            public ChapterDef(E n, E a, E b, GroundStyle[] biomes) { New = n; SupportA = a; SupportB = b; Biomes = biomes; }
        }

        static readonly GroundStyle[] TundraGelada =
            { GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Tundra,
              GroundStyle.Tundra, GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Tundra };
        static readonly GroundStyle[] EstepeGlacial =
            { GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Savanna, GroundStyle.Meadow, GroundStyle.Meadow,
              GroundStyle.Savanna, GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Meadow, GroundStyle.Tundra };
        static readonly GroundStyle[] CrescenteFertil =
            { GroundStyle.Meadow, GroundStyle.Meadow, GroundStyle.Forest, GroundStyle.Forest, GroundStyle.Savanna,
              GroundStyle.Savanna, GroundStyle.Desert, GroundStyle.Desert, GroundStyle.Meadow, GroundStyle.Desert };
        static readonly GroundStyle[] Cavernas =
            { GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Highland,
              GroundStyle.Tundra, GroundStyle.Highland, GroundStyle.Tundra, GroundStyle.Meadow, GroundStyle.Tundra };

        /// <summary>Índice = capítulo − 1 (o capítulo 1 usa as tabelas da estrada da saga acima).</summary>
        public static readonly ChapterDef[] Chapters =
        {
            default,
            new ChapterDef(E.SnowTiger, E.Wolf, E.Alpha, TundraGelada),            // 2 · chefe: Matilha Dente-de-Sabre
            new ChapterDef(E.Hyena, E.SnowTiger, E.Alpha, TundraGelada),           // 3 · Urso-das-Cavernas
            new ChapterDef(E.Rhino, E.Hyena, E.ArmoredRhino, EstepeGlacial),       // 4 · Rinoceronte-Lanudo
            new ChapterDef(E.TerrorBird, E.Wolf, E.Rhino, EstepeGlacial),          // 5 · Terror Alado
            new ChapterDef(E.Locust, E.TerrorBird, E.Hyena, EstepeGlacial),        // 6 · Nuvem de Gafanhotos (Gara)
            new ChapterDef(E.Glyptodon, E.Rhino, E.ArmoredRhino, CrescenteFertil), // 7 · Gliptodonte
            new ChapterDef(E.Giant, E.Glyptodon, E.Tiger, CrescenteFertil),        // 8 · Megatério
            new ChapterDef(E.Alpha, E.TerrorBird, E.Glyptodon, Cavernas),          // 9 · Leão-das-Cavernas
            new ChapterDef(E.Giant, E.ArmoredRhino, E.Locust, Cavernas),           // 10 · Fera Primordial da Entropia
        };

        /// <summary>Ameaça de um inimigo em "lobos" (vida efetiva com armadura, escudo, reforço e camadas ÷ 70, ajustada pela velocidade).</summary>
        public static float Threat(EnemyDataSO e, int depth = 0)
        {
            if (e == null) return 0f;
            float hp = e.BaseHp * (1f + e.Armor / 100f);
            if (e.HasTrait(EnemyTraits.Shield)) hp *= 1.5f;
            if (e.HasTrait(EnemyTraits.Fortified)) hp *= 2f;
            float t = hp / 70f;
            // Velocidade pesa (30/11, robô de balanceamento): rápido fica menos tempo no alcance das torres. Voador só é
            // atingido por parte dos campeões e não é segurado pelos soldados. Referência: o lobo (2,2 m/s) ≈ 1.
            float v = Mathf.Max(0.3f, e.Speed) / 2.2f;
            t *= Mathf.Pow(v, v >= 1f ? 0.8f : 0.5f);   // lento e blindado ainda aguenta muito tiro: desconta menos
            if (e.HasTrait(EnemyTraits.Flying)) t *= 1.3f;
            if (e.HasTrait(EnemyTraits.Camo)) t *= 1.8f;   // só quem detecta camuflagem acerta
            if (e.Child != null && e.ChildCount > 0 && depth < 4) t += e.ChildCount * Threat(e.Child, depth + 1);
            return t;
        }

        static int WaveCountFor(int p) => p <= 3 ? 12 : p <= 6 ? 14 : p <= 8 ? 16 : 12;

        /// <summary>Ondas de uma fase comum dos capítulos 2–10 (PROV).</summary>
        static WaveDataSO[] BuildChapterWaves(int L, ChapterDef ch, Dictionary<E, EnemyDataSO> enemies, int waveCount = 0, int pIntensity = 0)
        {
            int p = BalanceFormulas.ChapterPosition(L);
            int pi = pIntensity > 0 ? pIntensity : p;
            if (waveCount <= 0) waveCount = WaveCountFor(p);
            float newShare = pi <= 3 ? 0.35f : pi <= 6 ? 0.30f : pi <= 8 ? (L > 100 && BalanceFormulas.ChapterOf(L) % 10 == 0 ? 0.24f : L > 80 ? 0.30f : 0.40f) : 0.20f;   // pico menor depois da Era 1
            EnemyDataSO fresh = enemies[ch.New], a = enemies[ch.SupportA], b = enemies[ch.SupportB];
            EnemyDataSO wolf = FillerFor(L, enemies);
            var waves = new WaveDataSO[waveCount];
            var groups = new List<SpawnGroup>(4);
            for (int w = 1; w <= waveCount; w++)
            {
                groups.Clear();
                // Orçamento de ameaça: cresce com a onda, a posição no capítulo e o capítulo (as melhorias T3–T5 abrem
                // com os capítulos e precisam de inimigos grandes para valer a pena)
                // ondas 13–16 (só nas fases-pico 7–8) quase não crescem (+25%/onda): o robô perdia todas as 20 vidas nelas por
                // excesso de tropa leve no fim (eras 4–5, cap. 9, 16, 19, 20, 30, 38), não por falta de torre certa
                float wEff = w <= 12 ? w : 12f + (w - 12) * 0.25f;
                float budget = (5f + 1.3f * wEff) * (1f + 0.04f * (pi - 1)) * (1f + 0.35f * (ChapterRamp(L) - 1f)) * EraBudget(L);
                float delay = 0f;
                bool freshOn = w >= (pi <= 3 ? 3 : 1);
                float spent = 0f;
                spent += AddShare(groups, fresh, freshOn ? newShare * budget : 0f, ref delay);
                spent += AddShare(groups, a, 0.18f * budget, ref delay);
                spent += AddShare(groups, b, w >= waveCount / 2 ? 0.14f * budget : 0f, ref delay);
                // base: metade "pesada" e metade tropa leve quando a base da era é blindada (robô: só blindados vazavam
                // por resistência; só tropa leve vazava por quantidade)
                EnemyDataSO light = LightBaseFor(L, enemies);
                float rest = System.Math.Max(1f, budget - spent);
                if (light != null && light != wolf) { AddShare(groups, light, rest * 0.5f, ref delay); rest *= 0.5f; }
                AddShare(groups, wolf, rest, ref delay);
                waves[w - 1] = Wave(L, w, groups.ToArray());
            }
            return waves;
        }

        /// <summary>
        /// Inimigo de base que completa o orçamento da onda. Pré-História: lobo. Antiguidade: lanceiro, depois carro de
        /// hoplita (cap. 16–20), sempre meio a meio com a tropa leve, para o fim da era não virar 50 lanceiros por onda. Carros de
        /// guerra (rápidos) como base vazavam demais no robô de balanceamento.
        /// </summary>
        static EnemyDataSO FillerFor(int L, Dictionary<E, EnemyDataSO> enemies)
        {
            int c = BalanceFormulas.ChapterOf(L);
            if (BalanceFormulas.EraOf(L) == 5 && enemies.ContainsKey(E.Rifleman))
                return c >= 45 ? enemies[E.CyberSoldier] : enemies[E.Rifleman];
            if (BalanceFormulas.EraOf(L) == 4 && enemies.ContainsKey(E.Pikeman))
                return c >= 35 ? enemies[E.Musketeer] : enemies[E.Pikeman];
            if (BalanceFormulas.EraOf(L) == 3 && enemies.ContainsKey(E.Raider))
                return c >= 25 ? enemies[E.ManAtArms] : enemies[E.Raider];
            if (BalanceFormulas.EraOf(L) < 2 || !enemies.ContainsKey(E.Spearman)) return enemies[E.Wolf];
            return c >= 16 ? enemies[E.Hoplite] : enemies[E.Spearman];
        }

        /// <summary>Tropa leve de base de cada era (lobo, lanceiro, saqueador, piqueiro, fuzileiro).</summary>
        static EnemyDataSO LightBaseFor(int L, Dictionary<E, EnemyDataSO> enemies)
        {
            switch (BalanceFormulas.EraOf(L))
            {
                case 2: return enemies.TryGetValue(E.Spearman, out var a) ? a : null;
                case 3: return enemies.TryGetValue(E.Raider, out var b) ? b : null;
                case 4: return enemies.TryGetValue(E.Pikeman, out var c) ? c : null;
                case 5: return enemies.TryGetValue(E.Rifleman, out var d) ? d : null;
                default: return null;
            }
        }

        /// <summary>
        /// "Capítulo efetivo" do orçamento de ondas. Era 1: o próprio capítulo (1..10). Eras seguintes recomeçam a rampa
        /// (o ouro inicial volta a 300 na fase 1 da era e os inimigos já valem 1,25× pela pressão da era, GDD §8.2),
        /// e sobem mais devagar (robô de balanceamento, 30/11): cap. 11 = 1, cap. 20 = 6,4.
        /// </summary>
        public static float ChapterRamp(int L)
        {
            int c = BalanceFormulas.ChapterOf(L);
            if (BalanceFormulas.EraOf(L) <= 1) return c;
            int inEra = (c - 1) % 10 + 1;
            // a pressão da era (GDD §8.2: +25% por era) já endurece os inimigos; a rampa sobe mais devagar nas eras 3+
            int era = BalanceFormulas.EraOf(L);
            return 1f + (era == 2 ? 0.5f : era == 3 ? 0.35f : 0.15f) * (inEra - 1);
        }

        /// <summary>
        /// Orçamento das ondas por era. A vida dos inimigos cresce com a pressão da era (GDD §8.2: ×1,25 / ×1,5 / ×1,75 / ×2
        /// além da potência), mas o ouro por abate não: nas eras 4 e 5 as ondas trazem menos inimigos (robô, 30/11).
        /// </summary>
        public static float EraBudget(int L)
        {
            int era = BalanceFormulas.EraOf(L);
            // fim da Era 4 (cap. 38–40) e toda a Era 5 um pouco mais leves: o robô perdia as 20 vidas por quantidade
            if (era <= 3) return 1f;
            if (era == 4)
            {
                int c = BalanceFormulas.ChapterOf(L);
                // fases-pico 7–8 do capítulo 40 (16 ondas): a 398 perdia nas ondas 12–16 por quantidade (robô, 30/11)
                if (c >= 40 && BalanceFormulas.ChapterPosition(L) >= 7 && BalanceFormulas.ChapterPosition(L) <= 8) return 0.6f;
                return c >= 40 ? 0.68f : c >= 38 ? 0.76f : 0.85f;
            }
            return 0.58f;
        }

        /// <summary>Põe N do inimigo para gastar <paramref name="share"/> de ameaça; devolve o que gastou.</summary>
        static float AddShare(List<SpawnGroup> groups, EnemyDataSO e, float share, ref float delay)
        {
            if (e == null || share <= 0f) return 0f;
            float t = Mathf.Max(0.2f, Threat(e));
            int n = Mathf.FloorToInt(share / t);
            if (n == 0 && share >= t * 0.6f) n = 1;
            if (n <= 0) return 0f;
            if (e.HasTrait(EnemyTraits.Light) && e.HasTrait(EnemyTraits.Flying)) n = Mathf.Max(n, 6);   // enxame voador (gafanhotos): sempre em bando
            for (int i = 0; i < groups.Count; i++)
                if (groups[i].Enemy == e)
                {
                    SpawnGroup g = groups[i];   // mesmo inimigo já na onda (ex.: lobos de apoio e lobos de base): soma no grupo
                    g.Count += n;
                    groups[i] = g;
                    return n * t;
                }
            groups.Add(Group(e, n, delay));
            delay += e.Mass >= 80f ? 4f : 2.5f;
            return n * t;
        }

        /// <summary>Fase de chefe dos capítulos 2–10: 9 ondas de pico e o chefe com escolta do inimigo do capítulo.</summary>
        static WaveDataSO[] BuildChapterBossWaves(int L, ChapterDef ch, Dictionary<E, EnemyDataSO> enemies, BossDataSO boss)
        {
            // ondas 1–9 com a intensidade da fase 8 (pico) até a Era 1; depois, da fase 6: o robô perdia as fases 200, 300 e
            // 400 nas ondas antes do chefe, não no chefe
            // chefe camuflado (470, 490): as torres sem detecção não ajudam nele, então as ondas antes dele vêm mais leves
            // (intensidade da fase 5) e a escolta pela metade (robô, 30/11: a 470 perdia 10 vidas nas ondas 5–9)
            bool camoBoss = boss.HasTrait(EnemyTraits.Camo) && L > 100;
            WaveDataSO[] early = BuildChapterWaves(L, ch, enemies, 10, L > 100 ? (camoBoss ? 5 : 6) : 8);
            var last = early[9];
            last.Groups = new[]
            {
                Group(boss, 1, 0f),
                // capítulo final da era (20, 30, 40, 50): escolta pela metade — o chefe já fecha a era (robô)
                Group(enemies[ch.New], (BalanceFormulas.ChapterOf(L) % 10 == 0 && L > 100) || camoBoss
                    ? Mathf.Max(1, EscortCount(enemies[ch.New]) / 2) : EscortCount(enemies[ch.New]), 3f),
            };
            EditorUtility.SetDirty(last);
            return early;
        }

        /// <summary>Escolta do chefe: ~12 lobos de ameaça (1 mamute, 4 tigres, 12 gafanhotos…).</summary>
        static int EscortCount(EnemyDataSO e) =>
            e.HasTrait(EnemyTraits.Light) && e.HasTrait(EnemyTraits.Flying) ? 12 : Mathf.Clamp(Mathf.RoundToInt(12f / Mathf.Max(0.2f, Threat(e))), 1, 12);

        static BossDataSO Boss(string file, int id, string title, float hpBase, float armor, float mr, float speed, EnemyTraits extra, params BossPhase[] phases) =>
            BossAt(E1, file, id, title, hpBase, armor, mr, speed, extra, phases);

        static BossDataSO BossAt(string folder, string file, int id, string title, float hpBase, float armor, float mr, float speed, EnemyTraits extra, params BossPhase[] phases)
        {
            var b = GetOrCreate<BossDataSO>($"{folder}/Bosses/{file}.asset");
            hpBase *= ChapterBossHpTune * BossTune(id);
            b.Id = id;
            b.Title = title;
            b.HpBase = hpBase;
            b.BaseHp = hpBase;
            b.Armor = armor;
            b.MagicResist = mr;
            b.Speed = speed;
            b.Mass = 200f;
            b.Traits = EnemyTraits.Boss | extra;
            b.LeakWeight = 999;
            b.GoldOverride = BalanceFormulas.BossKillGold;
            b.Child = null;
            b.ChildCount = 0;
            b.Phases = phases;
            EditorUtility.SetDirty(b);
            return b;
        }

        /// <summary>Vida dos chefes dos capítulos 2+ (robô de balanceamento, 30/11: perdia quase todas as fases de chefe).</summary>
        public const float ChapterBossHpTune = 0.65f;

        /// <summary>
        /// Ajuste fino por chefe (robô de balanceamento, 30/11): os que chegavam ao Núcleo com o jogador mediano
        /// (sem Poderes) perdem 20% da vida. Continuam os mais difíceis da sua era.
        /// </summary>
        static float BossTune(int id)
        {
            switch (id)
            {
                case 10100: return 0.65f;
                case 10250: return 0.55f;
                case 10490: return 0.4f;    // camuflado + 4 escudos
                case 10200: return 0.45f;   // Colosso de Rodes (final da Era 2)
                case 10470: return 0.38f;   // submarino camuflado e blindado: o robô perdia 10 vidas só nele (30/11)
                case 10300: case 10400: case 10500: return 0.6f;   // finais de era   // submarino (camuflado, salta) e a Entropia final: ainda pedem Poderes
                case 10270: case 10450: return 0.8f;
                default: return 1f;
            }
        }

        static BossPhase Summon(float at, EnemyDataSO who, int n) => new BossPhase { HpThreshold = at, Action = BossAction.Summon, SummonType = who, SummonCount = n };
        static BossPhase ShieldAt(float at, float fraction) => new BossPhase { HpThreshold = at, Action = BossAction.Shield, Value = fraction };
        static BossPhase RegenBelow(float at, float every, float fraction) => new BossPhase { HpThreshold = at, Action = BossAction.Regen, Interval = every, Value = fraction };
        static BossPhase StunEvery(float every, float seconds, float at = 1f) => new BossPhase { HpThreshold = at, Action = BossAction.StunTowers, Interval = every, Value = seconds };

        /// <summary>Chefes das fases 20–100 (Bíblia §6.2). Índice = capítulo − 1 (o 1 é o Mamute-Lanudo Alfa).</summary>
        static BossDataSO[] BuildChapterBosses(Dictionary<E, EnemyDataSO> e, BossDataSO mammoth)
        {
            return new[]
            {
                mammoth,
                Boss("BOS_020_SabreToothPack", 10020, "Matilha Dente-de-Sabre", 3600f, 20f, 0f, 0.7f, EnemyTraits.Camo,
                     Summon(0.66f, e[E.SnowTiger], 3), Summon(0.33f, e[E.SnowTiger], 3)),
                Boss("BOS_030_CaveBear", 10030, "Urso-das-Cavernas", 4500f, 40f, 0f, 0.55f, EnemyTraits.None,
                     RegenBelow(0.5f, 4f, 0.03f)),
                Boss("BOS_040_WoollyRhino", 10040, "Rinoceronte-Lanudo", 5000f, 60f, 0f, 0.6f, EnemyTraits.None,
                     StunEvery(10f, 2f), Summon(0.5f, e[E.Rhino], 2)),
                Boss("BOS_050_TerrorBird", 10050, "Terror Alado", 3500f, 0f, 20f, 0.9f, EnemyTraits.Flying,
                     Summon(0.5f, e[E.TerrorBird], 4)),
                Boss("BOS_060_LocustCloud", 10060, "Nuvem de Gafanhotos da Seca", 3000f, 0f, 0f, 0.8f, EnemyTraits.Flying,
                     Summon(0.75f, e[E.Locust], 12), Summon(0.5f, e[E.Locust], 12), Summon(0.25f, e[E.Locust], 12)),
                Boss("BOS_070_Glyptodon", 10070, "Gliptodonte", 5500f, 80f, 0f, 0.5f, EnemyTraits.None,
                     ShieldAt(0.75f, 0.3f), ShieldAt(0.5f, 0.3f), ShieldAt(0.25f, 0.3f)),
                Boss("BOS_080_Megatherium", 10080, "Megatério", 9000f, 30f, 0f, 0.35f, EnemyTraits.None,
                     StunEvery(14f, 1.5f, 0.6f)),
                Boss("BOS_090_CaveLion", 10090, "Leão-das-Cavernas", 6000f, 20f, 0f, 0.8f, EnemyTraits.None,
                     Summon(0.8f, e[E.Hyena], 6), Summon(0.6f, e[E.Hyena], 6), Summon(0.4f, e[E.Hyena], 6), Summon(0.2f, e[E.Hyena], 6)),
                Boss("BOS_100_PrimordialBeast", 10100, "Fera Primordial da Entropia", 10500f, 50f, 20f, 0.45f, EnemyTraits.None,
                     StunEvery(12f, 2f), Summon(0.66f, e[E.Giant], 2), ShieldAt(0.5f, 0.25f), RegenBelow(0.33f, 5f, 0.02f), Summon(0.33f, e[E.Alpha], 4)),
            };
        }

        static int LayoutFor(int L)
        {
            int p = BalanceFormulas.ChapterPosition(L), c = BalanceFormulas.ChapterOf(L);
            if (p == 10) return 4;                                 // chefe: Padrão Matriz
            if (c == 1) return LevelLayout[p - 1];
            return (LevelLayout[p - 1] + c) % 4;                   // os 4 traçados comuns giram entre capítulos
        }

        // ---------------- Inimigos (GDD §9.2) ----------------
        static Dictionary<E, EnemyDataSO> BuildEnemies(out EnemyDataSO hunter)
        {
            var d = new Dictionary<E, EnemyDataSO>
            {
                [E.Wolf]  = Enemy("CRP_E1_GreyWolf",       101,  70f,  0f, 0f, 2.2f, 10f),
                [E.Tiger] = Enemy("CRP_E1_SabreTiger",     102, 180f, 15f, 0f, 1.6f, 30f),
                [E.Rhino] = Enemy("CRP_E1_WoollyRhino",    103, 450f, 40f, 0f, 0.9f, 80f),
            };
            // Camadas (estilo BTD6, 29/11): ao morrer, soltam inimigos menores no mesmo ponto do caminho.
            // Lobo Alfa → 3 lobos (a "bexiga com bexigas dentro" da Pré-História).
            // Mamute-Lanudo → 2 rinocerontes: o "dirigível" comum da Era 1, lento, enorme e blindado.
            d[E.Alpha] = Layered(Enemy("CRP_E1_AlphaWolf",    105, 220f, 5f, 0f, 1.9f, 30f), d[E.Wolf], 3);
            d[E.Giant] = Layered(Enemy("CRP_E1_WoollyMammoth", 106, 1400f, 30f, 0f, 0.6f, 200f), d[E.Rhino], 2);
            d[E.Giant].LeakWeight = 2;
            // Reforçado (BTD6 "Fortified"): vida dobrada e anel de placas de ferro no chão. Aparece no fim das fases 6+.
            d[E.ArmoredRhino] = Enemy("CRP_E1_ArmoredRhino", 107, 450f, 40f, 0f, 0.9f, 80f);
            d[E.ArmoredRhino].Traits = EnemyTraits.Fortified;
            d[E.ArmoredRhino].GoldOverride = 40;

            // Capítulos 2–10 (Bíblia §6.1, 29/11): um tipo novo por capítulo
            d[E.SnowTiger] = Enemy("CRP_E1_SnowTiger", 109, 180f, 15f, 0f, 1.7f, 30f);    // camuflado na neve (cap. 2)
            d[E.SnowTiger].Traits = EnemyTraits.Camo;
            d[E.Hyena] = Enemy("CRP_E1_CaveHyena", 112, 90f, 0f, 0f, 2.8f, 10f);          // rápida (cap. 3)
            d[E.TerrorBird] = Enemy("CRP_E1_TerrorBird", 110, 140f, 0f, 10f, 1.9f, 30f); // voadora (cap. 5): segue a pista, mas soldados não seguram
            d[E.TerrorBird].Traits = EnemyTraits.Flying;
            d[E.Locust] = Enemy("CRP_E1_Locust", 108, 25f, 0f, 0f, 2.4f, 5f);            // enxame voador (cap. 6)
            d[E.Locust].Traits = EnemyTraits.Flying | EnemyTraits.Light;
            d[E.Locust].GoldOverride = 1;
            d[E.Glyptodon] = Enemy("CRP_E1_Glyptodon", 111, 320f, 60f, 0f, 0.8f, 80f);   // carapaça com escudo (cap. 7)
            d[E.Glyptodon].Traits = EnemyTraits.Shield | EnemyTraits.Armored;
            hunter = Enemy("CRP_E1_CorruptedHunter", 104, 120f, 0f, 0f, 2.0f /* PROV */, 10f);
            return d;
        }

        static EnemyDataSO Layered(EnemyDataSO parent, EnemyDataSO child, int count)
        {
            parent.Child = child;
            parent.ChildCount = count;
            EditorUtility.SetDirty(parent);
            return parent;
        }

        static EnemyDataSO Enemy(string file, int id, float hp, float armor, float mr, float speed, float mass, string folder = E1)
        {
            var e = GetOrCreate<EnemyDataSO>($"{folder}/Enemies/{file}.asset");
            e.Id = id;
            e.BaseHp = hp;
            e.Armor = armor;
            e.MagicResist = mr;
            e.Speed = speed;
            e.Mass = mass;
            e.Traits = EnemyTraits.None;
            e.LeakWeight = 1;
            e.GoldOverride = -1;                  // ceil(HP/20): 4 · 9 · 23 · 6
            e.Child = null;                       // Layered() liga as camadas depois
            e.ChildCount = 0;
            EditorUtility.SetDirty(e);
            return e;
        }

        // ---------------- Chefe: Mamute-Lanudo Alfa (substitui o Krog Corrompido, 26/11) ----------------
        // O mamute tomou a caverna do Krog; ao vencê-lo, o Krog é resgatado (level.UnlocksHero).
        static BossDataSO BuildMammothBoss(EnemyDataSO wolf)
        {
            var b = GetOrCreate<BossDataSO>($"{E1}/Bosses/BOS_010_MammothAlpha.asset");
            b.Id = 10010;
            b.HpBase = 3000f;                     // → 3.538 na fase 10 (mesma dificuldade do chefe anterior)
            b.BaseHp = 3000f;
            b.Armor = 40f;                        // couro e pelo grosso: o Lançador (área) e o Atirador T2 resolvem
            b.MagicResist = 0f;
            b.Speed = 0.5f;
            b.Mass = 200f;
            b.Traits = EnemyTraits.Boss;
            b.LeakWeight = 999;                   // §1.2: chefe custa todas as vidas
            b.GoldOverride = BalanceFormulas.BossKillGold;
            b.Phases = new[]
            {
                // Pisão Glacial: a cada 12 s congela por 3 s a torre de um pedestal ocupado (telegrafia 1,5 s no sistema).
                new BossPhase { HpThreshold = 1f, Action = BossAction.DisablePedestal, Interval = 12f, Value = 3f },
                // Chamado da Manada aos 66% e 33%: 4 Lobos-Cinzentos saem da caverna.
                new BossPhase { HpThreshold = 0.66f, Action = BossAction.Summon, SummonType = wolf, SummonCount = 4 },
                new BossPhase { HpThreshold = 0.33f, Action = BossAction.Summon, SummonType = wolf, SummonCount = 4 },
            };
            EditorUtility.SetDirty(b);
            return b;
        }

        // ---------------- Herói: Krog (GDD §6.2) ----------------
        static HeroDataSO BuildKrogHero()
        {
            var s = GetOrCreate<SkillDataSO>($"{E1}/Heroes/SKL_01_CoordinatedFireHunt.asset");
            s.Id = 1;
            s.Cooldown = 30f;
            s.CastTime = 0.3f;                    // antecipação mínima (Bíblia §5.0)
            s.Targeting = SkillTargeting.Point;
            s.Radius = 3f;
            s.Length = 0f;
            s.Duration = 6f;
            s.Effects = new[]
            {
                // Magnitude de DoT = DPS.
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.Magical, Magnitude = 40f,
                                  Duration = 6f, TickInterval = 0.5f, BossMultiplier = 1f },
                // +15% de DPS por inimigo extra na zona (teto +150%).
                new SkillEffect { Type = EffectType.CrowdBonus, Magnitude = 0.15f, BossMultiplier = 1f },
            };
            EditorUtility.SetDirty(s);

            var h = GetOrCreate<HeroDataSO>($"{E1}/Heroes/HER_01_Krog.asset");
            h.Id = 1;
            h.Era = 1;
            h.UnlockLevel = 10;
            h.SummonCost = 250;
            h.MaxHp = 1200f;
            h.Armor = 20f;
            h.MagicResist = 0f;
            h.AttackType = DamageType.Physical;
            h.AttackDamage = 45f;
            h.AttackInterval = 1.2f;
            h.AttackRange = KrogAttackRange;
            h.AttackHits = 1;
            h.GuardRadius = BalanceFormulas.DefaultGuardRadius;
            h.MassClass = 30f;
            h.Skill = s;
            h.Sensitivity = SensitivityFlags.None;
            EditorUtility.SetDirty(h);
            return h;
        }

        /// <summary>
        /// Gara, a Guardiã do Neolítico (Bíblia §5.1): controle e dano perfurante. Habilidade "Raízes do Sedentarismo":
        /// espinhos brotam no caminho, atordoam por 3 s e deixam um campo de dano verdadeiro (perfurante) por 6 s.
        /// PROV: números a calibrar. Atordoa os 5 inimigos mais adiantados no raio de 2,5 m (SkillEffect.MaxTargets).
        /// </summary>
        static HeroDataSO BuildGaraHero()
        {
            var s = GetOrCreate<SkillDataSO>($"{E1}/Heroes/SKL_02_SedentaryRoots.asset");
            s.Id = 2;
            s.Cooldown = 32f;
            s.CastTime = 0.3f;
            s.Targeting = SkillTargeting.Point;
            s.Radius = 2.5f;
            s.Length = 0f;
            s.Duration = 6f;
            s.Effects = new[]
            {
                new SkillEffect { Type = EffectType.Stun, DamageType = DamageType.Physical, Duration = 3f, BossMultiplier = 0.5f, MaxTargets = 5 },
                new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.True, Magnitude = 30f,
                                  Duration = 6f, TickInterval = 0.5f, BossMultiplier = 1f },
            };
            EditorUtility.SetDirty(s);

            var h = GetOrCreate<HeroDataSO>($"{E1}/Heroes/HER_02_Gara.asset");
            h.Id = 2;
            h.Era = 1;
            h.UnlockLevel = 60;
            h.SummonCost = 230;
            h.MaxHp = 1000f;
            h.Armor = 15f;
            h.MagicResist = 10f;
            h.AttackType = DamageType.Physical;
            h.AttackDamage = 32f;
            h.AttackInterval = 1.0f;
            h.AttackRange = KrogAttackRange;
            h.AttackHits = 1;
            h.GuardRadius = BalanceFormulas.DefaultGuardRadius;
            h.MassClass = 30f;
            h.Skill = s;
            h.Sensitivity = SensitivityFlags.None;
            EditorUtility.SetDirty(h);
            return h;
        }

        // ---------------- Torres (GDD §7.1, §7.3) ----------------
        static TowerDataSO[] BuildTowers()
        {
            var marksman = Tower("TWR_Marksman", 1, TowerArchetype.Marksman, 100, DamageType.Physical, 18f, 0.8f, TowerBaseRange[0], 0f, true);
            var launcher = Tower("TWR_Launcher", 2, TowerArchetype.Launcher, 150, DamageType.Physical, 40f, 2.2f, TowerBaseRange[1], 1.5f, false);
            var alchemist = Tower("TWR_Alchemist", 3, TowerArchetype.Alchemist, 140, DamageType.Magical, 30f, 1.4f, TowerBaseRange[2], 0f, true);
            var guard = Tower("TWR_Guard", 4, TowerArchetype.Guard, 120, DamageType.Physical, 0f, 0f, TowerBaseRange[3], 0f, false);
            guard.SoldierCount = 3;
            guard.SoldierHp = 150f;
            guard.SoldierDamage = 10f;
            guard.SoldierInterval = 1.1f;

            FillMarksmanTiers(marksman);
            FillLauncherTiers(launcher);
            FillAlchemistTiers(alchemist);
            FillGuardTiers(guard);
            EditorUtility.SetDirty(alchemist);

            EditorUtility.SetDirty(guard);
            EditorUtility.SetDirty(marksman);
            EditorUtility.SetDirty(launcher);
            return new[] { marksman, launcher, alchemist, guard };
        }

        static TowerDataSO Tower(string file, int id, TowerArchetype arch, int baseCost, DamageType type,
                                 float dmg, float interval, float range, float splash, bool hitsFlying)
        {
            var t = GetOrCreate<TowerDataSO>($"{E1}/Towers/{file}.asset");
            t.Id = id;
            t.Archetype = arch;
            t.BaseCost = baseCost;
            t.DamageType = type;
            t.Damage = dmg;
            t.Interval = interval;
            t.Range = range;
            t.SplashRadius = splash;
            t.HitsFlying = hitsFlying;
            t.DetectsCamo = false;
            EnsureTierStructure(t);
            EditorUtility.SetDirty(t);
            return t;
        }

        /// <summary>Cria a estrutura 3 × 5 e fixa k_t, preservando modificadores já preenchidos.</summary>
        public static void EnsureTierStructure(TowerDataSO t)
        {
            if (t.Paths == null || t.Paths.Length != UpgradeState.PathCount)
                t.Paths = new UpgradePath[UpgradeState.PathCount];
            for (int p = 0; p < t.Paths.Length; p++)
            {
                if (t.Paths[p].Tiers == null || t.Paths[p].Tiers.Length != UpgradeState.MaxTier)
                    t.Paths[p].Tiers = new UpgradeTier[UpgradeState.MaxTier];
                for (int k = 0; k < UpgradeState.MaxTier; k++)
                    t.Paths[p].Tiers[k].CostMultiplier = BalanceFormulas.TierCostMultipliers[k];
            }
        }

        // ---------------- Tiers T1–T2 (PROV, temas do GDD §7.2) ----------------
        // Acúmulo: (base + ΣAdd) × ΠMul (TowerDataSO.GetStat). OnHitEffects: vale o do maior tier.
        // Só preenche tiers vazios; para regenerar um tier, apague seus Modifiers/OnHitEffects no Inspector.

        /// <summary>Atirador (B 100 · 18 F / 0,8 s · 6 m).</summary>
        public static void FillMarksmanTiers(TowerDataSO t)
        {
            // A — Precisão (dano e alcance): 18 → 26 → 38 F; alcance 6,75 m no T2.
            Fill(t, 0, 0, Mods(Add(StatId.Damage, 8f)));
            Fill(t, 0, 1, Mods(Add(StatId.Damage, 12f), Add(StatId.Range, 0.75f)));
            // B — Rajada (cadência): 0,80 → 0,68 → 0,51 s.
            Fill(t, 1, 0, Mods(Mul(StatId.Interval, 0.85f)));
            Fill(t, 1, 1, Mods(Mul(StatId.Interval, 0.75f)));
            // C — Batedor: alcance 7 → 7,5 m; T2 detecta camuflados (GDD §7.1) e ganha 10% de crítico.
            Fill(t, 2, 0, Mods(Add(StatId.Range, 1.0f)));
            Fill(t, 2, 1, Mods(Add(StatId.Range, 0.5f), Add(StatId.CritChance, 0.10f)));
            t.Paths[2].Tiers[1].GrantsCamoDetection = true;
            // T3–T5 (29/11, PROV; temas do GDD §7.2). Os Adds somam antes dos Muls: (base + ΣAdd) × ΠMul.
            Fill(t, 0, 2, Mods(Add(StatId.Damage, 25f), Add(StatId.ArmorIgnore, 0.2f)));
            Fill(t, 0, 3, Mods(Mul(StatId.Damage, 1.8f), Add(StatId.Range, 1f)));
            // T5 Sniper de Elite: ~600 F por tiro, mais lento, ignora 50% da armadura
            Fill(t, 0, 4, Mods(Add(StatId.Damage, 300f), Mul(StatId.Interval, 1.6f), Add(StatId.ArmorIgnore, 0.3f), Add(StatId.Range, 2f)));
            Fill(t, 1, 2, Mods(Mul(StatId.Interval, 0.75f), Add(StatId.Damage, 4f)));
            Fill(t, 1, 3, Mods(Mul(StatId.Interval, 0.7f), Add(StatId.Damage, 6f)));
            // T5 Chuva de Flechas: rajada que espalha em área (equivalente aos 6 projéteis)
            Fill(t, 1, 4, Mods(Mul(StatId.Interval, 0.6f), Add(StatId.Damage, 10f), Add(StatId.SplashRadius, 1.2f)));
            Fill(t, 2, 2, Mods(Add(StatId.Range, 1.5f), Add(StatId.CritChance, 0.10f)));
            Fill(t, 2, 3, Mods(Add(StatId.CritChance, 0.15f), Add(StatId.Damage, 10f)));
            // T5 Marca do Caçador: críticos frequentes e perfuração de armadura
            Fill(t, 2, 4, Mods(Add(StatId.CritChance, 0.25f), Add(StatId.Damage, 20f), Add(StatId.ArmorIgnore, 0.3f)));
        }

        /// <summary>Lançador (B 150 · 40 F r1,5 m / 2,2 s · 4,5 m).</summary>
        public static void FillLauncherTiers(TowerDataSO t)
        {
            // A — Impacto (dano e raio): 40 → 55 → 75 F; raio 1,8 m no T2.
            Fill(t, 0, 0, Mods(Add(StatId.Damage, 15f)));
            Fill(t, 0, 1, Mods(Add(StatId.Damage, 20f), Add(StatId.SplashRadius, 0.3f)));
            // B — Incendiário: queimadura mágica em área por 3 s (renova a cada impacto, §5.3): 5 → 12 DPS.
            Fill(t, 1, 0, Mods(), Fx(Burn(5f)));
            Fill(t, 1, 1, Mods(), Fx(Burn(12f)));
            // C — Concussão: empurrão 0,6 → 0,8 m (chefe × 0,25, §5.3); T2 soma atordoamento de 0,3 s (chefe × 0,5).
            Fill(t, 2, 0, Mods(), Fx(Knockback(0.6f)));
            Fill(t, 2, 1, Mods(), Fx(Knockback(0.8f),
                new SkillEffect { Type = EffectType.Stun, DamageType = DamageType.Physical, Duration = 0.3f, BossMultiplier = 0.5f }));
            // T3–T5 (29/11, PROV)
            Fill(t, 0, 2, Mods(Add(StatId.Damage, 40f), Add(StatId.SplashRadius, 0.4f)));
            Fill(t, 0, 3, Mods(Mul(StatId.Damage, 1.6f), Add(StatId.SplashRadius, 0.4f)));
            // T5 Morteiro Pesado: raio ~3 m e perfura armadura (o "+100% contra Armored")
            Fill(t, 0, 4, Mods(Add(StatId.Damage, 120f), Add(StatId.SplashRadius, 0.8f), Add(StatId.ArmorIgnore, 0.5f)));
            Fill(t, 1, 2, Mods(Add(StatId.Damage, 5f)), Fx(Burn(25f)));
            Fill(t, 1, 3, Mods(Mul(StatId.Interval, 0.85f)), Fx(Burn(50f)));
            // T5 Catapulta de Fogo: área em chamas por 4 s
            Fill(t, 1, 4, Mods(Add(StatId.SplashRadius, 0.6f)), Fx(new SkillEffect
                { Type = EffectType.DoT, DamageType = DamageType.Magical, Magnitude = 110f, Duration = 4f, TickInterval = 0.5f, BossMultiplier = 1f }));
            Fill(t, 2, 2, Mods(Add(StatId.Damage, 10f)), Fx(Knockback(1.0f), Stun(0.5f)));
            Fill(t, 2, 3, Mods(Mul(StatId.Interval, 0.85f)), Fx(Knockback(1.2f), Stun(0.8f)));
            // T5 Bombarda Sísmica: atordoa 1,5 s em área
            Fill(t, 2, 4, Mods(Add(StatId.SplashRadius, 0.8f)), Fx(Knockback(1.5f), Stun(1.5f)));
        }

        static SkillEffect Stun(float seconds) => new SkillEffect { Type = EffectType.Stun, DamageType = DamageType.Physical, Duration = seconds, BossMultiplier = 0.5f };
        static SkillEffect Slow(float pct, float seconds) => new SkillEffect { Type = EffectType.Slow, Magnitude = pct, Duration = seconds, BossMultiplier = 0.5f };
        static SkillEffect Shred(float pct) => new SkillEffect { Type = EffectType.Shred, DamageType = DamageType.True, Magnitude = pct, BossMultiplier = 1f };
        static SkillEffect Acid(float dps) => new SkillEffect { Type = EffectType.DoT, DamageType = DamageType.True, Magnitude = dps, Duration = 3f, TickInterval = 0.5f, BossMultiplier = 1f };

        /// <summary>Alquimista / Xamã (B 140 · 30 M / 1,4 s · 8 m). PROV, temas do GDD §7.2.</summary>
        public static void FillAlchemistTiers(TowerDataSO t)
        {
            // A — Arcano (dano perfurante; a "travessia" vira área pequena): 30 → 40 → 55 → … → T5 Raio Arcano
            Fill(t, 0, 0, Mods(Add(StatId.Damage, 10f)));
            Fill(t, 0, 1, Mods(Add(StatId.Damage, 15f), Add(StatId.Range, 0.5f)));
            Fill(t, 0, 2, Mods(Add(StatId.Damage, 30f), Add(StatId.SplashRadius, 0.8f)));
            Fill(t, 0, 3, Mods(Mul(StatId.Damage, 1.7f), Add(StatId.SplashRadius, 0.4f)));
            Fill(t, 0, 4, Mods(Add(StatId.Damage, 120f), Add(StatId.SplashRadius, 1.0f)));
            // B — Corrosão (shred + ácido): T5 Ácido Alquímico ignora 60% de armadura e RM
            Fill(t, 1, 0, Mods(), Fx(Shred(0.15f)));
            Fill(t, 1, 1, Mods(Add(StatId.Damage, 5f)), Fx(Shred(0.25f)));
            Fill(t, 1, 2, Mods(), Fx(Shred(0.35f), Acid(10f)));
            Fill(t, 1, 3, Mods(), Fx(Shred(0.45f), Acid(25f)));
            Fill(t, 1, 4, Mods(), Fx(Shred(0.6f), Acid(60f)));
            // C — Transmutação (lentidão; T3 enxerga camuflados): T5 Polimorfia vira um atordoamento longo
            Fill(t, 2, 0, Mods(), Fx(Slow(0.2f, 1.5f)));
            Fill(t, 2, 1, Mods(), Fx(Slow(0.3f, 2f)));
            Fill(t, 2, 2, Mods(), Fx(Slow(0.4f, 2f)));
            t.Paths[2].Tiers[2].GrantsCamoDetection = true;
            Fill(t, 2, 3, Mods(), Fx(Slow(0.5f, 2f), Stun(0.2f)));
            Fill(t, 2, 4, Mods(), Fx(Slow(0.6f, 2.5f), Stun(1.0f)));
        }

        /// <summary>Guarda / Guardião (B 120 · 3 soldados de 150 HP, 10 F / 1,1 s). PROV, temas do GDD §7.2.</summary>
        public static void FillGuardTiers(TowerDataSO t)
        {
            // A — Veteranos (vida): T5 Paladinos de Elite
            Fill(t, 0, 0, Mods(Add(StatId.SoldierHp, 60f)));
            Fill(t, 0, 1, Mods(Add(StatId.SoldierHp, 90f)));
            Fill(t, 0, 2, Mods(Add(StatId.SoldierHp, 150f), Add(StatId.Damage, 5f)));
            Fill(t, 0, 3, Mods(Mul(StatId.SoldierHp, 1.6f)));
            Fill(t, 0, 4, Mods(Add(StatId.SoldierHp, 400f), Add(StatId.Damage, 15f)));
            // B — Fúria (dano e cadência dos soldados): T5 Berserkers
            Fill(t, 1, 0, Mods(Add(StatId.Damage, 5f)));
            Fill(t, 1, 1, Mods(Add(StatId.Damage, 8f)));
            Fill(t, 1, 2, Mods(Add(StatId.Damage, 10f), Mul(StatId.Interval, 0.8f)));
            Fill(t, 1, 3, Mods(Add(StatId.Damage, 20f), Mul(StatId.Interval, 0.85f)));
            Fill(t, 1, 4, Mods(Add(StatId.Damage, 45f), Mul(StatId.Interval, 0.7f)));
            // C — Formação (alcance do posto e vida em grupo): T5 Muralha Viva
            Fill(t, 2, 0, Mods(Add(StatId.Range, 1f), Add(StatId.SoldierHp, 40f)));
            Fill(t, 2, 1, Mods(Add(StatId.SoldierHp, 60f)));
            Fill(t, 2, 2, Mods(Add(StatId.SoldierHp, 100f), Add(StatId.Range, 1f)));
            Fill(t, 2, 3, Mods(Mul(StatId.SoldierHp, 1.4f)));
            Fill(t, 2, 4, Mods(Mul(StatId.SoldierHp, 1.8f), Add(StatId.Damage, 10f)));
        }

        static void Fill(TowerDataSO t, int path, int tierIndex, StatModifier[] mods, SkillEffect[] fx = null)
        {
            ref UpgradeTier u = ref t.Paths[path].Tiers[tierIndex];
            bool curated = (u.Modifiers != null && u.Modifiers.Length > 0) || (u.OnHitEffects != null && u.OnHitEffects.Length > 0);
            if (curated) return;
            u.Modifiers = mods;
            u.OnHitEffects = fx ?? new SkillEffect[0];
        }

        static StatModifier[] Mods(params StatModifier[] m) => m;
        static SkillEffect[] Fx(params SkillEffect[] e) => e;
        static StatModifier Add(StatId s, float v) => new StatModifier { Stat = s, Op = ModifierOp.Add, Value = v };
        static StatModifier Mul(StatId s, float v) => new StatModifier { Stat = s, Op = ModifierOp.Mul, Value = v };

        static SkillEffect Burn(float dps) => new SkillEffect
        {
            Type = EffectType.DoT, DamageType = DamageType.Magical, Magnitude = dps,
            Duration = 3f, TickInterval = 0.5f, BossMultiplier = 1f,
        };

        static SkillEffect Knockback(float meters) => new SkillEffect
        {
            Type = EffectType.Knockback, DamageType = DamageType.Physical, Magnitude = meters, BossMultiplier = 0.25f,
        };

        // ---------------- Layout ----------------
        static LevelLayoutSO BuildLayout(LayoutDef def)
        {
            var l = GetOrCreate<LevelLayoutSO>($"{E1}/Layouts/{def.File}.asset");
            l.Id = def.Id;
            l.DisplayName = def.Name;
            l.PathPolyline = (Vector3[])def.Path.Clone();
            l.PathWidth = PathWidth;
            l.Pedestals = (Vector3[])def.Spots.Clone();
            l.LairPosition = def.Path[0];                       // fora da tela (entrada)
            l.CorePosition = def.Path[def.Path.Length - 1];     // fora da tela (saída)
            l.CameraBounds = def.Frame;
            l.ShowLairAndCore = false;                          // sem bases (Bíblia §3.6)
            l.Ground = GroundStyle.Auto;                        // bioma da Era (Era 1: Tundra)
            EditorUtility.SetDirty(l);
            return l;
        }

        // ---------------- Ondas ----------------
        static WaveDataSO[] BuildLevel10Waves(Dictionary<E, EnemyDataSO> enemies, BossDataSO boss)
        {
            var waves = new WaveDataSO[Level10Waves.Length];
            for (int w = 0; w < waves.Length; w++)
            {
                var src = Level10Waves[w];
                var groups = new SpawnGroup[src.Length];
                for (int g = 0; g < src.Length; g++)
                {
                    EnemyDataSO e = src[g].type == E.Mammoth ? boss : enemies[src[g].type];
                    groups[g] = Group(e, src[g].count, g * 3f);   // PROV: grupos defasados em 3 s
                }
                waves[w] = Wave(10, w + 1, groups);
            }
            return waves;
        }

        /// <summary>
        /// PROV — modelo simples para as fases 1–9 seguindo o ritmo da Bíblia §2.2:
        /// 1–3 lobos · 4–6 + tigres · 7–8 + rinocerontes (pico) · 9 respiro.
        /// O número de ondas fica em 12–16 (GDD §1.1: 12–25). Calibrar no simulador (§14.3).
        /// </summary>
        static WaveDataSO[] BuildCommonWaves(int L, Dictionary<E, EnemyDataSO> enemies)
        {
            int p = BalanceFormulas.ChapterPosition(L);
            int waveCount = p <= 3 ? 12 : p <= 6 ? 14 : p <= 8 ? 16 : 12;
            var waves = new WaveDataSO[waveCount];
            var groups = new List<SpawnGroup>(3);
            for (int w = 1; w <= waveCount; w++)
            {
                groups.Clear();
                int wolves, tigers = 0, rhinos = 0, alphas = 0, giants = 0, armored = 0;
                if (p == 9)
                {
                    wolves = 4 + w;
                    if (w >= 4) tigers = w / 4;
                }
                else
                {
                    wolves = 5 + w + Mathf.Min(p - 1, 4);   // fases 7–8 (16 ondas, com rinocerontes) já pesam: menos lobos
                    if (p >= 4 && w >= 3) tigers = (w - 1) / 3 + Mathf.Min(p - 4, 2);   // fases 7–8: no máximo +2 tigres (robô: 2 e 7 vidas)
                    if (p >= 7 && w >= 5) rhinos = (w - 3) / 4;
                    if (p >= 2 && w >= 6) alphas = (w - 3) / 3;                 // camadas a partir da fase 2
                    if (p >= 8 && w >= waveCount - 1) giants = 1;              // mamute nas 2 últimas ondas
                    if (p >= 6 && w >= waveCount - 3) armored = 1 + (p >= 8 ? 1 : 0);   // reforçados no fim
                }
                float delay = 0f;
                if (giants > 0) { groups.Add(Group(enemies[E.Giant], giants, delay)); delay += 4f; }
                if (alphas > 0) { groups.Add(Group(enemies[E.Alpha], alphas, delay)); delay += 3f; }
                if (armored > 0) { groups.Add(Group(enemies[E.ArmoredRhino], armored, delay)); delay += 3f; }
                if (rhinos > 0) { groups.Add(Group(enemies[E.Rhino], rhinos, delay)); delay += 3f; }
                if (tigers > 0) { groups.Add(Group(enemies[E.Tiger], tigers, delay)); delay += 3f; }
                groups.Add(Group(enemies[E.Wolf], wolves, delay));
                waves[w - 1] = Wave(L, w, groups.ToArray());
            }
            return waves;
        }

        static SpawnGroup Group(EnemyDataSO e, int count, float startDelay) => new SpawnGroup
        {
            Enemy = e,
            Count = count,
            StartDelay = startDelay,
            // PROV: espaçamento por classe de massa (pesados mais espaçados).
            Interval = e.HasTrait(EnemyTraits.Boss) ? 0f : e.Mass >= 80f ? 2.5f : e.Mass >= 30f ? 1.4f : 0.8f,
            SpawnPointIndex = 0,
        };

        static WaveDataSO Wave(int L, int w, SpawnGroup[] groups)
        {
            var wave = GetOrCreate<WaveDataSO>($"{E1}/Waves/L{L:000}/WAV_{L:000}_{w:00}.asset");
            wave.Groups = groups;
            wave.BonusGoldOverride = -1;          // 50 + 5w
            EditorUtility.SetDirty(wave);
            return wave;
        }

        // ---------------- Utilitários ----------------
        static T GetOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(path.Substring(0, path.LastIndexOf('/')));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            int slash = folder.LastIndexOf('/');
            string parent = folder.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder.Substring(slash + 1));
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}
