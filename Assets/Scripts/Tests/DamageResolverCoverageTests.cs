using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Combat;

public class DamageResolverCoverageTests
{
    private GameObject source;
    private GameObject destination;
    private HumanoidCreature attacker;
    private HumanoidCreature target;
    private HealthComponent victimHealth;

    [SetUp]
    public void SetUp()
    {
        source = new GameObject("DamageSource");
        destination = new GameObject("DamageTarget");
        source.AddComponent<HealthComponent>();
        attacker = source.AddComponent<HumanoidCreature>();
        victimHealth = destination.AddComponent<HealthComponent>();
        target = destination.AddComponent<HumanoidCreature>();
        attacker.Initialize();
        target.Initialize();
        victimHealth.Configure(100f);
    }

    [TearDown]
    public void TearDown()
    {
        if (source != null) Object.DestroyImmediate(source);
        if (destination != null) Object.DestroyImmediate(destination);
    }

    [TestCase(10f, 90f)]
    [TestCase(50f, 50f)]
    [TestCase(100f, 0f)]
    public void ValidAttack_DecreasesTargetHealth(float damage, float expected)
    {
        DamageResolver.DealDamage(attacker, target, damage);
        Assert.AreEqual(expected, victimHealth.CurrentHealth, 0.0001f);
    }

    [Test]
    public void NullAttacker_DoesNotDamageTarget()
    {
        DamageResolver.DealDamage(null, target, 50f);
        Assert.AreEqual(100f, victimHealth.CurrentHealth);
    }

    [Test]
    public void NullTarget_DoesNotThrow() =>
        Assert.DoesNotThrow(() => DamageResolver.DealDamage(attacker, null, 50f));

    [Test]
    public void AlreadyDeadTarget_IsNotDamagedAgain()
    {
        victimHealth.TakeDamage(1000f);
        DamageResolver.DealDamage(attacker, target, 50f);
        Assert.AreEqual(0f, victimHealth.CurrentHealth);
    }
}
