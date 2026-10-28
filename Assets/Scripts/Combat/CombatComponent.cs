using System;
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Combat.Strategies;
using ZENGGame.Equipment;

namespace ZENGGame.Combat
{
    public sealed class CombatComponent : MonoBehaviour
    {
        [Header("Base Attack Settings")]
        [SerializeField, Min(0.05f)] private float attackCooldown = 0.8f;
        [SerializeField, Min(0f)] private float attackPower = 10f;
        [SerializeField, Min(0.1f)] private float attackRange = 2f;
        [Header("Stamina Settings")]
        [SerializeField, Min(0f)] private float normalAttackStaminaCost = 10f;
        [SerializeField, Min(0f)] private float heavyAttackStaminaCost = 25f;
        [Header("Heavy Attack Settings")]
        [SerializeField, Min(1f)] private float heavyAttackMultiplier = 2f;
        [SerializeField, Min(1f)] private float heavyAttackCooldownMultiplier = 1.5f;
        [Header("Ranged Attack Settings")]
        [SerializeField] private GameObject projectilePrefab;

        private IAttackStrategy attackStrategy;
        private Creature owner;
        private StaminaComponent stamina;
        private EquipmentComponent equipment;
        private float nextAttackTime;

        public float AttackRange => attackRange + (equipment != null ? equipment.RangeBonus : 0f);
        public float AttackPower => (attackPower + (equipment != null ? equipment.DamageBonus : 0f)) *
                                    (equipment != null ? equipment.StanceMultiplier : 1f);
        public float AttackCooldown => attackCooldown;
        public bool CanAttack => Time.time >= nextAttackTime;
        public IAttackStrategy CurrentStrategy => attackStrategy;
        public event Action<Creature> AttackPerformed;
        public event Action<Creature> HeavyAttackPerformed;

        private void Awake()
        {
            owner = GetComponent<Creature>();
            stamina = GetComponent<StaminaComponent>();
            equipment = GetComponent<EquipmentComponent>();
            attackStrategy = new MeleeAttackStrategy();
        }
        public void Configure(float power, float range)
        {
            attackPower = Mathf.Max(0f, power);
            attackRange = Mathf.Max(0.1f, range);
        }
        public void Configure(float power, float range, float cooldown)
        {
            Configure(power, range);
            attackCooldown = Mathf.Max(0.05f, cooldown);
        }
        public void SetStrategy(IAttackStrategy strategy)
        {
            if (strategy != null) attackStrategy = strategy;
        }
        public void UseMeleeStrategy() => attackStrategy = new MeleeAttackStrategy();
        public void UseRangedStrategy()
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning("Projectile prefab is not assigned.");
                return;
            }
            attackStrategy = new RangedAttackStrategy(projectilePrefab);
        }
        public bool TryAttack(Creature target)
        {
            if (!CanPerformAttack(target) || !ConsumeStamina(normalAttackStaminaCost)) return false;
            nextAttackTime = Time.time + attackCooldown;
            attackStrategy.Execute(owner, target, AttackPower);
            AttackPerformed?.Invoke(target);
            return true;
        }
        public bool TryHeavyAttack(Creature target)
        {
            if (!CanPerformAttack(target) || !ConsumeStamina(heavyAttackStaminaCost)) return false;
            nextAttackTime = Time.time + attackCooldown * heavyAttackCooldownMultiplier;
            IAttackStrategy strategy = new HeavyAttackStrategy();
            strategy.Execute(owner, target, AttackPower * heavyAttackMultiplier);
            HeavyAttackPerformed?.Invoke(target);
            return true;
        }
        public bool IsTargetInRange(Creature target) => target != null &&
            Vector3.Distance(transform.position, target.transform.position) <= AttackRange;
        public float GetDistanceToTarget(Creature target) => target == null ? float.MaxValue :
            Vector3.Distance(transform.position, target.transform.position);
        public void ResetCooldown() => nextAttackTime = 0f;
        private bool CanPerformAttack(Creature target) => owner != null && owner.IsAlive &&
            target != null && target.IsAlive && CanAttack && IsTargetInRange(target) && attackStrategy != null;
        private bool ConsumeStamina(float amount) => stamina == null || stamina.Consume(amount);
    }
}
