using UnityEngine;
using ZENGGame.Character.Components;
using ZENGGame.Combat;

namespace ZENGGame.Character
{
    public abstract class Creature : MonoBehaviour
    {
        public HealthComponent Health
        {
            get;
            private set;
        }

        public MovementComponent Movement
        {
            get;
            private set;
        }

        public StaminaComponent Stamina
        {
            get;
            private set;
        }

        public StatusEffectComponent StatusEffects
        {
            get;
            private set;
        }

        public DetectionComponent Detection
        {
            get;
            private set;
        }

        public CombatComponent Combat
        {
            get;
            private set;
        }

        public bool IsAlive
        {
            get
            {
                return Health != null &&
                       !Health.IsDead;
            }
        }

        protected virtual void Awake()
        {
            Initialize();
        }

        public virtual void Initialize()
        {
            Health =
                GetComponent<HealthComponent>();

            Movement =
                GetComponent<MovementComponent>();

            Stamina =
                GetComponent<StaminaComponent>();

            StatusEffects =
                GetComponent<StatusEffectComponent>();

            Detection =
                GetComponent<DetectionComponent>();

            Combat =
                GetComponent<CombatComponent>();
        }
    }
}