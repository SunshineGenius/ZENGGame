using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat.Strategies
{
    public sealed class MeleeAttackStrategy :
        IAttackStrategy
    {
        public void Execute(
            Creature attacker,
            Creature target,
            float attackPower)
        {
            if (attacker == null ||
                target == null)
            {
                return;
            }

            if (!target.IsAlive)
                return;

            if (target.Health == null)
                return;

            target.Health.TakeDamage(
                attackPower
            );

            Debug.Log(
                attacker.name +
                " performed melee attack on " +
                target.name +
                " for " +
                attackPower +
                " damage."
            );
        }
    }
}