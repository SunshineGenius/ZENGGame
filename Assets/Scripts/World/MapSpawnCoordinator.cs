
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    [RequireComponent(typeof(NavMeshSurface))]
    public sealed class MapSpawnCoordinator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GridMapGenerator mapGenerator;

        [SerializeField]
        private SpawnManager spawnManager;

        [SerializeField]
        private Transform player;

        [SerializeField]
        private NavMeshSurface navMeshSurface;

        [Header("Player Settings")]
        [SerializeField]
        private float playerHeightOffset = 1f;

        [Header("Enemy Settings")]
        [SerializeField]
        private bool spawnEnemiesAfterGeneration = true;

        private void Awake()
        {
            if (mapGenerator == null)
                mapGenerator = GetComponent<GridMapGenerator>();

            if (spawnManager == null)
                spawnManager = GetComponent<SpawnManager>();

            if (navMeshSurface == null)
                navMeshSurface = GetComponent<NavMeshSurface>();
        }

        private void OnEnable()
        {
            if (mapGenerator != null)
                mapGenerator.MapGenerated += OnMapGenerated;
        }

        private void OnDisable()
        {
            if (mapGenerator != null)
                mapGenerator.MapGenerated -= OnMapGenerated;
        }

        private void OnMapGenerated(MapData map)
        {
            if (map == null || navMeshSurface == null)
            {
                Debug.LogError(
                    "MapSpawnCoordinator: Missing map or NavMeshSurface.",
                    this);
                return;
            }

            // Step 1: Build NavMesh after BSP map generation.
            navMeshSurface.BuildNavMesh();

            // Step 2: Diagnostic information.
            NavMeshTriangulation triangulation =
                NavMesh.CalculateTriangulation();

            int triangleCount =
                triangulation.indices.Length / 3;

            Debug.Log(
                $"NavMesh triangle count: {triangleCount}",
                this);

            if (navMeshSurface.navMeshData == null ||
                triangleCount == 0)
            {
                Debug.LogError(
                    "MapSpawnCoordinator: No navigable NavMesh generated.",
                    this);
                return;
            }

            // Step 3: Find a valid player spawn position.
            Vector3 desiredPosition =
                mapGenerator.GetPlayerSpawnPosition(0f);

            if (!NavMesh.SamplePosition(
                desiredPosition,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
            {
                Debug.LogError(
                    "MapSpawnCoordinator: Player spawn is not on NavMesh.",
                    this);
                return;
            }

            // Step 4: Place player.
            if (player != null)
            {
                CharacterController controller =
                    player.GetComponent<CharacterController>();

                if (controller != null)
                    controller.enabled = false;

                player.position =
                    hit.position +
                    Vector3.up * playerHeightOffset;

                if (controller != null)
                    controller.enabled = true;
            }

            // Step 5: Generate enemies after navigation is ready.
            if (spawnManager != null)
            {
                spawnManager.SetPlayerTarget(player);

                if (spawnEnemiesAfterGeneration)
                    spawnManager.SpawnFromMap(map);
            }

            Debug.Log(
                "MapSpawnCoordinator: NavMesh built, " +
                "player placed, enemy spawning processed.",
                this);
        }
    }
}
