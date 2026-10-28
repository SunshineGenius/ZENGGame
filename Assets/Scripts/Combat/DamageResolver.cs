using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat
{
    public static class DamageResolver
    {
        public static void DealDamage(Creature attacker, Creature target, float rawDamage)
        {
            if (attacker == null || target == null || !target.IsAlive || target.Health == null) return;
            float actual = Mathf.Max(0f, rawDamage);
            BlockComponent block = target.GetComponent<BlockComponent>();
            if (block != null) actual = block.CalculateIncomingDamage(attacker.transform, actual);
            target.Health.TakeDamage(actual);
        }
    }
}
