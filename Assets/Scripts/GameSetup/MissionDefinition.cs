using UnityEngine;
namespace ZENGGame.GameSetup
{
    public enum MissionMode { CrystalCollection, EnemyElimination, DungeonExpedition }
    [CreateAssetMenu(menuName="ZENG Game/Game Setup/Mission")]
    public sealed class MissionDefinition : ScriptableObject
    {
        public MissionMode mode = MissionMode.CrystalCollection;
        public string title = "Crystal Collection";
        [TextArea] public string description;
    }
}
