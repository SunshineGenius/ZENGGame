using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ZENGGame.AI;
using ZENGGame.AI.States;
using ZENGGame.Character;

// Exercises concrete FSM behaviours, not just state constructors.
public class EnemyConcreteStateBehaviorTests
{
    private GameObject enemy, target;
    private EnemyAIController ai;
    private static readonly BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    private static void Call(object targetObject, string method)
    {
        var m = targetObject.GetType().GetMethod(method, F);
        Assert.NotNull(m, method);
        m.Invoke(targetObject, null);
    }
    private static void Set(object targetObject, string name, object value)
    {
        var field = targetObject.GetType().GetField(name, F);
        Assert.NotNull(field, name);
        field.SetValue(targetObject, value);
    }
    [SetUp]
    public void Setup()
    {
        enemy = new GameObject("StateTestEnemy");
        enemy.SetActive(false);
        var creature = enemy.AddComponent<HumanoidCreature>();
        creature.Initialize();
        enemy.AddComponent<NavigationAgent>().Configure();
        ai = enemy.AddComponent<EnemyAIController>();
        Call(ai, "Awake");
        target = new GameObject("StateTestTarget");
    }
    [TearDown]
    public void Cleanup()
    {
        if(target != null) UnityEngine.Object.DestroyImmediate(target);
        if(enemy != null) UnityEngine.Object.DestroyImmediate(enemy);
    }
    [Test]
    public void Chase_WithoutTarget_ReturnsToPatrol()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.ChaseState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Chase_WithTargetButNoDetection_Investigates()
    {
        ai.SetTarget(target.transform);
        ai.StateMachine.ChangeState(ai.ChaseState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.InvestigateState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Attack_NoTarget_Investigates()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.AttackState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.InvestigateState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Attack_TargetNotDetected_Investigates()
    {
        ai.SetTarget(target.transform);
        ai.StateMachine.ChangeState(ai.AttackState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.InvestigateState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Retreat_NoTarget_EnterDoesNotThrow()
    {
        ai.SetTarget(null);
        Assert.DoesNotThrow(() => ai.StateMachine.ChangeState(ai.RetreatState));
    }
    [Test]
    public void Retreat_NoTarget_TickTransitionsToPatrol()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.RetreatState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Retreat_DistantTarget_TickTransitionsToPatrol()
    {
        target.transform.position = new Vector3(20, 0, 0);
        ai.SetTarget(target.transform);
        ai.StateMachine.ChangeState(ai.RetreatState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Retreat_CloseTarget_RemainsRetreating()
    {
        target.transform.position = new Vector3(3, 0, 0);
        ai.SetTarget(target.transform);
        ai.StateMachine.ChangeState(ai.RetreatState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.RetreatState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Investigate_NoTarget_BeginsSearch()
    {
        ai.SetTarget(null);
        ai.LastKnownPosition = new Vector3(4, 0, 5);
        ai.StateMachine.ChangeState(ai.InvestigateState);
        Assert.AreSame(ai.InvestigateState, ai.StateMachine.CurrentState);
        Assert.DoesNotThrow(() => ai.StateMachine.Tick());
    }
    [Test]
    public void Investigate_SearchTimeout_GoesToPatrol()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.InvestigateState);
        Set(ai.InvestigateState, "searchTimer", 5f);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Idle_EnterResetsTimer()
    {
        Set(ai.IdleState, "idleTimer", 50f);
        ai.StateMachine.ChangeState(ai.IdleState);
        Assert.AreEqual(0f, (float)typeof(IdleState).GetField("idleTimer", F).GetValue(ai.IdleState));
    }
    [Test]
    public void Idle_Timeout_TransitionsToPatrol()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.IdleState);
        Set(ai.IdleState, "idleDuration", -1f);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Patrol_WithoutNavMesh_KeepsPatrol()
    {
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.PatrolState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.PatrolState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Dead_EntryStopsNavigationWithoutNavMesh()
    {
        Assert.DoesNotThrow(() => ai.StateMachine.ChangeState(ai.DeadState));
        Assert.DoesNotThrow(() => ai.StateMachine.Tick());
    }
    [Test]
    public void Stun_WithZeroDuration_GoesToChaseOnNextTick()
    {
        ai.SetTarget(null);
        ai.Stun(0f);
        Assert.AreSame(ai.StunnedState, ai.StateMachine.CurrentState);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.ChaseState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Stun_WithPositiveDuration_RemainsStunnedInitially()
    {
        ai.Stun(60f);
        ai.StateMachine.Tick();
        Assert.AreSame(ai.StunnedState, ai.StateMachine.CurrentState);
    }
    [Test]
    public void Stunned_SetDurationAndEnter_ResetTimer()
    {
        ai.StunnedState.SetDuration(5f);
        Set(ai.StunnedState, "timer", 999f);
        ai.StateMachine.ChangeState(ai.StunnedState);
        var timer = typeof(StunnedState).GetField("timer", F);
        Assert.AreEqual(0f, (float)timer.GetValue(ai.StunnedState));
    }
    [Test]
    public void EnemyController_Update_NoCreatureDeath_DoesNotThrow()
    {
        // Explicitly exercise the main update path with a valid controlled creature.
        ai.SetTarget(null);
        ai.StateMachine.ChangeState(ai.ChaseState);
        Assert.DoesNotThrow(() => Call(ai, "Update"));
    }
}