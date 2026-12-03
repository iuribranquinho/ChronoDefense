// Configura na importação os FBX do Mixamo dos heróis: Art/Heroes/<HER_xx_Nome>/Anim/<HER_xx_Nome>@<Pose>.fbx
// e das caminhadas de inimigos e chefes: Art/Creeps/E<n>/Anim/<CRP_…>@Walk.fbx, Art/Bosses/Anim/<BOS_…>@Walk.fbx (com pele;
// o ModelPrefabBuilder grava quadros dela, ver BakeWalk).
// (@Idle traz o modelo com a pele; as outras só o movimento). Rig Generic (todos têm o mesmo esqueleto do Tripo, com
// nomes mixamorig:*), sem materiais (o ModelPrefabBuilder usa URP/Lit com a textura do .glb), e laço em Idle/Walk/Victory.
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public sealed class MixamoAnimImporter : AssetPostprocessor
    {
        static bool IsHeroAnim(string path) =>
            IsArtFolder(path.Replace('\\', '/')) && path.Contains("/Anim/") &&
            Path.GetFileName(path).Contains("@") && path.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);

        // muda quando a configuração muda: o Unity reimporta sozinho os FBX já importados
        // (2 = preserveHierarchy, 3 = sem dedos, 4 = campeões em Art/Towers)
        public override uint GetVersion() => 4;

        static bool IsArtFolder(string p) => p.Contains("/Art/Heroes/") || p.Contains("/Art/Towers/") || p.Contains("/Art/Creeps/") || p.Contains("/Art/Bosses/");
        /// <summary>Personagem com Animator (herói ou campeão, ex.: o Caçador): várias poses, uma por arquivo.</summary>
        static bool IsHero(string p) { p = p.Replace('\\', '/'); return p.Contains("/Art/Heroes/") || p.Contains("/Art/Towers/"); }

        public static string PoseOf(string path)
        {
            string n = Path.GetFileNameWithoutExtension(path);
            int at = n.LastIndexOf('@');
            return at >= 0 ? n.Substring(at + 1) : n;
        }

        void OnPreprocessModel()
        {
            if (!IsHeroAnim(assetPath)) return;
            var mi = (ModelImporter)assetImporter;
            mi.animationType = ModelImporterAnimationType.Generic;
            mi.avatarSetup = PoseOf(assetPath) == "Idle" || !IsHero(assetPath) ? ModelImporterAvatarSetup.CreateFromThisModel : ModelImporterAvatarSetup.NoAvatar;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            // 01/12: sem isto, nos FBX só de animação (um único nó no topo, "Root") o Unity faz do Root a raiz do
            // modelo. Aí os caminhos dos ossos perdem o "Root/" e a rotação de −90° do Root vira rotação do herói
            // inteiro: o Krog deitava em toda animação que não fosse a Idle (a Idle tem malha + Root no topo).
            mi.preserveHierarchy = true;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importAnimation = true;
            mi.animationCompression = ModelImporterAnimationCompression.Optimal;
            mi.resampleCurves = true;
        }

        void OnPreprocessAnimation()
        {
            if (!IsHeroAnim(assetPath)) return;
            var mi = (ModelImporter)assetImporter;
            string pose = PoseOf(assetPath);
            bool loop = pose == "Idle" || pose == "Walk" || pose == "Victory";
            ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i].name = pose;
                clips[i].loopTime = loop;
                clips[i].loopPose = loop;
                clips[i].lockRootRotation = true;    // a simulação gira o herói; o clipe não
                clips[i].keepOriginalOrientation = true;
            }
            mi.clipAnimations = clips;
        }

        /// <summary>
        /// Tira o movimento dos dedos (01/12). Os heróis do Tripo têm mão de "luva", sem dedos separados, mas o esqueleto
        /// tem ossos de dedo com peso em pedaços grandes da luva (no Krog, a ponta do mindinho esquerdo move 435
        /// vértices). Quando o Mixamo fecha a mão, a luva amassava. Sem as curvas dos dedos, a mão se move inteira.
        /// </summary>
        void OnPostprocessAnimation(GameObject root, AnimationClip clip)
        {
            if (!IsHeroAnim(assetPath) || !IsHero(assetPath)) return;
            foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(clip))
                if (IsFingerPath(b.path)) AnimationUtility.SetEditorCurve(clip, b, null);
        }

        static readonly string[] Fingers = { "Thumb", "Index", "Middle", "Ring", "Pinky" };

        static bool IsFingerPath(string path)
        {
            int slash = path.LastIndexOf('/');
            string bone = slash >= 0 ? path.Substring(slash + 1) : path;
            if (!bone.Contains("Hand")) return false;
            foreach (string f in Fingers) if (bone.Contains("Hand" + f)) return true;
            return false;
        }
    }
}
