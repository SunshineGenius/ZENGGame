
using UnityEngine;
using ZENGGame.Inventory;
using ZENGGame.Tasks;

namespace ZENGGame.Interaction
{
    public sealed class PickupItem : MonoBehaviour, IInteractable
    {
        [Header("Item")]
        [SerializeField]
        private ItemDefinition item;

        [SerializeField, Min(1)]
        private int quantity = 1;

        [Header("Task Integration")]
        [SerializeField]
        private string relatedTaskId = "";

        public string Prompt
        {
            get
            {
                return item == null
                    ? "Pick up"
                    : "Pick up " + item.displayName;
            }
        }

        public void Interact(InteractionController interactor)
        {
            if (interactor == null || item == null)
                return;

            InventoryComponent inventory =
                interactor.GetComponentInParent<InventoryComponent>();

            if (inventory == null)
            {
                Debug.LogWarning(
                    "PickupItem: No InventoryComponent on player.",
                    this);
                return;
            }

            // Only continue if inventory accepts the item.
            if (!inventory.Add(item, quantity))
                return;

            TaskManager taskManager =
                FindFirstObjectByType<TaskManager>();

            if (taskManager != null &&
                !string.IsNullOrEmpty(relatedTaskId))
            {
                taskManager.AddProgress(
                    relatedTaskId, quantity);
            }

            Debug.Log(
                $"Picked up {quantity} x {item.displayName}",
                this);

            Destroy(gameObject);
        }
    }
}
