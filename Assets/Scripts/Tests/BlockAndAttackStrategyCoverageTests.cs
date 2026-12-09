using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Combat;
using ZENGGame.Combat.Strategies;

public class BlockAndAttackStrategyCoverageTests
{
    private GameObject defenderObject, attackerObject;
    private BlockComponent block;
    private StaminaComponent stamina;
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

    [SetUp]
    public void SetUp()
    {
        defenderObject = new GameObject("BlockDefender");
        defenderObject.SetActive(false);
        stamina = defenderObject.AddComponent<StaminaComponent>();
        stamina.RestoreFull();
        block = defenderObject.AddComponent<BlockComponent>();
        typeof(BlockComponent).GetField("stamina", Flags).SetValue(block, stamina);
        attackerObject = new GameObject("BlockAttacker");
        attackerObject.transform.position = new Vector3(0, 0, 3);
    }
    private void SetBlocking(bool value)
    {
        var field = typeof(BlockComponent).GetField("<IsBlocking>k__BackingField", Flags);
        Assert.NotNull(field);
        field.SetValue(block, value);
    }
    [TearDown]
    public void TearDown()
    {
        if (defenderObject != null) Object.DestroyImmediate(defenderObject);
        if (attackerObject != null) Object.DestroyImmediate(attackerObject);
    }
    [TestCase(-10f)]
    [TestCase(0f)]
    [TestCase(40f)]
    public void NotBlocking_ReturnsOriginalDamage(float damage)
    {
        Assert.AreEqual(damage, block.CalculateIncomingDamage(attackerObject.transform, damage));
    }
    [Test]
    public void MissingAttacker_ReturnsOriginalDamage()
    {
        SetBlocking(true);
        Assert.AreEqual(40f, block.CalculateIncomingDamage(null, 40f));
    }
    [Test]
    public void BlockingFrontAttack_ReducesDamageAndConsumesStamina()
    {
        SetBlocking(true);
        Assert.AreEqual(30f, block.CalculateIncomingDamage(attackerObject.transform, 100f), 0.001f);
        Assert.AreEqual(85f, stamina.CurrentStamina);
    }
    [Test]
    public void BlockingBehind_DoesNotReduceDamageOrConsumeStamina()
    {
        SetBlocking(true);
        attackerObject.transform.position = new Vector3(0,0,-3);
        Assert.AreEqual(100f, block.CalculateIncomingDamage(attackerObject.transform, 100f));
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [Test]
    public void BlockingAtSamePosition_DoesNotReduceDamage()
    {
        SetBlocking(true);
        attackerObject.transform.position = defenderObject.transform.position;
        Assert.AreEqual(100f, block.CalculateIncomingDamage(attackerObject.transform, 100f));
    }
    [Test]
    public void InsufficientStamina_PreventsDamageReduction()
    {
        SetBlocking(true);
        stamina.Consume(99f);
        Assert.AreEqual(100f, block.CalculateIncomingDamage(attackerObject.transform, 100f));
        Assert.AreEqual(1f, stamina.CurrentStamina);
    }
    [TestCase(-1f)]
    [TestCase(0f)]
    public void BlockingNonPositiveDamage_DoesNotConsumeStamina(float damage)
    {
        SetBlocking(true);
        Assert.AreEqual(damage, block.CalculateIncomingDamage(attackerObject.transform, damage));
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [Test]
    public void HeavyAttack_WithNullAttacker_DoesNothing() => new HeavyAttackStrategy().Execute(null, null, 12f);
    [Test]
    public void MeleeAttack_WithNullAttacker_DoesNothing() => new MeleeAttackStrategy().Execute(null, null, 12f);
    [Test]
    public void AreaAttack_WithNullAttacker_DoesNothing() => new AreaAttackStrategy(2f).Execute(null, null, 12f);
    [Test]
    public void RangedAttack_WithNullAttacker_DoesNothing() => new RangedAttackStrategy(null).Execute(null, null, 12f);
    [Test]
    public void AreaAttack_NegativeRadius_IsClampedToMinimum()
    {
        var s = new AreaAttackStrategy(-3f);
        var f = typeof(AreaAttackStrategy).GetField("radius", Flags);
        Assert.NotNull(f);
        Assert.AreEqual(0.1f, (float)f.GetValue(s), 0.0001f);
    }
    [Test]
    public void AreaAttack_PositiveRadius_IsPreserved()
    {
        var s = new AreaAttackStrategy(4f);
        var f = typeof(AreaAttackStrategy).GetField("radius", Flags);
        Assert.AreEqual(4f, (float)f.GetValue(s), 0.0001f);
    }
    [Test]
    public void HeavyAttack_DamagesValidLivingTarget()
    {
        var source = attackerObject.AddComponent<HumanoidCreature>();
        var target = defenderObject.AddComponent<HealthComponent>();
        var targetCreature = defenderObject.AddComponent<HumanoidCreature>();
        var sourceHealth = attackerObject.AddComponent<HealthComponent>();
        sourceHealth.Configure(100f);
        target.Configure(100f);
        source.Initialize(); targetCreature.Initialize();
        new HeavyAttackStrategy().Execute(source, targetCreature, 15f);
        Assert.AreEqual(85f, target.CurrentHealth);
    }
    [Test]
    public void MeleeAttack_DamagesValidLivingTarget()
    {
        var sourceHealth = attackerObject.AddComponent<HealthComponent>();
        var source = attackerObject.AddComponent<HumanoidCreature>();
        var targetHealth = defenderObject.AddComponent<HealthComponent>();
        var targetCreature = defenderObject.AddComponent<HumanoidCreature>();
        sourceHealth.Configure(100f); targetHealth.Configure(100f);
        source.Initialize(); targetCreature.Initialize();
        new MeleeAttackStrategy().Execute(source, targetCreature, 15f);
        Assert.AreEqual(85f, targetHealth.CurrentHealth);
    }
}
