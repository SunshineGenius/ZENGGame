using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat.Strategies
{
    public sealed class RangedAttackStrategy :
        IAttackStrategy
    {
        private readonly GameObject projectilePrefab;


        public RangedAttackStrategy(
            GameObject projectilePrefab)
        {
            this.projectilePrefab =
                projectilePrefab;
        }


        public void Execute(
            Creature attacker,
            Creature target,
            float attackPower)
        {
            if (attacker == null ||
                target == null ||
                projectilePrefab == null)
            {
                return;
            }

            Vector3 spawnPosition =
                attacker.transform.position +
                Vector3.up;

            Vector3 direction =
                (
                    target.transform.position -
                    spawnPosition
                ).normalized;

            GameObject projectileObject =
                Object.Instantiate(
                    projectilePrefab,
                    spawnPosition,
                    Quaternion.LookRotation(
                        direction
                    )
                );

            Projectile projectile =
                projectileObject
                    .GetComponent<Projectile>();

            if (projectile == null)
            {
                Debug.LogWarning(
                    "Projectile prefab does not contain Projectile component."
                );

                Object.Destroy(
                    projectileObject
                );

                return;
            }

            projectile.Configure(
                attacker,
                attackPower
            );

            Debug.Log(
                attacker.name +
                " performed ranged attack on " +
                target.name
            );
        }
    }
}