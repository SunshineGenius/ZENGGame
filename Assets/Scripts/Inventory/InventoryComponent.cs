using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.Inventory
{
    public sealed class InventoryComponent : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 20;
        [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

        public IReadOnlyList<InventorySlot> Slots { get { return slots; } }
        public event Action InventoryChanged;

        public bool Add(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0) return false;

            InventorySlot existing = slots.Find(slot => slot.item == item && slot.quantity < item.maxStack);
            if (existing != null)
            {
                int accepted = Mathf.Min(quantity, item.maxStack - existing.quantity);
                existing.quantity += accepted;
                quantity -= accepted;
            }

            while (quantity > 0 && slots.Count < capacity)
            {
                int stack = Mathf.Min(quantity, item.maxStack);
                slots.Add(new InventorySlot(item, stack));
                quantity -= stack;
            }

            InventoryChanged?.Invoke();
            return quantity == 0;
        }

        public bool Remove(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0) return false;
            int owned = 0;
            foreach (InventorySlot slot in slots) if (slot.item == item) owned += slot.quantity;
            if (owned < quantity) return false;

            for (int i = slots.Count - 1; i >= 0 && quantity > 0; i--)
            {
                if (slots[i].item != item) continue;
                int removed = Mathf.Min(quantity, slots[i].quantity);
                slots[i].quantity -= removed;
                quantity -= removed;
                if (slots[i].quantity == 0) slots.RemoveAt(i);
            }

            InventoryChanged?.Invoke();
            return true;
        }
    }
}
