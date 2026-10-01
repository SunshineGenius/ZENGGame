using System;
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Combat.Strategies;

namespace ZENGGame.Combat
{
    public sealed class CombatComponent : MonoBehaviour
    {
        [Header("Attack Settings")]

        [SerializeField, Min(0.05f)]
        private float attackCooldown = 0.8f;

        [SerializeField, Min(0f)]
        private float attackPower = 10f;

        [SerializeField, Min(0.1f)]
        private float attackRange = 2f;


        [Header("Stamina Settings")]

        [SerializeField, Min(0f)]
        private float normalAttackStaminaCost = 10f;

        [SerializeField, Min(0f)]
        private float heavyAttackStaminaCost = 25f;


        [Header("Heavy Attack Settings")]

        [SerializeField, Min(1f)]
        private float heavyAttackMultiplier = 2f;

        [SerializeField, Min(1f)]
        private float heavyAttackCooldownMultiplier = 1.5f;


        [Header("Ranged Attack Settings")]

        [SerializeField]
        private GameObject projectilePrefab;


        private IAttackStrategy attackStrategy;

        private Creature owner;

        private StaminaComponent stamina;

        private float nextAttackTime;


        public float AttackRange
        {
            get { return attackRange; }
        }

        public float AttackPower
        {
            get { return attackPower; }
        }

        public float AttackCooldown
        {
            get { return attackCooldown; }
        }

        public bool CanAttack
        {
            get
            {
                return Time.time >= nextAttackTime;
            }
        }

        public IAttackStrategy CurrentStrategy
        {
            get { return attackStrategy; }
        }


        public event Action<Creature> AttackPerformed;

        public event Action<Creature> HeavyAttackPerformed;


        private void Awake()
        {
            owner = GetComponent<Creature>();

            stamina = GetComponent<StaminaComponent>();

            attackStrategy =
                new MeleeAttackStrategy();
        }


        public void Configure(
            float power,
            float range)
        {
            attackPower =
                Mathf.Max(
                    0f,
                    power
                );

            attackRange =
                Mathf.Max(
                    0.1f,
                    range
                );
        }


        public void Configure(
            float power,
            float range,
            float cooldown)
        {
            Configure(
                power,
                range
            );

            attackCooldown =
                Mathf.Max(
                    0.05f,
                    cooldown
                );
        }


        public void SetStrategy(
            IAttackStrategy strategy)
        {
            if (strategy == null)
                return;

            attackStrategy =
                strategy;
        }


        public void UseMeleeStrategy()
        {
            attackStrategy =
                new MeleeAttackStrategy();
        }


        public void UseRangedStrategy()
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning(
                    "Projectile prefab is not assigned."
                );

                return;
            }

            attackStrategy =
                new RangedAttackStrategy(
                    projectilePrefab
                );
        }


        public bool TryAttack(
            Creature target)
        {
            if (!CanPerformAttack(target))
                return false;

            if (!ConsumeStamina(
                    normalAttackStaminaCost))
            {
                return false;
            }

            nextAttackTime =
                Time.time +
                attackCooldown;

            attackStrategy.Execute(
                owner,
                target,
                attackPower
            );

            AttackPerformed?.Invoke(
                target
            );

            return true;
        }


        public bool TryHeavyAttack(
            Creature target)
        {
            if (!CanPerformAttack(target))
                return false;

            if (!ConsumeStamina(
                    heavyAttackStaminaCost))
            {
                return false;
            }

            float heavyDamage =
                attackPower *
                heavyAttackMultiplier;

            nextAttackTime =
                Time.time +
                attackCooldown *
                heavyAttackCooldownMultiplier;

            IAttackStrategy heavyStrategy =
                new HeavyAttackStrategy();

            heavyStrategy.Execute(
                owner,
                target,
                heavyDamage
            );

            HeavyAttackPerformed?.Invoke(
                target
            );

            return true;
        }


        public bool IsTargetInRange(
            Creature target)
        {
            if (target == null)
                return false;

            float distance =
                Vector3.Distance(
                    transform.position,
                    target.transform.position
                );

            return distance <=
                   attackRange;
        }


        public float GetDistanceToTarget(
            Creature target)
        {
            if (target == null)
            {
                return float.MaxValue;
            }

            return Vector3.Distance(
                transform.position,
                target.transform.position
            );
        }


        public void ResetCooldown()
        {
            nextAttackTime = 0f;
        }


        private bool CanPerformAttack(
            Creature target)
        {
            if (owner == null)
                return false;

            if (!owner.IsAlive)
                return false;

            if (target == null)
                return false;

            if (!target.IsAlive)
                return false;

            if (!CanAttack)
                return false;

            if (!IsTargetInRange(target))
                return false;

            if (attackStrategy == null)
                return false;

            return true;
        }


        private bool ConsumeStamina(
            float amount)
        {
            if (stamina == null)
            {
                return true;
            }

            return stamina.Consume(
                amount
            );
        }
    }
}