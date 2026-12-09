using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.Inventory;

public class InventoryComponentTests
{
    private GameObject obj;
    private InventoryComponent inventory;
    private ItemDefinition item;
    private ItemDefinition other;
    [SetUp] public void SetUp()
    {
        obj = new GameObject("InventoryUnitTest");
        inventory = obj.AddComponent<InventoryComponent>();
        item = ScriptableObject.CreateInstance<ItemDefinition>();
        item.displayName = "TestPotion"; item.maxStack = 5;
        other = ScriptableObject.CreateInstance<ItemDefinition>();
        other.displayName = "OtherItem"; other.maxStack = 1;
    }
    [TearDown] public void TearDown()
    {
        Object.DestroyImmediate(obj);
        Object.DestroyImmediate(item);
        Object.DestroyImmediate(other);
    }
    [Test] public void NewInventory_IsEmpty()
    {
        Assert.AreEqual(0, inventory.Slots.Count);
        Assert.AreEqual(0, inventory.GetItemCount(item));
    }
    [Test] public void Add_OneItemSucceeds()
    {
        Assert.IsTrue(inventory.Add(item));
        Assert.AreEqual(1, inventory.GetItemCount(item));
    }
    [Test] public void Add_NullIsRejected()
    {
        Assert.IsFalse(inventory.Add(null));
    }
    [TestCase(0)] [TestCase(-2)]
    public void Add_NonpositiveQuantityIsRejected(int quantity)
    {
        Assert.IsFalse(inventory.Add(item, quantity));
        Assert.AreEqual(0, inventory.Slots.Count);
    }
    [Test] public void Add_FillsExistingStackBeforeNewStack()
    {
        inventory.Add(item, 3); inventory.Add(item, 4);
        Assert.AreEqual(2, inventory.Slots.Count);
        Assert.AreEqual(5, inventory.Slots[0].quantity);
        Assert.AreEqual(2, inventory.Slots[1].quantity);
    }
    [Test] public void Add_ExactlyOneStackUsesOneSlot()
    {
        inventory.Add(item, 5);
        Assert.AreEqual(1, inventory.Slots.Count);
        Assert.AreEqual(5, inventory.Slots[0].quantity);
    }
    [Test] public void Add_FullInventoryRejectsAdditionalItem()
    {
        Assert.IsTrue(inventory.Add(other, inventory.Capacity));
        LogAssert.Expect(LogType.Warning, "Inventory is full. Cannot add 1 x OtherItem.");
        Assert.IsFalse(inventory.Add(other));
        Assert.AreEqual(inventory.Capacity, inventory.Slots.Count);
    }
    [Test] public void Add_OverflowBatchIsAtomic()
    {
        Assert.IsTrue(inventory.Add(other, inventory.Capacity - 1));
        LogAssert.Expect(LogType.Warning, "Inventory is full. Cannot add 2 x OtherItem.");
        Assert.IsFalse(inventory.Add(other, 2));
        Assert.AreEqual(inventory.Capacity - 1, inventory.GetItemCount(other));
    }
    [Test] public void DifferentItems_DoNotShareStacks()
    {
        inventory.Add(item); inventory.Add(other);
        Assert.AreEqual(2, inventory.Slots.Count);
        Assert.AreEqual(1, inventory.GetItemCount(item));
        Assert.AreEqual(1, inventory.GetItemCount(other));
    }
    [Test] public void Remove_ExistingItemDecreasesCount()
    {
        inventory.Add(item, 5);
        Assert.IsTrue(inventory.Remove(item, 2));
        Assert.AreEqual(3, inventory.GetItemCount(item));
    }
    [Test] public void Remove_LastUnitRemovesSlot()
    {
        inventory.Add(item);
        Assert.IsTrue(inventory.Remove(item));
        Assert.AreEqual(0, inventory.Slots.Count);
    }
    [Test] public void Remove_OverMultipleStacksWorks()
    {
        inventory.Add(item, 9);
        Assert.IsTrue(inventory.Remove(item, 7));
        Assert.AreEqual(2, inventory.GetItemCount(item));
    }
    [Test] public void Remove_TooManyItemsDoesNotMutateInventory()
    {
        inventory.Add(item, 3);
        Assert.IsFalse(inventory.Remove(item, 4));
        Assert.AreEqual(3, inventory.GetItemCount(item));
    }
    [Test] public void Remove_NullIsRejected()
    {
        Assert.IsFalse(inventory.Remove(null));
    }
    [TestCase(0)] [TestCase(-1)]
    public void Remove_NonpositiveQuantityIsRejected(int quantity)
    {
        inventory.Add(item);
        Assert.IsFalse(inventory.Remove(item, quantity));
    }
    [Test] public void HasItem_ChecksAmountAndIdentity()
    {
        inventory.Add(item, 3);
        Assert.IsTrue(inventory.HasItem(item, 3));
        Assert.IsFalse(inventory.HasItem(item, 4));
        Assert.IsFalse(inventory.HasItem(other));
    }
    [Test] public void Events_AreRaisedOnSuccessfulMutationsOnly()
    {
        int events = 0;
        inventory.InventoryChanged += () => events++;
        inventory.Add(item, 2);
        inventory.Remove(item);
        inventory.Remove(item, 200);
        Assert.AreEqual(2, events);
    }
}
