using System;
using UnityEngine;
using ZENGGame.Inventory;

namespace ZENGGame.Equipment
{
    [RequireComponent(typeof(InventoryComponent))]
    public sealed class EquipmentComponent : MonoBehaviour
    {
        [SerializeField] private InventoryComponent inventory;
        [SerializeField] private ItemDefinition rightHand;
        [SerializeField] private ItemDefinition leftHand;
        [SerializeField] private bool twoHanded;
        [SerializeField, Min(1f)] private float twoHandedDamageMultiplier = 1.5f;

        public ItemDefinition RightHand => rightHand;
        public ItemDefinition LeftHand => leftHand;
        public bool IsTwoHanded => twoHanded;
        public bool HasShield => leftHand != null && leftHand.equipmentKind == EquipmentKind.Shield;
        public float DamageBonus => rightHand != null ? rightHand.damageBonus : 0f;
        public float RangeBonus => rightHand != null ? rightHand.rangeBonus : 0f;
        public float StanceMultiplier => twoHanded ? twoHandedDamageMultiplier : 1f;
        public event Action EquipmentChanged;

        private void Awake()
        {
            if (inventory == null) inventory = GetComponent<InventoryComponent>();
        }

        private void OnEnable()
        {
            if (inventory == null) inventory = GetComponent<InventoryComponent>();
            if (inventory != null) inventory.InventoryChanged += ValidateOwnedEquipment;
        }

        private void OnDisable()
        {
            if (inventory != null) inventory.InventoryChanged -= ValidateOwnedEquipment;
        }

        // Equipment remains in inventory. One unique owned copy is required per equipped slot.
        public bool Equip(ItemDefinition item)
        {
            if (item == null || inventory == null || !inventory.HasItem(item)) return false;
            switch (item.equipmentKind)
            {
                case EquipmentKind.Longsword:
                    if (rightHand == item) return true;
                    rightHand = item;
                    break;
                case EquipmentKind.Shield:
                    if (leftHand == item) return true;
                    leftHand = item;
                    twoHanded = false;
                    break;
                default: return false;
            }
            EquipmentChanged?.Invoke();
            return true;
        }

        public void UnequipRight()
        {
            if (rightHand == null) return;
            rightHand = null;
            twoHanded = false;
            EquipmentChanged?.Invoke();
        }

        public void UnequipLeft()
        {
            if (leftHand == null) return;
            leftHand = null;
            EquipmentChanged?.Invoke();
        }

        public bool ToggleTwoHanded()
        {
            if (rightHand == null || rightHand.equipmentKind != EquipmentKind.Longsword || leftHand != null)
                return false;
            twoHanded = !twoHanded;
            EquipmentChanged?.Invoke();
            return true;
        }

        private void ValidateOwnedEquipment()
        {
            bool changed = false;
            if (rightHand != null && !inventory.HasItem(rightHand))
            {
                rightHand = null;
                twoHanded = false;
                changed = true;
            }
            if (leftHand != null && !inventory.HasItem(leftHand))
            {
                leftHand = null;
                changed = true;
            }
            if (leftHand != null && twoHanded)
            {
                twoHanded = false;
                changed = true;
            }
            if (changed) EquipmentChanged?.Invoke();
        }
    }
}
