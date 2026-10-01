using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private HumanoidCreature controlledCharacter;
        [SerializeField] private Transform cameraTransform;
        [SerializeField, Min(1f)] private float targetDistance = 3f;
        [SerializeField] private LayerMask attackMask = ~0;

        private void Awake()
        {
            if (controlledCharacter == null) controlledCharacter = GetComponent<HumanoidCreature>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (controlledCharacter == null || !controlledCharacter.IsAlive) return;
            HandleMovement();
            HandleAttack();
        }

        private void HandleMovement()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 forward = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
            controlledCharacter.Movement.Move(forward * vertical + right * horizontal);
        }

        private void HandleAttack()
        {
            if (!Input.GetMouseButtonDown(0) || cameraTransform == null) return;

            RaycastHit hit;
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out hit, targetDistance, attackMask, QueryTriggerInteraction.Ignore))
            {
                Creature target = hit.collider.GetComponentInParent<Creature>();
                if (target != null && target != controlledCharacter) controlledCharacter.Combat.TryAttack(target);
            }
        }
    }
}
