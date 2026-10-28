using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZENGGame.Equipment;
using ZENGGame.Inventory;

namespace ZENGGame.UI
{
    public sealed class InventoryEquipmentUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InventoryComponent inventory;
        [SerializeField] private EquipmentComponent equipment;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform itemListContent;
        [SerializeField] private Button itemButtonPrefab;
        [SerializeField] private TMP_Text rightHandText;
        [SerializeField] private TMP_Text leftHandText;
        [SerializeField] private TMP_Text stanceText;
        [SerializeField] private TMP_Text selectedText;
        [SerializeField] private TMP_Text capacityText;
        [SerializeField] private KeyCode toggleKey = KeyCode.B;
        private readonly List<Button> entries = new List<Button>();
        private ItemDefinition selected;
        public bool IsOpen => inventoryPanel != null && inventoryPanel.activeSelf;

        private void Awake()
        {
            if (inventoryPanel != null) inventoryPanel.SetActive(false);
        }
        private void OnEnable()
        {
            if (inventory != null) inventory.InventoryChanged += Refresh;
            if (equipment != null) equipment.EquipmentChanged += Refresh;
        }
        private void OnDisable()
        {
            if (inventory != null) inventory.InventoryChanged -= Refresh;
            if (equipment != null) equipment.EquipmentChanged -= Refresh;
        }
        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (Input.GetKeyDown(toggleKey)) Toggle();
        }
        public void Toggle()
        {
            if (inventoryPanel == null) return;
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            if (IsOpen) Refresh();
        }
        public void Close()
        {
            if (inventoryPanel != null) inventoryPanel.SetActive(false);
        }
        public void EquipSelected()
        {
            if (selected != null && equipment != null) equipment.Equip(selected);
            Refresh();
        }
        public void UnequipRight() { if (equipment != null) equipment.UnequipRight(); }
        public void UnequipLeft() { if (equipment != null) equipment.UnequipLeft(); }
        public void ToggleStance() { if (equipment != null) equipment.ToggleTwoHanded(); }
        private void Select(ItemDefinition item)
        {
            selected = item;
            RefreshLabels();
        }
        public void Refresh()
        {
            RefreshLabels();
            if (!IsOpen || itemListContent == null || itemButtonPrefab == null || inventory == null) return;
            foreach (Button button in entries) if (button != null) Destroy(button.gameObject);
            entries.Clear();
            foreach (InventorySlot slot in inventory.Slots)
            {
                if (slot == null || slot.item == null) continue;
                ItemDefinition item = slot.item;
                Button button = Instantiate(itemButtonPrefab, itemListContent);
                button.gameObject.SetActive(true);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = item.displayName + "  x" + slot.quantity;
                button.onClick.AddListener(() => Select(item));
                entries.Add(button);
            }
        }
        private void RefreshLabels()
        {
            if (equipment != null)
            {
                if (rightHandText != null) rightHandText.text = "RIGHT: " +
                    (equipment.RightHand != null ? equipment.RightHand.displayName : "Empty");
                if (leftHandText != null) leftHandText.text = "LEFT: " +
                    (equipment.LeftHand != null ? equipment.LeftHand.displayName : "Empty");
                if (stanceText != null) stanceText.text = equipment.IsTwoHanded ? "Two-handed" :
                    (equipment.HasShield ? "Sword & Shield" : "One-handed");
            }
            if (selectedText != null) selectedText.text = "SELECTED: " +
                (selected != null ? selected.displayName : "None");
            if (capacityText != null && inventory != null)
                capacityText.text = $"SLOTS: {inventory.Slots.Count}/{inventory.Capacity}";
        }
    }
}
