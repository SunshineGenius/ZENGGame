using UnityEngine;
using ZENGGame.World;
using ZENGGame.Tasks;

namespace ZENGGame.GameSetup
{
    // Configure all systems before GridMapGenerator.Start generates a map.
    [DefaultExecutionOrder(-500)]
    public sealed class GameSessionInitializer : MonoBehaviour
    {
        [Header("Difficulty Assets")]
        [SerializeField] private DifficultyDefinition easy;
        [SerializeField] private DifficultyDefinition normal;
        [SerializeField] private DifficultyDefinition hard;

        [Header("Scene References")]
        [SerializeField] private GridMapGenerator mapGenerator;
        [SerializeField] private SpawnManager spawnManager;
        [SerializeField] private MapPickupSpawner pickupSpawner;
        [SerializeField] private TaskManager taskManager;
        [SerializeField] private MissionRunController missionRun;

        [Header("Map Seed")]
        [SerializeField] private bool randomSeed = true;
        [SerializeField] private int fixedSeed = 12345;

        public DifficultyDefinition ActiveDifficulty { get; private set; }
        public MissionMode ActiveMission { get; private set; }

        private void Awake()
        {
            switch (GameSessionConfig.SelectedDifficulty)
            {
                case DifficultyLevel.Easy: ActiveDifficulty = easy; break;
                case DifficultyLevel.Hard: ActiveDifficulty = hard; break;
                default: ActiveDifficulty = normal; break;
            }

            ActiveMission = GameSessionConfig.SelectedMission;

            if (ActiveDifficulty == null)
            {
                Debug.LogError("GameSessionInitializer: Missing difficulty asset.", this);
                return;
            }

            if (mapGenerator == null) mapGenerator = FindAnyObjectByType<GridMapGenerator>();
            if (spawnManager == null) spawnManager = FindAnyObjectByType<SpawnManager>();
            if (pickupSpawner == null) pickupSpawner = FindAnyObjectByType<MapPickupSpawner>();
            if (taskManager == null) taskManager = FindAnyObjectByType<TaskManager>();
            if (missionRun == null) missionRun = FindAnyObjectByType<MissionRunController>();

            if (mapGenerator != null)
                mapGenerator.ConfigureDifficulty(ActiveDifficulty, randomSeed, fixedSeed);
            else
                Debug.LogError("GameSessionInitializer: GridMapGenerator missing.", this);

            if (spawnManager != null)
                spawnManager.ConfigureEnemyCount(ActiveDifficulty.enemyCount);
            else
                Debug.LogWarning("GameSessionInitializer: SpawnManager missing.", this);

            // Calculate the actual objectives for this difficulty and mission.
            int crystalCount = 0;
            bool requiresAltar = false;

            switch (ActiveMission)
            {
                case MissionMode.CrystalCollection:
                    crystalCount = ActiveDifficulty.crystalGoal;
                    break;
                case MissionMode.EnemyElimination:
                    crystalCount = 0;
                    break;
                case MissionMode.DungeonExpedition:
                    crystalCount = ActiveDifficulty.expeditionCrystalGoal;
                    requiresAltar = ActiveDifficulty.expeditionRequiresAltar;
                    break;
            }

            if (pickupSpawner != null)
                pickupSpawner.ConfigureMissionSpawns(crystalCount, requiresAltar);
            else
                Debug.LogWarning("GameSessionInitializer: MapPickupSpawner missing.", this);

            if (missionRun != null && taskManager != null)
                missionRun.Configure(taskManager, ActiveDifficulty, ActiveMission);
            else
                Debug.LogError("GameSessionInitializer: TaskManager or MissionRunController missing.", this);

            Debug.Log($"Session: difficulty={ActiveDifficulty.level}, mission={ActiveMission}, " +
                      $"map={ActiveDifficulty.mapWidth}x{ActiveDifficulty.mapHeight}, " +
                      $"enemies={ActiveDifficulty.enemyCount}, crystals={crystalCount}, altar={requiresAltar}.", this);
        }
    }
}
