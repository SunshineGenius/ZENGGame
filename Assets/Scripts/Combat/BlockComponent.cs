using UnityEngine;
using ZENGGame.Character.Components;
using ZENGGame.Equipment;

namespace ZENGGame.Combat
{
    public sealed class BlockComponent : MonoBehaviour
    {
        [SerializeField] private EquipmentComponent equipment;
        [SerializeField] private StaminaComponent stamina;
        [SerializeField] private KeyCode blockKey = KeyCode.LeftShift;
        [SerializeField, Range(1f, 180f)] private float frontalAngle = 120f;
        [SerializeField, Range(0f, 1f)] private float damageReduction = 0.7f;
        [SerializeField, Min(0f)] private float staminaCostPerHit = 15f;
        public bool IsBlocking { get; private set; }

        private void Awake()
        {
            if (equipment == null) equipment = GetComponent<EquipmentComponent>();
            if (stamina == null) stamina = GetComponent<StaminaComponent>();
        }
        private void Update()
        {
            IsBlocking = Time.timeScale > 0f && equipment != null && equipment.HasShield && Input.GetKey(blockKey);
        }
        public float CalculateIncomingDamage(Transform attacker, float rawDamage)
        {
            if (rawDamage <= 0f || attacker == null || !IsBlocking) return rawDamage;
            Vector3 direction = attacker.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return rawDamage;
            Vector3 facing = transform.forward;
            facing.y = 0f;
            if (Vector3.Angle(facing, direction) > frontalAngle * 0.5f) return rawDamage;
            if (stamina != null && !stamina.Consume(staminaCostPerHit)) return rawDamage;
            return rawDamage * (1f - damageReduction);
        }
    }
}
