// Herói vivo no menu principal: o modelo 3D do Krog renderizado numa textura com fundo transparente e mostrado
// na praça da tela. Os modelos ainda não têm esqueleto, então o movimento é procedural e CONTÍNUO sobre a pose
// Idle (sem trocar de modelo): respiração, peso passando de um pé para o outro, olhar para os lados e, de tempos
// em tempos ou ao toque, um golpe com preparação (inclina para trás e gira), ataque (avança e estica) e
// recuperação com leve balanço. Animação esquelética de verdade exige rig (Tripo/Mixamo).
// Herói com animações (Mixamo, 01/12): o Animator faz tudo (respira em Idle e ataca de verdade); aqui só gira o
// corpo devagar para os lados. O balanço procedural ficava por cima das animações e deformava o golpe.
// Só no menu; nada aqui roda durante a partida.
using System.Threading;
using ChronoDefense.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ChronoDefense.UI
{
    public sealed class HubHeroView : MonoBehaviour
    {
        const int TextureWidth = 640, TextureHeight = 900;
        static readonly Vector3 StagePosition = new Vector3(0f, -500f, 0f);   // longe de tudo que a câmera do menu vê

        RenderTexture _rt;
        /// <summary>Textura onde o herói é desenhado (a mesma que Begin devolve).</summary>
        public RenderTexture Texture => _rt;
        Camera _cam;
        Light _light;
        GameObject _hero;
        Transform _body;
        HeroPoseView _view;   // != null: herói com esqueleto (Mixamo/rig): golpes pelo Animator, sem balanço procedural
        AsyncOperationHandle<GameObject> _handle;
        Vector3 _baseScale = Vector3.one, _basePos;
        Quaternion _baseRot = Quaternion.identity;
        float _nextAction, _time, _height = 1f;
        float _attackT = -1f;          // 0..1 durante um golpe; < 0 parado
        const float AttackSeconds = 1.15f;
        readonly CancellationTokenSource _cts = new CancellationTokenSource();

        /// <summary>Carrega o herói e devolve a textura (fica preenchida quando o modelo terminar de carregar).</summary>
        public RenderTexture Begin(HeroDataSO hero)
        {
            _rt = new RenderTexture(TextureWidth, TextureHeight, 24, RenderTextureFormat.ARGB32) { name = "RT_HubHero", antiAliasing = 2 };
            var camGo = new GameObject("HubHeroCamera");
            camGo.transform.SetParent(transform, false);
            _cam = camGo.AddComponent<Camera>();
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0f, 0f, 0f, 0f);   // transparente: o cenário pintado aparece atrás
            _cam.targetTexture = _rt;
            _cam.fieldOfView = 24f;
            _cam.nearClipPlane = 0.1f;
            _cam.farClipPlane = 50f;
            _cam.enabled = false;

            var lightGo = new GameObject("HubHeroLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.rotation = Quaternion.Euler(35f, 150f, 0f);
            _light = lightGo.AddComponent<Light>();
            _light.type = LightType.Directional;
            _light.intensity = 1.25f;
            _light.color = new Color(1f, 0.96f, 0.88f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.7f);

            if (hero != null && hero.ViewPrefab != null && hero.ViewPrefab.RuntimeKeyIsValid()) _ = LoadAsync(hero);
            return _rt;
        }

        async Awaitable LoadAsync(HeroDataSO hero)
        {
            _handle = hero.ViewPrefab.InstantiateAsync(StagePosition, Quaternion.identity);
            while (!_handle.IsDone)
            {
                if (_cts.IsCancellationRequested) return;
                await Awaitable.NextFrameAsync();
            }
            if (_handle.Status != AsyncOperationStatus.Succeeded || _handle.Result == null) return;
            _hero = _handle.Result;
            _body = _hero.transform;
            _baseScale = _body.localScale;
            _basePos = _body.position;
            _baseRot = _body.rotation;
            var view = _hero.GetComponent<HeroPoseView>();
            _view = view != null && (view.Anim != null || view.Rig != null) ? view : null;
            Frame();
            _cam.enabled = enabled;
            _hero.SetActive(enabled);
            _nextAction = Time.time + 2.5f;
        }

        /// <summary>Enquadra o modelo inteiro, de frente (os modelos olham para +Z), com uma folga.</summary>
        void Frame()
        {
            var renderers = _hero.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return;
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            float height = Mathf.Max(b.size.y, b.size.x * TextureHeight / TextureWidth) * 1.18f;
            float dist = height * 0.5f / Mathf.Tan(_cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector3 center = b.center;
            _cam.transform.position = center + new Vector3(0f, height * 0.04f, dist);
            _cam.transform.LookAt(center);
            _cam.farClipPlane = dist + b.size.magnitude * 2f;
            _height = Mathf.Max(0.01f, b.size.y);
        }

        /// <summary>Liga/desliga a câmera e o modelo (o mapa da saga não precisa dele).</summary>
        public void SetVisible(bool visible)
        {
            enabled = visible;
            if (_cam != null) _cam.enabled = visible && _hero != null;
            if (_light != null) _light.enabled = visible;   // o Salão dos Heróis tem a própria luz: sem luz em dobro
            if (_hero != null) _hero.SetActive(visible);
        }

        /// <summary>Toque no herói: ele dá um golpe.</summary>
        public void Poke()
        {
            if (_body == null || _attackT >= 0f) return;
            if (_view != null) { _view.Play(HeroPose.Attack, HeroPoseView.AttackHold); _attackT = 0f; }
            else _attackT = 0f;
            _nextAction = Time.time + 5f;
        }

        static float Smooth(float a, float b, float t) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }

        void Update()
        {
            if (_body == null) return;
            float dt = Time.deltaTime;
            _time += dt;

            if (_view != null)
            {
                // animado: o Animator respira e golpeia; aqui só o olhar lento para os lados e um golpe de vez em quando
                if (_attackT >= 0f) { _attackT += dt / AttackSeconds; if (_attackT >= 1f) _attackT = -1f; }
                else if (Time.time >= _nextAction)
                {
                    _view.Play(HeroPose.Attack, HeroPoseView.AttackHold);
                    _attackT = 0f;
                    _nextAction = Time.time + Random.Range(5f, 8f);
                }
                float look = 12f * Mathf.Sin(_time * 0.37f) + 3f * Mathf.Sin(_time * 1.1f);
                _body.rotation = Quaternion.Euler(0f, look, 0f) * _baseRot;
                return;
            }

            // ---- parado: respiração + peso de um pé para o outro + olhar
            float breath = Mathf.Sin(_time * 2.1f);
            float sway = Mathf.Sin(_time * 0.8f);
            float sx = 1f - 0.008f * breath, sy = 1f + 0.018f * breath;
            float pitch = 1.2f * breath;                                   // o peito vai à frente ao inspirar
            float yaw = 10f * Mathf.Sin(_time * 0.37f) + 3f * Mathf.Sin(_time * 1.1f);
            float roll = 2.2f * sway;
            Vector3 offset = new Vector3(0.025f * sway, 0.008f * (breath + 1f), 0f) * _height;

            // ---- golpe: preparação → ataque → recuperação (curvas suaves, sem trocar de modelo)
            if (_attackT >= 0f)
            {
                _attackT += dt / AttackSeconds;
                float t = _attackT;
                float wind = Smooth(0f, 0.32f, t) * (1f - Smooth(0.32f, 0.44f, t));     // inclina para trás
                float hit = Smooth(0.32f, 0.44f, t) * (1f - Smooth(0.5f, 1f, t));       // avança e golpeia
                float wobble = Mathf.Sin(Mathf.Clamp01((t - 0.5f) / 0.5f) * Mathf.PI * 2f) * (1f - Smooth(0.5f, 1f, t));
                pitch += -11f * wind + 17f * hit + 3f * wobble;
                yaw += -24f * wind + 18f * hit;
                sy *= 1f - 0.05f * wind + 0.06f * hit;
                sx *= 1f + 0.035f * wind - 0.03f * hit;
                offset += new Vector3(0f, -0.02f * wind + 0.015f * hit, 0.16f * hit) * _height;
                if (_attackT >= 1f) _attackT = -1f;
            }
            else if (Time.time >= _nextAction)
            {
                _attackT = 0f;
                _nextAction = Time.time + Random.Range(5f, 8f);
            }

            _body.localScale = new Vector3(_baseScale.x * sx, _baseScale.y * sy, _baseScale.z * sx);
            _body.rotation = Quaternion.Euler(pitch, yaw, roll) * _baseRot;
            _body.position = _basePos + offset;
        }

        void OnDestroy()
        {
            _cts.Cancel();
            if (_handle.IsValid()) Addressables.ReleaseInstance(_handle);
            if (_rt != null) { _rt.Release(); Destroy(_rt); }
        }
    }
}
