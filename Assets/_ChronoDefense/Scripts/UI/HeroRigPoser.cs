// Poses do herói pelo esqueleto (rig Mixamo do Tripo), até as animações de verdade chegarem: em vez de trocar de
// malha (HeroPoseView com 5 modelos), gira os ossos dos braços e da coluna para cada pose e mistura suavemente.
// Bíblia §5.0: Idle, Ataque, Habilidade, Movimento, Vitória. Também prende os adereços nas mãos (lança, tocha).
// Zero-GC no Update: só lê/escreve localRotation e ativa/desativa um adereço na troca de pose.
using UnityEngine;

namespace ChronoDefense.UI
{
    public sealed class HeroRigPoser : MonoBehaviour
    {
        // Ossos preenchidos pelo ModelPrefabBuilder (nomes do rig Mixamo)
        public Transform LeftArm, LeftForeArm, LeftHand, LeftFinger;
        public Transform RightArm, RightForeArm, RightHand, RightFinger;
        public Transform Spine;
        [Tooltip("Adereço da mão direita, sempre visível (lança do Krog).")] public Transform RightProp;
        [Tooltip("Comprimento do adereço da direita, em m; ponto de pega em fração da altura.")] public float RightPropGrip = 0.42f;
        [Tooltip("Adereço da mão esquerda, só na pose de habilidade (tocha do Krog).")] public Transform LeftProp;
        public float LeftPropGrip = 0.25f;

        const int Bones = 5;   // LeftArm, LeftForeArm, RightArm, RightForeArm, Spine
        Transform[] _bones;
        Quaternion[] _bind;
        Quaternion[,] _pose;   // [pose, osso]
        HeroPose _target = HeroPose.Idle;
        bool _ready;

        /// <summary>Direções (no espaço do herói: frente +Z, direita +X) do braço e do antebraço de cada lado, por pose.</summary>
        static readonly Vector3[,] RightDirs =
        {
            { new Vector3(0.30f, -0.95f, 0.08f), new Vector3(0.15f, -0.75f, 0.65f) },   // Idle: lança em pé
            { new Vector3(0.15f, 0.05f, 1f), new Vector3(0f, 0.05f, 1f) },              // Ataque: estocada à frente
            { new Vector3(0.30f, -0.30f, 0.90f), new Vector3(0.10f, 0f, 1f) },          // Habilidade: lança apontando
            { new Vector3(0.30f, -0.90f, -0.25f), new Vector3(0.15f, -0.80f, 0.55f) },  // Movimento
            { new Vector3(0.55f, 0.80f, 0.10f), new Vector3(0.30f, 0.95f, 0.10f) },     // Vitória: braços em V
        };
        static readonly Vector3[,] LeftDirs =
        {
            { new Vector3(-0.30f, -0.95f, 0.08f), new Vector3(-0.20f, -0.90f, 0.35f) },
            { new Vector3(-0.35f, -0.90f, 0.20f), new Vector3(-0.20f, -0.70f, 0.65f) },
            { new Vector3(-0.25f, 0.95f, 0.15f), new Vector3(-0.10f, 1f, 0.10f) },      // tocha erguida
            { new Vector3(-0.30f, -0.90f, 0.30f), new Vector3(-0.15f, -0.60f, 0.80f) },
            { new Vector3(-0.55f, 0.80f, 0.10f), new Vector3(-0.30f, 0.95f, 0.10f) },
        };
        static readonly float[] Lean = { 0f, 12f, 4f, 7f, -6f };   // graus de inclinação da coluna para a frente

