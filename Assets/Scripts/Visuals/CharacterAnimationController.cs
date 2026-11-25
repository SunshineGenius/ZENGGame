
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Equipment;
using ZENGGame.Combat;

namespace ZENGGame.Visuals
{
    public sealed class CharacterAnimationController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Animator animator;

        [SerializeField]
        private Creature creature;

        [SerializeField]
        private CombatComponent combat;

        [SerializeField]
        private EquipmentComponent equipment;

        [SerializeField]
        private BlockComponent block;

        [SerializeField]
        private Transform motionTransform;

        [Header("Movement Animation")]
        [SerializeField, Min(0.01f)]
        private float runSpeedReference = 5f;

        [SerializeField, Min(0.01f)]
        private float smoothingSeconds = 0.12f;

        [Header("Debug")]
        [SerializeField]
        private bool logAttackAnimations = false;

        private Vector3 lastPosition;
        private bool initialized;

        private static readonly int SpeedHash =
            Animator.StringToHash("Speed");

        private static readonly int TwoHandedHash =
            Animator.StringToHash("IsTwoHanded");

        private static readonly int BlockingHash =
            Animator.StringToHash("IsBlocking");

        private static readonly int DeadHash =
            Animator.StringToHash("IsDead");

        private static readonly int LightAttackHash =
            Animator.StringToHash("LightAttack");

        private static readonly int HeavyAttackHash =
            Animator.StringToHash("HeavyAttack");

        private static readonly int HitHash =
            Animator.StringToHash("Hit");

        private void Awake()
        {
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            if (creature == null)
                creature = GetComponent<Creature>();

            if (combat == null)
                combat = GetComponent<CombatComponent>();

            if (equipment == null)
                equipment = GetComponent<EquipmentComponent>();

            if (block == null)
                block = GetComponent<BlockComponent>();

            if (motionTransform == null)
                motionTransform = transform;

            if (animator != null)
                animator.applyRootMotion = false;
        }

        private void OnEnable()
        {
            initialized = false;

            if (combat == null)
                combat = GetComponent<CombatComponent>();

            if (combat != null)
            {
                combat.AttackPerformed += OnLightAttack;
                combat.HeavyAttackPerformed += OnHeavyAttack;
            }
        }

        private void OnDisable()
        {
            if (combat != null)
            {
                combat.AttackPerformed -= OnLightAttack;
                combat.HeavyAttackPerformed -= OnHeavyAttack;
            }
        }

        private void Update()
        {
            if (animator == null ||
                motionTransform == null)
                return;

            UpdateMovement();
            UpdateEquipmentAndDefense();
            UpdateLifeState();
        }

        private void UpdateMovement()
        {
            if (!initialized)
            {
                lastPosition = motionTransform.position;
                initialized = true;
            }

            float horizontalSpeed = 0f;

            if (Time.deltaTime > 0.00001f)
            {
                Vector3 delta =
                    motionTransform.position - lastPosition;

                delta.y = 0f;

                horizontalSpeed =
                    delta.magnitude / Time.deltaTime;
            }

            lastPosition = motionTransform.position;

            float normalizedSpeed = Mathf.Clamp01(
                horizontalSpeed / runSpeedReference);

            if (HasParameter(
                SpeedHash,
                AnimatorControllerParameterType.Float))
            {
                animator.SetFloat(
                    SpeedHash,
                    normalizedSpeed,
                    smoothingSeconds,
                    Time.deltaTime);
            }
        }

        private void UpdateEquipmentAndDefense()
        {
            bool twoHanded =
                equipment != null &&
                equipment.IsTwoHanded;

            bool blocking =
                block != null &&
                block.IsBlocking;

            if (HasParameter(
                TwoHandedHash,
                AnimatorControllerParameterType.Bool))
            {
                animator.SetBool(
                    TwoHandedHash,
                    twoHanded);
            }

            if (HasParameter(
                BlockingHash,
                AnimatorControllerParameterType.Bool))
            {
                animator.SetBool(
                    BlockingHash,
                    blocking);
            }
        }

        private void UpdateLifeState()
        {
            bool dead =
                creature != null &&
                !creature.IsAlive;

            if (HasParameter(
                DeadHash,
                AnimatorControllerParameterType.Bool))
            {
                animator.SetBool(
                    DeadHash,
                    dead);
            }

            if (dead)
                ResetAttackTriggers();
        }

        // CombatComponent normal attack event.
        private void OnLightAttack(Creature target)
        {
            PlayLightAttack();
        }

        // CombatComponent heavy attack event.
        private void OnHeavyAttack(Creature target)
        {
            PlayHeavyAttack();
        }

        public void PlayLightAttack()
        {
            if (!CanPlayCombatAnimation())
                return;

            if (!HasParameter(
                LightAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                Debug.LogWarning(
                    "Animator is missing LightAttack trigger.",
                    this);
                return;
            }

            if (HasParameter(
                HeavyAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                animator.ResetTrigger(HeavyAttackHash);
            }

            animator.SetTrigger(LightAttackHash);

            if (logAttackAnimations)
            {
                Debug.Log(
                    "CharacterAnimationController: LightAttack",
                    this);
            }
        }

        public void PlayHeavyAttack()
        {
            if (!CanPlayCombatAnimation())
                return;

            if (!HasParameter(
                HeavyAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                Debug.LogWarning(
                    "Animator is missing HeavyAttack trigger.",
                    this);
                return;
            }

            if (HasParameter(
                LightAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                animator.ResetTrigger(LightAttackHash);
            }

            animator.SetTrigger(HeavyAttackHash);

            if (logAttackAnimations)
            {
                Debug.Log(
                    "CharacterAnimationController: HeavyAttack",
                    this);
            }
        }

        // For future HealthComponent damage events.
        public void PlayHitReaction()
        {
            if (!CanPlayCombatAnimation())
                return;

            if (HasParameter(
                HitHash,
                AnimatorControllerParameterType.Trigger))
            {
                animator.SetTrigger(HitHash);
            }
        }

        private bool CanPlayCombatAnimation()
        {
            return animator != null &&
                   animator.isActiveAndEnabled &&
                   animator.runtimeAnimatorController != null &&
                   (creature == null || creature.IsAlive) &&
                   Time.timeScale > 0f;
        }

        private void ResetAttackTriggers()
        {
            if (animator == null)
                return;

            if (HasParameter(
                LightAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                animator.ResetTrigger(LightAttackHash);
            }

            if (HasParameter(
                HeavyAttackHash,
                AnimatorControllerParameterType.Trigger))
            {
                animator.ResetTrigger(HeavyAttackHash);
            }
        }

        private bool HasParameter(
            int hash,
            AnimatorControllerParameterType type)
        {
            if (animator == null ||
                animator.runtimeAnimatorController == null)
            {
                return false;
            }

            foreach (
                AnimatorControllerParameter parameter
                in animator.parameters)
            {
                if (parameter.nameHash == hash &&
                    parameter.type == type)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
