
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

        [Header("Animation Combat")]
        [SerializeField, Min(0.1f)]
        private float animationHitTimeout = 2f;

        [SerializeField]
        private bool logAnimatedCombat = false;

        [Header("Ranged Attack Settings")]
        [SerializeField]
        private GameObject projectilePrefab;

        private IAttackStrategy attackStrategy;
        private Creature owner;
        private StaminaComponent stamina;
        private EquipmentComponent equipment;
        private float nextAttackTime;

        private bool attackPending;
        private bool pendingHeavy;
        private float pendingExpiry;
        private float pendingDamage;

        public float AttackRange =>
            attackRange +
            (equipment != null ? equipment.RangeBonus : 0f);

        public float AttackPower =>
            (attackPower +
             (equipment != null ? equipment.DamageBonus : 0f)) *
            (equipment != null ? equipment.StanceMultiplier : 1f);

        public float AttackCooldown => attackCooldown;

        public bool CanAttack =>
            Time.timeScale > 0f &&
            Time.time >= nextAttackTime &&
            !attackPending &&
            owner != null &&
            owner.IsAlive;

        public bool HasPendingAttack => attackPending;

        public IAttackStrategy CurrentStrategy => attackStrategy;

        // These notify the animation system that an attack started.
        public event Action<Creature> AttackPerformed;
        public event Action<Creature> HeavyAttackPerformed;

        private void Awake()
        {
            owner = GetComponent<Creature>();
            stamina = GetComponent<StaminaComponent>();
            equipment = GetComponent<EquipmentComponent>();

            attackStrategy = new MeleeAttackStrategy();
        }

        private void Update()
        {
            if (!attackPending)
                return;

            if (owner == null || !owner.IsAlive)
            {
                CancelPendingAttack();
                return;
            }

            if (Time.time > pendingExpiry)
            {
                if (logAnimatedCombat)
                    Debug.LogWarning(
                        "Combat: Animation hit event timed out.",
                        this);

                CancelPendingAttack();
            }
        }

        public void Configure(float power, float range)
        {
            attackPower = Mathf.Max(0f, power);
            attackRange = Mathf.Max(0.1f, range);
        }

        public void Configure(
            float power, float range, float cooldown)
        {
            Configure(power, range);
            attackCooldown = Mathf.Max(0.05f, cooldown);
        }

        public void SetStrategy(IAttackStrategy strategy)
        {
            if (strategy != null)
                attackStrategy = strategy;
        }

        public void UseMeleeStrategy()
        {
            attackStrategy = new MeleeAttackStrategy();
        }

        public void UseRangedStrategy()
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning(
                    "Projectile prefab is not assigned.",
                    this);
                return;
            }

            attackStrategy =
                new RangedAttackStrategy(projectilePrefab);
        }

        // =================================================
        // Existing immediate attacks: keep for Enemy AI.
        // =================================================

        public bool TryAttack(Creature target)
        {
            if (!CanPerformAttack(target) ||
                !ConsumeStamina(normalAttackStaminaCost))
                return false;

            nextAttackTime = Time.time + attackCooldown;

            attackStrategy.Execute(owner, target, AttackPower);
            AttackPerformed?.Invoke(target);

            return true;
        }

        public bool TryHeavyAttack(Creature target)
        {
            if (!CanPerformAttack(target) ||
                !ConsumeStamina(heavyAttackStaminaCost))
                return false;

            nextAttackTime = Time.time +
                attackCooldown * heavyAttackCooldownMultiplier;

            new HeavyAttackStrategy().Execute(
                owner,
                target,
                AttackPower * heavyAttackMultiplier);

            HeavyAttackPerformed?.Invoke(target);
            return true;
        }

        // =================================================
        // New animated attack: called on mouse click.
        // No target is required at this stage.
        // =================================================

        public bool TryBeginAnimatedAttack(bool heavy)
        {
            if (!CanAttack || attackStrategy == null)
                return false;

            float staminaCost = heavy
                ? heavyAttackStaminaCost
                : normalAttackStaminaCost;

            if (!ConsumeStamina(staminaCost))
                return false;

            float cooldown = heavy
                ? attackCooldown * heavyAttackCooldownMultiplier
                : attackCooldown;

            nextAttackTime = Time.time + cooldown;

            attackPending = true;
            pendingHeavy = heavy;
            pendingDamage = AttackPower *
                (heavy ? heavyAttackMultiplier : 1f);
            pendingExpiry = Time.time + animationHitTimeout;

            // The animation begins now.
            // Creature target is intentionally null:
            // hit detection happens at the impact frame.
            if (heavy)
                HeavyAttackPerformed?.Invoke(null);
            else
                AttackPerformed?.Invoke(null);

            if (logAnimatedCombat)
                Debug.Log(
                    $"Combat: Started {(heavy ? "Heavy" : "Light")} " +
                    "attack animation.",
                    this);

            return true;
        }

        // =================================================
        // New hit-frame damage resolution.
        // Called once by an Animation Event relay.
        // =================================================

        public bool ResolveAnimatedHit(Creature target)
        {
            if (!attackPending)
                return false;

            if (Time.time > pendingExpiry ||
                owner == null || !owner.IsAlive)
            {
                CancelPendingAttack();
                return false;
            }

            bool heavy = pendingHeavy;
            float damage = pendingDamage;

            // Consume the pending attack BEFORE dealing damage.
            // Duplicate animation events cannot damage twice.
            CancelPendingAttack();

            if (target == null ||
                !target.IsAlive ||
                !IsTargetInRange(target))
            {
                if (logAnimatedCombat)
                    Debug.Log(
                        "Combat: Attack missed.", this);

                return false;
            }

            if (heavy)
            {
                new HeavyAttackStrategy().Execute(
                    owner, target, damage);
            }
            else
            {
                attackStrategy.Execute(
                    owner, target, damage);
            }

            if (logAnimatedCombat)
            {
                Debug.Log(
                    $"Combat: Hit {target.name}, " +
                    $"raw damage={damage:F1}.",
                    this);
            }

            return true;
        }

        public void CancelPendingAttack()
        {
            attackPending = false;
            pendingHeavy = false;
            pendingDamage = 0f;
            pendingExpiry = 0f;
        }

        public bool IsTargetInRange(Creature target)
        {
            return target != null &&
                Vector3.Distance(
                    transform.position,
                    target.transform.position) <= AttackRange;
        }

        public float GetDistanceToTarget(Creature target)
        {
            return target == null
                ? float.MaxValue
                : Vector3.Distance(
                    transform.position,
                    target.transform.position);
        }

        public void ResetCooldown()
        {
            nextAttackTime = 0f;
        }

        private bool CanPerformAttack(Creature target)
        {
            return CanAttack &&
                target != null &&
                target.IsAlive &&
                IsTargetInRange(target) &&
                attackStrategy != null;
        }

        private bool ConsumeStamina(float amount)
        {
            return stamina == null || stamina.Consume(amount);
        }

        private void OnDisable()
        {
            CancelPendingAttack();
        }
    }
}
