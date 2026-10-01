using ZENGGame.Character;

namespace ZENGGame.Combat
{
    public class DamageInfo
    {
        public float Amount { get; private set; }

        public DamageType DamageType { get; private set; }

        public Creature Source { get; private set; }

        public DamageInfo(
            float amount,
            DamageType damageType,
            Creature source)
        {
            Amount = amount;
            DamageType = damageType;
            Source = source;
        }
    }
}