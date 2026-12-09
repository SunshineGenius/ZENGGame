using NUnit.Framework;
using UnityEngine;
using ZENGGame.GameSetup;
using ZENGGame.World;

// Factory and scene-facing generator tests; intentionally avoid building a full NavMesh.
public class MapSceneCoverageTests
{
    private GameObject root;
    private GameObject floorPrefab;
    private GameObject wallPrefab;
    private MapObjectFactory factory;
    private GridMapGenerator generator;

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("MapCoverageRoot");
        factory = root.AddComponent<MapObjectFactory>();
        generator = root.AddComponent<GridMapGenerator>();
    }

    [TearDown]
    public void TearDown()
    {
        if (root != null) Object.DestroyImmediate(root);
        if (floorPrefab != null) Object.DestroyImmediate(floorPrefab);
        if (wallPrefab != null) Object.DestroyImmediate(wallPrefab);
    }

    [Test]
    public void Factory_Unconfigured_IsNotReady() => Assert.IsFalse(factory.IsConfigured);

    [Test]
    public void Factory_MissingFloor_ReturnsNull() => Assert.IsNull(factory.CreateFloor(0, 0, root.transform));

    [Test]
    public void Factory_MissingWall_ReturnsNull() => Assert.IsNull(factory.CreateWall(0, 0, root.transform));

    [Test]
    public void Factory_Configured_CreatesCorrectGridPositions()
    {
        floorPrefab = new GameObject("FloorPrototype");
        wallPrefab = new GameObject("WallPrototype");
        // Serialized fields are normally assigned in Unity Inspector.
        SetPrivate(factory, "floorPrefab", floorPrefab);
        SetPrivate(factory, "wallPrefab", wallPrefab);
        SetPrivate(factory, "tileSize", 2f);
        Assert.IsTrue(factory.IsConfigured);
        Assert.AreEqual(2f, factory.TileSize, 0.0001f);
        var floor = factory.CreateFloor(3, 4, root.transform);
        var wall = factory.CreateWall(5, 6, root.transform);
        try
        {
            Assert.NotNull(floor);
            Assert.NotNull(wall);
            Assert.AreEqual(new Vector3(6f, 0f, 8f), floor.transform.localPosition);
            Assert.AreEqual(new Vector3(10f, 0f, 12f), wall.transform.localPosition);
            Assert.AreEqual(Quaternion.identity, floor.transform.localRotation);
        }
        finally
        {
            if (floor != null) Object.DestroyImmediate(floor);
            if (wall != null) Object.DestroyImmediate(wall);
        }
    }

    [Test]
    public void Generator_InitiallyHasNoMap()
    {
        Assert.IsNull(generator.CurrentMap);
        Assert.AreEqual(root.transform.position, generator.GetPlayerSpawnPosition());
    }

    [Test]
    public void Generator_ClearWhenEmpty_IsSafe()
    {
        generator.Clear();
        Assert.IsNull(generator.CurrentMap);
    }

    [Test]
    public void Generator_ConfigureDifficulty_StoresMapSettings()
    {
        var difficulty = ScriptableObject.CreateInstance<DifficultyDefinition>();
        try
        {
            difficulty.mapWidth = 64;
            difficulty.mapHeight = 48;
            difficulty.bspSplitDepth = 3;
            SetPrivate(generator, "logDiagnostics", false);
            generator.ConfigureDifficulty(difficulty, false, 12345);
            var settings = GetPrivate(generator, "settings");
            Assert.NotNull(settings);
            Assert.AreEqual(64, ReadField<int>(settings, "width"));
            Assert.AreEqual(48, ReadField<int>(settings, "height"));
            Assert.AreEqual(3, ReadField<int>(settings, "maxSplitDepth"));
            Assert.AreEqual(3, ReadField<int>(settings, "corridorWidth"));
            Assert.IsFalse(ReadField<bool>(settings, "randomSeed"));
            Assert.AreEqual(12345, ReadField<int>(settings, "seed"));
        }
        finally { Object.DestroyImmediate(difficulty); }
    }

    private static object GetPrivate(object target, string name)
    {
        var field = target.GetType().GetField(name,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(field, "Missing production field: " + name);
        return field.GetValue(target);
    }

    private static void SetPrivate(object target, string name, object value)
    {
        var field = target.GetType().GetField(name,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(field, "Missing production field: " + name);
        field.SetValue(target, value);
    }

    private static T ReadField<T>(object target, string name)
    {
        var field = target.GetType().GetField(name,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(field, "Missing settings field: " + name);
        return (T)field.GetValue(target);
    }
}
