using NUnit.Framework;
using UnityEngine;
using ZENGGame.AI;
using ZENGGame.Character.Components;
using System.Reflection;

// Deterministic geometry checks: obstacleMask=0 deliberately isolates sensing geometry.
public class PerceptionAndDetectionCoverageTests
{
    private GameObject observer;
    private GameObject target;
    private PerceptionSensor sensor;
    private DetectionComponent detection;
    private static readonly BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    private static void Set(object obj, string name, object value)
    {
        FieldInfo f = obj.GetType().GetField(name, Fields);
        Assert.NotNull(f, "Field not found: " + name);
        f.SetValue(obj, value);
    }
    [SetUp]
    public void SetUp()
    {
        observer = new GameObject("SensorObserver");
        target = new GameObject("SensorTarget");
        sensor = observer.AddComponent<PerceptionSensor>();
        detection = observer.AddComponent<DetectionComponent>();
        observer.transform.position = Vector3.zero;
        observer.transform.rotation = Quaternion.identity;
        Set(sensor, "obstacleMask", (LayerMask)0);
        Set(detection, "obstacleMask", (LayerMask)0);
        Set(sensor, "sightRange", 12f);
        Set(sensor, "attackRange", 2f);
        Set(sensor, "fieldOfView", 120f);
        Set(detection, "detectionRange", 12f);
        Set(detection, "fieldOfView", 120f);
    }
    [TearDown]
    public void TearDown()
    {
        if (target != null) Object.DestroyImmediate(target);
        if (observer != null) Object.DestroyImmediate(observer);
    }
    [Test]
    public void Sensor_NoTarget_IsNotVisibleOrAttackable()
    {
        Assert.IsNull(sensor.Target);
        Assert.IsTrue(float.IsPositiveInfinity(sensor.DistanceToTarget));
        Assert.IsFalse(sensor.IsInAttackRange);
        Assert.IsFalse(sensor.CanSeeTarget());
    }
    [TestCase(1f,true)]
    [TestCase(2f,true)]
    [TestCase(3f,false)]
    [TestCase(13f,false)]
    public void Sensor_AttackRange_IsGeometricallyCorrect(float distance, bool expected)
    {
        target.transform.position = Vector3.forward * distance;
        sensor.SetTarget(target.transform);
        Assert.AreEqual(expected, sensor.IsInAttackRange);
        Assert.AreEqual(distance, sensor.DistanceToTarget, 0.0001f);
    }
    [TestCase(3f,true)]
    [TestCase(12f,true)]
    [TestCase(13f,false)]
    public void Sensor_SightRange_ControlsVisibility(float distance, bool expected)
    {
        target.transform.position = Vector3.forward * distance;
        sensor.SetTarget(target.transform);
        Assert.AreEqual(expected, sensor.CanSeeTarget());
    }
    [TestCase(0f,true)]
    [TestCase(45f,true)]
    [TestCase(90f,false)]
    [TestCase(180f,false)]
    public void Sensor_FieldOfView_RejectsAnglesOutsideCone(float angle, bool expected)
    {
        target.transform.position = Quaternion.Euler(0f, angle, 0f) * (Vector3.forward * 5f);
        sensor.SetTarget(target.transform);
        Assert.AreEqual(expected, sensor.CanSeeTarget());
    }
    [Test]
    public void Sensor_CanClearTarget()
    {
        sensor.SetTarget(target.transform);
        Assert.AreSame(target.transform, sensor.Target);
        sensor.SetTarget(null);
        Assert.IsFalse(sensor.CanSeeTarget());
    }
    [Test]
    public void Detection_NullTarget_IsRejected()
    {
        Assert.IsFalse(detection.CanDetect(null));
        Assert.IsFalse(detection.HasLineOfSight(null));
    }
    [TestCase(2f,true)]
    [TestCase(12f,true)]
    [TestCase(13f,false)]
    public void Detection_Range_ControlsDetection(float distance, bool expected)
    {
        target.transform.position = Vector3.forward * distance;
        Assert.AreEqual(expected, detection.CanDetect(target.transform));
    }
    [TestCase(0f,true)]
    [TestCase(45f,true)]
    [TestCase(90f,false)]
    [TestCase(180f,false)]
    public void Detection_FieldOfView_ControlsDetection(float angle, bool expected)
    {
        target.transform.position = Quaternion.Euler(0f, angle, 0f) * (Vector3.forward * 5f);
        Assert.AreEqual(expected, detection.CanDetect(target.transform));
    }
    [Test]
    public void Detection_UnobstructedTarget_HasLineOfSight()
    {
        target.transform.position = new Vector3(0f, 0f, 4f);
        Assert.IsTrue(detection.HasLineOfSight(target.transform));
    }
}
