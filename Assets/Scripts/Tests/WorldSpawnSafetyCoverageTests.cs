using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.World;
using ZENGGame.World.Generation;

// Real validation of spawn preconditions, settings, and failure paths.
public class WorldSpawnSafetyCoverageTests
{
    private const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
    private GameObject root;
    private static void Set(object obj, string field, object value)
    {
        var f = obj.GetType().GetField(field, F);
        Assert.NotNull(f, field);
        f.SetValue(obj, value);
    }
    private static object Get(object obj, string field)
    {
        var f = obj.GetType().GetField(field, F);
        Assert.NotNull(f, field);
        return f.GetValue(obj);
    }
    [SetUp] public void Setup() { root = new GameObject("WorldSpawnSafety"); root.SetActive(false); }
    [TearDown] public void Cleanup() { if(root != null) UnityEngine.Object.DestroyImmediate(root); }
    [TestCase(-4,0)]
    [TestCase(0,0)]
    [TestCase(1,1)]
    [TestCase(4,4)]
    [TestCase(15,15)]
    public void SpawnManager_ConfigureEnemyCount_ClampsNegative(int count,int expected)
    {
        var spawn = root.AddComponent<SpawnManager>();
        spawn.ConfigureEnemyCount(count);
        Assert.AreEqual(expected,spawn.EnemiesToSpawn);
    }
    [Test]
    public void SpawnManager_WithNoFactory_WarnsAndReturns()
    {
        var spawn = root.AddComponent<SpawnManager>();
        LogAssert.Expect(LogType.Warning,"SpawnManager: EnemyFactory is missing.");
        spawn.SpawnAll();
    }
    [Test]
    public void SpawnManager_WithFactoryButNoMapOrPoints_WarnsAndReturns()
    {
        root.AddComponent<EnemyFactory>();
        var spawn = root.AddComponent<SpawnManager>();
        LogAssert.Expect(LogType.Warning,"SpawnManager: no generated map or manual spawn points.");
        spawn.SpawnAll();
    }
    [Test]
    public void SpawnManager_SpawnFromMap_NullMapWarns()
    {
        var spawn = root.AddComponent<SpawnManager>();
        LogAssert.Expect(LogType.Warning,"SpawnManager: missing factory, generator, or map.");
        spawn.SpawnFromMap(null);
    }
    [Test]
    public void SpawnManager_SpawnFromMap_NoGeneratorWarns()
    {
        root.AddComponent<EnemyFactory>();
        var spawn = root.AddComponent<SpawnManager>();
        LogAssert.Expect(LogType.Warning,"SpawnManager: missing factory, generator, or map.");
        spawn.SpawnFromMap(new MapData(12,12,1));
    }
    [Test]
    public void SpawnManager_SpawnFromMap_NoEnemies_NoSpawns()
    {
        root.AddComponent<MapObjectFactory>();
        root.AddComponent<GridMapGenerator>();
        root.AddComponent<EnemyFactory>();
        var spawn = root.AddComponent<SpawnManager>();
        spawn.ConfigureEnemyCount(0);
        LogAssert.Expect(LogType.Log,"SpawnManager: difficulty requests zero enemies.");
        spawn.SpawnFromMap(new MapData(12,12,1));
    }
    [Test]
    public void SpawnManager_SpawnFromMap_ZeroRooms_RejectsMap()
    {
        root.AddComponent<MapObjectFactory>();
        root.AddComponent<GridMapGenerator>();
        root.AddComponent<EnemyFactory>();
        var spawn = root.AddComponent<SpawnManager>();
        LogAssert.Expect(LogType.Warning,"SpawnManager: not enough BSP rooms.");
        spawn.SpawnFromMap(new MapData(12,12,1));
    }
    [Test]
    public void SpawnManager_Validate_EnforcesMinima()
    {
        var spawn = root.AddComponent<SpawnManager>();
        Set(spawn,"enemiesToSpawn",-3);
        Set(spawn,"maxCandidatesPerRoom",0);
        Set(spawn,"candidateCellStep",0);
        Set(spawn,"minEnemySeparation",0f);
        var validate = typeof(SpawnManager).GetMethod("OnValidate",F);
        Assert.NotNull(validate);
        validate.Invoke(spawn,null);
        Assert.AreEqual(0,spawn.EnemiesToSpawn);
        Assert.GreaterOrEqual((int)Get(spawn,"maxCandidatesPerRoom"),1);
        Assert.GreaterOrEqual((int)Get(spawn,"candidateCellStep"),1);
        Assert.GreaterOrEqual((float)Get(spawn,"minEnemySeparation"),0.1f);
    }
    [TestCase(-5,false,0)]
    [TestCase(0,true,0)]
    [TestCase(7,false,7)]
    public void PickupSpawner_ConfigureMission_ClampsCount(int requested,bool altar,int expected)
    {
        var spawner = root.AddComponent<MapPickupSpawner>();
        spawner.ConfigureMissionSpawns(requested,altar);
        Assert.AreEqual(expected,(int)Get(spawner,"pickupCount"));
        Assert.AreEqual(altar,(bool)Get(spawner,"spawnAltar"));
    }
    [Test]
    public void PickupSpawner_NullMap_DoesNothing()
    {
        var spawner = root.AddComponent<MapPickupSpawner>();
        var m = typeof(MapPickupSpawner).GetMethod("OnMapGenerated",F);
        Assert.NotNull(m);
        Assert.DoesNotThrow(()=>m.Invoke(spawner,new object[]{null}));
    }
    [Test]
    public void PickupSpawner_MapWithoutGenerator_DoesNothing()
    {
        var spawner = root.AddComponent<MapPickupSpawner>();
        var m = typeof(MapPickupSpawner).GetMethod("OnMapGenerated",F);
        Assert.DoesNotThrow(()=>m.Invoke(spawner,new object[]{new MapData(12,12,3)}));
    }
    [Test]
    public void Factory_NotConfigured_ReturnsFalse()
    {
        var factory = root.AddComponent<MapObjectFactory>();
        Assert.IsFalse(factory.IsConfigured);
    }
    [Test]
    public void Factory_CreateWithoutPrefab_ReturnsNull()
    {
        var factory = root.AddComponent<MapObjectFactory>();
        Assert.IsNull(factory.CreateFloor(0,0,root.transform));
        Assert.IsNull(factory.CreateWall(0,0,root.transform));
    }
}