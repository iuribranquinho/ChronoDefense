// Tutorial curto da primeira partida (Bloco 3, 03/12): só na Fase 1, na primeira vez (conta sem vitórias e sem
// ProfileData.TutorialSeen). Balões com seta apontando: loja → colocar um campeão → botão verde (onda) → melhorar.
// Cada passo termina sozinho quando a simulação mostra que o jogador fez a ação; "Pular tutorial" encerra na hora.
// Camada própria (Canvas por cima do HUD) que não bloqueia toques, só o botão Pular recebe clique.
// Zero-GC no Update: só compara números da simulação; o texto muda só na troca de passo.
using ChronoDefense.Core;
using ChronoDefense.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed class FirstMatchTutorial : MonoBehaviour
    {
        static readonly string[] StepTexts =
        {
            "Arraste um campeão da loja até o chão, fora do caminho.",
            "Toque no botão verde para chamar a primeira onda.",
            "Toque no seu campeão e compre uma melhoria.",
            "Muito bem! Agora é com você. Defenda a aldeia!",
        };
        // Onde fica o balão (âncora na tela) e para onde a seta aponta (graus; 0 = direita, -90 = baixo)
        static readonly Vector2[] BalloonAnchor = { new Vector2(0.60f, 0.62f), new Vector2(0.72f, 0.24f), new Vector2(0.43f, 0.62f), new Vector2(0.43f, 0.62f) };
        static readonly float[] ArrowAngle = { 0f, -45f, -90f, 0f };
        static readonly bool[] ShowArrow = { true, true, false, false };
        const float FinalStepSeconds = 4f;

        CombatSimulation _sim;
        RectTransform _balloon, _arrow;
        TMP_Text _text;
        int _step = -1;
        float _time, _finalTimer;

        /// <summary>Chamado pelo GameBootstrap depois do HUD. Não faz nada se não for a primeira partida da Fase 1.</summary>
        public static void TryStart(GameBootstrap game)
        {
            if (game == null || game.Sim == null || game.Level == null) return;
            if (game.ManualTicksPerFrame > 0) return;                       // testes de estresse
            if (game.Level.GlobalIndex != 1) return;
            if (GameSession.Odyssey != null || !string.IsNullOrEmpty(GameSession.QuestId) || GameSession.ResumeSave != null) return;
            ProfileData d = PlayerProfile.Data;
            if (d.TutorialSeen || d.Wins > 0) return;
            game.gameObject.AddComponent<FirstMatchTutorial>().Build(game.Sim);
        }

        void Build(CombatSimulation sim)
        {
            _sim = sim;
            var root = new GameObject("TutorialCanvas", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;   // por cima do HUD, abaixo do contador de FPS (32000)
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            root.AddComponent<GraphicRaycaster>();   // só o botão Pular é clicável (o resto tem raycastTarget = false)

            _balloon = NewRect("Balloon", root.transform, new Vector2(620f, 150f));
            var bg = _balloon.gameObject.AddComponent<Image>();
            bg.color = new Color32(255, 246, 214, 245);
            bg.raycastTarget = false;
            var outline = _balloon.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color32(92, 56, 24, 255);
            outline.effectDistance = new Vector2(5f, -5f);

            var textRect = NewRect("Text", _balloon, Vector2.zero);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(24f, 16f);
            textRect.offsetMax = new Vector2(-24f, -16f);
            _text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            _text.fontSize = 34f;
            _text.fontStyle = FontStyles.Bold;
            _text.color = new Color32(60, 36, 14, 255);
            _text.alignment = TextAlignmentOptions.Center;
            _text.textWrappingMode = TextWrappingModes.Normal;
            _text.raycastTarget = false;

            _arrow = NewRect("Arrow", _balloon, new Vector2(120f, 120f));
            var arrowText = _arrow.gameObject.AddComponent<TextMeshProUGUI>();
            arrowText.text = "→";
            arrowText.fontSize = 110f;
            arrowText.fontStyle = FontStyles.Bold;
            arrowText.color = new Color32(255, 196, 30, 255);
            arrowText.outlineWidth = 0.3f;
            arrowText.outlineColor = new Color32(60, 36, 14, 255);
            arrowText.alignment = TextAlignmentOptions.Center;
            arrowText.raycastTarget = false;

            // Pular: canto superior do balão
            var skip = NewRect("Skip", root.transform, new Vector2(300f, 64f));
            skip.anchorMin = skip.anchorMax = new Vector2(0.5f, 1f);
            skip.pivot = new Vector2(0.5f, 1f);
            skip.anchoredPosition = new Vector2(-200f, -120f);
            var skipBg = skip.gameObject.AddComponent<Image>();
            skipBg.color = new Color32(92, 56, 24, 230);
            var skipButton = skip.gameObject.AddComponent<Button>();
            skipButton.targetGraphic = skipBg;
            skipButton.onClick.AddListener(Finish);
            var skipTextRect = NewRect("Text", skip, Vector2.zero);
            skipTextRect.anchorMin = Vector2.zero;
            skipTextRect.anchorMax = Vector2.one;
            skipTextRect.offsetMin = skipTextRect.offsetMax = Vector2.zero;
            var skipText = skipTextRect.gameObject.AddComponent<TextMeshProUGUI>();
            skipText.text = Loc.Tr("Pular tutorial");
            skipText.fontSize = 28f;
            skipText.fontStyle = FontStyles.Bold;
            skipText.color = Color.white;
            skipText.alignment = TextAlignmentOptions.Center;
            skipText.raycastTarget = false;

            GoTo(0);
        }

        static RectTransform NewRect(string name, Transform parent, Vector2 size)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.sizeDelta = size;
            return r;
        }

        void GoTo(int step)
        {
            _step = step;
            _time = 0f;
            _text.SetText(Loc.Tr(StepTexts[step]));
            _balloon.anchorMin = _balloon.anchorMax = BalloonAnchor[step];
            _balloon.pivot = new Vector2(0.5f, 0.5f);
            _balloon.anchoredPosition = Vector2.zero;
            _arrow.gameObject.SetActive(ShowArrow[step]);
            if (ShowArrow[step])
            {
                // seta na borda do balão do lado para onde aponta
                float a = ArrowAngle[step] * Mathf.Deg2Rad;
                _arrow.anchorMin = _arrow.anchorMax = new Vector2(0.5f, 0.5f);
                _arrow.localRotation = Quaternion.Euler(0f, 0f, ArrowAngle[step]);
                _arrow.anchoredPosition = new Vector2(Mathf.Cos(a) * 380f, Mathf.Sin(a) * 120f);
            }
            if (step == StepTexts.Length - 1) _finalTimer = FinalStepSeconds;
        }

        void Update()
        {
            if (_sim == null || _step < 0) return;
            _time += Time.unscaledDeltaTime;

            // seta "quica" na direção em que aponta
            if (_arrow.gameObject.activeSelf)
            {
                float a = ArrowAngle[_step] * Mathf.Deg2Rad;
                float bounce = 14f * Mathf.Sin(_time * 6f);
                _arrow.anchoredPosition = new Vector2(Mathf.Cos(a) * (380f + bounce), Mathf.Sin(a) * (120f + bounce));
            }

            if (!_sim.IsPlaying && _step < StepTexts.Length - 1) { Finish(); return; }   // partida acabou no meio

            switch (_step)
            {
                case 0: if (_sim.TowerCount > 0) GoTo(1); break;
                case 1: if (_sim.WaveNumber >= 1) GoTo(2); break;
                case 2: if (AnyUpgrade()) GoTo(3); break;
                default:
                    _finalTimer -= Time.unscaledDeltaTime;
                    if (_finalTimer <= 0f) Finish();
                    break;
            }
        }

        bool AnyUpgrade()
        {
            var ups = _sim.Upgrades;
            if (ups == null) return false;
            for (int i = 0; i < ups.Length; i++)
                if (ups[i].A + ups[i].B + ups[i].C > 0) return true;
            return false;
        }

        void Finish()
        {
            if (_step < 0) return;
            _step = -1;
            // só marca: o perfil é gravado no fim da partida/pausa (gravar JSON no meio da onda travava o jogo — QA 03/12)
            PlayerProfile.Data.TutorialSeen = true;
            Destroy(this);
            Transform canvas = transform.Find("TutorialCanvas");
            if (canvas != null) Destroy(canvas.gameObject);
        }
    }
}
