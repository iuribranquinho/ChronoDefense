// Importa os modelos 3D gerados por Tools/gerar_modelos_e1.ps1 (.glb via glTFast) e liga aos dados do MVP:
//  - material URP/Lit por modelo (textura base do glTF → _BaseMap; GPU instancing ligado)
//  - prefab PFB_<nome>.prefab ao lado do .glb
//  - herói: HeroDataSO.ViewPrefab (Addressables) → LevelRenderer.ShowHero. Se existirem <nome>_Idle.glb,
//    _Attack, _Skill, _Move e _Victory (Tools/split_poses.py), o prefab ganha um filho por pose + HeroPoseView
//  - material com as duas faces visíveis: modelos do Tripo têm cascas abertas (camadas de pelo)
//  - chefe e creeps: EnemyDataSO.VatMesh/VatMaterial → UnitRenderer (RenderMeshInstanced)
//  - torres: THM_E1_Tundra.TowerSkins[arquétipo].BaseL1 → LevelRenderer.ShowTowerStage
//  - cenário: pedestal → tema.Pedestal · caverna → tema.Portal e BossDataSO.LairPrefab · Núcleo → tema.Core
//  - props: só o prefab (espalhar props no mapa é a Fase C do Referencia_BTD6.md)
// Lista de modelos e prompts do Tripo: Tools/tripo/modelos_era1.json (mesmos caminhos e medidas daqui).
// Menu: Tools ▸ Chrono ▸ Importar modelos 3D (Era 1). Batchmode: -executeMethod ChronoDefense.Editor.ModelPrefabBuilder.Run
// Rodar de novo depois de Tools ▸ Chrono ▸ Configurar projeto se o gerador recriar os ScriptableObjects.
using System.Collections.Generic;
using System.IO;
using System.Text;
using ChronoDefense.Data;
using ChronoDefense.UI;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ChronoDefense.Editor
{
    public static class ModelPrefabBuilder
    {
        public enum Kind { Hero, Boss, Creep, Tower, Pedestal, Core, Lair, Prop }

        public readonly struct Entry
        {
            public readonly string Glb, Data;
            public readonly Kind Kind;
            public readonly float Height;   // metros (altura); 0 = medido pela largura. Unidades são ampliadas no jogo
                                            // por ArtLibrary.UnitScale; cenário entra em tamanho real.
            public readonly float Width;    // metros (maior medida horizontal), para cenário
            public readonly int Archetype;  // torres: índice de TowerArchetype
            public readonly string Alias;   // reaproveita o .glb de outro bicho com outro nome/tamanho (provisório)
            public readonly bool RelaxArms; // humanoide em T-pose: abaixa os braços na malha estática do jogo
            public readonly bool LiveRig;   // herói com esqueleto vivo no jogo: poses pelos ossos (HeroRigPoser)
            public readonly string RightProp, LeftProp;   // adereços presos às mãos (lança, tocha)
            public readonly string Projectile;   // campeão: o que voa, quando não é o item da mão (orbe do Xamã)
            public readonly float RightGrip;     // fração do item abaixo do punho (0,42 lança; 0,5 pedra no meio da mão)
            public readonly bool KeepRightProp;  // arma de corpo a corpo (foice da Gara): não some no ataque
            public Entry(string glb, string data, Kind kind, float height, float width = 0f, int archetype = -1,
                         string alias = null, bool relaxArms = false, bool liveRig = false,
                         string rightProp = null, string leftProp = null, string projectile = null, float rightGrip = 0.42f,
                         bool keepRightProp = false)
            {
                Glb = glb; Data = data; Kind = kind; Height = height; Width = width; Archetype = archetype; Alias = alias;
                RelaxArms = relaxArms; LiveRig = liveRig; RightProp = rightProp; LeftProp = leftProp;
                Projectile = projectile; RightGrip = rightGrip; KeepRightProp = keepRightProp;
            }
            public string Name => Alias ?? Path.GetFileNameWithoutExtension(Glb);
            public override string ToString() => Name;   // nome do caso no Test Runner
            public string Dir => Path.GetDirectoryName(Glb).Replace('\\', '/');
            public string MaterialPath => $"{Dir}/MAT_{Name}.mat";
            public string PrefabPath => $"{Dir}/PFB_{Name}.prefab";
            /// <summary>Malha estática gerada (modelos com esqueleto do Tripo e apelidos).</summary>
            public string BakedMeshPath => $"{Dir}/MESH_{Name}.asset";
        }

        const string Art = "Assets/_ChronoDefense/Art";
        const string E1 = "Assets/_ChronoDefense/Data/E1";
        const string Theme = E1 + "/THM_E1_Tundra.asset";
        const string E2 = "Assets/_ChronoDefense/Data/E2";
        const string Theme2 = E2 + "/THM_E2_Desert.asset";
        const string E3 = "Assets/_ChronoDefense/Data/E3";
        const string Theme3 = E3 + "/THM_E3_Castle.asset";
        const string E4 = "Assets/_ChronoDefense/Data/E4";
        const string E5 = "Assets/_ChronoDefense/Data/E5";
        const string Theme4 = E4 + "/THM_E4_Workshop.asset";
        const string Theme5 = E5 + "/THM_E5_Bunker.asset";
        const string Env = Art + "/Environment/E1_Tundra";
        const string Boss10 = E1 + "/Bosses/BOS_010_MammothAlpha.asset";
        const string LitShader = "Universal Render Pipeline/Lit";

        public static readonly Entry[] Entries =
        {
            // Krog refeito (30/11, Tripo com rig Mixamo): esqueleto vivo, lança na mão direita e tocha na esquerda
            // (só na habilidade). O HER_01_Krog.glb antigo e as 5 poses continuam na pasta, sem uso.
            new Entry($"{Art}/Heroes/HER_01_Krog/HER_01_Krog_Rigged.glb", $"{E1}/Heroes/HER_01_Krog.asset", Kind.Hero, 1.7f, liveRig: true,
                      rightProp: $"{Art}/Heroes/HER_01_Krog/HER_01_Krog_Spear.glb", leftProp: $"{Art}/Heroes/HER_01_Krog/HER_01_Krog_Torch.glb"),
            new Entry($"{Art}/Bosses/BOS_010_MammothAlpha.glb", Boss10, Kind.Boss, 2.4f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_GreyWolf.glb", $"{E1}/Enemies/CRP_E1_GreyWolf.asset", Kind.Creep, 0.9f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_SabreTiger.glb", $"{E1}/Enemies/CRP_E1_SabreTiger.asset", Kind.Creep, 1.0f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_WoollyRhino.glb", $"{E1}/Enemies/CRP_E1_WoollyRhino.asset", Kind.Creep, 1.3f),
            // Caçador (01/12): personagem do Hunyuan com esqueleto do Mixamo e lança separada, arremessada como a do Krog.
            // A torre de presas antiga (TWR_E1_Marksman.glb) fica no projeto como reserva.
            new Entry($"{Art}/Towers/E1/TWR_E1_Hunter.glb", Theme, Kind.Tower, 1.6f, archetype: (int)TowerArchetype.Marksman,
                      liveRig: true, rightProp: $"{Art}/Towers/E1/TWR_E1_Hunter_Spear.glb"),
            // Catapulta de Pedra (02/12): gigante que arremessa a pedra (a pedra da mão é o projétil)
            new Entry($"{Art}/Towers/E1/TWR_E1_Thrower.glb", Theme, Kind.Tower, 1.7f, archetype: (int)TowerArchetype.Launcher,
                      liveRig: true, rightProp: $"{Art}/Towers/E1/TWR_E1_Thrower_Boulder.glb", rightGrip: 0.5f),
            // Xamã (02/12): o cajado fica na mão; o orbe é o projétil
            new Entry($"{Art}/Towers/E1/TWR_E1_Shaman.glb", Theme, Kind.Tower, 1.6f, archetype: (int)TowerArchetype.Alchemist,
                      liveRig: true, rightProp: $"{Art}/Towers/E1/TWR_E1_Shaman_Staff.glb",
                      projectile: $"{Art}/Towers/E1/TWR_E1_Shaman_Orb.glb"),
            // (as torres paradas TWR_E1_Launcher e TWR_E1_Alchemist ficam no projeto como reserva)
            // Acampamento do Clã (07/12): construção de onde saem os guerreiros (o TWR_E1_Guard antigo fica como reserva)
            new Entry($"{Art}/Towers/E1/TWR_E1_ClanCamp.glb", Theme, Kind.Tower, 1.5f, archetype: (int)TowerArchetype.Guard),
            new Entry($"{Env}/ENV_E1_Pedestal.glb", Theme, Kind.Pedestal, 0f, width: 2.8f),
            new Entry($"{Env}/ENV_E1_KrogCave.glb", Boss10, Kind.Lair, 0f, width: 7.0f),
            new Entry($"{Env}/ENV_E1_ChronoCore.glb", Theme, Kind.Core, 3.0f),
            new Entry($"{Env}/ENV_E1_MammothSkeleton.glb", "", Kind.Prop, 0f, width: 7.0f),
            new Entry($"{Env}/ENV_E1_Campfire.glb", "", Kind.Prop, 0f, width: 1.6f),
            new Entry($"{Env}/ENV_E1_SnowyPine.glb", "", Kind.Prop, 7.0f),
            new Entry($"{Env}/ENV_E1_Rock.glb", "", Kind.Prop, 0f, width: 2.5f),
            new Entry($"{Env}/ENV_E1_IceBlock.glb", "", Kind.Prop, 0f, width: 3.0f),

            // Rodada 6 (30/11): modelos do Tripo COM esqueleto (Tools/tripo/relatorio_tripo.json). O jogo usa uma
            // malha estática tirada da pose do rig; o esqueleto fica no .glb para as animações (Mixamo / Tripo).
            // 07/12: foice de sílex na mão direita (corpo a corpo: não sai da mão no golpe)
            new Entry($"{Art}/Heroes/HER_02_Gara/HER_02_Gara.glb", $"{E1}/Heroes/HER_02_Gara.asset", Kind.Hero, 1.8f, liveRig: true,
                      rightProp: $"{Art}/Heroes/HER_02_Gara/HER_02_Gara_Sickle.glb", rightGrip: 0.22f, keepRightProp: true),
            new Entry($"{Art}/Creeps/E1/CRP_E1_AlphaWolf.glb", $"{E1}/Enemies/CRP_E1_AlphaWolf.asset", Kind.Creep, 1.1f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_CaveHyena.glb", $"{E1}/Enemies/CRP_E1_CaveHyena.asset", Kind.Creep, 1.0f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_Glyptodon.glb", $"{E1}/Enemies/CRP_E1_Glyptodon.asset", Kind.Creep, 1.2f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_TerrorBird.glb", $"{E1}/Enemies/CRP_E1_TerrorBird.asset", Kind.Creep, 1.3f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_WoollyMammoth.glb", $"{E1}/Enemies/CRP_E1_WoollyMammoth.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Bosses/BOS_020_SabreToothPack.glb", $"{E1}/Bosses/BOS_020_SabreToothPack.asset", Kind.Boss, 2.0f),
            new Entry($"{Art}/Bosses/BOS_030_CaveBear.glb", $"{E1}/Bosses/BOS_030_CaveBear.asset", Kind.Boss, 2.2f),

            // PROVISÓRIOS até o Tripo gerar os modelos próprios (replica/PROMPTS_3D_Era1.md, pendentes no relatório):
            // o bicho mais parecido, com outro nome e tamanho. Trocar pelo .glb próprio quando ele existir.
            // 07/12: modelos próprios (antes usavam o tigre-dentes-de-sabre e o rinoceronte-lanudo como provisórios)
            new Entry($"{Art}/Creeps/E1/CRP_E1_SnowTiger.glb", $"{E1}/Enemies/CRP_E1_SnowTiger.asset", Kind.Creep, 1.0f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_ArmoredRhino.glb", $"{E1}/Enemies/CRP_E1_ArmoredRhino.asset", Kind.Creep, 1.35f),
            new Entry($"{Art}/Creeps/E1/CRP_E1_Locust.glb", $"{E1}/Enemies/CRP_E1_Locust.asset", Kind.Creep, 0.8f),
            new Entry($"{Art}/Bosses/BOS_040_WoollyRhino.glb", $"{E1}/Bosses/BOS_040_WoollyRhino.asset", Kind.Boss, 2.3f),   // 07/12: modelo próprio
            new Entry($"{Art}/Creeps/E1/CRP_E1_TerrorBird.glb", $"{E1}/Bosses/BOS_050_TerrorBird.asset", Kind.Boss, 2.4f, alias: "BOS_050_TerrorBird_Prov"),
            new Entry($"{Art}/Creeps/E1/CRP_E1_Glyptodon.glb", $"{E1}/Bosses/BOS_070_Glyptodon.asset", Kind.Boss, 2.0f, alias: "BOS_070_Glyptodon_Prov"),
            new Entry($"{Art}/Bosses/BOS_030_CaveBear.glb", $"{E1}/Bosses/BOS_080_Megatherium.asset", Kind.Boss, 2.6f, alias: "BOS_080_Megatherium_Prov"),
            new Entry($"{Art}/Bosses/BOS_020_SabreToothPack.glb", $"{E1}/Bosses/BOS_090_CaveLion.asset", Kind.Boss, 2.1f, alias: "BOS_090_CaveLion_Prov"),
            new Entry($"{Art}/Bosses/BOS_010_MammothAlpha.glb", $"{E1}/Bosses/BOS_100_PrimordialBeast.asset", Kind.Boss, 2.8f, alias: "BOS_100_PrimordialBeast_Prov"),

            // Era 2 — Antiguidade (replica/PROMPTS_3D_Era2.md). Pulados até o .glb existir.
            new Entry($"{Art}/Heroes/HER_03_Hammurabi/HER_03_Hammurabi.glb", $"{E2}/Heroes/HER_03_Hammurabi.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_04_TrinoSocratico/HER_04_TrinoSocratico.glb", $"{E2}/Heroes/HER_04_TrinoSocratico.asset", Kind.Hero, 1.7f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_05_Alexandros/HER_05_Alexandros.glb", $"{E2}/Heroes/HER_05_Alexandros.asset", Kind.Hero, 2.2f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_06_Julius/HER_06_Julius.glb", $"{E2}/Heroes/HER_06_Julius.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_07_Yeshua/HER_07_Yeshua.glb", $"{E2}/Heroes/HER_07_Yeshua.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Spearman.glb", $"{E2}/Enemies/CRP_E2_Spearman.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Chariot.glb", $"{E2}/Enemies/CRP_E2_Chariot.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Scorpion.glb", $"{E2}/Enemies/CRP_E2_Scorpion.asset", Kind.Creep, 0.8f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Mummy.glb", $"{E2}/Enemies/CRP_E2_Mummy.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Hoplite.glb", $"{E2}/Enemies/CRP_E2_Hoplite.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Harpy.glb", $"{E2}/Enemies/CRP_E2_Harpy.asset", Kind.Creep, 1.4f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Gaul.glb", $"{E2}/Enemies/CRP_E2_Gaul.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Legionary.glb", $"{E2}/Enemies/CRP_E2_Legionary.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Testudo.glb", $"{E2}/Enemies/CRP_E2_Testudo.asset", Kind.Creep, 1.5f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_WarElephant.glb", $"{E2}/Enemies/CRP_E2_WarElephant.asset", Kind.Creep, 2.6f),
            new Entry($"{Art}/Creeps/E2/CRP_E2_Shade.glb", $"{E2}/Enemies/CRP_E2_Shade.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Bosses/BOS_110_Lamassu.glb", $"{E2}/Bosses/BOS_110_Lamassu.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_120_ScorpionKing.glb", $"{E2}/Bosses/BOS_120_ScorpionKing.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_130_Hydra.glb", $"{E2}/Bosses/BOS_130_Hydra.asset", Kind.Boss, 2.8f),
            new Entry($"{Art}/Bosses/BOS_140_Sphinx.glb", $"{E2}/Bosses/BOS_140_Sphinx.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_150_DariusIII.glb", $"{E2}/Bosses/BOS_150_DariusIII.asset", Kind.Boss, 2.8f),
            new Entry($"{Art}/Bosses/BOS_160_HannibalElephants.glb", $"{E2}/Bosses/BOS_160_HannibalElephants.asset", Kind.Boss, 3.0f),
            new Entry($"{Art}/Bosses/BOS_170_GaulHordes.glb", $"{E2}/Bosses/BOS_170_GaulHordes.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_180_HarpyFlock.glb", $"{E2}/Bosses/BOS_180_HarpyFlock.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_190_ShadowLegion.glb", $"{E2}/Bosses/BOS_190_ShadowLegion.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_200_ColossusRhodes.glb", $"{E2}/Bosses/BOS_200_ColossusRhodes.asset", Kind.Boss, 4.0f),

            // Era 3 — Idade Média (replica/PROMPTS_3D_Era3.md). Pulados até o .glb existir.
            new Entry($"{Art}/Heroes/HER_08_AlMuallim/HER_08_AlMuallim.glb", $"{E3}/Heroes/HER_08_AlMuallim.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_09_Karolus/HER_09_Karolus.glb", $"{E3}/Heroes/HER_09_Karolus.asset", Kind.Hero, 1.9f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_10_Temujin/HER_10_Temujin.glb", $"{E3}/Heroes/HER_10_Temujin.asset", Kind.Hero, 2.2f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_11_Jehanne/HER_11_Jehanne.glb", $"{E3}/Heroes/HER_11_Jehanne.asset", Kind.Hero, 1.9f, relaxArms: true),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Raider.glb", $"{E3}/Enemies/CRP_E3_Raider.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Berserker.glb", $"{E3}/Enemies/CRP_E3_Berserker.asset", Kind.Creep, 1.8f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_DuneRaider.glb", $"{E3}/Enemies/CRP_E3_DuneRaider.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Crow.glb", $"{E3}/Enemies/CRP_E3_Crow.asset", Kind.Creep, 0.9f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_ManAtArms.glb", $"{E3}/Enemies/CRP_E3_ManAtArms.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Knight.glb", $"{E3}/Enemies/CRP_E3_Knight.asset", Kind.Creep, 2.2f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_HorseArcher.glb", $"{E3}/Enemies/CRP_E3_HorseArcher.asset", Kind.Creep, 2.2f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_PlagueRat.glb", $"{E3}/Enemies/CRP_E3_PlagueRat.asset", Kind.Creep, 0.6f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Archer.glb", $"{E3}/Enemies/CRP_E3_Archer.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_SiegeRam.glb", $"{E3}/Enemies/CRP_E3_SiegeRam.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_SiegeTower.glb", $"{E3}/Enemies/CRP_E3_SiegeTower.asset", Kind.Creep, 3.2f),
            new Entry($"{Art}/Creeps/E3/CRP_E3_Shinobi.glb", $"{E3}/Enemies/CRP_E3_Shinobi.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Bosses/BOS_210_Drakkar.glb", $"{E3}/Bosses/BOS_210_Drakkar.asset", Kind.Boss, 2.8f),
            new Entry($"{Art}/Bosses/BOS_220_DuneRaiders.glb", $"{E3}/Bosses/BOS_220_DuneRaiders.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_230_BlackKnights.glb", $"{E3}/Bosses/BOS_230_BlackKnights.asset", Kind.Boss, 2.8f),
            new Entry($"{Art}/Bosses/BOS_240_SaxonShieldWall.glb", $"{E3}/Bosses/BOS_240_SaxonShieldWall.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_250_ShinobiClan.glb", $"{E3}/Bosses/BOS_250_ShinobiClan.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_260_JinFortress.glb", $"{E3}/Bosses/BOS_260_JinFortress.asset", Kind.Boss, 3.4f),
            new Entry($"{Art}/Bosses/BOS_270_PlagueRats.glb", $"{E3}/Bosses/BOS_270_PlagueRats.asset", Kind.Boss, 2.2f),
            new Entry($"{Art}/Bosses/BOS_280_Longbowmen.glb", $"{E3}/Bosses/BOS_280_Longbowmen.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_290_Trebuchet.glb", $"{E3}/Bosses/BOS_290_Trebuchet.asset", Kind.Boss, 3.6f),
            new Entry($"{Art}/Bosses/BOS_300_GreatBombard.glb", $"{E3}/Bosses/BOS_300_GreatBombard.asset", Kind.Boss, 3.8f),

            // Era 4 (replica/PROMPTS_3D_Era4.md). Pulados até o .glb existir.
            new Entry($"{Art}/Heroes/HER_12_Gutenberg/HER_12_Gutenberg.glb", $"{E4}/Heroes/HER_12_Gutenberg.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_13_Colombo/HER_13_Colombo.glb", $"{E4}/Heroes/HER_13_Colombo.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_14_Leonardo/HER_14_Leonardo.glb", $"{E4}/Heroes/HER_14_Leonardo.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_15_Lutero/HER_15_Lutero.glb", $"{E4}/Heroes/HER_15_Lutero.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_16_Newton/HER_16_Newton.glb", $"{E4}/Heroes/HER_16_Newton.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Pikeman.glb", $"{E4}/Enemies/CRP_E4_Pikeman.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Pirate.glb", $"{E4}/Enemies/CRP_E4_Pirate.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Censor.glb", $"{E4}/Enemies/CRP_E4_Censor.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Musketeer.glb", $"{E4}/Enemies/CRP_E4_Musketeer.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_ClockworkSoldier.glb", $"{E4}/Enemies/CRP_E4_ClockworkSoldier.asset", Kind.Creep, 1.8f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Homunculus.glb", $"{E4}/Enemies/CRP_E4_Homunculus.asset", Kind.Creep, 0.9f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Ornithopter.glb", $"{E4}/Enemies/CRP_E4_Ornithopter.asset", Kind.Creep, 1.4f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_SteamCrawler.glb", $"{E4}/Enemies/CRP_E4_SteamCrawler.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_CannonCart.glb", $"{E4}/Enemies/CRP_E4_CannonCart.asset", Kind.Creep, 1.5f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_Galleon.glb", $"{E4}/Enemies/CRP_E4_Galleon.asset", Kind.Creep, 3.0f),
            new Entry($"{Art}/Creeps/E4/CRP_E4_BronzeGolem.glb", $"{E4}/Enemies/CRP_E4_BronzeGolem.asset", Kind.Creep, 2.2f),
            new Entry($"{Art}/Bosses/BOS_310_Censors.glb", $"{E4}/Bosses/BOS_310_Censors.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_320_HarborKraken.glb", $"{E4}/Bosses/BOS_320_HarborKraken.asset", Kind.Boss, 3.0f),
            new Entry($"{Art}/Bosses/BOS_330_StormSerpent.glb", $"{E4}/Bosses/BOS_330_StormSerpent.asset", Kind.Boss, 2.8f),
            new Entry($"{Art}/Bosses/BOS_340_PirateGalleons.glb", $"{E4}/Bosses/BOS_340_PirateGalleons.asset", Kind.Boss, 3.2f),
            new Entry($"{Art}/Bosses/BOS_350_SiegeEngines.glb", $"{E4}/Bosses/BOS_350_SiegeEngines.asset", Kind.Boss, 3.2f),
            new Entry($"{Art}/Bosses/BOS_360_MusketeerFormation.glb", $"{E4}/Bosses/BOS_360_MusketeerFormation.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_370_DogmaticGolem.glb", $"{E4}/Bosses/BOS_370_DogmaticGolem.asset", Kind.Boss, 3.2f),
            new Entry($"{Art}/Bosses/BOS_380_CorruptAlchemist.glb", $"{E4}/Bosses/BOS_380_CorruptAlchemist.asset", Kind.Boss, 2.4f),
            new Entry($"{Art}/Bosses/BOS_390_AstroAutomaton.glb", $"{E4}/Bosses/BOS_390_AstroAutomaton.asset", Kind.Boss, 3.2f),
            new Entry($"{Art}/Bosses/BOS_400_SteamDreadnought.glb", $"{E4}/Bosses/BOS_400_SteamDreadnought.asset", Kind.Boss, 4.0f),

            // Era 5 (replica/PROMPTS_3D_Era5.md). Pulados até o .glb existir.
            new Entry($"{Art}/Heroes/HER_17_Napoleon/HER_17_Napoleon.glb", $"{E5}/Heroes/HER_17_Napoleon.asset", Kind.Hero, 1.7f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_18_Marx/HER_18_Marx.glb", $"{E5}/Heroes/HER_18_Marx.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_19_Einstein/HER_19_Einstein.glb", $"{E5}/Heroes/HER_19_Einstein.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_20_Bapu/HER_20_Bapu.glb", $"{E5}/Heroes/HER_20_Bapu.asset", Kind.Hero, 1.7f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_21_Turing/HER_21_Turing.glb", $"{E5}/Heroes/HER_21_Turing.asset", Kind.Hero, 1.8f, relaxArms: true),
            new Entry($"{Art}/Heroes/HER_22_Neil/HER_22_Neil.glb", $"{E5}/Heroes/HER_22_Neil.asset", Kind.Hero, 1.9f, relaxArms: true),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Rifleman.glb", $"{E5}/Enemies/CRP_E5_Rifleman.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Grenadier.glb", $"{E5}/Enemies/CRP_E5_Grenadier.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Agent.glb", $"{E5}/Enemies/CRP_E5_Agent.asset", Kind.Creep, 1.7f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Drone.glb", $"{E5}/Enemies/CRP_E5_Drone.asset", Kind.Creep, 1.0f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Worker.glb", $"{E5}/Enemies/CRP_E5_Worker.asset", Kind.Creep, 1.4f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Mutant.glb", $"{E5}/Enemies/CRP_E5_Mutant.asset", Kind.Creep, 2.0f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_CyberSoldier.glb", $"{E5}/Enemies/CRP_E5_CyberSoldier.asset", Kind.Creep, 1.9f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Tank.glb", $"{E5}/Enemies/CRP_E5_Tank.asset", Kind.Creep, 1.8f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_Zeppelin.glb", $"{E5}/Enemies/CRP_E5_Zeppelin.asset", Kind.Creep, 3.0f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_MechWalker.glb", $"{E5}/Enemies/CRP_E5_MechWalker.asset", Kind.Creep, 3.4f),
            new Entry($"{Art}/Creeps/E5/CRP_E5_DataWraith.glb", $"{E5}/Enemies/CRP_E5_DataWraith.asset", Kind.Creep, 1.6f),
            new Entry($"{Art}/Bosses/BOS_410_WinterGiant.glb", $"{E5}/Bosses/BOS_410_WinterGiant.asset", Kind.Boss, 3.6f),
            new Entry($"{Art}/Bosses/BOS_420_TankMkI.glb", $"{E5}/Bosses/BOS_420_TankMkI.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_430_FactoryGolem.glb", $"{E5}/Bosses/BOS_430_FactoryGolem.asset", Kind.Boss, 3.4f),
            new Entry($"{Art}/Bosses/BOS_440_WarZeppelin.glb", $"{E5}/Bosses/BOS_440_WarZeppelin.asset", Kind.Boss, 3.6f),
            new Entry($"{Art}/Bosses/BOS_450_AtomicElemental.glb", $"{E5}/Bosses/BOS_450_AtomicElemental.asset", Kind.Boss, 3.0f),
            new Entry($"{Art}/Bosses/BOS_460_DiscordArmies.glb", $"{E5}/Bosses/BOS_460_DiscordArmies.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_470_StealthSub.glb", $"{E5}/Bosses/BOS_470_StealthSub.asset", Kind.Boss, 2.6f),
            new Entry($"{Art}/Bosses/BOS_480_CipherMachine.glb", $"{E5}/Bosses/BOS_480_CipherMachine.asset", Kind.Boss, 3.0f),
            new Entry($"{Art}/Bosses/BOS_490_SentinelMainframe.glb", $"{E5}/Bosses/BOS_490_SentinelMainframe.asset", Kind.Boss, 3.2f),
            new Entry($"{Art}/Bosses/BOS_500_Entropy.glb", $"{E5}/Bosses/BOS_500_Entropy.asset", Kind.Boss, 4.5f),
        };

        /// <summary>Arquivo de uma pose do herói (ordem de HeroPose).</summary>
        public static string PoseGlb(Entry e, HeroPose pose) => $"{e.Dir}/{e.Name}_{pose}.glb";
        public static bool HasPoses(Entry e) => e.Kind == Kind.Hero && File.Exists(PoseGlb(e, HeroPose.Idle));
        /// <summary>O .glb que define escala e textura: a pose Idle, se houver poses; senão o modelo único.</summary>
        public static string MainGlb(Entry e) => HasPoses(e) ? PoseGlb(e, HeroPose.Idle) : e.Glb;

        [MenuItem("Tools/Chrono/Importar modelos 3D (Era 1)")]
        public static void Run()
        {
            var log = new StringBuilder("ModelPrefabBuilder:\n");
            foreach (Entry e in Entries)
            {
                if (!File.Exists(MainGlb(e))) { log.AppendLine($"  — {e.Name}: .glb não encontrado (pulado)"); continue; }
                // um modelo com problema não pode impedir os outros de entrar (nem o salvamento no fim)
                try { log.AppendLine($"  {e.Name}: {Build(e)}"); }
                catch (System.Exception ex)
                {
                    log.AppendLine($"  {e.Name}: ERRO {ex.GetType().Name}: {ex.Message}");
                    Debug.LogException(ex);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log(log.ToString());
        }

        /// <summary>Malha e textura base de um .glb importado pelo glTFast (null se não importou).</summary>
        static Mesh LoadMesh(string glb, out Texture baseMap)
        {
            baseMap = null;
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(glb);
            var mf = imported != null ? imported.GetComponentInChildren<MeshFilter>(true) : null;
            if (mf == null || mf.sharedMesh == null) return null;
            var r = mf.GetComponent<Renderer>();
            baseMap = r != null ? FindBaseTexture(r.sharedMaterial) : null;
            return mf.sharedMesh;
        }

        static string Build(Entry e)
        {
            if (e.LiveRig) return BuildLiveRig(e);
            Mesh mesh = NeedsBake(e) ? BakeStatic(e, out Texture baseMap) : LoadMesh(MainGlb(e), out baseMap);
            if (mesh == null) return "ERRO: o Unity não importou o .glb ou ele não tem malha (o pacote com.unity.cloud.gltfast está instalado?)";

            // Material URP/Lit (o URP/Lit ignora cor de vértice: a cor tem de vir de textura, ver normalize_glb.py)
            var mat = AssetDatabase.LoadAssetAtPath<Material>(e.MaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find(LitShader)) { name = "MAT_" + e.Name };
                AssetDatabase.CreateAsset(mat, e.MaterialPath);
            }
            mat.shader = Shader.Find(LitShader);
            mat.enableInstancing = true;   // creeps: Graphics.RenderMeshInstanced (GDD §3.5)
            mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", baseMap != null ? Color.white : new Color(0.7f, 0.7f, 0.7f));
            mat.SetFloat("_Smoothness", 0.15f);
            mat.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);   // Render Face: Both
            mat.doubleSidedGI = true;
            EditorUtility.SetDirty(mat);

            // Prefab: malha já normalizada (pivô na base, frente em +Z). Com poses: um filho por pose,
            // todos com o mesmo material (a textura do Tripo é um atlas único para as 5 poses).
            var go = new GameObject("PFB_" + e.Name);
            int poses = 0;
            if (HasPoses(e))
            {
                var view = go.AddComponent<HeroPoseView>();
                foreach (HeroPose pose in System.Enum.GetValues(typeof(HeroPose)))
                {
                    Mesh pm = LoadMesh(PoseGlb(e, pose), out _);
                    if (pm == null) continue;
                    var child = new GameObject(pose.ToString());
                    child.transform.SetParent(go.transform, false);
                    child.AddComponent<MeshFilter>().sharedMesh = pm;
                    child.AddComponent<MeshRenderer>().sharedMaterial = mat;
                    child.SetActive(pose == HeroPose.Idle);
                    view.Poses[(int)pose] = child;
                    poses++;
                }
            }
            else
            {
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, e.PrefabPath);
            Object.DestroyImmediate(go);

            string link = Link(e, prefab, mesh, mat);
            string walk = e.Kind == Kind.Creep || e.Kind == Kind.Boss ? BakeWalk(e) : null;
            string check = Validate(e);
            return $"{mesh.triangles.Length / 3} tris, textura {(baseMap != null ? "sim" : "NÃO")}, " +
                   (poses > 0 ? $"{poses} poses, " : "") + (walk != null ? walk + ", " : "") + link +
                   (check != null ? $" — AVISO: {check}" : " — OK");
        }

        static string Link(Entry e, GameObject prefab, Mesh mesh, Material mat)
        {
            switch (e.Kind)
            {
                case Kind.Hero:
                {
                    var hero = AssetDatabase.LoadAssetAtPath<HeroDataSO>(e.Data);
                    if (hero == null) return "ERRO: HeroDataSO não encontrado";
                    hero.ViewPrefab = MakeAddressable(prefab, e.Name);
                    // projétil do ataque = o adereço da mão direita (01/12: a lança de verdade do Krog, não o desenho 2D)
                    hero.ProjectileMesh = null;
                    hero.ProjectileMaterial = null;
                    if (!string.IsNullOrEmpty(e.RightProp) && File.Exists(e.RightProp))
                    {
                        Mesh pm = LoadMesh(e.RightProp, out Texture ptex);
                        if (pm != null)
                        {
                            string pn = Path.GetFileNameWithoutExtension(e.RightProp);
                            hero.ProjectileMesh = pm;
                            hero.ProjectileMaterial = LitMaterial($"{Path.GetDirectoryName(e.RightProp).Replace('\\', '/')}/MAT_{pn}.mat", "MAT_" + pn, ptex);
                        }
                    }
                    EditorUtility.SetDirty(hero);
                    return "HeroDataSO.ViewPrefab" + (hero.ProjectileMesh != null ? " + lança 3D como projétil" : "");
                }
                case Kind.Boss:
                {
                    var boss = AssetDatabase.LoadAssetAtPath<BossDataSO>(e.Data);
                    if (boss == null) return "ERRO: BossDataSO não encontrado";
                    boss.VatMesh = mesh;          // o chefe anda pelo caminho: desenhado pelo UnitRenderer
                    boss.VatMaterial = mat;
                    boss.ViewPrefab = MakeAddressable(prefab, e.Name);   // para cinemáticas futuras
                    EditorUtility.SetDirty(boss);
                    return "BossDataSO.VatMesh/VatMaterial + ViewPrefab";
                }
                case Kind.Creep:
                {
                    var enemy = AssetDatabase.LoadAssetAtPath<EnemyDataSO>(e.Data);
                    if (enemy == null) return "ERRO: EnemyDataSO não encontrado";
                    enemy.VatMesh = mesh;
                    enemy.VatMaterial = mat;
                    EditorUtility.SetDirty(enemy);
                    return "EnemyDataSO.VatMesh/VatMaterial";
                }
                case Kind.Lair:
                {
                    var boss = AssetDatabase.LoadAssetAtPath<BossDataSO>(e.Data);
                    var theme = AssetDatabase.LoadAssetAtPath<EraBiomeThemeSO>(Theme);
                    if (boss == null || theme == null) return "ERRO: BossDataSO ou tema não encontrado";
                    var r = MakeAddressable(prefab, e.Name);
                    boss.LairPrefab = r;          // fase de chefe
                    theme.Portal = r;             // fases comuns: a mesma caverna (Covil do Krog)
                    EditorUtility.SetDirty(boss);
                    EditorUtility.SetDirty(theme);
                    return "BossDataSO.LairPrefab + tema.Portal";
                }
                case Kind.Tower:
                case Kind.Pedestal:
                case Kind.Core:
                {
                    var theme = AssetDatabase.LoadAssetAtPath<EraBiomeThemeSO>(Theme);
                    if (theme == null) return "ERRO: tema THM_E1_Tundra não encontrado (rode Gerar dados do MVP)";
                    string oldGuid = e.Kind == Kind.Tower && theme.TowerSkins[e.Archetype].BaseL1 != null
                                     ? theme.TowerSkins[e.Archetype].BaseL1.AssetGUID : null;
                    var r = MakeAddressable(prefab, e.Name);
                    if (e.Kind == Kind.Pedestal) theme.Pedestal = r;
                    else if (e.Kind == Kind.Core) theme.Core = r;
                    else theme.TowerSkins[e.Archetype].BaseL1 = r;
                    EditorUtility.SetDirty(theme);
                    // A Era 2 usa as torres, o pedestal e o núcleo da Era 1 até ganhar modelos próprios
                    foreach (string other in new[] { Theme2, Theme3, Theme4, Theme5 })
                    {
                        var t2 = AssetDatabase.LoadAssetAtPath<EraBiomeThemeSO>(other);
                        if (t2 == null) continue;
                        // modelo trocado (ex.: torre de presas → Caçador): as eras que usavam o antigo emprestado passam ao novo
                        if (!string.IsNullOrEmpty(oldGuid) && e.Archetype < t2.TowerSkins.Length
                            && t2.TowerSkins[e.Archetype].BaseL1 != null && t2.TowerSkins[e.Archetype].BaseL1.AssetGUID == oldGuid)
                            t2.TowerSkins[e.Archetype].BaseL1 = r;
                        MvpDataGenerator.CopyModelLinks(theme, t2); EditorUtility.SetDirty(t2);
                    }
                    return e.Kind == Kind.Tower ? $"tema.TowerSkins[{(TowerArchetype)e.Archetype}].BaseL1" : $"tema.{e.Kind}";
                }
                default:
                    return "prefab (props ainda não são espalhados no mapa: Fase C)";
            }
        }

        static AssetReferenceGameObject MakeAddressable(GameObject prefab, string address)
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(prefab));
            var entry = settings.CreateOrMoveEntry(guid, settings.DefaultGroup);
            entry.address = address;
            return new AssetReferenceGameObject(guid);
        }

        // =====================================================================================
        // Modelos com esqueleto (Tripo rig) e apelidos → malha estática para o jogo
        // =====================================================================================
        /// <summary>O .glb tem esqueleto (SkinnedMeshRenderer) ou é um apelido de outro bicho?</summary>
        static bool NeedsBake(Entry e)
        {
            if (e.Alias != null) return true;
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(MainGlb(e));
            return imported != null && imported.GetComponentInChildren<MeshFilter>(true) == null
                && imported.GetComponentInChildren<SkinnedMeshRenderer>(true) != null;
        }

        /// <summary>
        /// Tira a malha da pose atual do rig (com a frente/altura que o orient_rigged_glb.py pôs no nó raiz),
        /// abaixa os braços se for humanoide em T-pose, põe o pivô na base, escala para Entry.Height e grava
        /// em MESH_&lt;nome&gt;.asset (mantém as referências se já existir).
        /// </summary>
        static Mesh BakeStatic(Entry e, out Texture baseMap)
        {
            baseMap = null;
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(MainGlb(e));
            if (imported == null) return null;
            var inst = (GameObject)Object.Instantiate(imported);
            try
            {
                inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                inst.transform.localScale = Vector3.one;
                Mesh baked;
                Matrix4x4 toRoot;
                var smr = inst.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (smr != null && smr.sharedMesh != null)
                {
                    if (e.RelaxArms) RelaxArms(inst.transform);
                    baked = new Mesh { name = "MESH_" + e.Name };
                    smr.BakeMesh(baked, false);                 // espaço local do renderer, sem escala
                    toRoot = smr.transform.localToWorldMatrix;  // a raiz está na origem: mundo = espaço do modelo
                    baseMap = FindBaseTexture(smr.sharedMaterial);
                }
                else
                {
                    var mf = inst.GetComponentInChildren<MeshFilter>(true);
                    if (mf == null || mf.sharedMesh == null) return null;
                    baked = Object.Instantiate(mf.sharedMesh);
                    baked.name = "MESH_" + e.Name;
                    toRoot = mf.transform.localToWorldMatrix;
                    var r = mf.GetComponent<Renderer>();
                    baseMap = r != null ? FindBaseTexture(r.sharedMaterial) : null;
                }

                // Bichos com esqueleto (07/12): a malha do rig chega com a cabeça em −X (a rotação de frente que o
                // orient_rigged_glb.py põe no nó raiz se perde aqui). Gira 90° para a frente ficar em +Z, senão o
                // bicho anda de lado. Humanoides com esqueleto vivo (Krog, campeões) não passam por aqui.
                if (smr != null && GaitOf(e.Name) != Gait.None) toRoot = Matrix4x4.Rotate(Quaternion.Euler(0f, 90f, 0f)) * toRoot;
                Vector3[] v = baked.vertices;
                Vector3[] n = baked.normals;
                for (int i = 0; i < v.Length; i++) v[i] = toRoot.MultiplyPoint3x4(v[i]);
                if (n != null && n.Length == v.Length)
                    for (int i = 0; i < n.Length; i++) n[i] = toRoot.MultiplyVector(n[i]).normalized;
                // pivô no centro da base e altura exata (o jogo amplia unidades por ArtLibrary.UnitScale)
                var b = new Bounds(v[0], Vector3.zero);
                for (int i = 1; i < v.Length; i++) b.Encapsulate(v[i]);
                float k = e.Height > 0f && b.size.y > 1e-4f ? e.Height / b.size.y : 1f;
                var offset = new Vector3(b.center.x, b.min.y, b.center.z);
                for (int i = 0; i < v.Length; i++) v[i] = (v[i] - offset) * k;
                baked.vertices = v;
                if (n != null && n.Length == v.Length) baked.normals = n;
                baked.boneWeights = null;
                baked.bindposes = new Matrix4x4[0];
                baked.RecalculateBounds();

                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(e.BakedMeshPath);
                if (existing != null)
                {
                    EditorUtility.CopySerialized(baked, existing);
                    Object.DestroyImmediate(baked);
                    EditorUtility.SetDirty(existing);
                    return existing;
                }
                AssetDatabase.CreateAsset(baked, e.BakedMeshPath);
                return baked;
            }
            finally { Object.DestroyImmediate(inst); }
        }

        /// <summary>
        /// T-pose → braços para baixo (~65°): gira cada braço (osso "…LeftArm"/"…RightArm", nomes do rig Mixamo)
        /// em torno da frente do personagem, no sentido que abaixa a mão.
        /// </summary>
        static void RelaxArms(Transform root)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                bool arm = (n.EndsWith("LeftArm") || n.EndsWith("RightArm")) && !n.Contains("Fore");
                if (!arm) continue;
                Transform hand = null;
                foreach (Transform c in t.GetComponentsInChildren<Transform>(true))
                    if (c != t && c.name.Contains("Hand")) { hand = c; break; }
                if (hand == null) continue;
                float before = hand.position.y;
                t.RotateAround(t.position, Vector3.forward, 65f);
                if (hand.position.y > before) t.RotateAround(t.position, Vector3.forward, -130f);
            }
        }

        // =====================================================================================
        // Herói com esqueleto vivo (HeroRigPoser): o prefab guarda o modelo com SkinnedMeshRenderer
        // =====================================================================================
        static Material LitMaterial(string path, string name, Texture baseMap)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find(LitShader)) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = Shader.Find(LitShader);
            mat.enableInstancing = true;   // a lança do Krog também é desenhada em lote como projétil
            mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", baseMap != null ? Color.white : new Color(0.7f, 0.7f, 0.7f));
            mat.SetFloat("_Smoothness", 0.15f);
            // 01/12: as duas faces, como nos modelos parados (Build): os modelos do Tripo têm cascas abertas (pelo dos
            // ombros, saia) e só com a frente apareciam buracos na textura do Krog conforme o ângulo
            mat.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
            mat.doubleSidedGI = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Transform Bone(Transform root, string suffix)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == suffix || t.name.EndsWith(":" + suffix)) return t;
            return null;
        }

        /// <summary>Pasta e prefixo das animações do Mixamo do herói: Art/Heroes/HER_xx_Nome/Anim/HER_xx_Nome@Pose.fbx</summary>
        static string AnimPath(Entry e, string pose) =>
            $"{e.Dir}/Anim/{(e.Kind == Kind.Hero ? Path.GetFileNameWithoutExtension(e.Data) : e.Name)}@{pose}.fbx";
        static readonly string[] AnimPoses = { "Idle", "Walk", "Attack", "Skill", "Victory" };

        /// <summary>
        /// Cria (ou refaz) o AnimatorController do herói com os 5 estados das animações do Mixamo. Ataque e habilidade
        /// voltam sozinhos para Idle no fim; ataque mais rápido (o golpe dura ~1 s no jogo).
        /// </summary>
        const float AttackSeconds = 0.8f, SkillSeconds = 1.6f;

        static RuntimeAnimatorController BuildController(Entry e)
        {
            string path = $"{e.Dir}/Anim/AC_{Path.GetFileNameWithoutExtension(e.Data)}.controller";
            AssetDatabase.DeleteAsset(path);
            var ac = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(path);
            var sm = ac.layers[0].stateMachine;
            UnityEditor.Animations.AnimatorState idle = null;
            var states = new System.Collections.Generic.Dictionary<string, UnityEditor.Animations.AnimatorState>();
            foreach (string pose in AnimPoses)
            {
                AnimationClip clip = null;
                foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(AnimPath(e, pose)))
                    if (o is AnimationClip c && !c.name.StartsWith("__preview__")) { clip = c; break; }
                if (clip == null) continue;
                var st = sm.AddState(pose);
                st.motion = clip;
                // golpes com duração fixa, qualquer que seja o clipe baixado (01/12: o Bayonet Stab de 3,3 s a 2,6× durava
                // 1,3 s e o Krog ataca a cada 1,2 s — recomeçava antes de terminar e vivia no meio da estocada)
                float target = pose == "Attack" ? AttackSeconds : pose == "Skill" ? SkillSeconds : 0f;
                st.speed = target > 0f && clip.length > 0f ? Mathf.Clamp(clip.length / target, 0.5f, 4f) : 1f;
                states[pose] = st;
                if (pose == "Idle") idle = st;
            }
            if (idle != null)
            {
                sm.defaultState = idle;
                foreach (string once in new[] { "Attack", "Skill" })
                {
                    if (!states.TryGetValue(once, out var st)) continue;
                    var t = st.AddTransition(idle);
                    t.hasExitTime = true;
                    t.exitTime = 0.9f;
                    t.duration = 0.15f;
                    t.hasFixedDuration = true;
                }
            }
            EditorUtility.SetDirty(ac);
            return ac;
        }

        /// <summary>Caixa da malha como está agora (pose atual, em coordenadas do mundo).</summary>
        static Bounds PosedBounds(SkinnedMeshRenderer smr)
        {
            var m = new Mesh();
            smr.BakeMesh(m, true);
            Vector3[] v = m.vertices;
            Object.DestroyImmediate(m);
            if (v.Length == 0) return smr.bounds;
            Transform t = smr.transform;
            var b = new Bounds(t.position + t.rotation * v[0], Vector3.zero);
            for (int i = 1; i < v.Length; i++) b.Encapsulate(t.position + t.rotation * v[i]);
            return b;
        }

        static string BuildLiveRig(Entry e)
        {
            // Com animações do Mixamo (Anim/<herói>@Idle.fbx, com pele): o modelo vem do FBX e ganha Animator.
            // Sem elas: o .glb do Tripo com poses pelos ossos (HeroRigPoser).
            bool animated = File.Exists(AnimPath(e, "Idle"));
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(animated ? AnimPath(e, "Idle") : e.Glb);
            if (imported == null) return "ERRO: o Unity não importou o .glb (o pacote com.unity.cloud.gltfast está instalado?)";
            var go = new GameObject("PFB_" + e.Name);
            var model = (GameObject)Object.Instantiate(imported, go.transform);
            model.name = e.Name;
            var smr = model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (smr == null || smr.sharedMesh == null) { Object.DestroyImmediate(go); return "ERRO: o .glb não tem malha com esqueleto"; }

            // altura exata e pivô no centro da base (a frente +Z já vem do orient_rigged_glb.py).
            // 01/12: medido na pose de verdade (Idle, malha deformada). O smr.bounds do FBX do Mixamo é relativo ao osso
            // raiz e saía deslocado: o Krog girava em volta do pé esquerdo em vez do meio do corpo.
            if (animated)
            {
                AnimationClip idle = null;
                foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(AnimPath(e, "Idle")))
                    if (o is AnimationClip c && !c.name.StartsWith("__preview__")) { idle = c; break; }
                if (idle != null) idle.SampleAnimation(model, 0f);
            }
            Bounds b = PosedBounds(smr);
            float k = e.Height > 0f && b.size.y > 1e-4f ? e.Height / b.size.y : 1f;
            model.transform.localScale *= k;
            b = PosedBounds(smr);
            model.transform.position -= new Vector3(b.center.x, b.min.y, b.center.z);

            // textura: a do .glb do Tripo (o FBX do Mixamo vem sem material)
            Texture baseMap = smr.sharedMaterial != null ? FindBaseTexture(smr.sharedMaterial) : null;
            if (baseMap == null)
            {
                var glb = AssetDatabase.LoadAssetAtPath<GameObject>(e.Glb);
                // o .glb pode ser estático (Caçador do Hunyuan: mesma malha e UV do FBX enviado ao Mixamo)
                var gsmr = glb != null ? glb.GetComponentInChildren<Renderer>(true) : null;
                if (gsmr != null) baseMap = FindBaseTexture(gsmr.sharedMaterial);
                if (baseMap == null)   // último recurso: a primeira textura guardada dentro do .glb
                    foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(e.Glb))
                        if (o is Texture2D t2d) { baseMap = t2d; break; }
            }
            Material mat = LitMaterial(e.MaterialPath, "MAT_" + e.Name, baseMap);
            smr.sharedMaterial = mat;
            smr.updateWhenOffscreen = false;
            Transform r = model.transform;

            if (animated)
            {
                var animator = model.GetComponent<Animator>();
                if (animator == null) animator = model.AddComponent<Animator>();   // (sem ??: objeto Unity "nulo falso")
                animator.runtimeAnimatorController = BuildController(e);
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                var driver = model.AddComponent<HeroAnimDriver>();
                driver.LeftHand = Bone(r, "LeftHand"); driver.LeftFinger = Bone(r, "LeftHandMiddle1");
                driver.RightHand = Bone(r, "RightHand"); driver.RightFinger = Bone(r, "RightHandMiddle1");
                driver.RightProp = MakeProp(e.RightProp, go.transform);
                driver.LeftProp = MakeProp(e.LeftProp, go.transform);
                driver.RightPropGrip = e.RightGrip;
                if (e.KeepRightProp) driver.KeepRightProp = true;
                if (!string.IsNullOrEmpty(e.Projectile))
                {
                    // projétil próprio (orbe): guardado desligado só para o jogo achar a malha; o cajado não sai da mão
                    driver.Projectile = MakeProp(e.Projectile, go.transform);
                    if (driver.Projectile != null) driver.Projectile.gameObject.SetActive(false);
                    driver.KeepRightProp = true;
                }
                go.AddComponent<HeroPoseView>().Anim = driver;
                // tudo o que o relatório usa é lido ANTES de destruir o objeto temporário (01/12: ler smr/animator/driver
                // depois do DestroyImmediate dava MissingReferenceException, o Krog não era ligado e a Gara nem era montada)
                Mesh animMesh = smr.sharedMesh;
                int animTris = animMesh.triangles.Length / 3;
                int clips = animator.runtimeAnimatorController.animationClips.Length;
                bool spear = driver.RightProp != null, torch = driver.LeftProp != null;
                GameObject animPrefab = PrefabUtility.SaveAsPrefabAsset(go, e.PrefabPath);
                Object.DestroyImmediate(go);
                string animLink = Link(e, animPrefab, animMesh, mat);
                string animCheck = Validate(e);
                return $"{animTris} tris, ANIMADO (Mixamo, {clips} animações), " +
                       $"textura {(baseMap != null ? "sim" : "NÃO")}" + (spear ? ", lança" : "") +
                       (torch ? ", tocha" : "") + ", " + animLink + (animCheck != null ? $" — AVISO: {animCheck}" : " — OK");
            }

            var poser = go.AddComponent<HeroRigPoser>();
            poser.LeftArm = Bone(r, "LeftArm"); poser.LeftForeArm = Bone(r, "LeftForeArm");
            poser.LeftHand = Bone(r, "LeftHand"); poser.LeftFinger = Bone(r, "LeftHandMiddle1");
            poser.RightArm = Bone(r, "RightArm"); poser.RightForeArm = Bone(r, "RightForeArm");
            poser.RightHand = Bone(r, "RightHand"); poser.RightFinger = Bone(r, "RightHandMiddle1");
            poser.Spine = Bone(r, "Spine");
            poser.RightProp = MakeProp(e.RightProp, go.transform);
            poser.LeftProp = MakeProp(e.LeftProp, go.transform);
            var view = go.AddComponent<HeroPoseView>();
            view.Rig = poser;

            Mesh rigMesh = smr.sharedMesh;
            int rigTris = rigMesh.triangles.Length / 3, bones = smr.bones.Length;
            bool hasSpear = poser.RightProp != null, hasTorch = poser.LeftProp != null;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, e.PrefabPath);
            Object.DestroyImmediate(go);
            string link = Link(e, prefab, rigMesh, mat);
            string check = Validate(e);
            return $"{rigTris} tris, esqueleto vivo ({bones} ossos), textura {(baseMap != null ? "sim" : "NÃO")}" +
                   (hasSpear ? ", lança" : "") + (hasTorch ? ", tocha" : "") + ", " + link +
                   (check != null ? $" — AVISO: {check}" : " — OK");
        }

        // =====================================================================================
        // Inimigos e chefes com caminhada do Mixamo → quadros de malha (o UnitRenderer desenha em lote, sem Animator)
        // =====================================================================================
        public const int WalkFrameCount = 12;   // ~12 quadros por passada: liso no celular e 12 draw calls por tipo animado
        public static string WalkPath(Entry e) => $"{e.Dir}/Anim/{e.Name}@Walk.fbx";
        static string WalkFramePath(Entry e, int f) => $"{e.Dir}/Anim/MESH_{e.Name}_Walk{f}.asset";

        /// <summary>
        /// Grava WalkFrameCount poses da caminhada (Anim/&lt;nome&gt;@Walk.fbx, With Skin, In Place) como malhas
        /// estáticas, com o mesmo pivô e a mesma escala do quadro 0, e liga em EnemyDataSO.WalkFrames.
        /// Sem o FBX, limpa os quadros (o inimigo volta ao passo procedural). null = não há caminhada.
        /// </summary>
        static string BakeWalk(Entry e)
        {
            var enemy = AssetDatabase.LoadAssetAtPath<EnemyDataSO>(e.Data);
            if (enemy == null) return null;
            string path = WalkPath(e);
            if (!File.Exists(path))
            {
                // Sem caminhada do Mixamo (bichos: o Mixamo não faz quadrúpedes): passada procedural assada em quadros
                Gait gait = GaitOf(e.Name);
                if (gait != Gait.None && enemy.VatMesh != null) return BakeProceduralWalk(e, enemy, gait);
                if (enemy.WalkFrames != null && enemy.WalkFrames.Length > 0) { enemy.WalkFrames = null; EditorUtility.SetDirty(enemy); }
                return null;
            }
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            AnimationClip clip = null;
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
                if (o is AnimationClip c && !c.name.StartsWith("__preview__")) { clip = c; break; }
            if (imported == null || clip == null || clip.length <= 0f) return "caminhada: FBX sem modelo ou sem animação";

            var inst = (GameObject)Object.Instantiate(imported);
            try
            {
                inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var smr = inst.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (smr == null || smr.sharedMesh == null) return "caminhada: FBX sem pele (baixe With Skin)";

                var meshes = new Mesh[WalkFrameCount];
                Vector3 offset = Vector3.zero;
                float k = 1f;
                for (int f = 0; f < WalkFrameCount; f++)
                {
                    clip.SampleAnimation(inst, clip.length * f / WalkFrameCount);
                    var m = new Mesh { name = $"MESH_{e.Name}_Walk{f}" };
                    smr.BakeMesh(m, true);
                    Matrix4x4 toRoot = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
                    Vector3[] v = m.vertices;
                    Vector3[] n = m.normals;
                    for (int i = 0; i < v.Length; i++) v[i] = toRoot.MultiplyPoint3x4(v[i]);
                    if (n != null && n.Length == v.Length)
                        for (int i = 0; i < n.Length; i++) n[i] = toRoot.MultiplyVector(n[i]).normalized;
                    if (f == 0)
                    {
                        // pivô e altura do primeiro quadro valem para todos (o sobe-e-desce do passo fica)
                        var b = new Bounds(v[0], Vector3.zero);
                        for (int i = 1; i < v.Length; i++) b.Encapsulate(v[i]);
                        k = e.Height > 0f && b.size.y > 1e-4f ? e.Height / b.size.y : 1f;
                        offset = new Vector3(b.center.x, b.min.y, b.center.z);
                    }
                    for (int i = 0; i < v.Length; i++) v[i] = (v[i] - offset) * k;
                    m.vertices = v;
                    if (n != null && n.Length == v.Length) m.normals = n;
                    m.boneWeights = null;
                    m.bindposes = new Matrix4x4[0];
                    m.RecalculateBounds();

                    string fp = WalkFramePath(e, f);
                    var existing = AssetDatabase.LoadAssetAtPath<Mesh>(fp);
                    if (existing != null)
                    {
                        EditorUtility.CopySerialized(m, existing);
                        Object.DestroyImmediate(m);
                        EditorUtility.SetDirty(existing);
                        meshes[f] = existing;
                    }
                    else
                    {
                        AssetDatabase.CreateAsset(m, fp);
                        meshes[f] = m;
                    }
                }
                enemy.WalkFrames = meshes;
                enemy.WalkCycle = clip.length;
                EditorUtility.SetDirty(enemy);
                return $"caminhada do Mixamo em {WalkFrameCount} quadros ({clip.length:0.00} s)";
            }
            finally { Object.DestroyImmediate(inst); }
        }

        // ---------------------------------------------------------------- passada procedural (07/12)
        // Quadrúpedes: acha as 4 patas pelos vértices que tocam o chão (um grupo por quadrante), e cada pata balança
        // para a frente e para trás a partir do "quadril", em trote (diagonais juntas), com o pé subindo no avanço e
        // o corpo subindo e descendo de leve. Aves de pernas grudadas: gingado (balanço lateral). Tudo assado em
        // WalkFrameCount malhas no editor: no jogo é igual à caminhada do Mixamo (quadros instanciados, zero GC).
        public enum Gait { None, Quad, Waddle }

        static readonly string[] QuadNames =
            { "Wolf", "Tiger", "Rhino", "Hyena", "Glyptodon", "Mammoth", "SabreTooth", "Bear", "Megatherium", "Lion",
              "PrimordialBeast", "Elephant", "Lamassu", "Sphinx", "Scorpion" };
        // em pé sobre duas pernas: gingado (o rinoceronte blindado e o gafanhoto saíram bípedes do gerador)
        static readonly string[] WaddleNames = { "TerrorBird", "ArmoredRhino", "Locust" };

        public static Gait GaitOf(string name)
        {
            foreach (string k in WaddleNames) if (name.Contains(k)) return Gait.Waddle;
            foreach (string k in QuadNames) if (name.Contains(k)) return Gait.Quad;
            return Gait.None;
        }

        struct Leg { public float X, Z, Radius, Phase; }

        static float Smooth(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        static string BakeProceduralWalk(Entry e, EnemyDataSO enemy, Gait gait)
        {
            Mesh src = enemy.VatMesh;
            Vector3[] baseV = src.vertices;
            if (baseV.Length == 0) return null;
            Bounds b = src.bounds;
            float H = Mathf.Max(1e-3f, b.size.y), minY = b.min.y;

            var legs = new List<Leg>();
            if (gait == Gait.Quad)
            {
                // pés: vértices nos 6% de baixo, separados em quadrantes pelo centro dos pés
                float fx = 0f, fz = 0f; int nf = 0;
                for (int i = 0; i < baseV.Length; i++)
                    if (baseV[i].y - minY < 0.06f * H) { fx += baseV[i].x; fz += baseV[i].z; nf++; }
                if (nf < 8) return "caminhada procedural: patas não encontradas";
                fx /= nf; fz /= nf;
                for (int q = 0; q < 4; q++)
                {
                    bool right = (q & 1) != 0, front = (q & 2) != 0;
                    var d = new List<float>();
                    float cx = 0f, cz = 0f; int n = 0;
                    for (int i = 0; i < baseV.Length; i++)
                    {
                        Vector3 v = baseV[i];
                        if (v.y - minY >= 0.06f * H || (v.x > fx) != right || (v.z > fz) != front) continue;
                        cx += v.x; cz += v.z; n++;
                    }
                    if (n == 0) continue;
                    cx /= n; cz /= n;
                    for (int i = 0; i < baseV.Length; i++)
                    {
                        Vector3 v = baseV[i];
                        if (v.y - minY >= 0.06f * H || (v.x > fx) != right || (v.z > fz) != front) continue;
                        d.Add(Mathf.Sqrt((v.x - cx) * (v.x - cx) + (v.z - cz) * (v.z - cz)));
                    }
                    d.Sort();
                    float rad = Mathf.Max(1e-3f, d[Mathf.Clamp((int)(d.Count * 0.8f) - 1, 0, d.Count - 1)]);
                    legs.Add(new Leg { X = cx, Z = cz, Radius = rad, Phase = right == front ? 0f : Mathf.PI });   // trote
                }
                if (legs.Count < 4) return "caminhada procedural: menos de 4 patas";
            }

            const float HipFrac = 0.42f;
            float amp = 22f * Mathf.Deg2Rad;
            var meshes = new Mesh[WalkFrameCount];
            var v2 = new Vector3[baseV.Length];
            for (int f = 0; f < WalkFrameCount; f++)
            {
                float t = 2f * Mathf.PI * f / WalkFrameCount;
                if (gait == Gait.Quad)
                {
                    float hip = HipFrac * H;
                    float bob = 0.02f * H * (0.5f - 0.5f * Mathf.Cos(2f * t));
                    for (int i = 0; i < baseV.Length; i++)
                    {
                        Vector3 v = baseV[i];
                        float yr = v.y - minY, dz = 0f, dy = 0f;
                        if (yr < hip)
                        {
                            // a pata mais próxima manda; coluna justa na frente/atrás (não pega tromba nem cauda)
                            float best = 0f, phase = 0f, grow = 1f + 0.35f * yr / hip;
                            for (int l = 0; l < legs.Count; l++)
                            {
                                Leg g = legs[l];
                                float ex = (v.x - g.X) / (1.2f * grow), ez = (v.z - g.Z) / grow;
                                float w = Smooth(g.Radius * 1.75f, g.Radius * 1.25f, Mathf.Sqrt(ex * ex + ez * ez));
                                if (w > best) { best = w; phase = g.Phase; }
                            }
                            best *= Smooth(hip, hip * 0.45f, yr);
                            if (best > 0f)
                            {
                                float lever = hip - yr;
                                dz = lever * Mathf.Sin(amp * Mathf.Sin(t + phase)) * best;
                                dy = Mathf.Max(0f, Mathf.Cos(t + phase)) * 0.09f * H * (1f - yr / hip) * best;   // pé sobe no avanço
                            }
                        }
                        v2[i] = new Vector3(v.x, v.y + dy + bob, v.z + dz);
                    }
                }
                else
                {
                    // gingado: balança de um lado para o outro sobre os pés e sobe a cada passo
                    Quaternion roll = Quaternion.AngleAxis(7f * Mathf.Sin(t), Vector3.forward);
                    float bob = 0.035f * H * Mathf.Abs(Mathf.Sin(t));
                    Vector3 pivot = new Vector3(b.center.x, minY, b.center.z);
                    for (int i = 0; i < baseV.Length; i++) v2[i] = pivot + roll * (baseV[i] - pivot) + Vector3.up * bob;
                }

                var m = Object.Instantiate(src);
                m.name = $"MESH_{e.Name}_Walk{f}";
                m.vertices = v2;
                m.RecalculateBounds();
                string fp = WalkFramePath(e, f);
                string dir = Path.GetDirectoryName(fp).Replace('\\', '/');
                if (!AssetDatabase.IsValidFolder(dir))
                    AssetDatabase.CreateFolder(Path.GetDirectoryName(dir).Replace('\\', '/'), Path.GetFileName(dir));
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(fp);
                if (existing != null)
                {
                    EditorUtility.CopySerialized(m, existing);
                    Object.DestroyImmediate(m);
                    EditorUtility.SetDirty(existing);
                    meshes[f] = existing;
                }
                else
                {
                    AssetDatabase.CreateAsset(m, fp);
                    meshes[f] = m;
                }
            }
            enemy.WalkFrames = meshes;
            enemy.WalkCycle = e.Kind == Kind.Boss ? 1.1f : 0.75f;   // chefe pesado: passada mais lenta
            EditorUtility.SetDirty(enemy);
            return $"passada procedural ({(gait == Gait.Quad ? "4 patas" : "gingado")}, {WalkFrameCount} quadros)";
        }

        /// <summary>Adereço estático (lança, tocha) como filho do prefab; o HeroRigPoser o prende à mão no Awake.</summary>
        static Transform MakeProp(string glb, Transform parent)
        {
            if (string.IsNullOrEmpty(glb)) return null;
            Mesh mesh = LoadMesh(glb, out Texture tex);
            if (mesh == null) { Debug.LogWarning("[Modelos] adereço não importado: " + glb); return null; }
            string name = Path.GetFileNameWithoutExtension(glb);
            Material mat = LitMaterial($"{Path.GetDirectoryName(glb).Replace('\\', '/')}/MAT_{name}.mat", "MAT_" + name, tex);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go.transform;
        }

        static string ValidateLiveRig(Entry e)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(e.PrefabPath);
            if (prefab == null) return "prefab não gerado";
            var anim = prefab.GetComponentInChildren<HeroAnimDriver>(true);
            if (anim != null)
            {
                var a = anim.GetComponent<Animator>();
                int need = e.Kind == Kind.Hero ? 5 : 3;   // campeão fica no pedestal: Idle, Attack e Victory bastam
                if (a == null || a.runtimeAnimatorController == null || a.runtimeAnimatorController.animationClips.Length < need)
                    return e.Kind == Kind.Hero ? "Animator sem as 5 animações (Idle, Walk, Attack, Skill, Victory) em Anim/"
                                               : "Animator sem Idle, Attack e Victory em Anim/";
                return anim.RightHand == null ? "mão direita (mixamorig:RightHand) não encontrada" : null;
            }
            var poser = prefab.GetComponent<HeroRigPoser>();
            if (poser == null || poser.LeftArm == null || poser.RightArm == null || poser.Spine == null)
                return "ossos do rig Mixamo não encontrados (LeftArm/RightArm/Spine)";
            var smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (smr == null) return "sem SkinnedMeshRenderer";
            return null;
        }

        static Texture FindBaseTexture(Material m)
        {
            if (m == null) return null;
            // glTFast (shader graphs glTF) usa baseColorTexture; os demais cobrem URP/Built-in.
            foreach (string p in new[] { "baseColorTexture", "_BaseMap", "_MainTex", "_BaseColorMap" })
                if (m.HasProperty(p) && m.GetTexture(p) != null) return m.GetTexture(p);
            return null;
        }

        /// <summary>Verifica pivô, altura e ligação aos dados. null = tudo certo. Usado pelos testes EditMode.</summary>
        public static string Validate(Entry e)
        {
            if (e.LiveRig) return ValidateLiveRig(e);
            Mesh mesh = NeedsBake(e) ? AssetDatabase.LoadAssetAtPath<Mesh>(e.BakedMeshPath) : LoadMesh(MainGlb(e), out _);
            if (mesh == null) return "malha não importada";
            Bounds b = mesh.bounds;
            if (Mathf.Abs(b.min.y) > 0.01f) return $"pivô fora da base (min.y = {b.min.y:0.000})";
            if (e.Height > 0f && Mathf.Abs(b.size.y - e.Height) > e.Height * 0.02f) return $"altura {b.size.y:0.00} m, esperado {e.Height:0.00} m";
            float w = Mathf.Max(b.size.x, b.size.z);
            if (e.Width > 0f && Mathf.Abs(w - e.Width) > e.Width * 0.02f) return $"largura {w:0.00} m, esperado {e.Width:0.00} m";

            var mat = AssetDatabase.LoadAssetAtPath<Material>(e.MaterialPath);
            if (mat == null || mat.shader == null || mat.shader.name != LitShader) return $"material sem {LitShader}";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(e.PrefabPath);
            if (prefab == null) return "prefab não criado";
            if (HasPoses(e))
            {
                var view = prefab.GetComponent<HeroPoseView>();
                if (view == null || view.Poses.Length < 5 || view.Poses[(int)HeroPose.Idle] == null) return "prefab sem HeroPoseView/poses";
                foreach (HeroPose pose in System.Enum.GetValues(typeof(HeroPose)))
                    if (view.Poses[(int)pose] == null) return $"pose {pose} ausente ({PoseGlb(e, pose)})";
            }

            switch (e.Kind)
            {
                case Kind.Hero:
                    var hero = AssetDatabase.LoadAssetAtPath<HeroDataSO>(e.Data);
                    if (hero == null || hero.ViewPrefab == null || !hero.ViewPrefab.RuntimeKeyIsValid()) return "HeroDataSO.ViewPrefab vazio";
                    break;
                case Kind.Boss:
                case Kind.Creep:
                    var enemy = AssetDatabase.LoadAssetAtPath<EnemyDataSO>(e.Data);
                    if (enemy == null || enemy.VatMesh != mesh || enemy.VatMaterial != mat) return "EnemyDataSO.VatMesh/VatMaterial não ligados";
                    if (File.Exists(WalkPath(e)) && (enemy.WalkFrames == null || enemy.WalkFrames.Length != WalkFrameCount))
                        return $"caminhada sem quadros ({WalkPath(e)})";
                    break;
                case Kind.Lair:
                    var boss = AssetDatabase.LoadAssetAtPath<BossDataSO>(e.Data);
                    if (boss == null || boss.LairPrefab == null || !boss.LairPrefab.RuntimeKeyIsValid()) return "BossDataSO.LairPrefab vazio";
                    break;
                case Kind.Tower:
                case Kind.Pedestal:
                case Kind.Core:
                    var theme = AssetDatabase.LoadAssetAtPath<EraBiomeThemeSO>(Theme);
                    AssetReferenceGameObject r = theme == null ? null
                        : e.Kind == Kind.Pedestal ? theme.Pedestal : e.Kind == Kind.Core ? theme.Core : theme.TowerSkins[e.Archetype].BaseL1;
                    if (r == null || !r.RuntimeKeyIsValid()) return $"tema sem ligação para {e.Name}";
                    break;
            }
            return null;
        }
    }
}
