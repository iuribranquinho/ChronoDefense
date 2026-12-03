// Efeitos de habilidade no mapa (30/11). Tudo criado no carregamento da fase; durante o combate só liga, desliga,
// move e escala (zero GC, CLAUDE.md §1). O LevelRenderer escolhe o efeito pelo herói:
//  - Krog: lança em chamas + chão pegando fogo (LevelRenderer.PlaySkillThrow e UnitRenderer)
//  - Gara: raízes brotam em anel e no meio, seguram (atordoamento de 3 s) e voltam para a terra
//  - demais heróis: onda no chão na cor da era, até cada um ganhar o seu
using UnityEngine;
using UnityEngine.Rendering;

namespace ChronoDefense.UI
{
    public sealed class SkillVfx
    {
        const int RingRoots = 9, CenterRoots = 3, Roots = RingRoots + CenterRoots;
        const float RootGrow = 0.22f, RootHold = 2.6f, RootSink = 0.45f;
        const float ShockTime = 0.55f;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        readonly Transform[] _root = new Transform[Roots];
        readonly MeshRenderer[] _rootR = new MeshRenderer[Roots];
        readonly float[] _rootH = new float[Roots];      // altura final de cada raiz (m)
        readonly float[] _rootDelay = new float[Roots];  // brotam em sequência, não todas juntas
        readonly Transform _ground, _shock;
        readonly MeshRenderer _groundR, _shockR;
        readonly MaterialPropertyBlock _mpb = new MaterialPropertyBlock();
        float _rootsT = -1f, _shockT = -1f, _radius = 1f;
        Vector3 _at;

        public SkillVfx(ArtLibrary art, Transform parent)
        {
            for (int i = 0; i < Roots; i++)
            {
                _rootR[i] = Make(parent, "VFX_Root_" + i, art.QuadUpright, art.RootSpikeMaterial);
                _root[i] = _rootR[i].transform;
                float h = Mathf.Abs(Mathf.Sin(i * 12.9898f) * 43758.5453f) % 1f;   // pseudo-aleatório fixo
                _rootH[i] = i < RingRoots ? 1.0f + 0.5f * h : 1.5f + 0.4f * h;
                _rootDelay[i] = (i < RingRoots ? 0.04f * i : 0.12f) + 0.05f * h;
            }
            _groundR = Make(parent, "VFX_RootGround", art.QuadXZ, art.RootGroundMaterial);
            _ground = _groundR.transform;
            _shockR = Make(parent, "VFX_ShockRing", art.QuadXZ, art.ShockRingMaterial);
            _shock = _shockR.transform;
        }

        static MeshRenderer Make(Transform parent, string name, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.enabled = false;
            return r;
        }

        /// <summary>Raízes do Sedentarismo: anel de raízes na borda da área e algumas no meio.</summary>
        public void PlayRoots(Vector3 at, float radius)
        {
            _at = new Vector3(at.x, 0f, at.z);
            _radius = Mathf.Max(0.8f, radius);
            _rootsT = 0f;
        }

        /// <summary>Onda no chão na cor dada (cor da era).</summary>
        public void PlayShock(Vector3 at, float radius, Color tint)
        {
            _shock.position = new Vector3(at.x, 0.05f, at.z);
            _radius = Mathf.Max(0.8f, radius);
            _shockT = 0f;
            _mpb.Clear();
            _mpb.SetColor(BaseColor, tint);
            _shockR.SetPropertyBlock(_mpb);
            _shockR.enabled = true;
        }

        /// <param name="camYaw">Giro da câmera em Y: as raízes (quads) ficam de frente para ela.</param>
        public void Update(float dt, float camYaw)
        {
            if (_rootsT >= 0f) UpdateRoots(dt, camYaw);
            if (_shockT >= 0f)
            {
                _shockT += dt;
                float u = _shockT / ShockTime;
                if (u >= 1f) { _shockR.enabled = false; _shockT = -1f; }
                else
                {
                    float e = 1f - (1f - u) * (1f - u);                           // sai rápido e freia
                    float d = 2f * _radius * Mathf.Lerp(0.25f, 1.05f, e);
                    _shock.localScale = new Vector3(d, 1f, d);
                }
            }
        }

        void UpdateRoots(float dt, float camYaw)
        {
            _rootsT += dt;
            float t = _rootsT, total = RootGrow + RootHold + RootSink + 0.2f;
            if (t >= total)
            {
                for (int i = 0; i < Roots; i++) _rootR[i].enabled = false;
                _groundR.enabled = false;
                _rootsT = -1f;
                return;
            }

            // terra revolvida: abre junto com as raízes e fecha no fim
            float g = Mathf.Clamp01(t / RootGrow) * Mathf.Clamp01((total - t) / RootSink);
            _ground.position = new Vector3(_at.x, 0.03f, _at.z);
            float gd = 2.1f * _radius * (0.6f + 0.4f * g);
            _ground.localScale = new Vector3(gd, 1f, gd);
            _groundR.enabled = g > 0.01f;

            Quaternion face = Quaternion.Euler(0f, camYaw, 0f);
            for (int i = 0; i < Roots; i++)
            {
                float lt = t - _rootDelay[i];
                float h;
                if (lt <= 0f) h = 0f;
                else if (lt < RootGrow) { float u = lt / RootGrow; h = u < 0.8f ? 1.12f * u / 0.8f : Mathf.Lerp(1.12f, 1f, (u - 0.8f) / 0.2f); }   // passa um pouco e assenta
                else if (lt < RootGrow + RootHold) h = 1f + 0.03f * Mathf.Sin(lt * 9f + i);                            // treme segurando
                else h = 1f - Mathf.Clamp01((lt - RootGrow - RootHold) / RootSink);
                if (h <= 0.01f) { _rootR[i].enabled = false; continue; }

                Vector3 p;
                if (i < RingRoots)
                {
                    float a = i * (Mathf.PI * 2f / RingRoots) + 0.3f;
                    p = _at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (_radius * 0.92f);
                }
                else
                {
                    float a = (i - RingRoots) * (Mathf.PI * 2f / CenterRoots) + 1.1f;
                    p = _at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (_radius * 0.3f);
                }
                Transform r = _root[i];
                r.SetPositionAndRotation(p, face * Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 7f : -7f)));
                float w = 0.55f * _rootH[i];
                r.localScale = new Vector3(w, _rootH[i] * h, 1f);
                _rootR[i].enabled = true;
            }
        }
    }
}
