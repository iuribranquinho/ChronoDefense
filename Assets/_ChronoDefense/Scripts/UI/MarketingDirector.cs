// Diretor de cena para marketing (Bloco 5, 03/12). SÓ EXISTE NO EDITOR (#if UNITY_EDITOR): não vai para o celular.
// Ligado pelos comandos Tools ▸ Chrono ▸ Marketing (Editor/MarketingMenu.cs e Editor/Marketing/MarketingRecorder.cs),
// que escrevem Temp/ChronoMarketing.txt ("video" ou "stills") e entram no Play mode. Sem esse arquivo, não faz nada.
//  - "stills": 8 capturas 1920×1080 (menu, saga, heróis, partida cheia, chefe, evolução, 2 mapas) + imagem de
//    destaque 1024×500 sem HUD, em Marketing/Loja/.
//  - "video": em cada fase escolhida monta uma defesa (DemoBuilder), joga as ondas sozinho e avisa o gravador
//    (ShotStarted/ShotEnded): uma tomada com HUD e outra "cinema" sem HUD (para recortar 9:16). Marketing/Gravacoes/.
// Vidas infinitas e tutorial desligado durante as tomadas. Termina saindo do Play mode.
#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoDefense.UI
{
    public sealed class MarketingDirector : MonoBehaviour
    {
        public const string PlanFile = "Temp/ChronoMarketing.txt";
        public const string VideoFolder = "Marketing/Gravacoes";
        public const string StillsFolder = "Marketing/Loja";
        const string LevelPath = "Assets/_ChronoDefense/Data/E1/Levels/LVL_{0:000}.asset";

        /// <summary>(nome do arquivo sem extensão, tomada "cinema" sem HUD). O gravador do Editor escuta.</summary>
        public static event Action<string, bool> ShotStarted;
        public static event Action ShotEnded;
        public static bool Active { get; private set; }

        // Tomadas de vídeo: fase da Era 1, campeões, nível de melhoria, segundos com HUD, segundos sem HUD
        static readonly int[,] VideoShots =
        {
            { 4, 5, 2, 16, 12 },
            { 10, 7, 2, 18, 14 },   // chefe (avança até a última onda antes de gravar)
            { 25, 6, 4, 16, 12 },
            { 42, 7, 3, 16, 12 },
            { 77, 8, 4, 18, 14 },
        };

        GameObject _hiddenHud;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!File.Exists(PlanFile)) return;
            string mode = File.ReadAllText(PlanFile).Trim();
            File.Delete(PlanFile);   // a próxima vez que der Play é partida normal
            var go = new GameObject("MarketingDirector");
            DontDestroyOnLoad(go);
            var d = go.AddComponent<MarketingDirector>();
            Active = true;
            d.StartCoroutine(mode == "video" ? d.Video() : d.Stills());
        }

        // ------------------------------------------------------------------ roteiros

        IEnumerator Stills()
        {
            Directory.CreateDirectory(StillsFolder);
            yield return new WaitForSecondsRealtime(1f);

            SceneManager.LoadScene(GameSession.MenuScene);
            yield return new WaitForSecondsRealtime(3f);
            yield return Capture("01_menu", 1920, 1080);

            var hub = FindAnyObjectByType<MenuHub>();
            if (hub != null && hub.OnPlay != null)
            {
                hub.OnPlay();
                yield return new WaitForSecondsRealtime(2f);
                yield return Capture("02_saga", 1920, 1080);
            }

            SceneManager.LoadScene(GameSession.MenuScene);
            yield return new WaitForSecondsRealtime(2.5f);
            hub = FindAnyObjectByType<MenuHub>();
            if (hub != null)
            {
                hub.OpenHeroes();
                yield return new WaitForSecondsRealtime(1.5f);
                yield return Capture("03_herois", 1920, 1080);
            }

            GameBootstrap game = null;
            yield return LoadMatch(7, 6, 2, g => game = g);
            if (game != null)
            {
                yield return new WaitForSeconds(16f);
                yield return Capture("04_partida", 1920, 1080);
                SetHud(game, false);
                yield return null;
                yield return Capture("destaque_1024x500", 1024, 500);   // imagem de destaque da Play (sem HUD)
                SetHud(game, true);
            }

            yield return LoadMatch(10, 7, 2, g => game = g);
            if (game != null)
            {
                yield return FastForwardToLastWave(game);
                yield return new WaitForSeconds(5f);
                yield return Capture("05_chefe", 1920, 1080);
            }

            yield return LoadMatch(25, 6, 4, g => game = g);
            if (game != null) { yield return new WaitForSeconds(12f); yield return Capture("06_evolucao", 1920, 1080); }

            yield return LoadMatch(42, 7, 3, g => game = g);
            if (game != null) { yield return new WaitForSeconds(18f); yield return Capture("07_partida_2", 1920, 1080); }

            yield return LoadMatch(77, 8, 4, g => game = g);
            if (game != null) { yield return new WaitForSeconds(20f); yield return Capture("08_partida_3", 1920, 1080); }

            Debug.Log("[Marketing] Capturas prontas em " + Path.GetFullPath(StillsFolder));
            Finish();
        }

        IEnumerator Video()
        {
            Directory.CreateDirectory(VideoFolder);
            yield return new WaitForSecondsRealtime(1.5f);   // dá tempo do gravador do Editor se inscrever
            for (int i = 0; i < VideoShots.GetLength(0); i++)
            {
                int level = VideoShots[i, 0];
                GameBootstrap game = null;
                yield return LoadMatch(level, VideoShots[i, 1], VideoShots[i, 2], g => game = g);
                if (game == null) continue;
                if (level % 10 == 0) yield return FastForwardToLastWave(game);
                yield return new WaitForSeconds(3f);   // a ação já começou

                string name = string.Format("E1_{0:000}_hud", level);
                ShotStarted?.Invoke(name, false);
                yield return new WaitForSeconds(VideoShots[i, 3]);
                ShotEnded?.Invoke();

                SetHud(game, false);
                ShotStarted?.Invoke(string.Format("E1_{0:000}_cinema", level), true);
                yield return new WaitForSeconds(VideoShots[i, 4]);
                ShotEnded?.Invoke();
                SetHud(game, true);
            }
            Debug.Log("[Marketing] Vídeos prontos em " + Path.GetFullPath(VideoFolder));
            Finish();
        }

        // ------------------------------------------------------------------ partes

        static IEnumerator LoadMatch(int level, int towers, int tier, Action<GameBootstrap> done)
        {
            done(null);
            var data = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelDataSO>(string.Format(LevelPath, level));
            if (data == null) { Debug.LogError("[Marketing] Fase não encontrada: " + level); yield break; }
            GameSession.ClearSpecialModes();
            GameSession.ResumeSave = null;
            GameSession.SelectedLevel = data;
            GameSession.SelectedDifficulty = Difficulty.Medium;
            GameSession.SelectedMode = GameMode.Standard;
            PlayerProfile.Data.TutorialSeen = true;   // sem balões nas tomadas
            SceneManager.LoadScene(GameSession.GameplayScene);
            yield return null;

            GameBootstrap game = null;
            float waited = 0f;
            while (game == null || !game.Loaded)
            {
                game = FindAnyObjectByType<GameBootstrap>();
                waited += Time.unscaledDeltaTime;
                if (waited > 60f) { Debug.LogError("[Marketing] A fase " + level + " não carregou."); yield break; }
                yield return null;
            }
            CombatSimulation sim = game.Sim;
            sim.InfiniteLives = true;
            sim.AutoStartWaves = true;
            int built = DemoBuilder.Build(sim, data.Layout.Pedestals, towers, tier);
            if (built == 0) Debug.LogWarning("[Marketing] Nenhum campeão coube na fase " + level);
            sim.StartNextWave(false);
            game.SetSpeed(1);
            done(game);
        }

        /// <summary>Chefe: acelera e chama as ondas até a última (a do chefe), depois volta ao normal.</summary>
        static IEnumerator FastForwardToLastWave(GameBootstrap game)
        {
            CombatSimulation sim = game.Sim;
            game.SetSpeed(8);
            float guard = 0f;
            while (sim.IsPlaying && sim.WaveNumber < sim.WaveCount && guard < 240f)
            {
                if (sim.Phase != SimPhase.WaveActive) sim.StartNextWave(true);
                guard += Time.unscaledDeltaTime;
                yield return null;
            }
            game.SetSpeed(1);
        }

        void SetHud(GameBootstrap game, bool visible)
        {
            if (!visible)
            {
                _hiddenHud = GameObject.Find("HUD");
                if (_hiddenHud != null) _hiddenHud.SetActive(false);
            }
            else if (_hiddenHud != null)
            {
                _hiddenHud.SetActive(true);
                _hiddenHud = null;
            }
        }

        /// <summary>Captura a tela no fim do quadro, recorta no centro para a proporção pedida e redimensiona.</summary>
        static IEnumerator Capture(string name, int width, int height)
        {
            yield return new WaitForEndOfFrame();
            Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
            byte[] png = CropAndScale(shot, width, height);
            Destroy(shot);
            string path = Path.Combine(StillsFolder, name + ".png");
            File.WriteAllBytes(path, png);
            Debug.Log("[Marketing] " + path);
        }

        /// <summary>Recorte central + escala bilinear na CPU (sem RenderTexture: não mexe em cor/gama).</summary>
        static byte[] CropAndScale(Texture2D src, int w, int h)
        {
            int sw = src.width, sh = src.height;
            float target = (float)w / h, aspect = (float)sw / sh;
            int cw = sw, ch = sh;
            if (aspect > target) cw = Mathf.RoundToInt(sh * target); else ch = Mathf.RoundToInt(sw / target);
            int ox = (sw - cw) / 2, oy = (sh - ch) / 2;
            Color32[] from = src.GetPixels32();
            var to = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float fy = oy + (y + 0.5f) * ch / h - 0.5f;
                int y0 = Mathf.Clamp((int)fy, 0, sh - 1), y1 = Mathf.Min(y0 + 1, sh - 1);
                float ty = Mathf.Clamp01(fy - y0);
                for (int x = 0; x < w; x++)
                {
                    float fx = ox + (x + 0.5f) * cw / w - 0.5f;
                    int x0 = Mathf.Clamp((int)fx, 0, sw - 1), x1 = Mathf.Min(x0 + 1, sw - 1);
                    float tx = Mathf.Clamp01(fx - x0);
                    Color32 a = Color32.Lerp(from[y0 * sw + x0], from[y0 * sw + x1], tx);
                    Color32 b = Color32.Lerp(from[y1 * sw + x0], from[y1 * sw + x1], tx);
                    Color32 c = Color32.Lerp(a, b, ty);
                    c.a = 255;
                    to[y * w + x] = c;
                }
            }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels32(to);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            Destroy(tex);
            return png;
        }

        void Finish()
        {
            Active = false;
            ShotStarted = null;
            ShotEnded = null;
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
#endif
