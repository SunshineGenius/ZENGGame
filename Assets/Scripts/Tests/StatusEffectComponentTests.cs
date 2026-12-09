using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character.Components;

public class StatusEffectComponentTests
{
    private GameObject actor;
    private StatusEffectComponent effects;

    private sealed class CountingEffect : StatusEffect
    {
        public int Applied, Removed, Ticks;
        public CountingEffect(float duration) { Duration = duration; }
        public override void OnApply() { Applied++; }
        public override void OnRemove() { Removed++; }
        public override void Tick(float dt) { Ticks++; base.Tick(dt); }
    }

    [SetUp] public void SetUp()
    {
        actor = new GameObject("EffectsTestActor");
        effects = actor.AddComponent<StatusEffectComponent>();
    }
    [TearDown] public void TearDown()
    {
        if (actor != null) Object.DestroyImmediate(actor);
    }
    private void Tick(float dt)
    {
        var m = typeof(StatusEffectComponent).GetMethod("UpdateEffects",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(m);
        m.Invoke(effects, new object[] { dt });
    }
    [Test] public void NullEffect_IsIgnored()
    {
        effects.AddEffect(null); effects.RemoveEffect(null); effects.ClearAllEffects();
        Assert.Pass();
    }
    [Test] public void AddEffect_CallsApply()
    {
        var e = new CountingEffect(5f);
        effects.AddEffect(e);
        Assert.AreEqual(1, e.Applied);
        Assert.AreEqual(0, e.Removed);
    }
    [Test] public void Tick_AdvancesElapsedTime()
    {
        var e = new CountingEffect(5f);
        effects.AddEffect(e); Tick(0.5f);
        Assert.AreEqual(1, e.Ticks);
        Assert.AreEqual(0.5f, e.ElapsedTime, 0.0001f);
        Assert.IsFalse(e.IsFinished);
    }
    [Test] public void ExpiredEffect_IsRemoved()
    {
        var e = new CountingEffect(1f);
        effects.AddEffect(e); Tick(1f); Tick(1f);
        Assert.AreEqual(1, e.Removed);
        Assert.AreEqual(1, e.Ticks);
        Assert.IsTrue(e.IsFinished);
    }
    [Test] public void ExplicitRemove_CallsRemove()
    {
        var e = new CountingEffect(5f);
        effects.AddEffect(e); effects.RemoveEffect(e);
        Assert.AreEqual(1, e.Removed);
        Tick(2f);
        Assert.AreEqual(0, e.Ticks);
    }
    [Test] public void ClearAllEffects_RemovesAll()
    {
        var a = new CountingEffect(5f);
        var b = new CountingEffect(5f);
        effects.AddEffect(a); effects.AddEffect(b);
        effects.ClearAllEffects();
        Assert.AreEqual(1, a.Removed);
        Assert.AreEqual(1, b.Removed);
        Tick(1f);
        Assert.AreEqual(0, a.Ticks + b.Ticks);
    }
    [TestCase(0f, false)]
    [TestCase(0.5f, false)]
    [TestCase(2f, true)]
    public void EffectCompletion_RespectsDuration(float elapsed, bool expected)
    {
        var e = new CountingEffect(1f);
        e.Tick(elapsed);
        Assert.AreEqual(expected, e.IsFinished);
    }
}
