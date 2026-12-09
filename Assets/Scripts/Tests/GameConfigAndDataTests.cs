using NUnit.Framework;
using UnityEngine;
using ZENGGame.GameSetup;
using ZENGGame.Combat;
using ZENGGame.Inventory;
using ZENGGame.Tasks;

public class GameConfigAndDataTests
{
    [Test] public void GameSessionConfig_SelectionIsStored()
    {
        var oldDifficulty = GameSessionConfig.SelectedDifficulty;
        var oldMission = GameSessionConfig.SelectedMission;
        try
        {
            GameSessionConfig.Select(DifficultyLevel.Hard, MissionMode.EnemyElimination);
            Assert.AreEqual(DifficultyLevel.Hard, GameSessionConfig.SelectedDifficulty);
            Assert.AreEqual(MissionMode.EnemyElimination, GameSessionConfig.SelectedMission);
        }
        finally { GameSessionConfig.Select(oldDifficulty, oldMission); }
    }
    [Test] public void DamageInfo_ConstructorStoresPayload()
    {
        var info = new DamageInfo(12f, DamageType.Physical, null);
        Assert.AreEqual(12f, info.Amount);
        Assert.AreEqual(DamageType.Physical, info.DamageType);
        Assert.IsNull(info.Source);
    }
    [Test] public void InventorySlot_ConstructorStoresPayload()
    {
        var item = ScriptableObject.CreateInstance<ItemDefinition>();
        try
        {
            var slot = new InventorySlot(item, 7);
            Assert.AreSame(item, slot.item);
            Assert.AreEqual(7, slot.quantity);
        }
        finally { Object.DestroyImmediate(item); }
    }
    [Test] public void TaskProgress_ExactRequirementIsComplete()
    {
        var definition = ScriptableObject.CreateInstance<TaskDefinition>();
        try
        {
            definition.requiredAmount = 3;
            var progress = new TaskProgress(definition);
            progress.currentAmount = 3;
            Assert.IsTrue(progress.IsCompleted);
        }
        finally { Object.DestroyImmediate(definition); }
    }
    [Test] public void TaskProgress_BelowRequirementIsNotComplete()
    {
        var definition = ScriptableObject.CreateInstance<TaskDefinition>();
        try
        {
            definition.requiredAmount = 3;
            var progress = new TaskProgress(definition);
            progress.currentAmount = 2;
            Assert.IsFalse(progress.IsCompleted);
        }
        finally { Object.DestroyImmediate(definition); }
    }
}
