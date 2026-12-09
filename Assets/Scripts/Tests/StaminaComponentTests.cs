using NUnit.Framework;
using UnityEngine;
using ZENGGame.Character.Components;

public class StaminaComponentTests
{
    private GameObject obj;
    private StaminaComponent stamina;
    [SetUp] public void SetUp()
    {
        obj = new GameObject("StaminaUnitTest");
        stamina = obj.AddComponent<StaminaComponent>();
        stamina.RestoreFull();
    }
    [TearDown] public void TearDown() { Object.DestroyImmediate(obj); }

    [Test] public void StartsAtMaximum()
    {
        Assert.AreEqual(stamina.MaxStamina, stamina.CurrentStamina);
    }
    [TestCase(10f, 90f)] [TestCase(25f, 75f)] [TestCase(100f, 0f)]
    public void Consume_ValidAmounts(float amount, float expected)
    {
        Assert.IsTrue(stamina.Consume(amount));
        Assert.AreEqual(expected, stamina.CurrentStamina);
    }
    [Test] public void Consume_InsufficientStaminaIsAtomic()
    {
        Assert.IsFalse(stamina.Consume(101f));
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [Test] public void Consume_ExactlyRemainingSucceeds()
    {
        Assert.IsTrue(stamina.Consume(100f));
        Assert.IsTrue(stamina.HasEnough(0f));
        Assert.IsFalse(stamina.HasEnough(1f));
    }
    [TestCase(0f)] [TestCase(-20f)]
    public void Consume_NonpositiveAmountDoesNotDecreaseStamina(float amount)
    {
        Assert.IsTrue(stamina.Consume(amount));
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [Test] public void Restore_IncreasesCurrentStamina()
    {
        stamina.Consume(40f); stamina.Restore(15f);
        Assert.AreEqual(75f, stamina.CurrentStamina);
    }
    [Test] public void Restore_CannotExceedMaximum()
    {
        stamina.Consume(10f); stamina.Restore(100f);
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [TestCase(0f)] [TestCase(-10f)]
    public void Restore_NonpositiveAmountIsIgnored(float amount)
    {
        stamina.Consume(25f); stamina.Restore(amount);
        Assert.AreEqual(75f, stamina.CurrentStamina);
    }
    [Test] public void RestoreFull_ResetsAfterConsumption()
    {
        stamina.Consume(100f); stamina.RestoreFull();
        Assert.AreEqual(100f, stamina.CurrentStamina);
    }
    [Test] public void ConsecutiveConsumption_CalculatesCorrectly()
    {
        stamina.Consume(25f); stamina.Consume(25f);
        Assert.AreEqual(50f, stamina.CurrentStamina);
    }
    [Test] public void HasEnough_UsesGreaterThanOrEqual()
    {
        stamina.Consume(75f);
        Assert.IsTrue(stamina.HasEnough(25f));
        Assert.IsFalse(stamina.HasEnough(25.01f));
    }
}
