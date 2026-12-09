using NUnit.Framework;
using UnityEngine;
using ZENGGame.Tasks;

public class TaskManagerTests
{
    private GameObject obj;
    private TaskManager manager;
    private TaskDefinition task;
    [SetUp] public void SetUp()
    {
        obj = new GameObject("TaskManagerUnitTest");
        manager = obj.AddComponent<TaskManager>();
        task = ScriptableObject.CreateInstance<TaskDefinition>();
        task.taskId = "test.collect"; task.requiredAmount = 3;
    }
    [TearDown] public void TearDown()
    {
        Object.DestroyImmediate(obj);
        Object.DestroyImmediate(task);
    }
    [Test] public void InitiallyNoActiveTasks()
    {
        Assert.AreEqual(0, manager.ActiveTasks.Count);
    }
    [Test] public void StartTask_AddsTaskAtZeroProgress()
    {
        manager.StartTask(task);
        Assert.AreEqual(1, manager.ActiveTasks.Count);
        Assert.AreEqual(0, manager.ActiveTasks[0].currentAmount);
    }
    [Test] public void StartTask_NullIgnored()
    {
        manager.StartTask(null);
        Assert.AreEqual(0, manager.ActiveTasks.Count);
    }
    [Test] public void StartTask_DuplicateReferenceIgnored()
    {
        manager.StartTask(task); manager.StartTask(task);
        Assert.AreEqual(1, manager.ActiveTasks.Count);
    }
    [Test] public void AddProgress_IncreasesProgress()
    {
        manager.StartTask(task); manager.AddProgress(task.taskId, 2);
        Assert.AreEqual(2, manager.ActiveTasks[0].currentAmount);
    }
    [Test] public void AddProgress_ClampsToRequiredAmount()
    {
        manager.StartTask(task); manager.AddProgress(task.taskId, 999);
        Assert.AreEqual(3, manager.ActiveTasks[0].currentAmount);
        Assert.IsTrue(manager.ActiveTasks[0].IsCompleted);
    }
    [Test] public void AddProgress_UnknownIdIsIgnored()
    {
        manager.StartTask(task); manager.AddProgress("unknown", 1);
        Assert.AreEqual(0, manager.ActiveTasks[0].currentAmount);
    }
    [Test] public void AddProgress_NegativeAmountDoesNotDecrease()
    {
        manager.StartTask(task); manager.AddProgress(task.taskId, 2);
        manager.AddProgress(task.taskId, -100);
        Assert.AreEqual(2, manager.ActiveTasks[0].currentAmount);
    }
    [Test] public void CompletedTask_CannotProgressFurther()
    {
        manager.StartTask(task); manager.AddProgress(task.taskId, 3);
        manager.AddProgress(task.taskId, 2);
        Assert.AreEqual(3, manager.ActiveTasks[0].currentAmount);
    }
    [Test] public void TaskChanged_FiresOnStartAndValidProgress()
    {
        int raised = 0;
        manager.TaskChanged += progress => raised++;
        manager.StartTask(task); manager.AddProgress(task.taskId, 1);
        Assert.AreEqual(2, raised);
    }
    [Test] public void TaskChanged_NotFiredWhenAlreadyComplete()
    {
        int raised = 0;
        manager.TaskChanged += progress => raised++;
        manager.StartTask(task); manager.AddProgress(task.taskId, 3);
        manager.AddProgress(task.taskId, 1);
        Assert.AreEqual(2, raised);
    }
    [Test] public void TaskProgress_NullDefinitionIsNotCompleted()
    {
        Assert.IsFalse(new TaskProgress(null).IsCompleted);
    }
}
