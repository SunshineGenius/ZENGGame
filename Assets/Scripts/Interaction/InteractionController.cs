using UnityEngine;

namespace ZENGGame.Interaction
{
    public sealed class InteractionController : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.1f)] private float distance = 3f;
        [SerializeField] private LayerMask interactableMask = ~0;

        public IInteractable Current { get; private set; }

        private void Awake()
        {
            if (viewCamera == null) viewCamera = Camera.main;
        }

        private void Update()
        {
            Current = FindInteractable();
            if (Current != null && Input.GetKeyDown(KeyCode.E)) Current.Interact(this);
        }

        private IInteractable FindInteractable()
        {
            if (viewCamera == null) return null;
            RaycastHit hit;
            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out hit, distance, interactableMask, QueryTriggerInteraction.Collide))
                return null;

            MonoBehaviour[] behaviours = hit.collider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
            {
                IInteractable interactable = behaviour as IInteractable;
                if (interactable != null) return interactable;
            }
            return null;
        }
    }
}
