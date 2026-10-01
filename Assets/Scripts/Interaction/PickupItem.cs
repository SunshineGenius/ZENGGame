using UnityEngine;
using ZENGGame.Inventory;

namespace ZENGGame.Interaction
{
    public sealed class PickupItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemDefinition item;
        [SerializeField, Min(1)] private int quantity = 1;

        public string Prompt { get { return item == null ? "Pick up" : "Pick up " + item.displayName; } }

        public void Interact(InteractionController interactor)
        {
            InventoryComponent inventory = interactor.GetComponentInParent<InventoryComponent>();
            if (inventory != null && inventory.Add(item, quantity)) Destroy(gameObject);
        }
    }
}
