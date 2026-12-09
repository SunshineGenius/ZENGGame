using NUnit.Framework;
using UnityEngine;
using ZENGGame.AI;
using ZENGGame.Character;
using ZENGGame.Character.Components;

// EditMode-safe coverage of AI controller's non-navigation decisions.
public class EnemyAIControllerCoverageTests
{
    private GameObject enemy;
    private GameObject target;
    private EnemyAIController controller;
    private HealthComponent health;
    private HumanoidCreature creature;

    [SetUp]
    public void SetUp()
    {
        enemy = new GameObject("EnemyCoverage");
        health = enemy.AddComponent<HealthComponent>();
        creature = enemy.AddComponent<HumanoidCreature>();
        creature.Initialize();
        controller = enemy.AddComponent<EnemyAIController>();
        InvokeAwake(controller);
        target = new GameObject("TargetCoverage");
        controller.SetTarget(target.transform);
        health.Configure(100f);
    }

    // Explicitly initialize the AI for EditMode so its states/references exist.
    private static void InvokeAwake(object component)
    {
        var method = component.GetType().GetMethod("Awake",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(component, null);
    }

    [TearDown]
    public void TearDown()
    {
        if (target != null) Object.DestroyImmediate(target);
        if (enemy != null) Object.DestroyImmediate(enemy);
    }

    [Test]
    public void Awake_InitializesStateMachineAndStates()
    {
        Assert.NotNull(controller.StateMachine);
        Assert.NotNull(controller.IdleState);
        Assert.NotNull(controller.PatrolState);
        Assert.NotNull(controller.InvestigateState);
        Assert.NotNull(controller.ChaseState);
        Assert.NotNull(controller.AttackState);
        Assert.NotNull(controller.RetreatState);
        Assert.NotNull(controller.StunnedState);
        Assert.NotNull(controller.DeadState);
    }

    [Test]
    public void Awake_DiscoversCreatureComponent() => Assert.AreSame(creature, controller.ControlledCreature);

    [Test]
    public void Target_CanBeReassigned()
    {
        Assert.AreSame(target.transform, controller.Target);
        controller.SetTarget(null);
        Assert.IsNull(controller.Target);
    }

    [Test]
    public void LastKnownPosition_CanBeUpdated()
    {
        var expected = new Vector3(12f, 0f, 3f);
        controller.LastKnownPosition = expected;
        Assert.AreEqual(expected, controller.LastKnownPosition);
    }

    [Test]
    public void WithoutTarget_DistanceIsMaximumFloat()
    {
        controller.SetTarget(null);
        Assert.AreEqual(float.MaxValue, controller.DistanceToTarget());
        Assert.IsFalse(controller.CanSeeTarget());
        Assert.IsFalse(controller.IsTargetInAttackRange());
        Assert.IsNull(controller.GetTargetCreature());
    }

    [TestCase(0f, true)]
    [TestCase(1.9f, true)]
    [TestCase(2f, true)]
    [TestCase(2.1f, false)]
    [TestCase(10f, false)]
    public void AttackRange_DependsOnDistance(float distance, bool expected)
    {
        target.transform.position = new Vector3(distance, 0f, 0f);
        Assert.AreEqual(distance, controller.DistanceToTarget(), 0.0001f);
        Assert.AreEqual(expected, controller.IsTargetInAttackRange());
    }

    [Test]
    public void NoDetectionComponent_CannotSeeTarget() => Assert.IsFalse(controller.CanSeeTarget());

    [TestCase(100f, false)]
    [TestCase(21f, false)]
    [TestCase(20f, true)]
    [TestCase(19f, true)]
    public void RetreatThreshold_IsInclusiveAtTwentyPercent(float hp, bool expected)
    {
        health.Restore(hp);
        Assert.AreEqual(expected, controller.ShouldRetreat());
    }

    [Test]
    public void GetTargetCreature_WithoutCreatureOnTarget_ReturnsNull() =>
        Assert.IsNull(controller.GetTargetCreature());

    [Test]
    public void GetTargetCreature_WithCreatureOnTarget_ReturnsCreature()
    {
        var other = target.AddComponent<HumanoidCreature>();
        other.Initialize();
        Assert.AreSame(other, controller.GetTargetCreature());
    }
}
