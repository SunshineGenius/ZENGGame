using ZENGGame.Character;

namespace ZENGGame.Combat
{
    public interface IAttackStrategy
    {
        void Execute(
            Creature attacker,
            Creature target,
            float attackPower
        );
    }
}