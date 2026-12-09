using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.GameSetup;
using ZENGGame.Tasks;

public class MissionRunCoverageTests
{
    private GameObject root;
    private TaskManager manager;
    private MissionRunController run;
    private DifficultyDefinition difficulty;
    private TaskDefinition crystal, elimination, altar;
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("MissionRunCoverage");
        root.SetActive(false);
        manager = root.AddComponent<TaskManager>();
        run = root.AddComponent<MissionRunController>();
        difficulty = ScriptableObject.CreateInstance<DifficultyDefinition>();
        difficulty.level = DifficultyLevel.Normal;
        difficulty.crystalGoal = 3;
        difficulty.eliminationGoal = 4;
        difficulty.expeditionCrystalGoal = 2;
        difficulty.expeditionEliminationGoal = 5;
        difficulty.expeditionRequiresAltar = true;
        crystal = MakeTask("collect_crystals", "Crystals");
        elimination = MakeTask("eliminate_enemies", "Enemies");
        altar = MakeTask("activate_altar", "Altar");
        Set("crystalTemplate", crystal);
        Set("eliminationTemplate", elimination);
        Set("altarTemplate", altar);
    }
    private static TaskDefinition MakeTask(string id, string title)
    {
        var item = ScriptableObject.CreateInstance<TaskDefinition>();
        item.taskId = id;
        item.title = title;
        return item;
    }
    private void Set(string name, object value)
    {
        var f = typeof(MissionRunController).GetField(name, Flags);
        Assert.NotNull(f, name);
        f.SetValue(run, value);
    }
    [TearDown]
    public void TearDown()
    {
        // Runtime clones are ScriptableObject instances; remove them explicitly in EditMode.
        if (run != null)
            foreach (var item in run.Objectives.ToArray())
                if (item != null) UnityEngine.Object.DestroyImmediate(item);
        if (root != null) UnityEngine.Object.DestroyImmediate(root);
        if (crystal != null) UnityEngine.Object.DestroyImmediate(crystal);
        if (elimination != null) UnityEngine.Object.DestroyImmediate(elimination);
        if (altar != null) UnityEngine.Object.DestroyImmediate(altar);
        if (difficulty != null) UnityEngine.Object.DestroyImmediate(difficulty);
    }
    [TestCase(MissionMode.CrystalCollection, "collect_crystals", 3)]
    [TestCase(MissionMode.EnemyElimination, "eliminate_enemies", 4)]
    public void SingleGoalMode_CreatesTheExpectedObjective(MissionMode mode,string id,int amount)
    {
        run.Configure(manager, difficulty, mode);
        Assert.AreEqual(1, run.Objectives.Count);
        Assert.AreEqual(id, run.Objectives[0].taskId);
        Assert.AreEqual(amount, run.Objectives[0].requiredAmount);
        Assert.AreEqual(1, manager.ActiveTasks.Count);
    }
    [Test]
    public void ExpeditionOnNormalDifficulty_IncludesAllThreeObjectives()
    {
        run.Configure(manager, difficulty, MissionMode.DungeonExpedition);
        Assert.AreEqual(3, run.Objectives.Count);
        CollectionAssert.AreEquivalent(new [] {"collect_crystals", "eliminate_enemies", "activate_altar"},
            run.Objectives.Select(x => x.taskId).ToArray());
    }
    [Test]
    public void ExpeditionOnEasyDifficulty_OmitsElimination()
    {
        difficulty.level = DifficultyLevel.Easy;
        run.Configure(manager, difficulty, MissionMode.DungeonExpedition);
        Assert.AreEqual(2, run.Objectives.Count);
        Assert.False(run.Objectives.Any(x => x.taskId == "eliminate_enemies"));
    }
    [Test]
    public void ExpeditionWithoutAltar_OmitsAltar()
    {
        difficulty.expeditionRequiresAltar = false;
        run.Configure(manager, difficulty, MissionMode.DungeonExpedition);
        Assert.AreEqual(2, run.Objectives.Count);
    }
    [TestCase(0)]
    [TestCase(-8)]
    public void InvalidGoal_ClampedToOne(int goal)
    {
        difficulty.crystalGoal = goal;
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        Assert.AreEqual(1, run.Objectives[0].requiredAmount);
    }
    [Test]
    public void Configure_DoesNotMutateTemplateAsset()
    {
        crystal.requiredAmount = 12;
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        Assert.AreEqual(12, crystal.requiredAmount);
        Assert.AreNotSame(crystal, run.Objectives[0]);
    }
    [Test]
    public void Configure_RaisesObjectivesChangedForTaskCreationAndFinalConfiguration()
    {
        int count = 0;
        run.ObjectivesChanged += () => count++;
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        // StartTask fires TaskChanged (and thus ObjectivesChanged) once.
        // Configure then explicitly invokes ObjectivesChanged once again.
        // Both notifications are part of the current production behaviour.
        Assert.AreEqual(2, count);
        Assert.AreEqual(1, run.Objectives.Count);
    }
    [Test]
    public void IncompleteGoal_DoesNotCompleteRun()
    {
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        manager.AddProgress("collect_crystals", 2);
        Assert.False(run.AllCompleted);
    }
    [Test]
    public void CompletedGoal_CompletesRunAndRaisesEventOnce()
    {
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        int count = 0;
        run.AllObjectivesCompleted += () => count++;
        manager.AddProgress("collect_crystals", 3);
        manager.AddProgress("collect_crystals", 3);
        Assert.True(run.AllCompleted);
        Assert.AreEqual(1, count);
    }
    [Test]
    public void Expedition_RequiresAllObjectivesToComplete()
    {
        run.Configure(manager, difficulty, MissionMode.DungeonExpedition);
        manager.AddProgress("collect_crystals", 2);
        manager.AddProgress("eliminate_enemies", 5);
        Assert.False(run.AllCompleted);
        manager.AddProgress("activate_altar", 1);
        Assert.True(run.AllCompleted);
    }
    [Test]
    public void ObjectivesText_ShowsLiveProgress()
    {
        run.Configure(manager, difficulty, MissionMode.CrystalCollection);
        manager.AddProgress("collect_crystals", 1);
        StringAssert.Contains("Crystals: 1/3", run.GetObjectivesText());
    }
    [Test]
    public void BeforeConfigure_ObjectivesTextIsNoMission()
    {
        Assert.AreEqual("No mission", run.GetObjectivesText());
    }
    [Test]
    public void MissingManager_ReportsErrorAndDoesNotCreateObjectives()
    {
        LogAssert.Expect(LogType.Error, "Mission configuration missing references.");
        run.Configure(null, difficulty, MissionMode.CrystalCollection);
        Assert.AreEqual(0, run.Objectives.Count);
    }
    [Test]
    public void MissingDifficulty_ReportsErrorAndDoesNotCreateObjectives()
    {
        LogAssert.Expect(LogType.Error, "Mission configuration missing references.");
        run.Configure(manager, null, MissionMode.CrystalCollection);
        Assert.AreEqual(0, run.Objectives.Count);
    }
}
