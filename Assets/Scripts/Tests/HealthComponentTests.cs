using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character.Components;

public class HealthComponentTests
{
    private GameObject obj;
    private HealthComponent health;

    [SetUp] public void SetUp()
    {
        obj = new GameObject("HealthUnitTest");
        health = obj.AddComponent<HealthComponent>();
        health.Configure(100f);
    }
    [TearDown] public void TearDown() { Object.DestroyImmediate(obj); }

    [Test] public void InitialConfiguration_SetsMaximumAndCurrent()
    {
        Assert.AreEqual(100f, health.MaxHealth);
        Assert.AreEqual(100f, health.CurrentHealth);
        Assert.IsFalse(health.IsDead);
    }
    [TestCase(30f, 70f)]
    [TestCase(100f, 0f)]
    [TestCase(150f, 0f)]
    [TestCase(1f, 99f)]
    public void Damage_IsClampedToZero(float damage, float expected)
    {
        health.TakeDamage(damage);
        Assert.AreEqual(expected, health.CurrentHealth, 0.001f);
    }
    [TestCase(10f, 3f, 93f)]
    [TestCase(10f, 20f, 99f)]
    [TestCase(10f, -5f, 90f)]
    public void Defense_ReducesDamage_ButAtLeastOne(float raw, float defense, float expected)
    {
        health.TakeDamage(raw, defense);
        Assert.AreEqual(expected, health.CurrentHealth, 0.001f);
    }
    [Test] public void Configure_ClampsMinimumMaxHealth()
    {
        health.Configure(-10f);
        Assert.AreEqual(1f, health.MaxHealth);
        Assert.AreEqual(1f, health.CurrentHealth);
    }
    [Test] public void Configure_RaisesHealthChanged()
    {
        int fired = 0; float observed = -1f;
        health.HealthChanged += (current, maximum) => { fired++; observed = maximum; };
        health.Configure(120f);
        Assert.AreEqual(1, fired);
        Assert.AreEqual(120f, observed);
    }
    [Test] public void Damage_RaisesHealthChanged()
    {
        int fired = 0; float observed = -1f;
        health.HealthChanged += (current, max) => { fired++; observed = current; };
        health.TakeDamage(25f);
        Assert.AreEqual(1, fired);
        Assert.AreEqual(75f, observed);
    }
    [Test] public void FatalDamage_FiresDeathEventOnlyOnce()
    {
        int deaths = 0; health.Died += () => deaths++;
        health.TakeDamage(100f);
        health.TakeDamage(20f);
        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(1, deaths);
    }
    [Test] public void Heal_RestoresHealthWithoutExceedingMax()
    {
        health.TakeDamage(30f);
        health.Heal(100f);
        Assert.AreEqual(100f, health.CurrentHealth);
    }
    [TestCase(0f)] [TestCase(-10f)]
    public void Heal_NonpositiveAmountDoesNothing(float amount)
    {
        health.TakeDamage(20f);
        health.Heal(amount);
        Assert.AreEqual(80f, health.CurrentHealth);
    }
    [Test] public void Heal_AfterDeathDoesNothing()
    {
        health.TakeDamage(100f); health.Heal(40f);
        Assert.AreEqual(0f, health.CurrentHealth);
    }
    [TestCase(-30f, 0f)] [TestCase(35f, 35f)] [TestCase(300f, 100f)]
    public void Restore_ClampsToValidRange(float value, float expected)
    {
        health.Restore(value);
        Assert.AreEqual(expected, health.CurrentHealth);
    }
    [Test] public void Restore_FromDeathCanRevive()
    {
        health.TakeDamage(100f); health.Restore(10f);
        Assert.IsFalse(health.IsDead);
        Assert.AreEqual(10f, health.CurrentHealth);
    }
    [Test] public void ZeroRawDamage_CurrentImplementationCausesMinimumOneDamage()
    {
        // Characterizes existing production behavior; not an endorsement of design.
        health.TakeDamage(0f);
        Assert.AreEqual(99f, health.CurrentHealth);
    }
}
