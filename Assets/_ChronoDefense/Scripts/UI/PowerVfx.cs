// Visual dos poderes de uso único (07/12). Antes só havia o efeito na simulação e um aviso na tela.
//  · Chuva de Pedras: pedras caem do céu em cima de cada inimigo, levantam poeira e a câmera treme
//  · Era do Gelo: anel azul de gelo em cada inimigo (o HUD deixa a tela azulada enquanto dura)
//  · Fogueira do Clã: labaredas sobem do Núcleo com um anel dourado
//  · Tambores de Guerra: cada campeão pulsa um anel vermelho no ritmo do tambor enquanto dura
//  · Paliçada: anéis de madeira se fecham em volta do Núcleo
// Tudo criado no carregamento da fase; no combate só liga, move, escala e troca cor por MaterialPropertyBlock (zero GC).
using ChronoDefense.Data;
using ChronoDefense.Systems;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChronoDefense.UI
{
    public sealed class PowerVfx
    {
        const int RingSlots = 48, StoneSlots = 24, FlameSlots = 16;
        const float StoneFall = 0.45f, StoneHeight = 9f, FlameTime = 1.4f;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color StoneDust = new Color(0.85f, 0.75f, 0.6f), Ice = new Color(0.55f, 0.9f, 1.4f),
                              GoldRing = new Color(1.6f, 1.15f, 0.3f), DrumRed = new Color(1.5f, 0.35f, 0.2f),
                              Wood = new Color(0.95f, 0.65f, 0.3f);

        readonly MaterialPropertyBlock _mpb = new MaterialPropertyBlock();
        readonly ImpactVfx _impact;

        // anéis no chão: abrem de r0 a r1 em dur segundos, depois de delay
        readonly Transform[] _ring = new Transform[RingSlots];
        readonly MeshRenderer[] _ringR = new MeshRenderer[RingSlots];
        readonly float[] _ringT = new float[RingSlots], _ringDelay = new float[RingSlots], _ringDur = new float[RingSlots],
                         _ringR0 = new float[RingSlots], _ringR1 = new float[RingSlots];
        readonly Color[] _ringColor = new Color[RingSlots];
        int _nextRing;

        // pedras caindo
        readonly Transform[] _stone = new Transform[StoneSlots];
        readonly MeshRenderer[] _stoneR = new MeshRenderer[StoneSlots];
        readonly float[] _stoneT = new float[StoneSlots], _stoneDelay = new float[StoneSlots];
        readonly Vector3[] _stoneAt = new Vector3[StoneSlots];
        readonly float _stoneScale;

        // labaredas subindo
        readonly Transform[] _flame = new Transform[FlameSlots];
        readonly MeshRenderer[] _flameR = new MeshRenderer[FlameSlots];
        readonly float[] _flameT = new float[FlameSlots];
        readonly Vector3[] _flameAt = new Vector3[FlameSlots];

        float _drums, _beat;
        float _yaw;

        public PowerVfx(ArtLibrary art, Transform parent, ImpactVfx impact)
        {
            _impact = impact;
            for (int i = 0; i < RingSlots; i++)
            {
                _ringR[i] = Make(parent, "VFX_PowerRing_" + i, art.QuadXZ, art.ShockRingMaterial);
                _ring[i] = _ringR[i].transform;
                _ringT[i] = -1f;
            }
            // pedra 3D da Catapulta, se o modelo existir; senão a pedra desenhada
            Mesh stoneMesh = art.TowerProjMesh[(int)TowerArchetype.Launcher];
            Material stoneMat = art.TowerProjMat[(int)TowerArchetype.Launcher];
            bool is3D = stoneMesh != null && stoneMat != null;
            if (!is3D) { stoneMesh = art.QuadCenter; stoneMat = art.ProjectileMaterials[(int)TowerArchetype.Launcher]; }
            _stoneScale = is3D ? 1.6f / Mathf.Max(0.05f, stoneMesh.bounds.size.magnitude) : 1.1f;
            for (int i = 0; i < StoneSlots; i++)
            {
                _stoneR[i] = Make(parent, "VFX_PowerStone_" + i, stoneMesh, stoneMat);
                _stone[i] = _stoneR[i].transform;
                _stoneT[i] = -1f;
            }
            for (int i = 0; i < FlameSlots; i++)
            {
                _flameR[i] = Make(parent, "VFX_PowerFlame_" + i, art.QuadUpright, art.FlameMaterial);
                _flame[i] = _flameR[i].transform;
                _flameT[i] = -1f;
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

        /// <summary>Chamado no evento PowerUsed (a simulação já aplicou o efeito).</summary>
        public void Play(PowerId p, CombatSimulation sim)
        {
            float2 core = sim.CorePos;
            Vector3 corePos = new Vector3(core.x, 0f, core.y);
            switch (p)
            {
                case PowerId.StoneRain:
                {
                    int s = 0;
                    var creeps = sim.Creeps;
                    for (int i = 0; i < creeps.Capacity && s < StoneSlots; i++)
                    {
                        if (creeps.Active[i] == 0) continue;
                        CreepState c = creeps.Items[i];
                        if ((c.Flags & CreepFlags.Alive) == 0 && (c.Flags & CreepFlags.Dead) == 0) continue;
                        _stoneAt[s] = new Vector3(c.Pos.x, 0f, c.Pos.y);
                        _stoneDelay[s] = (s * 0.37f) % 0.5f;   // caem em sequência, não todas juntas
                        _stoneT[s] = 0f;
                        s++;
                    }
                    for (; s < StoneSlots; s++) { _stoneT[s] = -1f; _stoneR[s].enabled = false; }
                    break;
                }
                case PowerId.FrostAge:
                {
                    var creeps = sim.Creeps;
                    int n = 0;
                    for (int i = 0; i < creeps.Capacity && n < RingSlots - 4; i++)
                    {
                        if (creeps.Active[i] == 0) continue;
                        CreepState c = creeps.Items[i];
                        if ((c.Flags & CreepFlags.Alive) == 0) continue;
                        Ring(new Vector3(c.Pos.x, 0f, c.Pos.y), 0.3f, 1.4f, 0.6f, (n % 6) * 0.05f, Ice);
                        n++;
                    }
                    Ring(corePos, 1f, 9f, 1.0f, 0f, Ice);
                    break;
                }
                case PowerId.Bonfire:
                    Ring(corePos, 0.5f, 4f, 0.8f, 0f, GoldRing);
                    Ring(corePos, 0.5f, 6f, 1.0f, 0.2f, GoldRing);
                    for (int i = 0; i < FlameSlots; i++)
                    {
                        float a = i * 2.39996f, r = 0.4f + 0.15f * (i % 5);
                        _flameAt[i] = corePos + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                        _flameT[i] = -0.04f * i;   // acendem uma depois da outra
                    }
                    break;
                case PowerId.WarDrums:
                    _drums = Powers.DrumsDuration;
                    _beat = 0f;
                    break;
                case PowerId.Palisade:
                    for (int k = 0; k < 3; k++) Ring(corePos, 6f - k, 1.6f, 0.7f, k * 0.18f, Wood);   // se fecham no Núcleo
                    Ring(corePos, 0.5f, 3f, 0.9f, 0.6f, Wood);
                    break;
            }
        }

        void Ring(Vector3 at, float r0, float r1, float dur, float delay, Color color)
        {
            int i = _nextRing;
            _nextRing = (_nextRing + 1) % RingSlots;
            _ring[i].position = new Vector3(at.x, 0.05f + 0.002f * i, at.z);
            _ringR0[i] = r0; _ringR1[i] = r1; _ringDur[i] = dur; _ringDelay[i] = delay; _ringColor[i] = color;
            _ringT[i] = 0f;
            _ringR[i].enabled = false;
        }

        public void Update(float dt, CombatSimulation sim, float cameraYaw)
        {
            _yaw = cameraYaw;
            // Tambores: um anel por campeão a cada batida
            if (_drums > 0f && sim != null)
            {
                _drums -= dt;
                _beat -= dt;
                if (_beat <= 0f)
                {
                    _beat = 0.5f;
                    for (int u = 0; u < CombatSimulation.MaxUnits; u++)
                    {
                        TowerState t = sim.Units[u];
                        if (t.Active == 0 || t.Kind != UnitKind.Tower) continue;
                        Ring(new Vector3(t.Pos.x, 0f, t.Pos.y), 0.6f, 2.2f, 0.45f, 0f, DrumRed);
                    }
                }
            }

            for (int i = 0; i < RingSlots; i++)
            {
                if (_ringT[i] < 0f) continue;
                _ringT[i] += dt;
                float t = _ringT[i] - _ringDelay[i];
                if (t < 0f) continue;
                float u = t / _ringDur[i];
                if (u >= 1f) { _ringR[i].enabled = false; _ringT[i] = -1f; continue; }
                float e = 1f - (1f - u) * (1f - u);
                float d = 2f * Mathf.Lerp(_ringR0[i], _ringR1[i], e);
                _ring[i].localScale = new Vector3(d, 1f, d);
                Color c = _ringColor[i];
                c.a = 1f - u;
                _mpb.Clear();
                _mpb.SetColor(BaseColor, c);
                _ringR[i].SetPropertyBlock(_mpb);
                _ringR[i].enabled = true;
            }

            for (int i = 0; i < StoneSlots; i++)
            {
                if (_stoneT[i] < 0f) continue;
                _stoneT[i] += dt;
                float t = _stoneT[i] - _stoneDelay[i];
                if (t < 0f) continue;
                float u = t / StoneFall;
                if (u >= 1f)
                {
                    _stoneR[i].enabled = false;
                    _stoneT[i] = -1f;
                    _impact?.Play((int)TowerArchetype.Launcher, _stoneAt[i], 1.0f);   // poeira e anel de impacto
                    Ring(_stoneAt[i], 0.4f, 1.3f, 0.35f, 0f, StoneDust);
                    if (i < 4) CameraShake.Kick(0.18f);
                    continue;
                }
                Vector3 p = _stoneAt[i] + Vector3.up * (StoneHeight * (1f - u * u)) + new Vector3(1.2f, 0f, 0.6f) * (1f - u);
                _stone[i].SetPositionAndRotation(p, Quaternion.Euler(u * 300f + i * 40f, i * 70f, u * 200f));
                _stone[i].localScale = Vector3.one * _stoneScale;
                _stoneR[i].enabled = true;
            }

            Quaternion face = Quaternion.Euler(0f, _yaw, 0f);
            for (int i = 0; i < FlameSlots; i++)
            {
                if (_flameT[i] == -1f) continue;
                _flameT[i] += dt;
                float t = _flameT[i];
                if (t < 0f) continue;
                float u = t / FlameTime;
                if (u >= 1f) { _flameR[i].enabled = false; _flameT[i] = -1f; continue; }
                float h = 1.6f * Mathf.Sin(u * Mathf.PI) + 0.3f;
                _flame[i].SetPositionAndRotation(_flameAt[i] + Vector3.up * (u * 1.5f), face);
                _flame[i].localScale = new Vector3(0.7f * h, h, 1f);
                _flameR[i].enabled = true;
            }
        }
    }
}
