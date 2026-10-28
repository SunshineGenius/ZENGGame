using UnityEngine;

namespace ZENGGame.Equipment
{
    [RequireComponent(typeof(EquipmentComponent))]
    public sealed class EquipmentInput : MonoBehaviour
    {
        [SerializeField] private EquipmentComponent equipment;
        [SerializeField] private KeyCode stanceKey = KeyCode.T;
        private void Awake()
        {
            if (equipment == null) equipment = GetComponent<EquipmentComponent>();
        }
        private void Update()
        {
            if (Time.timeScale == 0f || equipment == null) return;
            if (Input.GetKeyDown(stanceKey)) equipment.ToggleTwoHanded();
        }
    }
}
