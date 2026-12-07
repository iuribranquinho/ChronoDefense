// Comandos de marketing (Bloco 5, 03/12): Tools ▸ Chrono ▸ Marketing ▸ …
// "Capturas da loja" não precisa de pacote extra. "Gravar cenas (vídeos)" fica em Editor/Marketing/ e só aparece
// com o Unity Recorder instalado (com.unity.recorder no Packages/manifest.json).
// Os dois escrevem o plano em Temp/ChronoMarketing.txt, abrem o menu e dão Play; quem joga é o MarketingDirector.
// Roteiro e dicas: Marketing/COMO_GRAVAR.md
using System.IO;
using ChronoDefense.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static class MarketingMenu
    {
        public const string MenuScenePath = "Assets/_ChronoDefense/Scenes/MainMenu.unity";

        [MenuItem("Tools/Chrono/Marketing ▸ Capturas da loja (8 telas + destaque 1024×500)", false, 200)]
        public static void StoreStills() => Run("stills");

        /// <summary>Usado também pelo gravador de vídeo (Editor/Marketing/MarketingRecorder.cs).</summary>
        public static void Run(string mode)
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Chrono Defense — marketing", "Saia do Play mode antes.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Vector2 view = Handles.GetMainGameViewSize();
            if (Mathf.Abs(view.x / Mathf.Max(1f, view.y) - 16f / 9f) > 0.02f &&
                !EditorUtility.DisplayDialog("Chrono Defense — marketing",
                    $"A janela Game está em {view.x:0}×{view.y:0}. Para a loja o ideal é 1920×1080 (16:9): escolha essa " +
                    "resolução no menu de proporção da janela Game. Continuar mesmo assim? (as imagens são recortadas no centro)",
                    "Continuar", "Cancelar"))
                return;
            Directory.CreateDirectory("Temp");
            File.WriteAllText(MarketingDirector.PlanFile, mode);
            EditorSceneManager.OpenScene(MenuScenePath);
            EditorApplication.EnterPlaymode();
        }
    }
}
