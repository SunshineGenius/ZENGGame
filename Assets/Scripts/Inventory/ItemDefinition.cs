using UnityEngine;

namespace ZENGGame.Inventory
{
    public enum EquipmentKind { None, Longsword, Shield }

    [CreateAssetMenu(fileName = "Item", menuName = "ZENG Game/Inventory/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        public string itemId = "item.id";
        public string displayName = "New Item";
        [TextArea] public string description;
        public Sprite icon;
        [Min(1)] public int maxStack = 99;
        [Header("Equipment (None for quest items)")]
        public EquipmentKind equipmentKind = EquipmentKind.None;
        [Min(0f)] public float damageBonus;
        [Min(0f)] public float rangeBonus;
    }
}
