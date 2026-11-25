using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.AI;
using ZENGGame.AI.States;
using ZENGGame.Inventory;
using ZENGGame.World.Generation;

/// <summary>
/// Focused Edit Mode unit tests for the thesis.
/// Add to an Editor-only Test Assembly that references ZENGGame.Runtime.
/// </summary>
public class CoreUnitTests
{
    private sealed class CountingState : IEnemyState
    {
        public int EnterCount { get; private set; }
        public int TickCount { get; private set; }
        public int ExitCount { get; private set; }

        public void Enter() { EnterCount++; }
        public void Tick() { TickCount++; }
        public void Exit() { ExitCount++; }
    }

    private static MapGenerationSettings CreateMapSettings()
    {
        return new MapGenerationSettings
        {
            width = 48,
            height = 48,
            minRoomSize = 5,
            maxRoomSize = 10,
            maxSplitDepth = 3,
            corridorWidth = 3,
            randomSeed = false
        };
    }

    // UT-01: FSM lifecycle and current-state reference.
    [Test]
    public void FSM_ChangesStateAndCallsLifecycleMethods()
    {
        var machine = new EnemyStateMachine();
        var first = new CountingState();
        var second = new CountingState();

        machine.ChangeState(first);
        machine.Tick();
        machine.ChangeState(second);
        machine.Tick();

        Assert.AreEqual(1, first.EnterCount, "The first state must be entered once.");
        Assert.AreEqual(1, first.TickCount, "The first state must be updated once.");
        Assert.AreEqual(1, first.ExitCount, "The first state must be exited once.");
        Assert.AreEqual(1, second.EnterCount, "The second state must be entered once.");
        Assert.AreEqual(1, second.TickCount, "The second state must be updated once.");
        Assert.AreEqual(0, second.ExitCount, "The current state must not be exited yet.");
        Assert.AreSame(second, machine.CurrentState);
    }

    // UT-02: same BSP parameters and same seed -> same logical map.
    [Test]
    public void BSP_SameSeedProducesSameLayout()
    {
        var generator = new BSPGenerationStrategy();
        var settings = CreateMapSettings();

        MapData first = generator.Generate(settings, 12345);
        MapData second = generator.Generate(settings, 12345);

        Assert.IsNotNull(first);
        Assert.IsNotNull(second);
        Assert.Greater(first.Rooms.Count, 0, "The map must contain at least one room.");
        Assert.AreEqual(first.Rooms.Count, second.Rooms.Count);
        Assert.AreEqual(first.Width, second.Width);
        Assert.AreEqual(first.Height, second.Height);

        for (int x = 0; x < first.Width; x++)
        {
            for (int y = 0; y < first.Height; y++)
            {
                Assert.AreEqual(first.IsFloor(x, y), second.IsFloor(x, y),
                    $"Different floor cells at ({x}, {y}).");
            }
        }
    }

    // UT-03: generated room centers must be connected by traversable floor cells.
    [Test]
    public void BSP_GeneratedRoomsAreReachable()
    {
        var settings = CreateMapSettings();
        var generator = new BSPGenerationStrategy();
        MapData map = generator.Generate(settings, 54321);

        Assert.Greater(map.Rooms.Count, 0);
        Assert.IsTrue(MapConnectivityValidator.AllRoomsReachable(map),
            "All generated rooms should be reachable by BFS.");
    }

    // UT-04: BFS must reject two rooms with no connecting floor corridor.
    [Test]
    public void Connectivity_RejectsDisconnectedRooms()
    {
        var map = new MapData(24, 24, 1);
        var roomA = new RoomData(0, new RectInt(2, 2, 3, 3));
        var roomB = new RoomData(1, new RectInt(14, 14, 3, 3));

        map.AddRoom(roomA);
        map.AddRoom(roomB);
        map.SetFloor(roomA.Center.x, roomA.Center.y);
        map.SetFloor(roomB.Center.x, roomB.Center.y);

        Assert.IsFalse(MapConnectivityValidator.AllRoomsReachable(map),
            "Disconnected room centers must not be accepted.");
    }

    // UT-05: 20 single-stack items fill the inventory; the 21st must be rejected.
    [Test]
    public void Inventory_RejectsItemWhenCapacityIsFull()
    {
        var go = new GameObject("InventoryTestObject");
        var item = ScriptableObject.CreateInstance<ItemDefinition>();

        try
        {
            item.displayName = "Unit Test Item";
            item.maxStack = 1;

            var inventory = go.AddComponent<InventoryComponent>();
            Assert.AreEqual(20, inventory.Capacity,
                "The default inventory capacity is expected to be 20 slots.");

            for (int i = 0; i < inventory.Capacity; i++)
                Assert.IsTrue(inventory.Add(item), $"Adding item {i + 1} should succeed.");

            Assert.AreEqual(20, inventory.Slots.Count);
            Assert.AreEqual(20, inventory.GetItemCount(item));

            // The production code intentionally logs a warning on overflow.
            // Expect this warning so Unity Test Framework does not treat it as an unexpected log.
            LogAssert.Expect(LogType.Warning,
                "Inventory is full. Cannot add 1 x Unit Test Item.");
            Assert.IsFalse(inventory.Add(item));

            Assert.AreEqual(20, inventory.Slots.Count,
                "Rejected addition must not create a new slot.");
            Assert.AreEqual(20, inventory.GetItemCount(item),
                "Rejected addition must not change item counts.");
        }
        finally
        {
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(item);
        }
    }

    // UT-06: the inventory must reject a batch that cannot fit, without partial writes.
    [Test]
    public void Inventory_FailedBatchDoesNotPartiallyAddItems()
    {
        var go = new GameObject("InventoryAtomicTestObject");
        var item = ScriptableObject.CreateInstance<ItemDefinition>();

        try
        {
            item.displayName = "Unit Test Item";
            item.maxStack = 1;

            var inventory = go.AddComponent<InventoryComponent>();
            for (int i = 0; i < 19; i++)
                Assert.IsTrue(inventory.Add(item));

            LogAssert.Expect(LogType.Warning,
                "Inventory is full. Cannot add 2 x Unit Test Item.");
            Assert.IsFalse(inventory.Add(item, 2));

            Assert.AreEqual(19, inventory.Slots.Count);
            Assert.AreEqual(19, inventory.GetItemCount(item));
        }
        finally
        {
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(item);
        }
    }
}
