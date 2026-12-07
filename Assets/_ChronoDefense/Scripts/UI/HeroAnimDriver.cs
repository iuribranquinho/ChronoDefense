// Herói com animações de verdade (Mixamo): o HeroPoseView pede a pose e este componente toca o estado do Animator
// com uma transição curta. Ataque e habilidade tocam até o fim e voltam sozinhos para Idle (transição de saída no
// AnimatorController); andar fica em loop enquanto o herói se move. Também prende os adereços às mãos.
// Zero-GC no combate: só CrossFadeInFixedTime com hashes pré-calculados e SetActive na troca de pose.
using UnityEngine;

namespace ChronoDefense.UI
{
    [RequireComponent(typeof(Animator))]
    public sealed class HeroAnimDriver : MonoBehaviour
    {
        public static readonly int IdleState = Animator.StringToHash("Idle");
        public static readonly int WalkState = Animator.StringToHash("Walk");
        public static readonly int AttackState = Animator.StringToHash("Attack");
        public static readonly int SkillState = Animator.StringToHash("Skill");
        public static readonly int VictoryState = Animator.StringToHash("Victory");

        public Transform RightHand, RightFinger, LeftHand, LeftFinger;
        [Tooltip("Adereço da mão direita, sempre visível (lança do Krog).")] public Transform RightProp;
        public float RightPropGrip = 0.42f;
        [Tooltip("O item da mão direita não é arremessado (cajado do Xamã): fica sempre na mão.")] public bool KeepRightProp;
        [Tooltip("Malha do projétil quando não é o item da mão (orbe do Xamã). Fica desligado; só o jogo lê.")]
        public Transform Projectile;
        [Tooltip("Adereço da mão esquerda, só na habilidade (tocha do Krog).")] public Transform LeftProp;
        public float LeftPropGrip = 0.25f;

        Animator _anim;
        HeroPose _current = HeroPose.Idle;
        const float AttackReleaseAt = 0.15f;   // a lança do ataque sai cedo: o projétil nasce no mesmo tick do golpe
        const float ThrowAt = 0.4f;   // fração do clipe de habilidade em que a lança deixa a mão

        void Awake()
        {
            _anim = GetComponent<Animator>();
            _anim.applyRootMotion = false;   // quem anda pelo mapa é a simulação
        }

        /// <summary>
        /// Torre vendida e o mesmo modelo reaproveitado (estoque do LevelRenderer): ao religar, o Animator volta para
        /// Idle, então o estado guardado também volta (senão um Victory/Move antigo impedia o próximo Show).
        /// </summary>
        void OnEnable() => _current = HeroPose.Idle;

        void Start()
        {
            // monta os adereços com o corpo já na pose de Idle (no T-pose a lança ficaria deitada)
            _anim.Play(IdleState, 0, 0f);
            _anim.Update(0f);
            CenterOnHips();
            HeroRigPoser.MountProp(transform, RightProp, RightHand, RightFinger, RightPropGrip, new Vector3(0f, 1f, 0.12f));
            HeroRigPoser.MountProp(transform, LeftProp, LeftHand, LeftFinger, LeftPropGrip, new Vector3(0f, 1f, 0.05f));
            if (LeftProp != null) LeftProp.gameObject.SetActive(false);
        }

        /// <summary>
        /// Põe o quadril (na pose de Idle) em cima do pivô do herói, só no plano do chão (01/12): o giro para mirar
        /// acontece no pivô, e com o corpo fora dele o Krog girava em volta do pé esquerdo.
        /// </summary>
        void CenterOnHips()
        {
            Transform hips = FindBone(transform, "Hips");
            if (hips == null || transform.parent == null) return;
            Vector3 local = transform.parent.InverseTransformPoint(hips.position);
            transform.localPosition -= new Vector3(local.x, 0f, local.z);
        }

        static Transform FindBone(Transform t, string suffix)
        {
            if (t.name.EndsWith(suffix)) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                Transform f = FindBone(t.GetChild(i), suffix);
                if (f != null) return f;
            }
            return null;
        }

        /// <summary>Chamado pelo HeroPoseView.</summary>
        public void Show(HeroPose pose)
        {
            if (_anim == null) return;
            if (pose == HeroPose.Idle)
            {
                // ataque e habilidade terminam sozinhos (transição de saída): não cortar no meio
                if (_current == HeroPose.Attack || _current == HeroPose.Skill)
                {
                    int st = _anim.GetCurrentAnimatorStateInfo(0).shortNameHash;
                    if (st == AttackState || st == SkillState) { _current = HeroPose.Idle; return; }
                }
                if (_current == HeroPose.Idle) return;
            }
            if (pose == _current && (pose == HeroPose.Move || pose == HeroPose.Victory)) return;   // loops: não reiniciar
            if (!_anim.HasState(0, StateFor(pose))) return;   // campeão no pedestal: só Idle, Attack e Victory
            _current = pose;
            _anim.CrossFadeInFixedTime(StateFor(pose), pose == HeroPose.Attack ? 0.06f : 0.15f, 0, 0f);
            if (LeftProp != null) LeftProp.gameObject.SetActive(pose == HeroPose.Skill);
        }

        void Update()
        {
            // habilidade = arremesso da lança em chamas (Throw do Mixamo) e ataque: a lança sai da mão enquanto voa
            // (o projétil é do LevelRenderer/UnitRenderer) e volta quando o Animator retorna para Idle
            if (RightProp != null && !KeepRightProp)
            {
                var info = _anim.GetCurrentAnimatorStateInfo(0);
                // ataque: a lança 3D sai voando (UnitRenderer) no avanço da estocada; volta à mão quando o golpe acaba
                bool thrown = (info.shortNameHash == SkillState && info.normalizedTime > ThrowAt && info.normalizedTime < 0.95f)
                           || (info.shortNameHash == AttackState && info.normalizedTime > AttackReleaseAt && info.normalizedTime < 0.9f);
                if (RightProp.gameObject.activeSelf == thrown) RightProp.gameObject.SetActive(!thrown);
            }

            // a tocha some quando a habilidade termina e o Animator volta sozinho para Idle
            if (LeftProp != null && LeftProp.gameObject.activeSelf && !_anim.IsInTransition(0)
                && _anim.GetCurrentAnimatorStateInfo(0).shortNameHash != SkillState)
                LeftProp.gameObject.SetActive(false);
        }

        static int StateFor(HeroPose pose)
        {
            switch (pose)
            {
                case HeroPose.Attack: return AttackState;
                case HeroPose.Skill: return SkillState;
                case HeroPose.Move: return WalkState;
                case HeroPose.Victory: return VictoryState;
                default: return IdleState;
            }
        }
    }
}
