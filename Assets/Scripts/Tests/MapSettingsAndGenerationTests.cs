using System;
using NUnit.Framework;
using UnityEngine;
using ZENGGame.World.Generation;

public class MapSettingsAndGenerationTests
{
    private static MapGenerationSettings Settings(int width = 48, int height = 48, int depth = 3)
    {
        return new MapGenerationSettings { width = width, height = height,
            minRoomSize = 5, maxRoomSize = 10, maxSplitDepth = depth, corridorWidth = 2 };
    }
    [Test] public void Settings_DefaultValuesAreValid()
    {
        Assert.DoesNotThrow(() => new MapGenerationSettings().Validate());
    }
    [TestCase(15, 48)] [TestCase(48, 15)]
    public void Settings_RejectSmallMap(int width, int height)
    {
        Assert.Throws<ArgumentException>(() => Settings(width, height).Validate());
    }
    [TestCase(2, 10)] [TestCase(8, 7)]
    public void Settings_RejectInvalidRoomRanges(int min, int max)
    {
        var s = Settings(); s.minRoomSize = min; s.maxRoomSize = max;
        Assert.Throws<ArgumentException>(() => s.Validate());
    }
    [Test] public void Settings_RejectExcessivelyLargeRoom()
    {
        var s = Settings(); s.maxRoomSize = 47;
        Assert.Throws<ArgumentException>(() => s.Validate());
    }
    [TestCase(0)] [TestCase(5)]
    public void Settings_RejectCorridorWidthOutsideRange(int width)
    {
        var s = Settings(); s.corridorWidth = width;
        Assert.Throws<ArgumentException>(() => s.Validate());
    }
    [TestCase(-1)] [TestCase(9)]
    public void Settings_RejectSplitDepthOutsideRange(int depth)
    {
        var s = Settings(); s.maxSplitDepth = depth;
        Assert.Throws<ArgumentException>(() => s.Validate());
    }
    [Test] public void Generation_InvalidSettingsThrow()
    {
        var s = Settings(); s.width = 12;
        Assert.Throws<ArgumentException>(() => new BSPGenerationStrategy().Generate(s, 9));
    }
    [TestCase(7)] [TestCase(29)] [TestCase(12345)] [TestCase(54321)]
    public void Generation_MultipleSeedsProduceConnectedMaps(int seed)
    {
        var map = new BSPGenerationStrategy().Generate(Settings(), seed);
        Assert.Greater(map.Rooms.Count, 0);
        Assert.IsTrue(MapConnectivityValidator.AllRoomsReachable(map));
    }
    [TestCase(32, 32)] [TestCase(48, 48)] [TestCase(72, 72)]
    public void Generation_DifferentMapSizesRespectDimensions(int width, int height)
    {
        var map = new BSPGenerationStrategy().Generate(Settings(width, height), 50);
        Assert.AreEqual(width, map.Width);
        Assert.AreEqual(height, map.Height);
    }
    [Test] public void Generation_SameSeedProducesIdenticalFloorGrid()
    {
        var generator = new BSPGenerationStrategy(); var s = Settings();
        var a = generator.Generate(s, 4242); var b = generator.Generate(s, 4242);
        Assert.AreEqual(a.Rooms.Count, b.Rooms.Count);
        for (int x = 0; x < a.Width; x++)
            for (int y = 0; y < a.Height; y++)
                Assert.AreEqual(a.IsFloor(x, y), b.IsFloor(x, y), "Different floor at (" + x + "," + y + ")");
    }
    [Test] public void Generation_RoomsStayInsideMapBounds()
    {
        var map = new BSPGenerationStrategy().Generate(Settings(), 27);
        foreach (var room in map.Rooms)
        {
            Assert.GreaterOrEqual(room.Bounds.xMin, 0);
            Assert.GreaterOrEqual(room.Bounds.yMin, 0);
            Assert.LessOrEqual(room.Bounds.xMax, map.Width);
            Assert.LessOrEqual(room.Bounds.yMax, map.Height);
        }
    }
    [Test] public void Generation_RoomSizesMeetConfiguredBounds()
    {
        var s = Settings(); var map = new BSPGenerationStrategy().Generate(s, 19);
        foreach (var room in map.Rooms)
        {
            Assert.GreaterOrEqual(room.Bounds.width, s.minRoomSize);
            Assert.LessOrEqual(room.Bounds.width, s.maxRoomSize);
            Assert.GreaterOrEqual(room.Bounds.height, s.minRoomSize);
            Assert.LessOrEqual(room.Bounds.height, s.maxRoomSize);
        }
    }
    [Test] public void Generation_RoomInteriorsAreFloor()
    {
        var map = new BSPGenerationStrategy().Generate(Settings(), 33);
        foreach (var room in map.Rooms)
            for (int x = room.Bounds.xMin; x < room.Bounds.xMax; x++)
                for (int y = room.Bounds.yMin; y < room.Bounds.yMax; y++)
                    Assert.IsTrue(map.IsFloor(x, y), "Missing floor in room " + room.Id);
    }
    [Test] public void Generation_RoomsDoNotOverlap()
    {
        var map = new BSPGenerationStrategy().Generate(Settings(), 81);
        for (int i = 0; i < map.Rooms.Count; i++)
            for (int j = i + 1; j < map.Rooms.Count; j++)
            {
                var a = map.Rooms[i].Bounds; var b = map.Rooms[j].Bounds;
                bool overlaps = a.xMin < b.xMax && a.xMax > b.xMin && a.yMin < b.yMax && a.yMax > b.yMin;
                Assert.IsFalse(overlaps, "Rooms " + i + " and " + j + " overlap");
            }
    }
    [Test] public void Generation_GraphHasTreeEdgeCount()
    {
        var map = new BSPGenerationStrategy().Generate(Settings(), 50);
        Assert.IsNotNull(map.Graph);
        Assert.AreEqual(map.Rooms.Count - 1, map.Graph.Edges.Count);
    }
    [Test] public void Generation_DepthZeroProducesOneRoom()
    {
        var map = new BSPGenerationStrategy().Generate(Settings(48, 48, 0), 111);
        Assert.AreEqual(1, map.Rooms.Count);
        Assert.AreEqual(0, map.Graph.Edges.Count);
    }
}
