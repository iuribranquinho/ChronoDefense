// Impacto dos projéteis 3D dos campeões no chão (02/12). Mostra onde o dano caiu:
//  - Catapulta de Pedra: poeira e terra rachada + anel do tamanho exato da área de dano + tremor rápido
//  - Xamã: anel azul pequeno (o orbe acerta um alvo só)
// Tudo criado no carregamento da fase; no combate só liga, move, escala e troca cor por MaterialPropertyBlock (zero GC).
using ChronoDefense.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChronoDefense.UI
{
    public sealed class ImpactVfx
    {
        const int Slots = 12;
        const float DustTime = 0.55f, RingTime = 0.35f;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color StoneRing = new Color(1f, 0.92f, 0.75f), OrbRing = new Color(0.35f, 0.85f, 1f);
        static readonly Color GoldRing = new Color(1.6f, 1.15f, 0.3f);   // subida de nível do herói (HDR: brilha mais)
        const float GoldTime = 0.9f;
        static readonly Color SlashRing = new Color(1.3f, 1.2f, 0.8f);   // cor de palha (foice de sílex da Gara)

        readonly Transform[] _dust = new Transform[Slots], _ring = new Transform[Slots];
        readonly MeshRenderer[] _dustR = new MeshRenderer[Slots], _ringR = new MeshRenderer[Slots];
        readonly float[] _t = new float[Slots], _radius = new float[Slots];
        readonly bool[] _stone = new bool[Slots];
        readonly float[] _ringTime = new float[Slots];
        readonly MaterialPropertyBlock _mpb = new MaterialPropertyBlock();
        int _next;

        public ImpactVfx(ArtLibrary art, Transform parent)
        {
            for (int i = 0; i < Slots; i++)
            {
                _dustR[i] = Make(parent, "VFX_ImpactDust_" + i, art.QuadXZ, art.ImpactDustMaterial);
                _dust[i] = _dustR[i].transform;
                _ringR[i] = Make(parent, "VFX_ImpactRing_" + i, art.QuadXZ, art.ShockRingMaterial);
                _ring[i] = _ringR[i].transform;
                _t[i] = -1f;
            }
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

        /// <param name="radius">Raio do dano em área (m); 0 = alvo único.</param>
        public void Play(int archetype, Vector3 at, float radius)
        {
            int i = _next;
            _next = (_next + 1) % Slots;
            bool stone = archetype == (int)TowerArchetype.Launcher || radius > 0f;
            _stone[i] = stone;
            _radius[i] = stone ? Mathf.Max(0.6f, radius) : 0.45f;
            _t[i] = 0f;
            float y = 0.04f + 0.002f * i;   // cada impacto numa altura: sem briga de profundidade quando se sobrepõem
            _dust[i].position = new Vector3(at.x, y, at.z);
            _dust[i].rotation = Quaternion.Euler(0f, (i * 47) % 360, 0f);   // poeira não sai sempre igual
            _ring[i].position = new Vector3(at.x, y + 0.01f, at.z);
            _dustR[i].enabled = stone;
            _mpb.Clear();
            _mpb.SetColor(BaseColor, stone ? StoneRing : OrbRing);
            _ringR[i].SetPropertyBlock(_mpb);
            _ringR[i].enabled = true;
            _ringTime[i] = RingTime;
            Update(0f);
        }

        /// <summary>Golpe corpo a corpo (Gara): anel claro, curto e rápido no alvo, do tamanho do arco do golpe.</summary>
        public void PlaySlash(Vector3 at, float radius)
        {
            Play(-1, at, 0f);
            int i = (_next + Slots - 1) % Slots;
            _radius[i] = Mathf.Max(0.5f, radius);
            _ringTime[i] = 0.18f;
            _mpb.Clear();
            _mpb.SetColor(BaseColor, SlashRing);
            _ringR[i].SetPropertyBlock(_mpb);
            Update(0f);
        }

        /// <summary>Brilho dourado ao subir de nível: anel largo que abre devagar em volta do herói.</summary>
        public void PlayLevelUp(Vector3 at)
        {
            Play(-1, at, 0f);
            int i = (_next + Slots - 1) % Slots;
            _radius[i] = 1.6f;
            _ringTime[i] = GoldTime;
            _mpb.Clear();
            _mpb.SetColor(BaseColor, GoldRing);
            _ringR[i].SetPropertyBlock(_mpb);
            Update(0f);
        }

        public void Update(float dt)
        {
            for (int i = 0; i < Slots; i++)
            {
                if (_t[i] < 0f) continue;
                _t[i] += dt;
                float t = _t[i], r = _radius[i];

                // anel: abre rápido até a borda exata da área e some
                float ur = t / _ringTime[i];
                if (ur >= 1f) _ringR[i].enabled = false;
                else
                {
                    float e = 1f - (1f - ur) * (1f - ur);
                    float d = 2f * r * Mathf.Lerp(0.3f, 1f, e);
                    _ring[i].localScale = new Vector3(d, 1f, d);
                }

                if (_stone[i])
                {
                    float ud = t / DustTime;
                    if (ud >= 1f) _dustR[i].enabled = false;
                    else
                    {
                        // poeira sobe com um tremor (salta e assenta) e se desfaz de fora para dentro
                        float shake = 1f + 0.08f * Mathf.Sin(t * 70f) * (1f - ud);
                        float d = 2f * r * Mathf.Lerp(0.55f, 1.05f, Mathf.Sqrt(ud)) * shake;
                        _dust[i].localScale = new Vector3(d, 1f, d);
                        _mpb.Clear();
                        _mpb.SetColor(BaseColor, new Color(1f, 1f, 1f, Mathf.Lerp(1.3f, 0.45f, ud)));
                        _dustR[i].SetPropertyBlock(_mpb);
                    }
                }
                if (!_ringR[i].enabled && !_dustR[i].enabled) _t[i] = -1f;
            }
        }
    }
}
