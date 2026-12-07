// Gravação dos vídeos de divulgação com o Unity Recorder (Bloco 5, 03/12).
// Este assembly (ChronoDefense.Editor.Marketing) só compila se o pacote com.unity.recorder estiver instalado
// (versionDefines → CHRONO_RECORDER). Se o Unity acusar erro de compilação AQUI (nome de assembly do Recorder
// diferente nesta versão), apague a pasta Editor/Marketing: o resto do jogo não depende dela.
// Fluxo: Tools ▸ Chrono ▸ Marketing ▸ Gravar cenas → MarketingMenu.Run("video") → Play → o MarketingDirector monta as
// fases e avisa cada tomada (ShotStarted/ShotEnded) → aqui liga e desliga um RecorderController (MP4 1920×1080, 60 fps).
using System.IO;
using ChronoDefense.UI;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEngine;

namespace ChronoDefense.Editor.Marketing
{
    [InitializeOnLoad]
    public static class MarketingRecorder
    {
        static RecorderController _controller;

        static MarketingRecorder()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("Tools/Chrono/Marketing ▸ Gravar cenas (vídeos 1080p, com e sem HUD)", false, 201)]
        public static void RecordScenes() => MarketingMenu.Run("video");

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                MarketingDirector.ShotStarted += Begin;
                MarketingDirector.ShotEnded += End;
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                End();
            }
        }

        static void Begin(string fileName, bool cinema)
        {
            End();
            Directory.CreateDirectory(MarketingDirector.VideoFolder);
            var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = fileName;
            movie.Enabled = true;
            movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1920, OutputHeight = 1080 };
            movie.OutputFile = Path.GetFullPath(Path.Combine(MarketingDirector.VideoFolder, fileName));   // o Recorder põe .mp4
            settings.AddRecorderSettings(movie);
            settings.SetRecordModeToManual();
            settings.FrameRate = 60f;
            settings.CapFrameRate = true;
            _controller = new RecorderController(settings);
            _controller.PrepareRecording();
            if (!_controller.StartRecording()) Debug.LogError("[Marketing] O Recorder não começou a gravar " + fileName);
            else Debug.Log("[Marketing] Gravando " + fileName + (cinema ? " (sem HUD)" : ""));
        }

        static void End()
        {
            if (_controller != null && _controller.IsRecording()) _controller.StopRecording();
            _controller = null;
        }
    }
}
