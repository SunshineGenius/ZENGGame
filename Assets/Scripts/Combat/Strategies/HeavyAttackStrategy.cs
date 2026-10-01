using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat.Strategies
{
    public sealed class HeavyAttackStrategy :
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
                " performed HEAVY attack on " +
                target.name +
                " for " +
                attackPower +
                " damage."
            );
        }
    }
}