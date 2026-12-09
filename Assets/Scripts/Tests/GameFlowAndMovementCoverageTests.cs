using NUnit.Framework;
using UnityEngine;
using ZENGGame.Gameplay;
using ZENGGame.Character.Components;
using System.Reflection;

public class GameFlowAndMovementCoverageTests
{
    private GameObject root;
    private GameFlowController flow;
    private GameObject win;
    private GameObject lose;
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;
        root = new GameObject("FlowTestRoot");
        root.SetActive(false); // Do not accidentally run Start or OnEnable.
        win = new GameObject("VictoryPanel");
        lose = new GameObject("GameOverPanel");
        flow = root.AddComponent<GameFlowController>();
        Set("victoryPanel", win);
        Set("gameOverPanel", lose);
    }
    private void Set(string name, object value)
    {
        FieldInfo field = typeof(GameFlowController).GetField(name, Flags);
        Assert.NotNull(field);
        field.SetValue(flow, value);
    }
    private void Invoke(string name)
    {
        MethodInfo m = typeof(GameFlowController).GetMethod(name, Flags);
        Assert.NotNull(m);
        m.Invoke(flow, null);
    }
    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;
        if (root != null) Object.DestroyImmediate(root);
        if (win != null) Object.DestroyImmediate(win);
        if (lose != null) Object.DestroyImmediate(lose);
    }
    [Test]
    public void Flow_Awake_ResetsBothPanels()
    {
        Invoke("Awake");
        Assert.IsFalse(flow.IsEnded);
        Assert.IsFalse(win.activeSelf);
        Assert.IsFalse(lose.activeSelf);
    }
    [Test]
    public void Flow_Victory_OpensOnlyVictoryPanel()
    {
        Invoke("Awake");
        Invoke("ShowVictory");
        Assert.IsTrue(flow.IsEnded);
        Assert.IsTrue(win.activeSelf);
        Assert.IsFalse(lose.activeSelf);
        Assert.AreEqual(0f, Time.timeScale);
    }
    [Test]
    public void Flow_GameOver_OpensOnlyGameOverPanel()
    {
        Invoke("Awake");
        Invoke("ShowGameOver");
        Assert.IsTrue(flow.IsEnded);
        Assert.IsFalse(win.activeSelf);
        Assert.IsTrue(lose.activeSelf);
        Assert.AreEqual(0f, Time.timeScale);
    }
    [Test]
    public void Flow_VictoryIsIdempotent()
    {
        Invoke("Awake");
        Invoke("ShowVictory");
        Invoke("ShowVictory");
        Assert.IsTrue(flow.IsEnded);
        Assert.IsTrue(win.activeSelf);
    }
    [Test]
    public void Flow_GameOverIsIdempotent()
    {
        Invoke("Awake");
        Invoke("ShowGameOver");
        Invoke("ShowGameOver");
        Assert.IsTrue(flow.IsEnded);
        Assert.IsTrue(lose.activeSelf);
    }
    [Test]
    public void Flow_VictoryCannotBeOverwrittenByGameOver()
    {
        Invoke("Awake");
        Invoke("ShowVictory");
        Invoke("ShowGameOver");
        Assert.IsTrue(win.activeSelf);
        Assert.IsFalse(lose.activeSelf);
    }
    [Test]
    public void Flow_GameOverCannotBeOverwrittenByVictory()
    {
        Invoke("Awake");
        Invoke("ShowGameOver");
        Invoke("ShowVictory");
        Assert.IsTrue(lose.activeSelf);
        Assert.IsFalse(win.activeSelf);
    }
    [Test]
    public void Flow_NoMission_DoesNotFinishDuringCheck()
    {
        Invoke("Awake");
        Invoke("CheckMissionCompletion");
        Assert.IsFalse(flow.IsEnded);
    }
    [TestCase(-5f,0.1f)]
    [TestCase(0f,0.1f)]
    [TestCase(3.5f,3.5f)]
    public void Movement_Configure_ClampsSpeed(float input, float expected)
    {
        var move = root.AddComponent<MovementComponent>();
        move.Configure(input);
        FieldInfo field = typeof(MovementComponent).GetField("moveSpeed", Flags);
        Assert.NotNull(field);
        Assert.AreEqual(expected, (float)field.GetValue(move), 0.0001f);
    }
}
