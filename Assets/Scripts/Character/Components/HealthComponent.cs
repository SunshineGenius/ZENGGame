using System;
using UnityEngine;

namespace ZENGGame.Character.Components
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath;

        public float CurrentHealth { get; private set; }
        public float MaxHealth { get { return maxHealth; } }
        public bool IsDead { get { return CurrentHealth <= 0f; } }

        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void Configure(float newMaxHealth)
        {
            maxHealth = Mathf.Max(1f, newMaxHealth);
            CurrentHealth = maxHealth;
            RaiseHealthChanged();
        }

        public void TakeDamage(float rawDamage, float defense = 0f)
        {
            if (IsDead) return;

            float finalDamage = Mathf.Max(1f, rawDamage - Mathf.Max(0f, defense));
            CurrentHealth = Mathf.Clamp(CurrentHealth - finalDamage, 0f, maxHealth);
            RaiseHealthChanged();

            if (IsDead)
            {
                Died?.Invoke();
                if (destroyOnDeath) Destroy(gameObject);
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
            RaiseHealthChanged();
        }

        public void Restore(float value)
        {
            CurrentHealth = Mathf.Clamp(value, 0f, maxHealth);
            RaiseHealthChanged();
        }

        private void RaiseHealthChanged()
        {
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}
