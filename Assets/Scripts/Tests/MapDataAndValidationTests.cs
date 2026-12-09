using NUnit.Framework;
using UnityEngine;
using ZENGGame.World.Generation;

public class MapDataAndValidationTests
{
    [TestCase(0, 0, true)]
    [TestCase(9, 9, true)]
    [TestCase(-1, 4, false)]
    [TestCase(10, 4, false)]
    [TestCase(3, 10, false)]
    public void MapData_InBoundsChecksCoordinates(int x, int y, bool expected)
    {
        var map = new MapData(10, 10, 7);
        Assert.AreEqual(expected, map.InBounds(x, y));
    }
    [Test] public void MapData_InitiallyContainsNoFloor()
    {
        var map = new MapData(10, 10, 7);
        Assert.IsFalse(map.IsFloor(3, 3));
        Assert.AreEqual(7, map.Seed);
    }
    [Test] public void MapData_SetFloorMarksGridCell()
    {
        var map = new MapData(10, 10, 7);
        map.SetFloor(4, 5);
        Assert.IsTrue(map.IsFloor(4, 5));
        Assert.IsFalse(map.IsFloor(5, 4));
    }
    [Test] public void MapData_OutOfBoundsSetFloorDoesNotThrow()
    {
        var map = new MapData(10, 10, 7);
        Assert.DoesNotThrow(() => map.SetFloor(-1, 999));
        Assert.IsFalse(map.IsFloor(-1, 999));
    }
    [Test] public void RoomData_CenterUsesIntegerFloorDivision()
    {
        var room = new RoomData(3, new RectInt(2, 3, 5, 7));
        Assert.AreEqual(new Vector2Int(4, 6), room.Center);
        Assert.AreEqual(3, room.Id);
    }
    [Test] public void RoomGraph_ConnectAddsEdge()
    {
        var graph = new RoomGraph();
        graph.Connect(new RoomData(1, new RectInt()), new RoomData(2, new RectInt()));
        Assert.AreEqual(1, graph.Edges.Count);
        Assert.AreEqual(1, graph.Edges[0].A);
        Assert.AreEqual(2, graph.Edges[0].B);
    }
    [Test] public void RoomGraph_SameIdDoesNotConnect()
    {
        var graph = new RoomGraph();
        graph.Connect(new RoomData(3, new RectInt()), new RoomData(3, new RectInt()));
        Assert.AreEqual(0, graph.Edges.Count);
    }
    [Test] public void RoomGraph_NullEndpointDoesNotConnect()
    {
        var graph = new RoomGraph();
        graph.Connect(null, new RoomData(3, new RectInt()));
        Assert.AreEqual(0, graph.Edges.Count);
    }
    [Test] public void BSPNode_InitialNodeIsLeaf()
    {
        var node = new BSPNode(new RectInt(0, 0, 10, 10));
        Assert.IsTrue(node.IsLeaf);
    }
    [Test] public void BSPNode_SetChildrenMarksInternalNode()
    {
        var node = new BSPNode(new RectInt(0, 0, 10, 10));
        node.SetChildren(new BSPNode(new RectInt()), new BSPNode(new RectInt()));
        Assert.IsFalse(node.IsLeaf);
    }
    [Test] public void Connectivity_NullMapFails()
    {
        Assert.IsFalse(MapConnectivityValidator.AllRoomsReachable(null));
    }
    [Test] public void Connectivity_EmptyMapFails()
    {
        Assert.IsFalse(MapConnectivityValidator.AllRoomsReachable(new MapData(12, 12, 1)));
    }
    [Test] public void Connectivity_RoomCenterWithoutFloorFails()
    {
        var map = new MapData(12, 12, 1);
        map.AddRoom(new RoomData(0, new RectInt(2, 2, 3, 3)));
        Assert.IsFalse(MapConnectivityValidator.AllRoomsReachable(map));
    }
    [Test] public void Connectivity_OneAccessibleRoomSucceeds()
    {
        var map = new MapData(12, 12, 1);
        var room = new RoomData(0, new RectInt(2, 2, 3, 3));
        map.AddRoom(room); map.SetFloor(room.Center.x, room.Center.y);
        Assert.IsTrue(MapConnectivityValidator.AllRoomsReachable(map));
    }
    [Test] public void Connectivity_AdjacentRoomCentersConnectedViaFloor()
    {
        var map = new MapData(12, 12, 1);
        var a = new RoomData(0, new RectInt(1, 1, 3, 3));
        var b = new RoomData(1, new RectInt(6, 1, 3, 3));
        map.AddRoom(a); map.AddRoom(b);
        for (int x = a.Center.x; x <= b.Center.x; x++) map.SetFloor(x, a.Center.y);
        Assert.IsTrue(MapConnectivityValidator.AllRoomsReachable(map));
    }
    [Test] public void Connectivity_DiagonalOnlyPathIsNotConnected()
    {
        var map = new MapData(12, 12, 1);
        var a = new RoomData(0, new RectInt(1, 1, 3, 3));
        var b = new RoomData(1, new RectInt(5, 5, 3, 3));
        map.AddRoom(a); map.AddRoom(b);
        for (int i = 2; i <= 6; i++) map.SetFloor(i, i);
        Assert.IsFalse(MapConnectivityValidator.AllRoomsReachable(map));
    }
}
