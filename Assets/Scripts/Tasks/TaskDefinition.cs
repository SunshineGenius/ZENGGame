using UnityEngine;

namespace ZENGGame.Tasks
{
    [CreateAssetMenu(fileName = "Task", menuName = "ZENG Game/Tasks/Task")]
    public sealed class TaskDefinition : ScriptableObject
    {
        public string taskId = "task.id";
        public string title = "New Task";
        [TextArea] public string description;
        [Min(1)] public int requiredAmount = 1;
    }
}
