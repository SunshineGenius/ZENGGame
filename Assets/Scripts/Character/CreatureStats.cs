using UnityEngine;

namespace ZENGGame.Character
{
    [CreateAssetMenu(fileName = "CreatureStats", menuName = "ZENG Game/Character/Creature Stats")]
    public sealed class CreatureStats : ScriptableObject
    {
        [Min(1f)] public float maxHealth = 100f;
        [Min(0f)] public float attackPower = 10f;
        [Min(0f)] public float defense = 2f;
        [Min(0.1f)] public float moveSpeed = 5f;
        [Min(0.1f)] public float attackRange = 2f;
    }
}
