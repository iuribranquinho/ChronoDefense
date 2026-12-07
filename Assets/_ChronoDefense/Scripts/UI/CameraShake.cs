// Tremor de câmera leve (Bloco 4, 03/12): impacto da pedra da Catapulta e chegada do chefe.
// Não briga com o CameraRig: no LateUpdate desfaz o deslocamento do quadro anterior (se o rig não mexeu na câmera)
// e aplica um novo, que decai rápido. Respeita a opção "Vibração" só para o celular, não para este tremor.
// Zero-GC: só matemática no LateUpdate.
using UnityEngine;

namespace ChronoDefense.UI
{
    public sealed class CameraShake : MonoBehaviour
    {
        const float MaxOffset = 0.18f;   // metros (câmera de cima a ~20–40 m: quase imperceptível, só "sente")
        const float Decay = 2.8f;        // trauma perdido por segundo
        const float Frequency = 28f;

        static CameraShake _instance;
        float _trauma, _time;
        Vector3 _lastOffset, _shakenPos;
        bool _applied;

        /// <summary>Liga o tremor na câmera da partida (GameAudio.OnMatchLoaded). Cria o componente uma vez.</summary>
        public static void Attach(Camera cam)
        {
            if (cam == null) return;
            _instance = cam.GetComponent<CameraShake>();
            if (_instance == null) _instance = cam.gameObject.AddComponent<CameraShake>();
        }

        /// <param name="amount">0–1; soma com o que ainda está tremendo.</param>
        public static void Kick(float amount)
        {
            if (_instance == null) return;
            _instance._trauma = Mathf.Min(1f, _instance._trauma + amount);
        }

        void LateUpdate()
        {
            Transform t = transform;
            // desfaz o deslocamento anterior se o CameraRig não reposicionou a câmera neste quadro
            if (_applied && t.position == _shakenPos) t.position -= _lastOffset;
            _applied = false;
            if (_trauma <= 0f) return;

            float dt = Time.unscaledDeltaTime;
            _time += dt;
            _trauma = Mathf.Max(0f, _trauma - Decay * dt);
            float k = _trauma * _trauma * MaxOffset;
            float x = (Mathf.PerlinNoise(_time * Frequency, 0.3f) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(0.7f, _time * Frequency) - 0.5f) * 2f;
            _lastOffset = (t.right * x + t.up * y) * k;
            t.position += _lastOffset;
            _shakenPos = t.position;
            _applied = true;
        }

        void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
