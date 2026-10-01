using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.Tasks
{
    public sealed class TaskManager : MonoBehaviour
    {
        [SerializeField] private List<TaskProgress> activeTasks = new List<TaskProgress>();

        public IReadOnlyList<TaskProgress> ActiveTasks { get { return activeTasks; } }
        public event Action<TaskProgress> TaskChanged;

        public void StartTask(TaskDefinition definition)
        {
            if (definition == null || activeTasks.Exists(task => task.definition == definition)) return;
            TaskProgress progress = new TaskProgress(definition);
            activeTasks.Add(progress);
            TaskChanged?.Invoke(progress);
        }

        public void AddProgress(string taskId, int amount = 1)
        {
            TaskProgress progress = activeTasks.Find(task => task.definition != null && task.definition.taskId == taskId);
            if (progress == null || progress.IsCompleted) return;
            progress.currentAmount = Mathf.Min(progress.currentAmount + Mathf.Max(0, amount), progress.definition.requiredAmount);
            TaskChanged?.Invoke(progress);
        }
    }
}
