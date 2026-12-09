using NUnit.Framework;
using ZENGGame.AI;
using ZENGGame.AI.States;

public class EnemyStateMachineTests
{
    private class MockState : IEnemyState
    {
        public int Enters, Ticks, Exits;
        public void Enter() { Enters++; }
        public void Tick() { Ticks++; }
        public void Exit() { Exits++; }
    }
    [Test] public void NewMachine_HasNoCurrentState()
    {
        Assert.IsNull(new EnemyStateMachine().CurrentState);
    }
    [Test] public void TickWithoutState_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => new EnemyStateMachine().Tick());
    }
    [Test] public void NullChange_IsIgnored()
    {
        var machine = new EnemyStateMachine();
        machine.ChangeState(null);
        Assert.IsNull(machine.CurrentState);
    }
    [Test] public void InitialState_EntersOnce()
    {
        var machine = new EnemyStateMachine(); var state = new MockState();
        machine.ChangeState(state);
        Assert.AreSame(state, machine.CurrentState);
        Assert.AreEqual(1, state.Enters);
        Assert.AreEqual(0, state.Exits);
    }
    [Test] public void Tick_DelegatesToActiveState()
    {
        var machine = new EnemyStateMachine(); var state = new MockState();
        machine.ChangeState(state); machine.Tick(); machine.Tick();
        Assert.AreEqual(2, state.Ticks);
    }
    [Test] public void Transition_ExitsOldAndEntersNew()
    {
        var machine = new EnemyStateMachine();
        var a = new MockState(); var b = new MockState();
        machine.ChangeState(a); machine.ChangeState(b);
        Assert.AreEqual(1, a.Exits);
        Assert.AreEqual(1, b.Enters);
        Assert.AreSame(b, machine.CurrentState);
    }
    [Test] public void NullTransition_PreservesActiveState()
    {
        var machine = new EnemyStateMachine(); var active = new MockState();
        machine.ChangeState(active); machine.ChangeState(null); machine.Tick();
        Assert.AreSame(active, machine.CurrentState);
        Assert.AreEqual(0, active.Exits);
        Assert.AreEqual(1, active.Ticks);
    }
    [Test] public void ReenteringSameState_InvokesExitAndEnter()
    {
        // Documents current implementation: it does not suppress same-state transitions.
        var machine = new EnemyStateMachine(); var state = new MockState();
        machine.ChangeState(state); machine.ChangeState(state);
        Assert.AreEqual(2, state.Enters);
        Assert.AreEqual(1, state.Exits);
    }
}
