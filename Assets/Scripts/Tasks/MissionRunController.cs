using System;
using System.Collections.Generic;
using UnityEngine;
using ZENGGame.GameSetup;
namespace ZENGGame.Tasks
{
    // Generates run-specific TaskDefinition instances so asset templates stay unchanged.
    [DefaultExecutionOrder(-400)]
    public sealed class MissionRunController : MonoBehaviour
    {
        [SerializeField] private TaskDefinition crystalTemplate;
        [SerializeField] private TaskDefinition eliminationTemplate;
        [SerializeField] private TaskDefinition altarTemplate;
        [SerializeField] private TaskManager taskManager;
        private readonly List<TaskDefinition> objectives = new List<TaskDefinition>();
        private readonly List<TaskDefinition> runtimeClones = new List<TaskDefinition>();
        public IReadOnlyList<TaskDefinition> Objectives => objectives;
        public bool AllCompleted { get; private set; }
        public event Action ObjectivesChanged;
        public event Action AllObjectivesCompleted;
        public void Configure(TaskManager manager, DifficultyDefinition difficulty, MissionMode mission)
        {
            if(manager == null || difficulty == null) { Debug.LogError("Mission configuration missing references.", this); return; }
            if(taskManager != null) taskManager.TaskChanged -= OnTaskChanged;
            taskManager = manager;
            taskManager.TaskChanged += OnTaskChanged;
            foreach(var clone in runtimeClones) if(clone != null) Destroy(clone);
            runtimeClones.Clear(); objectives.Clear(); AllCompleted = false;
            switch(mission)
            {
                case MissionMode.CrystalCollection:
                    AddObjective(crystalTemplate, difficulty.crystalGoal); break;
                case MissionMode.EnemyElimination:
                    AddObjective(eliminationTemplate, difficulty.eliminationGoal); break;
                case MissionMode.DungeonExpedition:
                    AddObjective(crystalTemplate, difficulty.expeditionCrystalGoal);
                    if(difficulty.level != DifficultyLevel.Easy)
                        AddObjective(eliminationTemplate, difficulty.expeditionEliminationGoal);
                    if(difficulty.expeditionRequiresAltar)
                        AddObjective(altarTemplate, 1);
                    break;
            }
            if(objectives.Count == 0) Debug.LogError("No objectives generated: assign task templates!",this);
            ObjectivesChanged?.Invoke();
        }
        private void AddObjective(TaskDefinition template, int amount)
        {
            if(template == null) { Debug.LogError("Missing TaskDefinition template",this);return; }
            var definition = Instantiate(template);
            definition.requiredAmount = Mathf.Max(1,amount);
            runtimeClones.Add(definition);
            objectives.Add(definition);
            taskManager.StartTask(definition);
        }
        private void OnTaskChanged(TaskProgress _)
        {
            ObjectivesChanged?.Invoke();
            if(AllCompleted || objectives.Count == 0 || taskManager == null) return;
            foreach(var definition in objectives)
            {
                bool completed = false;
                foreach(var p in taskManager.ActiveTasks)
                    if(p.definition == definition && p.IsCompleted) { completed = true; break; }
                if(!completed) return;
            }
            AllCompleted = true;
            AllObjectivesCompleted?.Invoke();
        }
        public string GetObjectivesText()
        {
            if(taskManager == null) return "No mission";
            var parts = new List<string>();
            foreach(var definition in objectives)
                foreach(var progress in taskManager.ActiveTasks)
                    if(progress.definition == definition)
                        parts.Add($"{definition.title}: {progress.currentAmount}/{definition.requiredAmount}");
            return string.Join("\n",parts);
        }
        private void OnDestroy()
        {
            if(taskManager != null) taskManager.TaskChanged -= OnTaskChanged;
        }
    }
}
