using NUnit.Framework;
using UnityEngine;
using ZENGGame.AI;
using UnityEngine.AI;

public class PatrolAndNavigationCoverageTests
{
    private GameObject root;
    private PatrolRoute route;
    private NavigationAgent navigation;
    [SetUp]
    public void SetUp()
    {
        root = new GameObject("PatrolTests");
        route = root.AddComponent<PatrolRoute>();
    }
    [TearDown]
    public void TearDown()
    {
        if (route != null && route.HasPoints && route.GetCurrentPoint() != null)
        {
            Transform runtime = route.GetCurrentPoint().parent;
            if (runtime != null && runtime.name == "RuntimePatrolPoints") Object.DestroyImmediate(runtime.gameObject);
        }
        if (root != null) Object.DestroyImmediate(root);
    }
    [Test]
    public void Route_InitiallyHasNoPoints()
    {
        Assert.IsFalse(route.HasPoints);
        Assert.IsNull(route.GetCurrentPoint());
        Assert.IsNull(route.GetNextPoint());
    }
    [Test]
    public void Route_NullArray_LeavesNoPoints()
    {
        route.SetRuntimePoints(null);
        Assert.IsFalse(route.HasPoints);
        Assert.IsNull(route.GetCurrentPoint());
    }
    [Test]
    public void Route_EmptyArray_LeavesNoPoints()
    {
        route.SetRuntimePoints(new Vector3[0]);
        Assert.IsFalse(route.HasPoints);
        Assert.IsNull(route.GetNextPoint());
    }
    [Test]
    public void Route_OnePoint_NextWrapsToSamePoint()
    {
        route.SetRuntimePoints(new[]{ new Vector3(2f,0f,3f) });
        Assert.IsTrue(route.HasPoints);
        Assert.AreEqual(new Vector3(2f,0f,3f), route.GetCurrentPoint().position);
        Assert.AreSame(route.GetCurrentPoint(), route.GetNextPoint());
    }
    [Test]
    public void Route_ThreePoints_AdvancesAndWraps()
    {
        route.SetRuntimePoints(new[]{ Vector3.zero, Vector3.right, Vector3.forward });
        Assert.AreEqual(Vector3.zero, route.GetCurrentPoint().position);
        Assert.AreEqual(Vector3.right, route.GetNextPoint().position);
        Assert.AreEqual(Vector3.forward, route.GetNextPoint().position);
        Assert.AreEqual(Vector3.zero, route.GetNextPoint().position);
    }
    [Test]
    public void Route_NextPointUpdatesCurrentPoint()
    {
        route.SetRuntimePoints(new[]{ Vector3.zero, Vector3.right });
        Transform next = route.GetNextPoint();
        Assert.AreSame(next, route.GetCurrentPoint());
    }
    [Test]
    public void Navigation_WithoutBakedNavMesh_IsNotReady()
    {
        navigation = root.AddComponent<NavigationAgent>();
        navigation.Configure();
        Assert.IsFalse(navigation.IsReady);
        Assert.IsFalse(navigation.HasArrived);
    }
    [Test]
    public void Navigation_WithoutBakedNavMesh_RejectsMovement()
    {
        navigation = root.AddComponent<NavigationAgent>();
        navigation.Configure();
        Assert.IsFalse(navigation.MoveTo(new Vector3(10f,0f,10f)));
        Assert.IsFalse(navigation.TryWarp(Vector3.zero));
        navigation.Stop();
        Assert.IsFalse(navigation.HasArrived);
    }
}
