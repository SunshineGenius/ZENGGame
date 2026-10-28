
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using ZENGGame.AI;
using ZENGGame.Character;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    public sealed class SpawnManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyFactory factory;
        [SerializeField] private GridMapGenerator mapGenerator;

        [Header("Manual Spawning")]
        [SerializeField] private Transform[] spawnPoints;

        [Header("Enemy Settings")]
        [SerializeField, Min(0)] private int enemyPrefabIndex = 0;
        [SerializeField, Min(0)] private int enemiesToSpawn = 3;

        [Header("Procedural Spawning")]
        [SerializeField, Min(0f)]
        private float minDistanceFromPlayer = 8f;

        [SerializeField, Min(0.1f)]
        private float navMeshSampleRadius = 1f;

        [SerializeField, Min(0.01f)]
        private float maxFloorHeightDifference = 0.3f;

        [SerializeField, Min(0.1f)]
        private float minPatrolPointDistance = 2f;

        [SerializeField, Range(1, 5)]
        private int patrolPointsPerEnemy = 3;

        private void Awake()
        {
            if (factory == null)
                factory = GetComponent<EnemyFactory>();

            if (mapGenerator == null)
                mapGenerator = GetComponent<GridMapGenerator>();
        }

        [ContextMenu("Spawn Enemies")]
        public void SpawnAll()
        {
            if (factory == null)
            {
                Debug.LogWarning(
                    "SpawnManager: EnemyFactory is missing.", this);
                return;
            }

            if (mapGenerator != null &&
                mapGenerator.CurrentMap != null)
            {
                SpawnFromMap(mapGenerator.CurrentMap);
                return;
            }

            // Legacy manual spawning.
            if (spawnPoints == null)
                return;

            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                    factory.Create(
                        enemyPrefabIndex,
                        point.position);
            }
        }

        public void SpawnFromMap(MapData map)
        {
            if (factory == null ||
                mapGenerator == null ||
                map == null)
            {
                Debug.LogWarning(
                    "SpawnManager: Missing references.", this);
                return;
            }

            if (map.Rooms.Count <= 1)
            {
                Debug.LogWarning(
                    "SpawnManager: Not enough BSP rooms.", this);
                return;
            }

            // Remove enemies from the previous map.
            factory.ClearSpawnedEnemies();

            float tileSize = GetTileSize();

            Vector3 playerPosition =
                mapGenerator.GetPlayerSpawnPosition(0f);

            List<Vector3> candidates =
                new List<Vector3>();

            // Step 1: Collect valid positions
            // from BSP-generated rooms.
            // Room 0 is reserved for the player.
            for (int i = 1; i < map.Rooms.Count; i++)
            {
                Vector2Int center = map.Rooms[i].Center;

                Vector3 desiredPosition =
                    mapGenerator.transform.TransformPoint(
                        new Vector3(
                            center.x * tileSize,
                            0f,
                            center.y * tileSize));

                if (!TryGetFloorNavMeshPosition(
                    desiredPosition,
                    out Vector3 validPosition))
                {
                    continue;
                }

                if (HorizontalDistance(
                    validPosition,
                    playerPosition) <
                    minDistanceFromPlayer)
                {
                    continue;
                }

                candidates.Add(validPosition);
            }

            if (candidates.Count == 0)
            {
                Debug.LogWarning(
                    "SpawnManager: No valid enemy spawn positions.",
                    this);
                return;
            }

            // Step 2: Greedy farthest-point selection.
            // Spread enemies across the generated dungeon.
            List<Vector3> selectedPositions =
                SelectDistributedPositions(
                    candidates,
                    playerPosition,
                    enemiesToSpawn);

            int successfulSpawns = 0;

            // Step 3: Create enemies using EnemyFactory.
            foreach (Vector3 position in selectedPositions)
            {
                Creature enemy = factory.Create(
                    enemyPrefabIndex,
                    position);

                if (enemy == null)
                    continue;

                NavigationAgent navigation =
                    enemy.GetComponent<NavigationAgent>();

                PatrolRoute patrolRoute =
                    enemy.GetComponent<PatrolRoute>();

                if (navigation == null || patrolRoute == null)
                {
                    Debug.LogWarning(
                        $"Enemy {enemy.name} is missing " +
                        "NavigationAgent or PatrolRoute.",
                        enemy);

                    continue;
                }

                navigation.Configure();

                if (!navigation.IsReady)
                {
                    Debug.LogWarning(
                        $"Enemy {enemy.name} is not on NavMesh.",
                        enemy);

                    // Do not leave invalid enemies in the scene.
                    enemy.gameObject.SetActive(false);
                    continue;
                }

                // Step 4: Generate a unique
                // reachable patrol route.
                Vector3[] patrolPositions =
                    GeneratePatrolPositions(
                        position,
                        candidates,
                        patrolPointsPerEnemy);

                patrolRoute.SetRuntimePoints(
                    patrolPositions);

                successfulSpawns++;
            }

            Debug.Log(
                $"SpawnManager: {successfulSpawns} enemies " +
                $"created from {map.Rooms.Count} BSP rooms. " +
                $"Valid candidates: {candidates.Count}.",
                this);
        }

        // Find a position on NavMesh while
        // rejecting unexpected height differences.

        private bool TryGetFloorNavMeshPosition(
            Vector3 desired,
            out Vector3 result)
        {
            result = Vector3.zero;

            if (!NavMesh.SamplePosition(
                desired,
                out NavMeshHit hit,
                navMeshSampleRadius,
                NavMesh.AllAreas))
            {
                Debug.LogWarning(
                    $"NavMesh sample FAILED: desired={desired}, " +
                    $"radius={navMeshSampleRadius}",
                    this);

                return false;
            }

            float heightDifference =
                Mathf.Abs(hit.position.y - desired.y);

            if (heightDifference > maxFloorHeightDifference)
            {
                Debug.LogWarning(
                    $"NavMesh HEIGHT REJECTED: " +
                    $"desired={desired}, " +
                    $"hit={hit.position}, " +
                    $"difference={heightDifference:F2}",
                    this);

                return false;
            }

            Debug.Log(
                $"NavMesh position ACCEPTED: {hit.position}",
                this);

            result = hit.position;
            return true;
        }


        // Greedy farthest-point selection.
        private List<Vector3> SelectDistributedPositions(
            List<Vector3> candidates,
            Vector3 playerPosition,
            int maxCount)
        {
            List<Vector3> remaining =
                new List<Vector3>(candidates);

            List<Vector3> selected =
                new List<Vector3>();

            while (selected.Count < maxCount &&
                   remaining.Count > 0)
            {
                int bestIndex = -1;
                float bestScore = float.NegativeInfinity;

                for (int i = 0; i < remaining.Count; i++)
                {
                    float score = HorizontalDistance(
                        remaining[i],
                        playerPosition);

                    foreach (Vector3 existing in selected)
                    {
                        score = Mathf.Min(
                            score,
                            HorizontalDistance(
                                remaining[i],
                                existing));
                    }

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }

                if (bestIndex < 0)
                    break;

                selected.Add(remaining[bestIndex]);
                remaining.RemoveAt(bestIndex);
            }

            return selected;
        }

        // Build a route using reachable NavMesh positions.
        private Vector3[] GeneratePatrolPositions(
            Vector3 origin,
            List<Vector3> candidates,
            int maxPoints)
        {
            List<Vector3> result =
                new List<Vector3>();

            // Sort candidates by distance from this enemy.
            List<Vector3> sorted =
                new List<Vector3>(candidates);

            sorted.Sort((a, b) =>
                HorizontalDistance(origin, a)
                    .CompareTo(
                        HorizontalDistance(origin, b)));

            foreach (Vector3 candidate in sorted)
            {
                if (result.Count >= maxPoints)
                    break;

                if (HorizontalDistance(
                    origin, candidate) <
                    minPatrolPointDistance)
                    continue;

                if (!HasCompletePath(origin, candidate))
                    continue;

                // Ensure targets can also be
                // reached from the previous patrol point.
                Vector3 previous = result.Count == 0
                    ? origin
                    : result[result.Count - 1];

                if (!HasCompletePath(previous, candidate))
                    continue;

                result.Add(candidate);
            }

            return result.ToArray();
        }

        private bool HasCompletePath(
            Vector3 from,
            Vector3 to)
        {
            NavMeshPath path = new NavMeshPath();

            bool found = NavMesh.CalculatePath(
                from,
                to,
                NavMesh.AllAreas,
                path);

            return found &&
                   path.status ==
                   NavMeshPathStatus.PathComplete;
        }

        private static float HorizontalDistance(
            Vector3 a,
            Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }

        private float GetTileSize()
        {
            MapObjectFactory mapFactory =
                mapGenerator.GetComponent<MapObjectFactory>();

            return mapFactory != null
                ? mapFactory.TileSize
                : 1f;
        }

        public void SetPlayerTarget(Transform player)
        {
            if (factory != null)
                factory.SetPlayerTarget(player);
        }
    }
}
