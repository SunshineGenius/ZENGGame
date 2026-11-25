
using UnityEngine;
using UnityEngine.EventSystems;
using ZENGGame.Character;

namespace ZENGGame.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private HumanoidCreature controlledCharacter;

        [SerializeField]
        private Transform cameraTransform;

        [Header("Melee Targeting")]
        [SerializeField, Min(0.5f)]
        private float searchRadius = 2.5f;

        [SerializeField, Range(1f, 180f)]
        private float attackArc = 120f;

        [SerializeField]
        private LayerMask targetLayers = ~0;

        [Header("UI Input Blocking")]
        [SerializeField]
        private GameObject inventoryPanel;

        [Header("Debug")]
        [SerializeField]
        private bool logAttacks = false;

        private readonly Collider[] hits = new Collider[64];

        private void Awake()
        {
            if (controlledCharacter == null)
                controlledCharacter =
                    GetComponent<HumanoidCreature>();

            if (cameraTransform == null &&
                Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (controlledCharacter == null ||
                !controlledCharacter.IsAlive)
                return;

            if (Time.timeScale == 0f)
                return;

            if (inventoryPanel != null &&
                inventoryPanel.activeInHierarchy)
                return;

            HandleMovement();

            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            if (Input.GetMouseButtonDown(0))
                RequestAttack(false);

            if (Input.GetMouseButtonDown(1))
                RequestAttack(true);
        }

        private void HandleMovement()
        {
            if (controlledCharacter.Movement == null)
                return;

            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(
                    cameraTransform.forward, Vector3.up).normalized
                : Vector3.forward;

            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(
                    cameraTransform.right, Vector3.up).normalized
                : Vector3.right;

            Vector3 direction =
                forward * vertical + right * horizontal;

            direction = Vector3.ClampMagnitude(direction, 1f);

            controlledCharacter.Movement.Move(direction);
        }

        private void RequestAttack(bool heavy)
        {
            if (controlledCharacter.Combat == null)
                return;

            // Start animation regardless of whether
            // an enemy is currently in range.
            bool started =
                controlledCharacter.Combat
                    .TryBeginAnimatedAttack(heavy);

            if (logAttacks)
            {
                Debug.Log(
                    $"Player attack requested: " +
                    $"heavy={heavy}, started={started}",
                    this);
            }
        }

        // Called by AttackAnimationEventRelay
        // at the actual impact frame.
        public void AnimationAttackHit()
        {
            if (controlledCharacter == null ||
                controlledCharacter.Combat == null)
                return;

            if (!controlledCharacter.Combat.HasPendingAttack)
                return;

            Creature target = FindTarget();

            bool hit = controlledCharacter.Combat
                .ResolveAnimatedHit(target);

            if (logAttacks)
            {
                Debug.Log(
                    $"Animation hit frame: " +
                    $"target={(target != null ? target.name : "None")}, " +
                    $"hit={hit}",
                    this);
            }
        }

        private Creature FindTarget()
        {
            if (controlledCharacter.Combat == null)
                return null;

            float effectiveRange = Mathf.Max(
                searchRadius,
                controlledCharacter.Combat.AttackRange);

            Vector3 origin =
                transform.position + Vector3.up;

            Vector3 facing = cameraTransform != null
                ? Vector3.ProjectOnPlane(
                    cameraTransform.forward, Vector3.up).normalized
                : Vector3.ProjectOnPlane(
                    transform.forward, Vector3.up).normalized;

            if (facing.sqrMagnitude < 0.001f)
                facing = transform.forward;

            int count = Physics.OverlapSphereNonAlloc(
                origin,
                effectiveRange + 0.5f,
                hits,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            Creature best = null;
            float closest = float.PositiveInfinity;

            for (int i = 0; i < count; i++)
            {
                Collider collider = hits[i];

                if (collider == null)
                    continue;

                Creature candidate =
                    collider.GetComponentInParent<Creature>();

                if (candidate == null ||
                    candidate == controlledCharacter ||
                    !candidate.IsAlive)
                    continue;

                if (!controlledCharacter.Combat
                    .IsTargetInRange(candidate))
                    continue;

                Vector3 direction =
                    candidate.transform.position -
                    transform.position;

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.001f)
                    continue;

                if (Vector3.Angle(facing, direction) >
                    attackArc * 0.5f)
                    continue;

                float sqrDistance = direction.sqrMagnitude;

                if (sqrDistance < closest)
                {
                    closest = sqrDistance;
                    best = candidate;
                }
            }

            return best;
        }
    }
}
