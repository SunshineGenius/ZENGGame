using NUnit.Framework;
using UnityEngine;
using ZENGGame.Equipment;
using ZENGGame.Inventory;

public class EquipmentComponentTests
{
    private GameObject actor;
    private InventoryComponent inventory;
    private EquipmentComponent equipment;
    private ItemDefinition sword, shield, other;

    [SetUp]
    public void SetUp()
    {
        actor = new GameObject("EquipmentTestActor");
        inventory = actor.AddComponent<InventoryComponent>();
        equipment = actor.AddComponent<EquipmentComponent>();
        sword = NewItem(EquipmentKind.Longsword, 5f, 2f);
        shield = NewItem(EquipmentKind.Shield, 0f, 0f);
        other = NewItem(EquipmentKind.None, 0f, 0f);
        // The original code subscribes in OnEnable, which is not guaranteed in EditMode.
        Invoke(equipment, "Awake");
        Invoke(equipment, "OnEnable");
    }

    private static ItemDefinition NewItem(EquipmentKind kind, float damage, float range)
    {
        var item = ScriptableObject.CreateInstance<ItemDefinition>();
        item.equipmentKind = kind;
        item.damageBonus = damage;
        item.rangeBonus = range;
        item.maxStack = 1;
        return item;
    }

    private static void Invoke(object instance, string methodName)
    {
        var method = instance.GetType().GetMethod(methodName,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(method);
        method.Invoke(instance, null);
    }

    [TearDown]
    public void TearDown()
    {
        if (equipment != null) Invoke(equipment, "OnDisable");
        if (actor != null) Object.DestroyImmediate(actor);
        if (sword != null) Object.DestroyImmediate(sword);
        if (shield != null) Object.DestroyImmediate(shield);
        if (other != null) Object.DestroyImmediate(other);
    }

    [Test] public void InitiallyEmpty_HasNoEquippedItems()
    {
        Assert.IsNull(equipment.RightHand);
        Assert.IsNull(equipment.LeftHand);
        Assert.IsFalse(equipment.HasShield);
        Assert.IsFalse(equipment.IsTwoHanded);
        Assert.AreEqual(0f, equipment.DamageBonus);
        Assert.AreEqual(0f, equipment.RangeBonus);
        Assert.AreEqual(1f, equipment.StanceMultiplier);
    }

    [Test] public void NullItem_CannotEquip() => Assert.IsFalse(equipment.Equip(null));
    [Test] public void UnownedSword_CannotEquip() => Assert.IsFalse(equipment.Equip(sword));
    [Test] public void UnownedShield_CannotEquip() => Assert.IsFalse(equipment.Equip(shield));
    [Test] public void UnrelatedItem_CannotEquip()
    {
        Assert.IsTrue(inventory.Add(other));
        Assert.IsFalse(equipment.Equip(other));
    }

    [Test] public void OwnedSword_EquipsAndExposesBonuses()
    {
        Assert.IsTrue(inventory.Add(sword));
        Assert.IsTrue(equipment.Equip(sword));
        Assert.AreSame(sword, equipment.RightHand);
        Assert.AreEqual(5f, equipment.DamageBonus);
        Assert.AreEqual(2f, equipment.RangeBonus);
    }

    [Test] public void OwnedShield_EquipsInLeftHand()
    {
        Assert.IsTrue(inventory.Add(shield));
        Assert.IsTrue(equipment.Equip(shield));
        Assert.AreSame(shield, equipment.LeftHand);
        Assert.IsTrue(equipment.HasShield);
    }

    [Test] public void EquippingUnchangedItem_SucceedsWithoutAnotherEvent()
    {
        inventory.Add(sword);
        int events = 0;
        equipment.EquipmentChanged += () => events++;
        Assert.IsTrue(equipment.Equip(sword));
        Assert.IsTrue(equipment.Equip(sword));
        Assert.AreEqual(1, events);
    }

    [Test] public void TwoHanded_RequiresSword()
    {
        Assert.IsFalse(equipment.ToggleTwoHanded());
        inventory.Add(sword);
        equipment.Equip(sword);
        Assert.IsTrue(equipment.ToggleTwoHanded());
        Assert.IsTrue(equipment.IsTwoHanded);
        Assert.Greater(equipment.StanceMultiplier, 1f);
        Assert.IsTrue(equipment.ToggleTwoHanded());
        Assert.IsFalse(equipment.IsTwoHanded);
    }

    [Test] public void Shield_PreventsTwoHandedStance()
    {
        inventory.Add(sword); inventory.Add(shield);
        equipment.Equip(sword); equipment.Equip(shield);
        Assert.IsFalse(equipment.ToggleTwoHanded());
    }

    [Test] public void EquippingShield_DisablesTwoHandedStance()
    {
        inventory.Add(sword); inventory.Add(shield);
        equipment.Equip(sword);
        Assert.IsTrue(equipment.ToggleTwoHanded());
        Assert.IsTrue(equipment.Equip(shield));
        Assert.IsFalse(equipment.IsTwoHanded);
    }

    [Test] public void UnequipRight_ClearsBonusesAndTwoHanded()
    {
        inventory.Add(sword);
        equipment.Equip(sword);
        equipment.ToggleTwoHanded();
        equipment.UnequipRight();
        Assert.IsNull(equipment.RightHand);
        Assert.IsFalse(equipment.IsTwoHanded);
        Assert.AreEqual(0f, equipment.DamageBonus);
    }

    [Test] public void UnequipLeft_RemovesShield()
    {
        inventory.Add(shield); equipment.Equip(shield);
        equipment.UnequipLeft();
        Assert.IsFalse(equipment.HasShield);
    }

    [Test] public void UnequipEmptySlots_IsSafe()
    {
        int events = 0;
        equipment.EquipmentChanged += () => events++;
        equipment.UnequipRight(); equipment.UnequipLeft();
        Assert.AreEqual(0, events);
    }

    [Test] public void RemovingOwnedSword_AutoUnequips()
    {
        inventory.Add(sword); equipment.Equip(sword);
        Assert.IsTrue(inventory.Remove(sword));
        Assert.IsNull(equipment.RightHand);
    }

    [Test] public void RemovingOwnedShield_AutoUnequips()
    {
        inventory.Add(shield); equipment.Equip(shield);
        Assert.IsTrue(inventory.Remove(shield));
        Assert.IsNull(equipment.LeftHand);
    }
}
