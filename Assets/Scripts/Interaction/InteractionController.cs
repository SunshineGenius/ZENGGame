
using UnityEngine;

namespace ZENGGame.Interaction
{
    public sealed class InteractionController : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [SerializeField, Min(0.1f)]
        private float distance = 2.5f;

        [SerializeField]
        private LayerMask interactableMask = ~0;

        [SerializeField]
        private KeyCode interactionKey = KeyCode.F;

        public IInteractable Current { get; private set; }

        private readonly Collider[] nearbyColliders =
            new Collider[64];

        private void Update()
        {
            if (Time.timeScale == 0f)
            {
                Current = null;
                return;
            }

            Current = FindInteractable();

            if (Current != null &&
                Input.GetKeyDown(interactionKey))
            {
                Current.Interact(this);
            }
        }

        private IInteractable FindInteractable()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position,
                distance,
                nearbyColliders,
                interactableMask,
                QueryTriggerInteraction.Collide);

            IInteractable closest = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider collider = nearbyColliders[i];

                if (collider == null)
                    continue;

                if (collider.transform.IsChildOf(transform))
                    continue;

                MonoBehaviour[] behaviours =
                    collider.GetComponentsInParent<MonoBehaviour>();

                foreach (MonoBehaviour behaviour in behaviours)
                {
                    if (behaviour == null ||
                        !behaviour.isActiveAndEnabled)
                        continue;

                    IInteractable interactable =
                        behaviour as IInteractable;

                    if (interactable == null)
                        continue;

                    float currentDistance =
                        Vector3.Distance(
                            transform.position,
                            collider.ClosestPoint(transform.position));

                    if (currentDistance < closestDistance)
                    {
                        closestDistance = currentDistance;
                        closest = interactable;
                    }
                }
            }

            return closest;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(
                transform.position,
                distance);
        }
    }
}
