using System;

namespace ZENGGame.Inventory
{
    [Serializable]
    public sealed class InventorySlot
    {
        public ItemDefinition item;
        public int quantity;

        public InventorySlot(ItemDefinition item, int quantity)
        {
            this.item = item;
            this.quantity = quantity;
        }
    }
}
