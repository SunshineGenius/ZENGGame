
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.Inventory
{
    public sealed class InventoryComponent : MonoBehaviour
    {
        [Header("Inventory Settings")]
        [SerializeField, Min(1)]
        private int capacity = 20;

        [SerializeField]
        private List<InventorySlot> slots =
            new List<InventorySlot>();

        public IReadOnlyList<InventorySlot> Slots => slots;

        public int Capacity => capacity;

        public event Action InventoryChanged;

        public bool Add(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0)
                return false;

            // Step 1: Calculate available storage.
            int availableSpace = GetAvailableSpace(item);

            // Atomic add: never partially add an item batch.
            if (availableSpace < quantity)
            {
                Debug.LogWarning(
                    $"Inventory is full. Cannot add " +
                    $"{quantity} x {item.displayName}.",
                    this);

                return false;
            }

            int remaining = quantity;
            int maxStack = Mathf.Max(1, item.maxStack);

            // Step 2: Fill existing stacks.
            foreach (InventorySlot slot in slots)
            {
                if (slot.item != item ||
                    slot.quantity >= maxStack)
                    continue;

                int accepted = Mathf.Min(
                    remaining,
                    maxStack - slot.quantity);

                slot.quantity += accepted;
                remaining -= accepted;

                if (remaining == 0)
                    break;
            }

            // Step 3: Create new stacks.
            while (remaining > 0 && slots.Count < capacity)
            {
                int accepted = Mathf.Min(
                    remaining,
                    maxStack);

                slots.Add(
                    new InventorySlot(item, accepted));

                remaining -= accepted;
            }

            InventoryChanged?.Invoke();

            return true;
        }

        public bool Remove(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0)
                return false;

            if (GetItemCount(item) < quantity)
                return false;

            int remaining = quantity;

            for (int i = slots.Count - 1;
                 i >= 0 && remaining > 0;
                 i--)
            {
                InventorySlot slot = slots[i];

                if (slot.item != item)
                    continue;

                int removed = Mathf.Min(
                    remaining,
                    slot.quantity);

                slot.quantity -= removed;
                remaining -= removed;

                if (slot.quantity == 0)
                    slots.RemoveAt(i);
            }

            InventoryChanged?.Invoke();

            return true;
        }

        public int GetItemCount(ItemDefinition item)
        {
            if (item == null)
                return 0;

            int total = 0;

            foreach (InventorySlot slot in slots)
            {
                if (slot.item == item)
                    total += slot.quantity;
            }

            return total;
        }

        public bool HasItem(ItemDefinition item, int quantity = 1)
        {
            return item != null &&
                   quantity > 0 &&
                   GetItemCount(item) >= quantity;
        }

        private int GetAvailableSpace(ItemDefinition item)
        {
            int maxStack = Mathf.Max(1, item.maxStack);
            int available = 0;

            foreach (InventorySlot slot in slots)
            {
                if (slot.item == item)
                {
                    available += Mathf.Max(
                        0,
                        maxStack - slot.quantity);
                }
            }

            int emptySlots = Mathf.Max(
                0,
                capacity - slots.Count);

            long totalAvailable =
                (long)available +
                (long)emptySlots * maxStack;

            return (int)Mathf.Min(
                totalAvailable,
                int.MaxValue);
        }
    }
}
