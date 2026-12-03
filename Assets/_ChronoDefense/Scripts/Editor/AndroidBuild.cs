// Build Android de teste (APK) com um clique: Tools ▸ Chrono ▸ Build Android ...
// Ajusta o que o GDD pede para celular (Android 10+, IL2CPP ARM64, paisagem), garante as cenas e os shaders
// usados por Shader.Find, gera o conteúdo Addressables para Android e escreve o APK em Builds/Android/.
// Em linha de comando: .\Tools\unity_batch.ps1 -Mode method -Method ChronoDefense.Editor.AndroidBuild.BuildFromCommandLine
using System;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static class AndroidBuild
    {
        public const string PackageName = "com.chronodefense.game";
        public const string OutputFolder = "Builds/Android";

        [MenuItem("Tools/Chrono/Build Android ▸ APK de teste (com Profiler)", false, 100)]
        public static void BuildDevelopment() => Build(development: true, install: false);

        [MenuItem("Tools/Chrono/Build Android ▸ APK de teste e instalar no celular (USB)", false, 101)]
        public static void BuildDevelopmentAndRun() => Build(development: true, install: true);

        [MenuItem("Tools/Chrono/Build Android ▸ APK release (medir desempenho real)", false, 102)]
        public static void BuildRelease() => Build(development: false, install: false);

        /// <summary>Para o unity_batch.ps1 (-executeMethod): sai com código 1 se falhar.</summary>
        public static void BuildFromCommandLine()
        {
            bool ok = Build(development: true, install: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        static bool Build(bool development, bool install)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Fail("O módulo Android não está instalado. No Unity Hub: Installs ▸ 6000.6.10f1 ▸ Add modules ▸ " +
                     "Android Build Support (com OpenJDK e Android SDK & NDK Tools).");
                return false;
            }

            // 1) Cenas e shaders (o que o jogo procura por nome em runtime precisa ir no build)
            ProjectSetup.UpdateBuildScenes();
            ProjectSetup.IncludeRuntimeShaders();
            KeepInstancingVariants();
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Fail("Nenhuma cena no build. Rode Tools ▸ Chrono ▸ Criar menu inicial antes.");
                return false;
            }

            // 2) Plataforma Android ativa (a primeira troca reimporta as texturas: pode demorar alguns minutos)
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Fail("Não consegui trocar a plataforma para Android.");
                return false;
            }

            // 3) Ajustes de jogador (GDD: Android 10+, 64 bits, paisagem)
            var android = NamedBuildTarget.Android;
            PlayerSettings.companyName = "Chrono Defense";
            PlayerSettings.productName = "Chrono Defense";
            // ID definitivo do app (27/11, decidido antes de publicar; o antigo era com.ChronoDefense.ChronoDefense)
            PlayerSettings.SetApplicationIdentifier(android, PackageName);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;   // Android 10
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            EditorUserBuildSettings.buildAppBundle = false;   // APK para instalar direto; .aab só para a loja
            AssetDatabase.SaveAssets();

            // 4) Conteúdo Addressables (modelos dos heróis e do chefe) para Android
            AddressableAssetSettings aas = AddressableAssetSettingsDefaultObject.Settings;
            if (aas != null)
            {
                AddressableAssetSettings.CleanPlayerContent(aas.ActivePlayerDataBuilder);
                AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult ar);
                if (!string.IsNullOrEmpty(ar.Error))
                {
                    Fail("Falha no Addressables: " + ar.Error);
                    return false;
                }
            }

            // 5) APK
            Directory.CreateDirectory(OutputFolder);
            string file = Path.Combine(OutputFolder, development ? "ChronoDefense_dev.apk" : "ChronoDefense.apk");
            var scenes = new string[EditorBuildSettings.scenes.Length];
            for (int i = 0; i < scenes.Length; i++) scenes[i] = EditorBuildSettings.scenes[i].path;
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = file,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = (development ? BuildOptions.Development | BuildOptions.ConnectWithProfiler : BuildOptions.None)
                          | (install ? BuildOptions.AutoRunPlayer : BuildOptions.None),
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary s = report.summary;
            if (s.result != BuildResult.Succeeded)
            {
                Fail($"Build {s.result}: {s.totalErrors} erro(s). Veja o Console.");
                return false;
            }
            string full = Path.GetFullPath(file);
            Debug.Log($"[Build] APK pronto: {full} ({s.totalSize / (1024f * 1024f):0.0} MB, {s.totalTime.TotalMinutes:0.0} min).");
            if (!Application.isBatchMode)
            {
                EditorUtility.RevealInFinder(full);
                EditorUtility.DisplayDialog("Chrono Defense", $"APK pronto ({s.totalSize / (1024f * 1024f):0.0} MB):\n{full}", "OK");
            }
            return true;
        }

        public const string KeepMaterialPath = "Assets/_ChronoDefense/Resources/Shaders/MAT_KeepInstancedUnlit.mat";

        /// <summary>
        /// Projéteis, inimigos, soldados, barras de vida e fogo são desenhados com Graphics.RenderMeshInstanced em
        /// materiais criados em runtime (URP/Unlit + instancing + alpha test). Como nenhum material salvo usava essa
        /// combinação, o build removia a variante do shader e no celular eles sumiam. Duas garantias: manter todas as
        /// variantes de instancing e um material "guardião" em Resources com exatamente essa combinação.
        /// </summary>
        public static void KeepInstancingVariants()
        {
            var graphics = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("ProjectSettings/GraphicsSettings.asset");
            var so = new SerializedObject(graphics);
            SerializedProperty strip = so.FindProperty("m_InstancingStripping");
            if (strip != null && strip.intValue != 2) { strip.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); }   // 2 = Keep All

            if (AssetDatabase.LoadAssetAtPath<Material>(KeepMaterialPath) != null) return;
            Shader unlit = Shader.Find(ChronoDefense.UI.ArtLibrary.UnlitShader);
            if (unlit == null) { Debug.LogError("[Build] Shader não encontrado: " + ChronoDefense.UI.ArtLibrary.UnlitShader); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(KeepMaterialPath));
            AssetDatabase.Refresh();
            var m = new Material(unlit) { name = "MAT_KeepInstancedUnlit", enableInstancing = true };
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.5f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            AssetDatabase.CreateAsset(m, KeepMaterialPath);
            AssetDatabase.SaveAssets();
        }

        static void Fail(string message)
        {
            Debug.LogError("[Build] " + message);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("Chrono Defense — build", message, "OK");
        }
    }
}
