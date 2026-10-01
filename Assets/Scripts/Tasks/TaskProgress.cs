using System;

namespace ZENGGame.Tasks
{
    [Serializable]
    public sealed class TaskProgress
    {
        public TaskDefinition definition;
        public int currentAmount;
        public bool IsCompleted { get { return definition != null && currentAmount >= definition.requiredAmount; } }

        public TaskProgress(TaskDefinition definition)
        {
            this.definition = definition;
        }
    }
}
