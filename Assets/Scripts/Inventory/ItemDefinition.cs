using UnityEngine;

namespace ZENGGame.Inventory
{
    [CreateAssetMenu(fileName = "Item", menuName = "ZENG Game/Inventory/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        public string itemId = "item.id";
        public string displayName = "New Item";
        [TextArea] public string description;
        public Sprite icon;
        [Min(1)] public int maxStack = 99;
    }
}
