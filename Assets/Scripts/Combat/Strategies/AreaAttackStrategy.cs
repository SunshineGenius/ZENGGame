using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Combat;

namespace ZENGGame.Combat.Strategies
{
    public sealed class AreaAttackStrategy : IAttackStrategy
    {
        private readonly float radius;

        public AreaAttackStrategy(float radius)
        {
            this.radius = Mathf.Max(0.1f, radius);
        }

        public void Execute(
            Creature attacker,
            Creature target,
            float attackPower)
        {
            if (attacker == null)
                return;

            Collider[] hits =
                Physics.OverlapSphere(
                    attacker.transform.position,
                    radius
                );

            foreach (Collider hit in hits)
            {
                Creature creature =
                    hit.GetComponent<Creature>();

                if (creature == null)
                    continue;

                if (creature == attacker)
                    continue;

                if (!creature.IsAlive)
                    continue;

                if (creature.Health == null)
                    continue;

                creature.Health.TakeDamage(
                    attackPower
                );
            }

            Debug.Log(
                attacker.name +
                " performed AREA attack with radius " +
                radius +
                " and damage " +
                attackPower
            );
        }
    }
}