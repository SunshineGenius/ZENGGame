using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZENGGame.Interaction;
using ZENGGame.Tasks;
using ZENGGame.World;

namespace ZENGGame.GameSetup
{
    /// <summary>
    /// Phase 4: logs an automated smoke-test result for the selected run.
    /// This is a diagnostic, not a substitute for gameplay / reachability tests.
    /// Place on GameSystems. Run via MainMenu -> Start Adventure.
    /// </summary>
    public sealed class GameSessionValidator : MonoBehaviour
    {
        [SerializeField] private GameSessionInitializer initializer;
        [SerializeField] private GridMapGenerator mapGenerator;
        [SerializeField] private MissionRunController missionRun;
        [SerializeField] private TaskManager taskManager;
        [SerializeField] private bool validateOnStart = true;
        [SerializeField, Min(0)] private int delayFrames = 3;

        private IEnumerator Start()
        {
            if (!validateOnStart) yield break;
            for (int i = 0; i < delayFrames; i++) yield return null;
            ValidateSession();
        }

        [ContextMenu("Validate Current Session")]
        public void ValidateSession()
        {
            if (initializer == null) initializer = GetComponent<GameSessionInitializer>();
            if (mapGenerator == null) mapGenerator = FindAnyObjectByType<GridMapGenerator>();
            if (missionRun == null) missionRun = FindAnyObjectByType<MissionRunController>();
            if (taskManager == null) taskManager = FindAnyObjectByType<TaskManager>();

            var errors = new List<string>();
            if (initializer == null || initializer.ActiveDifficulty == null)
            {
                Debug.LogError("[PHASE4] FAIL: GameSessionInitializer/active difficulty missing.", this);
                return;
            }
            var d = initializer.ActiveDifficulty;
            var mode = initializer.ActiveMission;
            var map = mapGenerator != null ? mapGenerator.CurrentMap : null;
            if (map == null)
                errors.Add("Map not generated.");
            else if (map.Width != d.mapWidth || map.Height != d.mapHeight)
                errors.Add($"Map size {map.Width}x{map.Height}; expected {d.mapWidth}x{d.mapHeight}.");
            else if (map.Rooms == null || map.Rooms.Count < 2)
                errors.Add("Too few BSP rooms.");

            int crystalsExpected = 0;
            int killsExpected = 0;
            bool altarExpected = false;
            switch (mode)
            {
                case MissionMode.CrystalCollection: crystalsExpected = d.crystalGoal; break;
                case MissionMode.EnemyElimination: killsExpected = d.eliminationGoal; break;
                case MissionMode.DungeonExpedition:
                    crystalsExpected = d.expeditionCrystalGoal;
                    killsExpected = d.level == DifficultyLevel.Easy ? 0 : d.expeditionEliminationGoal;
                    altarExpected = d.expeditionRequiresAltar;
                    break;
            }

            if (missionRun == null || taskManager == null)
                errors.Add("MissionRunController or TaskManager missing.");
            else
            {
                int expectedObjectiveKinds = (crystalsExpected > 0 ? 1 : 0) +
                    (killsExpected > 0 ? 1 : 0) + (altarExpected ? 1 : 0);
                if (missionRun.Objectives.Count != expectedObjectiveKinds)
                    errors.Add($"Objectives: {missionRun.Objectives.Count}; expected {expectedObjectiveKinds}.");
                CheckGoal(missionRun, "collect_crystals", crystalsExpected, errors);
                CheckGoal(missionRun, "eliminate_enemies", killsExpected, errors);
                CheckGoal(missionRun, "activate_altar", altarExpected ? 1 : 0, errors);
            }

            Transform root = mapGenerator != null ? mapGenerator.transform.Find("GeneratedPickups") : null;
            int crystals = 0, swords = 0, shields = 0, altars = 0;
            if (root != null)
            {
                foreach (PickupItem pickup in root.GetComponentsInChildren<PickupItem>(false))
                {
                    string name = pickup.gameObject.name.ToLowerInvariant();
                    if (name.Contains("crystal")) crystals++;
                    else if (name.Contains("longsword")) swords++;
                    else if (name.Contains("shield")) shields++;
                }
                altars = root.GetComponentsInChildren<AltarInteractable>(false).Length;
            }
            if (crystals < crystalsExpected)
                errors.Add($"Crystals spawned {crystals}/{crystalsExpected} (check prefab names / spawn positions).");
            if (altarExpected && altars < 1)
                errors.Add("Altar required but not spawned.");
            if (swords < 1 || shields < 1)
                errors.Add($"Starter equipment spawned sword={swords}, shield={shields}.");

            // Count EnemyKillReporter components as a practical spawn proxy, not proof of NavMesh viability.
            int enemyReporters = FindObjectsByType<EnemyKillReporter>(FindObjectsSortMode.None).Length;
            if (enemyReporters < d.enemyCount)
                errors.Add($"Enemies with EnemyKillReporter: {enemyReporters}/{d.enemyCount}. " +
                    "Verify Enemy prefab reporter and actual SpawnManager counts.");
            if (killsExpected > enemyReporters)
                errors.Add($"Unwinnable kill goal: need {killsExpected}, reporters found {enemyReporters}.");

            string header = $"[PHASE4] {d.level} + {mode} | map=" +
                (map != null ? $"{map.Width}x{map.Height}" : "none") +
                $" | enemies={enemyReporters}/{d.enemyCount} | crystals={crystals}/{crystalsExpected} " +
                $"| altar={altars}/{(altarExpected ? 1 : 0)} | sword={swords} | shield={shields}";
            if (errors.Count == 0) Debug.Log(header + " | BASIC CHECKS PASS", this);
            else Debug.LogError(header + " | BASIC CHECKS FAIL\n- " + string.Join("\n- ", errors), this);
        }

        private static void CheckGoal(MissionRunController run, string id, int expected, List<string> errors)
        {
            int actual = -1;
            foreach (var definition in run.Objectives)
            {
                if (definition != null && definition.taskId == id)
                {
                    actual = definition.requiredAmount;
                    break;
                }
            }
            if (expected == 0 && actual == -1) return;
            if (actual != expected)
                errors.Add($"Task '{id}' amount={actual}; expected={expected}.");
        }
    }
}
