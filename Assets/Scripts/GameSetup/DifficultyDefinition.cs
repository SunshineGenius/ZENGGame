using UnityEngine;
namespace ZENGGame.GameSetup
{
    public enum DifficultyLevel { Easy, Normal, Hard }
    [CreateAssetMenu(menuName="ZENG Game/Game Setup/Difficulty")]
    public sealed class DifficultyDefinition : ScriptableObject
    {
        public DifficultyLevel level = DifficultyLevel.Normal;
        [Min(16)] public int mapWidth = 72;
        [Min(16)] public int mapHeight = 72;
        [Range(0,8)] public int bspSplitDepth = 4;
        [Min(1)] public int enemyCount = 9;
        [Min(0.1f)] public float enemyHealthMultiplier = 1f;
        [Min(0.1f)] public float enemyDamageMultiplier = 1f;
        [Min(1)] public int crystalGoal = 4;
        [Min(1)] public int eliminationGoal = 5;
        [Min(1)] public int expeditionCrystalGoal = 3;
        [Min(1)] public int expeditionEliminationGoal = 4;
        public bool expeditionRequiresAltar = false;
    }
}
