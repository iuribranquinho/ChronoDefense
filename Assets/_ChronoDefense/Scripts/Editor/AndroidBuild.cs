// Build Android com um clique: Tools ▸ Chrono ▸ Build Android ...
//  - APK de teste (Development + Profiler, com contador de FPS) e APK release de medição (com FPS, define CHRONO_FPS);
//  - AAB de loja (release) para a Google Play: IL2CPP Release, ARM64 + ARMv7, versionCode automático, assinado com a
//    keystore de Keystore/ se existir (senão sai assinado com a chave de depuração e avisa — a Play recusa esse).
// Ajusta o que o GDD pede para celular (Android 10+, paisagem), garante as cenas e os shaders usados por Shader.Find,
// aplica o ícone adaptável, gera o conteúdo Addressables para Android e escreve em Builds/Android/.
// Em linha de comando:
//   .\Tools\unity_batch.ps1 -Mode method -Method ChronoDefense.Editor.AndroidBuild.BuildFromCommandLine       (APK de teste)
//   .\Tools\unity_batch.ps1 -Mode method -Method ChronoDefense.Editor.AndroidBuild.BuildStoreFromCommandLine  (AAB de loja)
// Passo a passo da keystore e da Play Console: replica/PLAY_STORE_CHECKLIST.md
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
        public const string ProductName = "Chrono Defense";
        public const string OutputFolder = "Builds/Android";

        /// <summary>Versão mostrada na loja (versionName). Subir à mão a cada versão pública (0.1.1, 0.2.0...).</summary>
        public const string StoreVersionName = "0.1.0";

        /// <summary>
        /// API alvo exigida pela Google Play: desde 31/08/2026 apps novos e atualizações precisam mirar o Android 16
        /// (API 36). Conferir em https://developer.android.com/google/play/requirements/target-sdk antes de cada envio.
        /// Cast numérico para não depender do nome do enum na versão do Unity.
        /// </summary>
        public const int TargetApiLevel = 36;

        /// <summary>Pasta (fora de Assets, ignorada pelo Git) com a keystore de upload e o keystore.properties.</summary>
        public const string KeystoreFolder = "Keystore";
        public const string KeystorePropertiesFile = "Keystore/keystore.properties";

        public const string IconFolder = "Assets/_ChronoDefense/Art/Icon/";
        public const string IconBackground = IconFolder + "ICON_Adaptive_Background.png";
        public const string IconForeground = IconFolder + "ICON_Adaptive_Foreground.png";
        public const string IconLegacy = IconFolder + "ICON_PlayStore_512.png";

        /// <summary>Define que liga o contador de FPS numa build release (só no APK de medição, nunca na loja).</summary>
        public const string FpsDefine = "CHRONO_FPS";

        [MenuItem("Tools/Chrono/Build Android ▸ APK de teste (com Profiler)", false, 100)]
        public static void BuildDevelopment() => Build(development: true, install: false);

        [MenuItem("Tools/Chrono/Build Android ▸ APK de teste e instalar no celular (USB)", false, 101)]
        public static void BuildDevelopmentAndRun() => Build(development: true, install: true);

        [MenuItem("Tools/Chrono/Build Android ▸ APK release (medir desempenho real)", false, 102)]
        public static void BuildRelease() => Build(development: false, install: false);

        [MenuItem("Tools/Chrono/Build Android ▸ AAB de loja (release)", false, 120)]
        public static void BuildStoreMenu() => BuildStore();

        [MenuItem("Tools/Chrono/Build Android ▸ Aplicar ícone do app", false, 121)]
        public static void ApplyAppIconMenu()
        {
            if (ApplyAppIcon())
                EditorUtility.DisplayDialog(ProductName, "Ícone adaptável aplicado em Player Settings ▸ Android ▸ Icon.", "OK");
        }

        /// <summary>Para o unity_batch.ps1 (-executeMethod): sai com código 1 se falhar.</summary>
        public static void BuildFromCommandLine()
        {
            bool ok = Build(development: true, install: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <summary>AAB de loja por linha de comando. Senhas por variável de ambiente ou Keystore/keystore.properties.</summary>
        public static void BuildStoreFromCommandLine()
        {
            bool ok = BuildStore();
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        // ------------------------------------------------------------------ APK de teste

        static bool Build(bool development, bool install)
        {
            if (!Prepare()) return false;

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;   // teste: só 64 bits (build mais rápido)
            PlayerSettings.Android.useCustomKeystore = false;   // APK de teste: chave de depuração
            EditorUserBuildSettings.buildAppBundle = false;     // APK para instalar direto; .aab só para a loja
            AssetDatabase.SaveAssets();

            if (!BuildAddressables()) return false;

            Directory.CreateDirectory(OutputFolder);
            string file = Path.Combine(OutputFolder, development ? "ChronoDefense_dev.apk" : "ChronoDefense.apk");
            var options = new BuildPlayerOptions
            {
                scenes = BuildScenes(),
                locationPathName = file,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = (development ? BuildOptions.Development | BuildOptions.ConnectWithProfiler : BuildOptions.None)
                          | (install ? BuildOptions.AutoRunPlayer : BuildOptions.None),
                // APK release de medição: liga o contador de FPS sem ser build de desenvolvimento
                extraScriptingDefines = development ? null : new[] { FpsDefine },
            };
            return RunBuild(options, "APK");
        }

        // ------------------------------------------------------------------ AAB de loja

        public static bool BuildStore()
        {
            if (!Prepare()) return false;

            var android = NamedBuildTarget.Android;
            PlayerSettings.SetIl2CppCompilerConfiguration(android, Il2CppCompilerConfiguration.Release);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.bundleVersion = StoreVersionName;

            // versionCode: a Play recusa código repetido, então sobe a cada AAB de loja (desfaz se o build falhar)
            int previousCode = PlayerSettings.Android.bundleVersionCode;
            int versionCode = Math.Max(1, previousCode + 1);
            PlayerSettings.Android.bundleVersionCode = versionCode;

            bool ok = false;
            try
            {
                bool signed = ConfigureSigning(out string signingNote);
                EditorUserBuildSettings.buildAppBundle = true;
                AssetDatabase.SaveAssets();

                if (!BuildAddressables()) return false;

                Directory.CreateDirectory(OutputFolder);
                string file = Path.Combine(OutputFolder,
                    $"ChronoDefense_{StoreVersionName}_vc{versionCode}{(signed ? "" : "_DEBUG-ASSINADO")}.aab");
                var options = new BuildPlayerOptions
                {
                    scenes = BuildScenes(),
                    locationPathName = file,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,   // release: sem Development, sem Profiler, sem FPS
                };
                ok = RunBuild(options, "AAB de loja", signingNote);
                return ok;
            }
            finally
            {
                if (!ok) PlayerSettings.Android.bundleVersionCode = previousCode;
                EditorUserBuildSettings.buildAppBundle = false;   // os comandos de APK continuam funcionando
                // As senhas ficam só na memória do Editor; limpa ao terminar para não sobrarem na sessão
                PlayerSettings.Android.useCustomKeystore = false;
                PlayerSettings.Android.keystorePass = string.Empty;
                PlayerSettings.Android.keyaliasPass = string.Empty;
                AssetDatabase.SaveAssets();
            }
        }

        /// <summary>
        /// Procura Keystore/*.keystore ou *.jks. Senhas e alias: variáveis de ambiente CHRONO_KEYSTORE_PASS,
        /// CHRONO_KEY_ALIAS, CHRONO_KEY_PASS; se faltarem, Keystore/keystore.properties (storePassword=, keyAlias=,
        /// keyPassword=). Sem keystore: assina com a chave de depuração do Unity (serve só para testar o AAB).
        /// </summary>
        static bool ConfigureSigning(out string note)
        {
            string keystore = FindKeystore();
            if (keystore == null)
            {
                PlayerSettings.Android.useCustomKeystore = false;
                note = "ATENÇÃO: nenhuma keystore em Keystore/. O AAB saiu assinado com a chave de DEPURAÇÃO e a " +
                       "Google Play vai recusar. Crie a keystore de upload (replica/PLAY_STORE_CHECKLIST.md) e gere de novo.";
                Debug.LogWarning("[Build] " + note);
                return false;
            }

            string storePass = Environment.GetEnvironmentVariable("CHRONO_KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("CHRONO_KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("CHRONO_KEY_PASS");
            if (File.Exists(KeystorePropertiesFile))
            {
                foreach (string raw in File.ReadAllLines(KeystorePropertiesFile))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == '#') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string value = line.Substring(eq + 1).Trim();
                    if (key == "storePassword" && string.IsNullOrEmpty(storePass)) storePass = value;
                    else if (key == "keyAlias" && string.IsNullOrEmpty(alias)) alias = value;
                    else if (key == "keyPassword" && string.IsNullOrEmpty(keyPass)) keyPass = value;
                }
            }
            if (string.IsNullOrEmpty(alias)) alias = "upload";
            if (string.IsNullOrEmpty(keyPass)) keyPass = storePass;   // keytool usa a mesma senha por padrão

            if (string.IsNullOrEmpty(storePass))
            {
                PlayerSettings.Android.useCustomKeystore = false;
                note = $"ATENÇÃO: achei {keystore}, mas sem senha (CHRONO_KEYSTORE_PASS ou {KeystorePropertiesFile}). " +
                       "O AAB saiu assinado com a chave de DEPURAÇÃO e a Google Play vai recusar.";
                Debug.LogWarning("[Build] " + note);
                return false;
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;   // caminho relativo ao projeto (vai para o ProjectSettings)
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            note = $"Assinado com a keystore de upload {keystore} (alias \"{alias}\").";
            return true;
        }

        static string FindKeystore()
        {
            if (!Directory.Exists(KeystoreFolder)) return null;
            string[] patterns = { "*.keystore", "*.jks" };
            foreach (string p in patterns)
            {
                string[] found = Directory.GetFiles(KeystoreFolder, p, SearchOption.TopDirectoryOnly);
                if (found.Length > 0) return found[0].Replace('\\', '/');
            }
            return null;
        }

        // ------------------------------------------------------------------ comum

        /// <summary>Módulo, cenas, shaders, plataforma, Player Settings comuns e ícone.</summary>
        static bool Prepare()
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

            // 3) Ajustes de jogador (GDD: Android 10+, IL2CPP, paisagem; Play: API alvo atual)
            var android = NamedBuildTarget.Android;
            PlayerSettings.companyName = ProductName;
            PlayerSettings.productName = ProductName;
            // ID definitivo do app (27/11, decidido antes de publicar; o antigo era com.ChronoDefense.ChronoDefense)
            PlayerSettings.SetApplicationIdentifier(android, PackageName);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;   // Android 10
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TargetApiLevel;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            if (PlayerSettings.bundleVersion == "1.0") PlayerSettings.bundleVersion = StoreVersionName;   // valor padrão antigo

            // 4) Ícone adaptável (se as imagens existirem)
            ApplyAppIcon();
            return true;
        }

        static bool BuildAddressables()
        {
            // Conteúdo Addressables (modelos dos heróis e do chefe) para Android
            AddressableAssetSettings aas = AddressableAssetSettingsDefaultObject.Settings;
            if (aas == null) return true;
            AddressableAssetSettings.CleanPlayerContent(aas.ActivePlayerDataBuilder);
            AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult ar);
            if (!string.IsNullOrEmpty(ar.Error))
            {
                Fail("Falha no Addressables: " + ar.Error);
                return false;
            }
            return true;
        }

        static string[] BuildScenes()
        {
            var scenes = new string[EditorBuildSettings.scenes.Length];
            for (int i = 0; i < scenes.Length; i++) scenes[i] = EditorBuildSettings.scenes[i].path;
            return scenes;
        }

        static bool RunBuild(BuildPlayerOptions options, string kind, string extraNote = null)
        {
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary s = report.summary;
            if (s.result != BuildResult.Succeeded)
            {
                Fail($"Build {s.result}: {s.totalErrors} erro(s). Veja o Console.");
                return false;
            }
            string full = Path.GetFullPath(options.locationPathName);
            string msg = $"{kind} pronto ({s.totalSize / (1024f * 1024f):0.0} MB, {s.totalTime.TotalMinutes:0.0} min):\n{full}" +
                         $"\nVersão {PlayerSettings.bundleVersion} (code {PlayerSettings.Android.bundleVersionCode})" +
                         (string.IsNullOrEmpty(extraNote) ? "" : "\n\n" + extraNote);
            Debug.Log("[Build] " + msg);
            if (!Application.isBatchMode)
            {
                EditorUtility.RevealInFinder(full);
                EditorUtility.DisplayDialog(ProductName, msg, "OK");
            }
            return true;
        }

        /// <summary>
        /// Ícone do app a partir de Art/Icon/ (gerado da arte do botão Campeões do hub: torre + engrenagens).
        /// Adaptável (Android 8+): camada 0 = fundo, camada 1 = frente. Ícones de 1 camada (legado/redondo) recebem o
        /// 512 px — com minSdk 29 todo launcher usa o adaptável, então eles quase nunca aparecem.
        /// </summary>
        public static bool ApplyAppIcon()
        {
            var bg = AssetDatabase.LoadAssetAtPath<Texture2D>(IconBackground);
            var fg = AssetDatabase.LoadAssetAtPath<Texture2D>(IconForeground);
            var legacy = AssetDatabase.LoadAssetAtPath<Texture2D>(IconLegacy);
            if (bg == null || fg == null)
            {
                Debug.LogWarning("[Build] Ícone não encontrado em " + IconFolder + " — o app vai sair com o ícone padrão do Unity.");
                return false;
            }

            var android = NamedBuildTarget.Android;
            PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKinds(android);
            for (int k = 0; k < kinds.Length; k++)
            {
                PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(android, kinds[k]);
                for (int i = 0; i < icons.Length; i++)
                {
                    if (icons[i].maxLayerCount >= 2) icons[i].SetTextures(bg, fg);
                    else if (legacy != null) icons[i].SetTexture(legacy);
                }
                PlayerSettings.SetPlatformIcons(android, kinds[k], icons);
            }
            AssetDatabase.SaveAssets();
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
