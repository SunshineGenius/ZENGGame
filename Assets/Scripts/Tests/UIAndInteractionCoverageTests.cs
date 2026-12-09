using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using ZENGGame.Character;
using ZENGGame.Character.Components;
using ZENGGame.Interaction;
using ZENGGame.Inventory;
using ZENGGame.Player;
using ZENGGame.Tasks;
using ZENGGame.UI;

public class UIAndInteractionCoverageTests
{
    private const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    private GameObject root;
    private static void Set(object o, string name, object v)
    {
        var f=o.GetType().GetField(name,F); Assert.NotNull(f,name); f.SetValue(o,v);
    }
    private static T Get<T>(object o,string name)
    {
        var f=o.GetType().GetField(name,F); Assert.NotNull(f,name); return (T)f.GetValue(o);
    }
    private static void Call(object o,string name)
    {
        var m=o.GetType().GetMethod(name,F); Assert.NotNull(m,name); m.Invoke(o,null);
    }
    [SetUp] public void Setup() { root=new GameObject("UISafety"); root.SetActive(false); }
    [TearDown] public void Cleanup() { Time.timeScale=1f; if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    [Test]
    public void PickupItem_WithoutItem_HasGenericPrompt()
    {
        var pickup=root.AddComponent<PickupItem>();
        Assert.AreEqual("Pick up",pickup.Prompt);
    }
    [Test]
    public void PickupItem_WithItem_HasNamedPrompt()
    {
        var pickup=root.AddComponent<PickupItem>();
        var item=ScriptableObject.CreateInstance<ItemDefinition>();
        try { item.displayName="Crystal"; Set(pickup,"item",item); Assert.AreEqual("Pick up Crystal",pickup.Prompt); }
        finally { UnityEngine.Object.DestroyImmediate(item); }
    }
    [Test]
    public void PickupItem_NullInteractor_LeavesPickupUntouched()
    {
        var pickup=root.AddComponent<PickupItem>();
        Assert.DoesNotThrow(()=>pickup.Interact(null));
        Assert.NotNull(pickup);
    }
    [Test]
    public void PickupItem_NoItemWithValidInteractor_DoesNotDestroy()
    {
        var pickup=root.AddComponent<PickupItem>();
        var interactor=root.AddComponent<InteractionController>();
        pickup.Interact(interactor);
        Assert.NotNull(pickup);
    }
    [Test]
    public void Altar_InitiallyCanActivate()
    {
        var altar=root.AddComponent<AltarInteractable>();
        Assert.AreEqual("Activate altar",altar.Prompt);
    }
    [Test]
    public void Altar_ActivationChangesPrompt()
    {
        var altar=root.AddComponent<AltarInteractable>();
        altar.Interact(null);
        Assert.AreEqual("Activated",altar.Prompt);
    }
    [Test]
    public void Altar_DoubleActivationRemainsActivated()
    {
        var altar=root.AddComponent<AltarInteractable>();
        altar.Interact(null);
        Assert.DoesNotThrow(()=>altar.Interact(null));
        Assert.AreEqual("Activated",altar.Prompt);
    }
    [Test]
    public void CameraWithoutTarget_DoesNotMove()
    {
        var c=root.AddComponent<ThirdPersonCameraFollow>();
        var before=c.transform.position;
        Call(c,"LateUpdate");
        Assert.AreEqual(before,c.transform.position);
    }
    [Test]
    public void CameraDuringPause_DoesNotMove()
    {
        var c=root.AddComponent<ThirdPersonCameraFollow>();
        var target=new GameObject("target");
        try { Set(c,"target",target.transform); Time.timeScale=0f; var before=c.transform.position; Call(c,"LateUpdate"); Assert.AreEqual(before,c.transform.position); }
        finally { UnityEngine.Object.DestroyImmediate(target); }
    }
    [Test]
    public void AnimationRelayWithoutPlayer_DoesNotThrow()
    {
        var relay=root.AddComponent<AttackAnimationEventRelay>();
        Call(relay,"Awake");
        Assert.DoesNotThrow(()=>relay.AnimationAttackHit());
    }
    [Test]
    public void HealthBar_ZeroMaximum_UsesZeroNormalizedHealth()
    {
        var bar=root.AddComponent<HealthBarUI>();
        var m=typeof(HealthBarUI).GetMethod("OnHealthChanged",F);
        m.Invoke(bar,new object[]{25f,0f});
        Assert.AreEqual(0f,Get<float>(bar,"normalizedHealth"));
    }
    [TestCase(25f,100f,0.25f)]
    [TestCase(50f,100f,0.5f)]
    [TestCase(100f,100f,1f)]
    public void HealthBar_TracksNormalizedHealth(float hp,float max,float expected)
    {
        var bar=root.AddComponent<HealthBarUI>();
        typeof(HealthBarUI).GetMethod("OnHealthChanged",F).Invoke(bar,new object[]{hp,max});
        Assert.AreEqual(expected,Get<float>(bar,"normalizedHealth"),0.00001f);
    }
    [Test]
    public void HealthBar_WithoutSourceCanEnableAndDisable()
    {
        var bar=root.AddComponent<HealthBarUI>();
        Assert.DoesNotThrow(()=>Call(bar,"OnEnable"));
        Assert.DoesNotThrow(()=>Call(bar,"OnDisable"));
    }
    [Test]
    public void EnemyHealthBar_WithoutCreature_LateUpdateSafe()
    {
        var bar=root.AddComponent<EnemyHealthBar>();
        Call(bar,"Awake");
        Assert.DoesNotThrow(()=>Call(bar,"LateUpdate"));
    }
    [Test]
    public void PlayerCombatHUD_WithoutPlayer_LateUpdateSafe()
    {
        var bar=root.AddComponent<PlayerCombatHUD>();
        Call(bar,"Awake");
        Assert.DoesNotThrow(()=>Call(bar,"LateUpdate"));
    }
    [Test]
    public void InteractionController_PauseClearsCurrent()
    {
        var interactor=root.AddComponent<InteractionController>();
        Time.timeScale=0f;
        Assert.DoesNotThrow(()=>Call(interactor,"Update"));
        Assert.IsNull(interactor.Current);
    }
    [Test]
    public void InteractionController_WithoutColliders_FindsNoInteractable()
    {
        var interactor=root.AddComponent<InteractionController>();
        Time.timeScale=1f;
        Set(interactor,"interactableMask",(LayerMask)0);
        var m=typeof(InteractionController).GetMethod("FindInteractable",F);
        Assert.IsNull(m.Invoke(interactor,null));
    }
}