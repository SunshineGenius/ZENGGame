using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HumanoidCreature controlledCharacter;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator characterAnimator;

        [Header("Melee Targeting")]
        [SerializeField, Min(0.5f)] private float searchRadius = 2.5f;
        [SerializeField, Range(1f, 180f)] private float attackArc = 120f;
        [SerializeField] private LayerMask targetLayers = ~0;

        [Header("Animation (optional)")]
        [SerializeField] private bool useAnimationEvents = false;
        [SerializeField] private string normalTrigger = "Attack";
        [SerializeField] private string heavyTrigger = "HeavyAttack";
        [SerializeField, Min(0.1f)] private float animationHitTimeout = 1f;

        private Creature pendingTarget;
        private bool pendingHeavy;
        private float pendingExpiry;
        private bool attackPending;
        private readonly Collider[] hits = new Collider[48];

        private void Awake()
        {
            if (controlledCharacter == null) controlledCharacter = GetComponent<HumanoidCreature>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            if (characterAnimator == null) characterAnimator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            if (controlledCharacter == null || !controlledCharacter.IsAlive) return;
            HandleMovement();
            if (attackPending && Time.time > pendingExpiry) ClearPendingAttack();
            if (Input.GetMouseButtonDown(0)) RequestAttack(false);
            if (Input.GetMouseButtonDown(1)) RequestAttack(true);
        }

        private void HandleMovement()
        {
            if (controlledCharacter.Movement == null) return;
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 forward = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
            controlledCharacter.Movement.Move(forward * vertical + right * horizontal);
            if (characterAnimator != null) characterAnimator.SetFloat("Speed", Mathf.Clamp01(new Vector2(horizontal, vertical).magnitude));
        }

        private void RequestAttack(bool heavy)
        {
            if (controlledCharacter.Combat == null || !controlledCharacter.Combat.CanAttack || attackPending) return;
            Creature target = FindTarget();
            if (target == null) return;

            if (useAnimationEvents && characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
            {
                pendingTarget = target;
                pendingHeavy = heavy;
                attackPending = true;
                pendingExpiry = Time.time + animationHitTimeout;
                characterAnimator.SetTrigger(heavy ? heavyTrigger : normalTrigger);
            }
            else
            {
                ExecuteAttack(target, heavy);
                if (characterAnimator != null && characterAnimator.runtimeAnimatorController != null)
                    characterAnimator.SetTrigger(heavy ? heavyTrigger : normalTrigger);
            }
        }

        // Attach this method as an Animation Event at the actual hit frame.
        // Enable 'Use Animation Events' only after both clips contain this event.
        public void AnimationAttackHit()
        {
            if (!attackPending) return;
            if (pendingTarget != null) ExecuteAttack(pendingTarget, pendingHeavy);
            ClearPendingAttack();
        }

        private void ExecuteAttack(Creature target, bool heavy)
        {
            if (target == null || !target.IsAlive) return;
            bool successful = heavy
                ? controlledCharacter.Combat.TryHeavyAttack(target)
                : controlledCharacter.Combat.TryAttack(target);
            if (!successful) Debug.Log("Attack rejected (range, cooldown, stamina, or target).", this);
        }

        private void ClearPendingAttack()
        {
            attackPending = false;
            pendingTarget = null;
        }

        private Creature FindTarget()
        {
            Vector3 origin = transform.position + Vector3.up;
            Vector3 facing = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (facing.sqrMagnitude < 0.001f) facing = transform.forward;
            int count = Physics.OverlapSphereNonAlloc(origin, searchRadius, hits, targetLayers, QueryTriggerInteraction.Ignore);
            Creature best = null;
            float bestDistance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                Creature candidate = hits[i].GetComponentInParent<Creature>();
                if (candidate == null || candidate == controlledCharacter || !candidate.IsAlive) continue;
                Vector3 direction = candidate.transform.position - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.001f) continue;
                if (Vector3.Angle(facing, direction) > attackArc * 0.5f) continue;
                float distance = direction.sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = candidate; }
            }
            return best;
        }
    }
}
