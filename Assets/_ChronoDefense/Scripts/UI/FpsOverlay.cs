// Contador de FPS no canto superior esquerdo, só em builds de teste no aparelho: Development, ou o APK release de
// medição (define CHRONO_FPS, passado pelo AndroidBuild). A build de loja (AAB) não tem nenhum dos dois.
// Média de 0,5 s e o pior quadro do período. Zero-GC: TMP SetText com números, sem strings novas.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed class FpsOverlay : MonoBehaviour
    {
        const float Window = 0.5f;
        TMP_Text _text;
        float _time, _worst;
        int _frames;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (Application.isEditor) return;
#if !CHRONO_FPS
            // Release (AAB de loja): nunca mostra. CHRONO_FPS só entra no "APK release (medir desempenho real)".
            if (!Debug.isDebugBuild) return;
#endif
            var go = new GameObject("FpsOverlay");
            DontDestroyOnLoad(go);
            go.AddComponent<FpsOverlay>();
        }

        void Awake()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;
            var r = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(transform, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(12f, -6f);
            r.sizeDelta = new Vector2(420f, 40f);
            _text = r.gameObject.AddComponent<TextMeshProUGUI>();
            _text.fontSize = 26;
            _text.color = new Color(1f, 1f, 0.6f, 0.9f);
            _text.outlineWidth = 0.25f;
            _text.outlineColor = Color.black;
            _text.raycastTarget = false;
            _text.textWrappingMode = TextWrappingModes.NoWrap;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            _frames++;
            if (dt > _worst) _worst = dt;
            if (_time < Window) return;
            _text.SetText("{0:0} FPS  pior {1:0} ms", _frames / _time, _worst * 1000f);
            _time = 0f;
            _frames = 0;
            _worst = 0f;
        }
    }
}