        void Awake()
        {
            _bones = new[] { LeftArm, LeftForeArm, RightArm, RightForeArm, Spine };
            for (int i = 0; i < Bones; i++) if (_bones[i] == null) { enabled = false; return; }
            _bind = new Quaternion[Bones];
            for (int i = 0; i < Bones; i++) _bind[i] = _bones[i].localRotation;

            int poses = RightDirs.GetLength(0);
            _pose = new Quaternion[poses, Bones];
            for (int p = 0; p < poses; p++)
            {
                for (int i = 0; i < Bones; i++) _bones[i].localRotation = _bind[i];
                Spine.localRotation = _bind[4];
                Spine.Rotate(transform.right, Lean[p], Space.World);
                Aim(LeftArm, LeftForeArm, LeftDirs[p, 0]);
                Aim(LeftForeArm, LeftHand, LeftDirs[p, 1]);
                Aim(RightArm, RightForeArm, RightDirs[p, 0]);
                Aim(RightForeArm, RightHand, RightDirs[p, 1]);
                for (int i = 0; i < Bones; i++) _pose[p, i] = _bones[i].localRotation;
            }

            // adereços: montados na pose Idle (a lança fica em pé) e presos à mão, mantendo o tamanho no mundo
            for (int i = 0; i < Bones; i++) _bones[i].localRotation = _pose[(int)HeroPose.Idle, i];
            MountProp(transform, RightProp, RightHand, RightFinger, RightPropGrip, new Vector3(0f, 1f, 0.12f));
            MountProp(transform, LeftProp, LeftHand, LeftFinger, LeftPropGrip, new Vector3(0f, 1f, 0.05f));
            if (LeftProp != null) LeftProp.gameObject.SetActive(false);
            _ready = true;
        }

        /// <summary>Gira o osso para que a direção osso→filho fique em dir (espaço do herói).</summary>
        void Aim(Transform bone, Transform child, Vector3 dir)
        {
            if (bone == null || child == null) return;
            Vector3 now = child.position - bone.position;
            if (now.sqrMagnitude < 1e-8f) return;
            Vector3 want = transform.TransformDirection(dir.normalized);
            bone.rotation = Quaternion.FromToRotation(now, want) * bone.rotation;
        }

        /// <summary>
        /// Prende o adereço à mão: o ponto de pega (grip × altura) no centro do punho, em pé na direção upDir
        /// (espaço do herói), mantendo o tamanho no mundo. Usado também pelo HeroAnimDriver.
        /// </summary>
        public static void MountProp(Transform hero, Transform prop, Transform hand, Transform finger, float grip, Vector3 upDir)
        {
            if (prop == null || hand == null) return;
            Vector3 fist = hand.position;
            if (finger != null) fist += (finger.position - hand.position) * 0.9f;   // centro do punho fechado
            Vector3 up = hero.TransformDirection(upDir.normalized);
            prop.rotation = Quaternion.FromToRotation(Vector3.up, up) * hero.rotation;
            float h = PropHeight(prop);
            prop.position = fist - up * (h * grip);
            prop.SetParent(hand, true);
        }

        static float PropHeight(Transform prop)
        {
            var mf = prop.GetComponent<MeshFilter>();
            return mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.size.y * prop.lossyScale.y : 1f;
        }

        /// <summary>Muda a pose-alvo (a mistura acontece no Update). Chamado pelo HeroPoseView.</summary>
        public void Show(HeroPose pose)
        {
            _target = pose;
            if (LeftProp != null) LeftProp.gameObject.SetActive(pose == HeroPose.Skill);
        }

        void Update()
        {
            if (!_ready) return;
            float k = 1f - Mathf.Exp(-14f * Time.deltaTime);
            int p = (int)_target;
            for (int i = 0; i < Bones - 1; i++)
                _bones[i].localRotation = Quaternion.Slerp(_bones[i].localRotation, _pose[p, i], k);
            // coluna: pose + respiração leve (±1,5°)
            Quaternion breath = Quaternion.AngleAxis(Mathf.Sin(Time.time * 2.2f) * 1.5f, Vector3.right);
            Spine.localRotation = Quaternion.Slerp(Spine.localRotation, _pose[p, 4] * breath, k);
        }
    }
}
