using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.Tasks;
using ZENGGame.GameSetup;

public class GameSessionValidatorGoalCoverageTests
{
    private GameObject root;
    private TaskManager manager;
    private MissionRunController mission;
    private GameSessionValidator validator;
    private DifficultyDefinition difficulty;
    private TaskDefinition template;
    private const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    [SetUp]
    public void SetUp()
    {
        root = new GameObject("ValidatorGoalCoverage");
        root.SetActive(false);
        manager = root.AddComponent<TaskManager>();
        mission = root.AddComponent<MissionRunController>();
        validator = root.AddComponent<GameSessionValidator>();
        difficulty = ScriptableObject.CreateInstance<DifficultyDefinition>();
        difficulty.crystalGoal = 3;
        template = ScriptableObject.CreateInstance<TaskDefinition>();
        template.taskId = "collect_crystals";
        typeof(MissionRunController).GetField("crystalTemplate", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(mission, template);
    }
    [TearDown]
    public void TearDown()
    {
        if (mission != null)
            foreach (var item in mission.Objectives)
                if (item != null) Object.DestroyImmediate(item);
        if (root != null) Object.DestroyImmediate(root);
        if (difficulty != null) Object.DestroyImmediate(difficulty);
        if (template != null) Object.DestroyImmediate(template);
    }
    private List<string> Check(string id, int expected)
    {
        var errors = new List<string>();
        var method = typeof(GameSessionValidator).GetMethod("CheckGoal", Flags);
        Assert.NotNull(method);
        method.Invoke(null, new object[] { mission, id, expected, errors });
        return errors;
    }
    [Test]
    public void NoObjectiveAndExpectedZero_IsValid()
    {
        Assert.AreEqual(0, Check("collect_crystals",0).Count);
    }
    [Test]
    public void MissingObjectiveAndExpectedPositive_ReportsMismatch()
    {
        Assert.AreEqual(1, Check("collect_crystals",3).Count);
    }
    [Test]
    public void ExistingObjectiveAndCorrectAmount_IsValid()
    {
        mission.Configure(manager,difficulty,MissionMode.CrystalCollection);
        Assert.AreEqual(0, Check("collect_crystals",3).Count);
    }
    [Test]
    public void ExistingObjectiveAndIncorrectAmount_ReportsMismatch()
    {
        mission.Configure(manager,difficulty,MissionMode.CrystalCollection);
        var errors=Check("collect_crystals",4);
        Assert.AreEqual(1,errors.Count);
        StringAssert.Contains("collect_crystals",errors[0]);
    }
    [Test]
    public void ExistingObjectiveWithExpectedZero_ReportsMismatch()
    {
        mission.Configure(manager,difficulty,MissionMode.CrystalCollection);
        Assert.AreEqual(1,Check("collect_crystals",0).Count);
    }
    [Test]
    public void UnknownObjectiveWithExpectedZero_IsValid()
    {
        mission.Configure(manager,difficulty,MissionMode.CrystalCollection);
        Assert.AreEqual(0,Check("activate_altar",0).Count);
    }
}
