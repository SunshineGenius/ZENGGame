using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Combat;
using ZENGGame.Combat.Strategies;

// V2: exercises the real CombatComponent, without modifying production scripts.
public class CombatComponentCoverageTests
{
    private GameObject actor;
    private HumanoidCreature creature;
    private CombatComponent combat;
    private HealthComponent health;
    private StaminaComponent stamina;

    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;
        actor = new GameObject("CombatCoverageActor");
        health = actor.AddComponent<HealthComponent>();
        stamina = actor.AddComponent<StaminaComponent>();
        creature = actor.AddComponent<HumanoidCreature>();
        combat = actor.AddComponent<CombatComponent>();
        creature.Initialize();
        InvokeAwake(combat);
        health.Configure(100f);
        // In EditMode, StaminaComponent.Awake may not run automatically.
        // This establishes the production-equivalent starting stamina.
        stamina.RestoreFull();
    }

    // EditMode does not always run MonoBehaviour.Awake when components are added.
    private static void InvokeAwake(object component)
    {
        var method = component.GetType().GetMethod("Awake",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(method, "Expected Awake on " + component.GetType().Name);
        method.Invoke(component, null);
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;
        if (actor != null) Object.DestroyImmediate(actor);
    }

    [Test]
    public void Awake_SelectsDefaultMeleeStrategy() =>
        Assert.IsInstanceOf<MeleeAttackStrategy>(combat.CurrentStrategy);

    [TestCase(12f, 3f)]
    [TestCase(-12f, -3f)]
    [TestCase(0f, 0f)]
    public void Configure_ClampsPowerAndRange(float power, float range)
    {
        combat.Configure(power, range);
        Assert.AreEqual(Mathf.Max(0f, power), combat.AttackPower, 0.0001f);
        Assert.AreEqual(Mathf.Max(0.1f, range), combat.AttackRange, 0.0001f);
    }

    [TestCase(0f)]
    [TestCase(0.6f)]
    [TestCase(-1f)]
    public void ConfigureCooldown_ClampsMinimum(float cooldown)
    {
        combat.Configure(10f, 2f, cooldown);
        Assert.AreEqual(Mathf.Max(0.05f, cooldown), combat.AttackCooldown, 0.0001f);
    }

    [Test]
    public void SetStrategy_Null_DoesNotReplaceExisting()
    {
        var before = combat.CurrentStrategy;
        combat.SetStrategy(null);
        Assert.AreSame(before, combat.CurrentStrategy);
    }

    [Test]
    public void UseMeleeStrategy_SelectsMelee()
    {
        combat.UseMeleeStrategy();
        Assert.IsInstanceOf<MeleeAttackStrategy>(combat.CurrentStrategy);
    }

    [Test]
    public void InitialState_CanAttackAndHasNoPendingHit()
    {
        Assert.IsTrue(combat.CanAttack);
        Assert.IsFalse(combat.HasPendingAttack);
    }

    [Test]
    public void TryAttack_NullTarget_IsRejected() => Assert.IsFalse(combat.TryAttack(null));

    [Test]
    public void TryHeavyAttack_NullTarget_IsRejected() => Assert.IsFalse(combat.TryHeavyAttack(null));

    [Test]
    public void ResolveAnimatedHit_WithoutPendingAttack_IsRejected() =>
        Assert.IsFalse(combat.ResolveAnimatedHit(null));

    [Test]
    public void CancelPendingAttack_WithoutPendingAttack_IsSafe()
    {
        combat.CancelPendingAttack();
        Assert.IsFalse(combat.HasPendingAttack);
    }

    [Test]
    public void LightAnimatedAttack_BeginsWithoutTarget_AndConsumesStamina()
    {
        float before = stamina.CurrentStamina;
        int eventCount = 0;
        combat.AttackPerformed += _ => eventCount++;
        Assert.IsTrue(combat.TryBeginAnimatedAttack(false));
        Assert.IsTrue(combat.HasPendingAttack);
        Assert.AreEqual(before - 10f, stamina.CurrentStamina, 0.0001f);
        Assert.AreEqual(1, eventCount);
    }

    [Test]
    public void HeavyAnimatedAttack_BeginsWithoutTarget_AndConsumesStamina()
    {
        float before = stamina.CurrentStamina;
        int eventCount = 0;
        combat.HeavyAttackPerformed += _ => eventCount++;
        Assert.IsTrue(combat.TryBeginAnimatedAttack(true));
        Assert.AreEqual(before - 25f, stamina.CurrentStamina, 0.0001f);
        Assert.AreEqual(1, eventCount);
    }

    [Test]
    public void PendingAttack_PreventsSecondStart()
    {
        Assert.IsTrue(combat.TryBeginAnimatedAttack(false));
        Assert.IsFalse(combat.TryBeginAnimatedAttack(false));
        Assert.IsFalse(combat.CanAttack);
    }

    [Test]
    public void ResolveAnimatedHit_NullTarget_ConsumesPendingAttack()
    {
        Assert.IsTrue(combat.TryBeginAnimatedAttack(false));
        Assert.IsFalse(combat.ResolveAnimatedHit(null));
        Assert.IsFalse(combat.HasPendingAttack);
    }

    [Test]
    public void CancelPendingAttack_ClearsPendingFlag()
    {
        Assert.IsTrue(combat.TryBeginAnimatedAttack(false));
        combat.CancelPendingAttack();
        Assert.IsFalse(combat.HasPendingAttack);
    }

    [Test]
    public void IsTargetInRange_Null_IsFalse() => Assert.IsFalse(combat.IsTargetInRange(null));

    [Test]
    public void GetDistanceToTarget_Null_IsMaxFloat() =>
        Assert.AreEqual(float.MaxValue, combat.GetDistanceToTarget(null));

    [Test]
    public void DeadOwner_CannotAttack()
    {
        health.TakeDamage(1000f);
        Assert.IsFalse(combat.CanAttack);
        Assert.IsFalse(combat.TryBeginAnimatedAttack(false));
    }

    [Test]
    public void PausedGame_CannotAttack()
    {
        Time.timeScale = 0f;
        Assert.IsFalse(combat.CanAttack);
        Assert.IsFalse(combat.TryBeginAnimatedAttack(false));
    }

    [Test]
    public void ResetCooldown_DoesNotClearPendingHit()
    {
        Assert.IsTrue(combat.TryBeginAnimatedAttack(false));
        combat.ResetCooldown();
        Assert.IsTrue(combat.HasPendingAttack);
    }
}
