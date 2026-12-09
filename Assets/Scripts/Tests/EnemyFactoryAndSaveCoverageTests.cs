using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZENGGame.World;
using ZENGGame.Save;

public class EnemyFactoryAndSaveCoverageTests
{
    private GameObject root;
    private EnemyFactory factory;
    private SaveSystem saver;
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    [SetUp]
    public void SetUp()
    {
        root = new GameObject("FactoryAndSaveTests");
        root.SetActive(false);
        factory = root.AddComponent<EnemyFactory>();
        saver = root.AddComponent<SaveSystem>();
    }
    [TearDown]
    public void TearDown()
    {
        if (root != null) Object.DestroyImmediate(root);
    }
    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(5)]
    public void Factory_WithoutPrefabs_RejectsInvalidIndex(int index)
    {
        LogAssert.Expect(LogType.Warning,"EnemyFactory: Invalid enemy prefab index.");
        Assert.IsNull(factory.Create(index,Vector3.zero));
    }
    [Test]
    public void Factory_EmptyArray_RejectsIndex()
    {
        var f=typeof(EnemyFactory).GetField("enemyPrefabs",Flags);
        f.SetValue(factory,new ZENGGame.Character.Creature[0]);
        LogAssert.Expect(LogType.Warning,"EnemyFactory: Invalid enemy prefab index.");
        Assert.IsNull(factory.Create(0,Vector3.zero));
    }
    [Test]
    public void Factory_CanUpdatePlayerTarget()
    {
        factory.SetPlayerTarget(root.transform);
        var f=typeof(EnemyFactory).GetField("playerTarget",Flags);
        Assert.AreSame(root.transform,f.GetValue(factory));
    }
    [Test]
    public void Factory_ClearEmptyCollection_DoesNotThrow()
    {
        Assert.DoesNotThrow(()=>factory.ClearSpawnedEnemies());
    }
    [Test]
    public void SaveWithoutPlayer_DoesNotCreateFile()
    {
        var fileName="unit-test-nonexistent-"+System.Guid.NewGuid().ToString("N")+".json";
        typeof(SaveSystem).GetField("fileName",Flags).SetValue(saver,fileName);
        Assert.DoesNotThrow(()=>saver.SaveGame());
        Assert.False(System.IO.File.Exists(saver.SavePath));
        Assert.DoesNotThrow(()=>saver.LoadGame());
    }
    [Test]
    public void SavePath_ContainsConfiguredFilename()
    {
        typeof(SaveSystem).GetField("fileName",Flags).SetValue(saver,"unit-save-test.json");
        Assert.AreEqual("unit-save-test.json",System.IO.Path.GetFileName(saver.SavePath));
    }
}
