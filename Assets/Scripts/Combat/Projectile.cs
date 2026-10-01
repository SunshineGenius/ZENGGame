using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat
{
    public sealed class Projectile :
        MonoBehaviour
    {
        [Header("Projectile Settings")]

        [SerializeField, Min(0.1f)]
        private float speed = 12f;

        [SerializeField, Min(0.1f)]
        private float lifeTime = 5f;


        private Creature owner;

        private float damage;


        private void Start()
        {
            Destroy(
                gameObject,
                lifeTime
            );
        }


        private void Update()
        {
            transform.position +=
                transform.forward *
                speed *
                Time.deltaTime;
        }


        public void Configure(
            Creature attacker,
            float attackPower)
        {
            owner = attacker;

            damage =
                Mathf.Max(
                    0f,
                    attackPower
                );
        }


        private void OnTriggerEnter(
            Collider other)
        {
            Creature target =
                other.GetComponent<Creature>();

            if (target == null)
                return;

            if (target == owner)
                return;

            if (!target.IsAlive)
                return;

            if (target.Health == null)
                return;

            target.Health.TakeDamage(
                damage
            );

            Destroy(
                gameObject
            );
        }
    }
}