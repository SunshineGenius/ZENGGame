using System.Collections.Generic;
using UnityEngine;
using ZENGGame.Interaction;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    /// <summary>
    /// Spawns mission crystals, optional altar and starter equipment on generated BSP floors.
    /// Configuration must be applied before GridMapGenerator.Generate().
    /// </summary>
    public sealed class MapPickupSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GridMapGenerator mapGenerator;

        [Header("Mission Prefabs")]
        [SerializeField] private PickupItem pickupPrefab;
        [SerializeField] private GameObject altarPrefab;

        [Header("Starting Equipment Prefabs")]
        [SerializeField] private PickupItem longswordPrefab;
        [SerializeField] private PickupItem shieldPrefab;

        [Header("Mission Configuration (set at runtime)")]
        [SerializeField, Min(0)] private int pickupCount = 3;
        [SerializeField] private bool spawnAltar = false;

        [Header("Placement")]
        [SerializeField, Min(0f)] private float heightAboveFloor = 0.7f;
        [SerializeField, Min(0f)] private float altarHeightAboveFloor = 0f;
        [SerializeField, Min(1)] private int startingEquipmentDistance = 3;
        [SerializeField, Min(1)] private int pickupSpacingCells = 2;
        [SerializeField, Min(2)] private int altarClearanceCells = 2;
        [SerializeField, Min(1)] private int equipmentSearchRadius = 8;

        private Transform spawnedRoot;
        private readonly List<Vector2Int> occupiedCells = new List<Vector2Int>();

        private void Awake()
        {
            if (mapGenerator == null) mapGenerator = GetComponent<GridMapGenerator>();
        }

        private void OnEnable()
        {
            if (mapGenerator == null) mapGenerator = GetComponent<GridMapGenerator>();
            if (mapGenerator != null) mapGenerator.MapGenerated += OnMapGenerated;
        }

        private void OnDisable()
        {
            if (mapGenerator != null) mapGenerator.MapGenerated -= OnMapGenerated;
        }

        public void ConfigureMissionSpawns(int crystalCount, bool requiresAltar)
        {
            pickupCount = Mathf.Max(0, crystalCount);
            spawnAltar = requiresAltar;
            Debug.Log($"MapPickupSpawner configured: crystals={pickupCount}, altar={spawnAltar}", this);
        }

        private void OnMapGenerated(MapData map)
        {
            if (mapGenerator == null || map == null || map.Rooms == null || map.Rooms.Count == 0)
                return;

            ClearSpawnedObjects();
            occupiedCells.Clear();

            spawnedRoot = new GameObject("GeneratedPickups").transform;
            spawnedRoot.SetParent(mapGenerator.transform, false);

            var factory = mapGenerator.GetComponent<MapObjectFactory>();
            float tileSize = factory != null ? factory.TileSize : 1f;
            Vector2Int playerCell = map.Rooms[0].Center;
            occupiedCells.Add(playerCell);

            SpawnStartingEquipment(map, playerCell, tileSize);

            int altarRoom = -1;
            if (spawnAltar)
            {
                if (altarPrefab == null)
                    Debug.LogError("MapPickupSpawner: altar required but prefab missing!", this);
                else
                {
                    altarRoom = FindFarthestRoom(map, playerCell);
                    if (!SpawnAltar(map, altarRoom, tileSize))
                        Debug.LogError("MapPickupSpawner: required altar could not be placed!", this);
                }
            }

            SpawnCrystals(map, altarRoom, tileSize);
        }

        private void SpawnStartingEquipment(MapData map, Vector2Int playerCell, float tileSize)
        {
            TrySpawnEquipment(map, playerCell + Vector2Int.right * startingEquipmentDistance,
                playerCell, longswordPrefab, tileSize, "longsword");
            TrySpawnEquipment(map, playerCell + Vector2Int.up * startingEquipmentDistance,
                playerCell, shieldPrefab, tileSize, "shield");
        }

        private void TrySpawnEquipment(MapData map, Vector2Int preferred, Vector2Int playerCell,
            PickupItem prefab, float tileSize, string label)
        {
            if (prefab == null)
            {
                Debug.LogWarning($"MapPickupSpawner: {label} prefab not assigned.", this);
                return;
            }

            // Search around the player, not an arbitrary point elsewhere in the dungeon.
            if (!TryFindFreeCell(map, preferred, playerCell, 1, equipmentSearchRadius,
                    equipmentSearchRadius + startingEquipmentDistance, out Vector2Int cell))
            {
                Debug.LogWarning($"MapPickupSpawner: No floor near player for {label}.", this);
                return;
            }

            SpawnObject(prefab.gameObject, cell, tileSize, heightAboveFloor);
            occupiedCells.Add(cell);
        }

        private int FindFarthestRoom(MapData map, Vector2Int playerCell)
        {
            int bestRoom = -1;
            float bestDistance = -1f;
            for (int i = 1; i < map.Rooms.Count; i++)
            {
                Vector2Int cell = map.Rooms[i].Center;
                float score = (cell - playerCell).sqrMagnitude;
                if (score <= bestDistance) continue;
                bestDistance = score;
                bestRoom = i;
            }
            return bestRoom;
        }

        private bool SpawnAltar(MapData map, int roomIndex, float tileSize)
        {
            if (roomIndex < 0 || altarPrefab == null) return false;
            Vector2Int center = map.Rooms[roomIndex].Center;
            if (!TryFindFreeCell(map, center, center, altarClearanceCells, 7, 7, out Vector2Int cell))
                return false;

            SpawnObject(altarPrefab, cell, tileSize, altarHeightAboveFloor);
            occupiedCells.Add(cell);
            Debug.Log($"MapPickupSpawner: Altar placed in room {roomIndex} at {cell}.", this);
            return true;
        }

        private void SpawnCrystals(MapData map, int altarRoomIndex, float tileSize)
        {
            if (pickupCount <= 0) return;
            if (pickupPrefab == null)
            {
                Debug.LogError("MapPickupSpawner: crystals required but Pickup Prefab missing!", this);
                return;
            }

            List<Vector2Int> candidates = new List<Vector2Int>();
            // Prioritize room interiors other than the player room and altar room.
            for (int i = 1; i < map.Rooms.Count; i++)
            {
                if (i == altarRoomIndex) continue;
                AddNearbyFloorCandidates(map, map.Rooms[i].Center, candidates);
            }

            // Fallback: collect all sufficiently clear floor cells, even on small BSP maps.
            if (candidates.Count < pickupCount * 4)
                for (int x = 1; x < map.Width - 1; x++)
                    for (int y = 1; y < map.Height - 1; y++)
                    {
                        Vector2Int cell = new Vector2Int(x, y);
                        if (IsUsableCell(map, cell, 1) && !candidates.Contains(cell))
                            candidates.Add(cell);
                    }

            int spawned = 0;
            int checkedCount = 0;
            while (spawned < pickupCount && candidates.Count > 0)
            {
                // Deterministic order based on current collection length.
                int index = (spawned * 7 + checkedCount * 3) % candidates.Count;
                Vector2Int cell = candidates[index];
                candidates.RemoveAt(index);
                checkedCount++;
                if (!IsFarEnoughFromOccupied(cell, pickupSpacingCells)) continue;
                SpawnObject(pickupPrefab.gameObject, cell, tileSize, heightAboveFloor);
                occupiedCells.Add(cell);
                spawned++;
            }

            Debug.Log($"MapPickupSpawner: spawned {spawned}/{pickupCount} crystals.", this);
            if (spawned < pickupCount)
                Debug.LogError("MapPickupSpawner: insufficient crystals, mission may be impossible!", this);
        }

        private void AddNearbyFloorCandidates(MapData map, Vector2Int center, List<Vector2Int> candidates)
        {
            const int radius = 4;
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                {
                    Vector2Int cell = center + new Vector2Int(dx, dy);
                    if (IsUsableCell(map, cell, 1) && !candidates.Contains(cell))
                        candidates.Add(cell);
                }
        }

        private bool TryFindFreeCell(MapData map, Vector2Int preferred, Vector2Int searchCenter,
            int clearance, int searchRadius, int maxDistanceFromCenter, out Vector2Int result)
        {
            result = preferred;
            for (int radius = 0; radius <= searchRadius; radius++)
                for (int dx = -radius; dx <= radius; dx++)
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        Vector2Int cell = preferred + new Vector2Int(dx, dy);
                        if ((cell - searchCenter).sqrMagnitude > maxDistanceFromCenter * maxDistanceFromCenter)
                            continue;
                        if (!IsUsableCell(map, cell, clearance)) continue;
                        if (!IsFarEnoughFromOccupied(cell, pickupSpacingCells)) continue;
                        result = cell;
                        return true;
                    }
            return false;
        }

        private static bool IsUsableCell(MapData map, Vector2Int cell, int clearance)
        {
            if (cell.x < clearance || cell.y < clearance ||
                cell.x >= map.Width - clearance || cell.y >= map.Height - clearance)
                return false;
            for (int dx = -clearance; dx <= clearance; dx++)
                for (int dy = -clearance; dy <= clearance; dy++)
                    if (!map.IsFloor(cell.x + dx, cell.y + dy)) return false;
            return true;
        }

        private bool IsFarEnoughFromOccupied(Vector2Int candidate, int distance)
        {
            int distanceSquared = distance * distance;
            foreach (Vector2Int occupied in occupiedCells)
                if ((candidate - occupied).sqrMagnitude < distanceSquared)
                    return false;
            return true;
        }

        private void SpawnObject(GameObject prefab, Vector2Int cell, float tileSize, float yOffset)
        {
            Vector3 localPosition = new Vector3(cell.x * tileSize, yOffset, cell.y * tileSize);
            Vector3 worldPosition = mapGenerator.transform.TransformPoint(localPosition);
            Instantiate(prefab, worldPosition, Quaternion.identity, spawnedRoot);
        }

        private void ClearSpawnedObjects()
        {
            if (spawnedRoot == null)
                spawnedRoot = mapGenerator.transform.Find("GeneratedPickups");
            if (spawnedRoot == null) return;
            // Detach old root immediately to avoid duplicate names during regeneration.
            spawnedRoot.name = "OldGeneratedPickups";
            if (Application.isPlaying) Destroy(spawnedRoot.gameObject);
            else DestroyImmediate(spawnedRoot.gameObject);
            spawnedRoot = null;
        }
    }
}
