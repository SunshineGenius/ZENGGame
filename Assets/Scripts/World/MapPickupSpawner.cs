
using System.Collections.Generic;
using UnityEngine;
using ZENGGame.Interaction;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    public sealed class MapPickupSpawner : MonoBehaviour
    {
        [SerializeField] private GridMapGenerator mapGenerator;
        [SerializeField] private PickupItem pickupPrefab;

        [SerializeField, Min(0)]
        private int pickupCount = 3;

        [SerializeField]
        private float heightAboveFloor = 0.7f;

        private Transform spawnedRoot;

        private void Awake()
        {
            if (mapGenerator == null)
                mapGenerator = GetComponent<GridMapGenerator>();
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
            if (map == null || pickupPrefab == null)
                return;

            if (spawnedRoot != null)
                Destroy(spawnedRoot.gameObject);

            spawnedRoot = new GameObject(
                "GeneratedPickups").transform;

            spawnedRoot.SetParent(transform, false);

            MapObjectFactory factory =
                mapGenerator.GetComponent<MapObjectFactory>();

            float tileSize =
                factory != null ? factory.TileSize : 1f;

            List<int> availableRooms = new List<int>();

            // Reserve room 0 for the player.
            for (int i = 1; i < map.Rooms.Count; i++)
                availableRooms.Add(i);

            // Deterministic distribution across distinct rooms.
            int count = Mathf.Min(
                pickupCount, availableRooms.Count);

            for (int i = 0; i < count; i++)
            {
                int index = i * availableRooms.Count / count;
                int roomIndex = availableRooms[index];

                Vector2Int cell =
                    map.Rooms[roomIndex].Center;

                Vector3 localPosition = new Vector3(
                    cell.x * tileSize,
                    heightAboveFloor,
                    cell.y * tileSize);

                Vector3 worldPosition =
                    mapGenerator.transform.TransformPoint(
                        localPosition);

                Instantiate(
                    pickupPrefab,
                    worldPosition,
                    Quaternion.identity,
                    spawnedRoot);
            }

            Debug.Log(
                $"MapPickupSpawner: Spawned {count} pickups.",
                this);
        }
    }
}
