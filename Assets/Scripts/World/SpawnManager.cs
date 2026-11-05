using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using ZENGGame.AI;
using ZENGGame.Character;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    /// <summary>
    /// Spawns enemies after the procedural map and NavMesh have been built.
    /// MapSpawnCoordinator should call SpawnFromMap(map) AFTER BuildNavMesh().
    /// </summary>
    public sealed class SpawnManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyFactory factory;
        [SerializeField] private GridMapGenerator mapGenerator;

        [Header("Manual Spawning (Fallback)")]
        [SerializeField] private Transform[] spawnPoints;

        [Header("Enemy Settings")]
        [SerializeField, Min(0)] private int enemyPrefabIndex = 0;
        [SerializeField, Min(0)] private int enemiesToSpawn = 3;

        [Header("Procedural Spawning")]
        [SerializeField, Min(0f)] private float minDistanceFromPlayer = 8f;
        [SerializeField, Min(0.1f)] private float navMeshSampleRadius = 1f;
        [SerializeField, Min(0.01f)] private float maxFloorHeightDifference = 0.3f;
        [SerializeField, Min(0.1f)] private float minEnemySeparation = 2.5f;
        [SerializeField, Min(1)] private int maxCandidatesPerRoom = 12;
        [SerializeField, Min(1)] private int candidateCellStep = 2;
        [SerializeField] private bool verboseNavMeshLogs = false;

        [Header("Patrol")]
        [SerializeField, Min(0.1f)] private float minPatrolPointDistance = 2f;
        [SerializeField, Range(1, 5)] private int patrolPointsPerEnemy = 3;

        public int EnemiesToSpawn => enemiesToSpawn;

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnValidate()
        {
            enemiesToSpawn = Mathf.Max(0, enemiesToSpawn);
            maxCandidatesPerRoom = Mathf.Max(1, maxCandidatesPerRoom);
            candidateCellStep = Mathf.Max(1, candidateCellStep);
            minEnemySeparation = Mathf.Max(0.1f, minEnemySeparation);
        }

        private void ResolveReferences()
        {
            if (factory == null)
                factory = GetComponent<EnemyFactory>();
            if (mapGenerator == null)
                mapGenerator = GetComponent<GridMapGenerator>();
        }

        /// <summary>
        /// Called by GameSessionInitializer BEFORE map generation/spawning.
        /// Does not trigger spawning itself.
        /// </summary>
        public void ConfigureEnemyCount(int count)
        {
            enemiesToSpawn = Mathf.Max(0, count);
            Debug.Log($"SpawnManager: configured enemy count = {enemiesToSpawn}.", this);
        }

        [ContextMenu("Spawn Enemies")]
        public void SpawnAll()
        {
            ResolveReferences();
            if (factory == null)
            {
                Debug.LogWarning("SpawnManager: EnemyFactory is missing.", this);
                return;
            }

            if (mapGenerator != null && mapGenerator.CurrentMap != null)
            {
                SpawnFromMap(mapGenerator.CurrentMap);
                return;
            }

            // Legacy/manual mode. This intentionally uses the supplied points.
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogWarning("SpawnManager: no generated map or manual spawn points.", this);
                return;
            }

            factory.ClearSpawnedEnemies();
            int spawned = 0;
            foreach (Transform point in spawnPoints)
            {
                if (spawned >= enemiesToSpawn) break;
                if (point != null && factory.Create(enemyPrefabIndex, point.position) != null)
                    spawned++;
            }
            Debug.Log($"SpawnManager: manual spawning {spawned}/{enemiesToSpawn}.", this);
        }

        public void SpawnFromMap(MapData map)
        {
            ResolveReferences();
            if (factory == null || mapGenerator == null || map == null)
            {
                Debug.LogWarning("SpawnManager: missing factory, generator, or map.", this);
                return;
            }

            // Preserve prior behavior: remove enemies from previous generation.
            factory.ClearSpawnedEnemies();

            if (enemiesToSpawn == 0)
            {
                Debug.Log("SpawnManager: difficulty requests zero enemies.", this);
                return;
            }
            if (map.Rooms == null || map.Rooms.Count <= 1)
            {
                Debug.LogWarning("SpawnManager: not enough BSP rooms.", this);
                return;
            }

            float tileSize = GetTileSize();
            Vector3 playerPosition = mapGenerator.GetPlayerSpawnPosition(0f);

            // Collect multiple walkable cells per room. One room center alone
            // cannot supply enough distinct positions for Hard difficulty.
            List<Vector3> candidates = BuildCandidates(map, tileSize, playerPosition);
            if (candidates.Count == 0)
            {
                Debug.LogWarning("SpawnManager: no valid NavMesh spawn candidates. " +
                    "Make sure MapSpawnCoordinator builds NavMesh first.", this);
                return;
            }

            List<Vector3> positions = SelectDistributedPositions(
                candidates, playerPosition, enemiesToSpawn);

            int successfulSpawns = 0;
            foreach (Vector3 position in positions)
            {
                Creature enemy = factory.Create(enemyPrefabIndex, position);
                if (enemy == null) continue;

                NavigationAgent navigation = enemy.GetComponent<NavigationAgent>();
                PatrolRoute patrolRoute = enemy.GetComponent<PatrolRoute>();

                if (navigation == null || patrolRoute == null)
                {
                    Debug.LogWarning($"SpawnManager: {enemy.name} is missing NavigationAgent or PatrolRoute.", enemy);
                    enemy.gameObject.SetActive(false);
                    continue;
                }

                navigation.Configure();
                if (!navigation.IsReady)
                {
                    Debug.LogWarning($"SpawnManager: {enemy.name} is not on NavMesh.", enemy);
                    enemy.gameObject.SetActive(false);
                    continue;
                }

                Vector3[] patrolPositions = GeneratePatrolPositions(
                    position, candidates, patrolPointsPerEnemy);
                patrolRoute.SetRuntimePoints(patrolPositions);
                successfulSpawns++;
            }

            Debug.Log($"SpawnManager: spawned {successfulSpawns}/{enemiesToSpawn} enemies; " +
                $"BSP rooms={map.Rooms.Count}, valid candidates={candidates.Count}, " +
                $"difficulty count={enemiesToSpawn}.", this);

            if (successfulSpawns < enemiesToSpawn)
                Debug.LogWarning("SpawnManager: fewer enemies were spawned than requested. " +
                    "Possible causes: insufficient walkable area, separation constraint, " +
                    "or an invalid enemy prefab/NavMeshAgent.", this);
        }

        private List<Vector3> BuildCandidates(MapData map, float tileSize, Vector3 playerPosition)
        {
            List<Vector3> candidates = new List<Vector3>();
            float duplicateDistance = Mathf.Max(0.5f, tileSize * 0.75f);
            int step = Mathf.Max(1, candidateCellStep);

            // Reserve room 0 for player; sample room centers first, then nearby
            // grid cells in a deterministic expanding square around each center.
            for (int roomIndex = 1; roomIndex < map.Rooms.Count; roomIndex++)
            {
                Vector2Int center = map.Rooms[roomIndex].Center;
                int addedInRoom = 0;
                int maxRadius = Mathf.Max(map.Width, map.Height);

                for (int radius = 0;
                     radius <= maxRadius && addedInRoom < maxCandidatesPerRoom;
                     radius += step)
                {
                    if (radius == 0)
                    {
                        if (TryAddCandidate(map, center.x, center.y, tileSize,
                            playerPosition, duplicateDistance, candidates))
                            addedInRoom++;
                        continue;
                    }

                    // Visit ring perimeter only (not all inner cells again).
                    for (int dx = -radius;
                         dx <= radius && addedInRoom < maxCandidatesPerRoom;
                         dx += step)
                    {
                        for (int dy = -radius;
                             dy <= radius && addedInRoom < maxCandidatesPerRoom;
                             dy += step)
                        {
                            if (Mathf.Abs(dx) != radius && Mathf.Abs(dy) != radius)
                                continue;
                            if (TryAddCandidate(map, center.x + dx, center.y + dy,
                                tileSize, playerPosition, duplicateDistance, candidates))
                                addedInRoom++;
                        }
                    }
                }
            }
            return candidates;
        }

        private bool TryAddCandidate(
            MapData map, int x, int y, float tileSize, Vector3 playerPosition,
            float duplicateDistance, List<Vector3> candidates)
        {
            if (x < 0 || y < 0 || x >= map.Width || y >= map.Height ||
                !map.IsFloor(x, y))
                return false;

            Vector3 desired = mapGenerator.transform.TransformPoint(
                new Vector3(x * tileSize, 0f, y * tileSize));

            if (!TryGetFloorNavMeshPosition(desired, out Vector3 validPosition))
                return false;
            if (HorizontalDistance(validPosition, playerPosition) < minDistanceFromPlayer)
                return false;

            foreach (Vector3 candidate in candidates)
            {
                if (HorizontalDistance(candidate, validPosition) < duplicateDistance)
                    return false;
            }

            candidates.Add(validPosition);
            return true;
        }

        private bool TryGetFloorNavMeshPosition(Vector3 desired, out Vector3 result)
        {
            result = Vector3.zero;
            if (!NavMesh.SamplePosition(desired, out NavMeshHit hit,
                navMeshSampleRadius, NavMesh.AllAreas))
            {
                if (verboseNavMeshLogs)
                    Debug.LogWarning($"NavMesh sample failed at {desired}", this);
                return false;
            }

            float heightDifference = Mathf.Abs(hit.position.y - desired.y);
            if (heightDifference > maxFloorHeightDifference)
            {
                if (verboseNavMeshLogs)
                    Debug.LogWarning($"NavMesh height rejected: desired={desired}, " +
                        $"hit={hit.position}, difference={heightDifference:F2}", this);
                return false;
            }

            if (verboseNavMeshLogs)
                Debug.Log($"NavMesh position accepted: {hit.position}", this);
            result = hit.position;
            return true;
        }

        // Greedy farthest-point selection with an enemy separation constraint.
        private List<Vector3> SelectDistributedPositions(
            List<Vector3> candidates, Vector3 playerPosition, int maxCount)
        {
            List<Vector3> remaining = new List<Vector3>(candidates);
            List<Vector3> selected = new List<Vector3>();

            while (selected.Count < maxCount && remaining.Count > 0)
            {
                int bestIndex = -1;
                float bestScore = float.NegativeInfinity;

                for (int i = 0; i < remaining.Count; i++)
                {
                    float score = HorizontalDistance(remaining[i], playerPosition);
                    bool tooClose = false;
                    foreach (Vector3 existing in selected)
                    {
                        float distance = HorizontalDistance(remaining[i], existing);
                        if (distance < minEnemySeparation)
                        {
                            tooClose = true;
                            break;
                        }
                        score = Mathf.Min(score, distance);
                    }
                    if (!tooClose && score > bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }

                if (bestIndex < 0) break;
                selected.Add(remaining[bestIndex]);
                remaining.RemoveAt(bestIndex);
            }
            return selected;
        }

        private Vector3[] GeneratePatrolPositions(
            Vector3 origin, List<Vector3> candidates, int maxPoints)
        {
            List<Vector3> result = new List<Vector3>();
            List<Vector3> sorted = new List<Vector3>(candidates);
            sorted.Sort((a, b) => HorizontalDistance(origin, a)
                .CompareTo(HorizontalDistance(origin, b)));

            foreach (Vector3 candidate in sorted)
            {
                if (result.Count >= maxPoints) break;
                if (HorizontalDistance(origin, candidate) < minPatrolPointDistance)
                    continue;
                Vector3 previous = result.Count == 0 ? origin : result[result.Count - 1];
                if (!HasCompletePath(origin, candidate) ||
                    !HasCompletePath(previous, candidate))
                    continue;
                result.Add(candidate);
            }
            return result.ToArray();
        }

        private static bool HasCompletePath(Vector3 from, Vector3 to)
        {
            NavMeshPath path = new NavMeshPath();
            return NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path) &&
                path.status == NavMeshPathStatus.PathComplete;
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }

        private float GetTileSize()
        {
            MapObjectFactory mapFactory = mapGenerator.GetComponent<MapObjectFactory>();
            return mapFactory != null ? mapFactory.TileSize : 1f;
        }

        public void SetPlayerTarget(Transform player)
        {
            ResolveReferences();
            if (factory != null)
                factory.SetPlayerTarget(player);
        }
    }
}
