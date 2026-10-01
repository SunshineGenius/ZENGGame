using UnityEngine;

namespace ZENGGame.Character.Components
{
    public sealed class StaminaComponent :
        MonoBehaviour
    {
        [Header("Stamina Settings")]

        [SerializeField, Min(1f)]
        private float maxStamina = 100f;

        [SerializeField, Min(0f)]
        private float regenerationRate = 15f;

        [SerializeField, Min(0f)]
        private float regenerationDelay = 1f;


        private float lastConsumeTime;


        public float CurrentStamina
        {
            get;
            private set;
        }


        public float MaxStamina
        {
            get { return maxStamina; }
        }


        private void Awake()
        {
            CurrentStamina =
                maxStamina;
        }


        private void Update()
        {
            if (Time.time <
                lastConsumeTime +
                regenerationDelay)
            {
                return;
            }

            Restore(
                regenerationRate *
                Time.deltaTime
            );
        }


        public bool HasEnough(
            float amount)
        {
            return CurrentStamina >=
                   amount;
        }


        public bool Consume(
            float amount)
        {
            amount =
                Mathf.Max(
                    0f,
                    amount
                );

            if (!HasEnough(amount))
                return false;

            CurrentStamina -=
                amount;

            lastConsumeTime =
                Time.time;

            return true;
        }


        public void Restore(
            float amount)
        {
            CurrentStamina +=
                Mathf.Max(
                    0f,
                    amount
                );

            CurrentStamina =
                Mathf.Clamp(
                    CurrentStamina,
                    0f,
                    maxStamina
                );
        }


        public void RestoreFull()
        {
            CurrentStamina =
                maxStamina;
        }
    }
}