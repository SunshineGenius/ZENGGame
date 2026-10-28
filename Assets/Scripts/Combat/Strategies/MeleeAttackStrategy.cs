
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Combat;

namespace ZENGGame.Combat.Strategies
{
    public sealed class MeleeAttackStrategy : IAttackStrategy
    {
        public void Execute(
            Creature attacker,
            Creature target,
            float attackPower)
        {
            if (attacker == null || target == null)
                return;

            if (!attacker.IsAlive || !target.IsAlive)
                return;

            if (target.Health == null)
                return;

            // Route damage through the centralized
            // damage system to support shield blocking.
            DamageResolver.DealDamage(
                attacker,
                target,
                attackPower
            );

            Debug.Log(
                attacker.name +
                " performed melee attack on " +
                target.name +
                " with " +
                attackPower +
                " raw damage."
            );
        }
    }
}
