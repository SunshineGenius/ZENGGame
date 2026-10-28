using System;
using UnityEngine;
using ZENGGame.World.Generation;

namespace ZENGGame.World
{
    [RequireComponent(typeof(MapObjectFactory))]
    public sealed class GridMapGenerator : MonoBehaviour
    {
        [SerializeField] private MapGenerationSettings settings = new MapGenerationSettings();
        [SerializeField] private MapObjectFactory objectFactory;
        [SerializeField] private bool generateOnStart = true;
        [SerializeField] private bool logDiagnostics = true;
        private Transform generatedRoot;
        private IMapGenerationStrategy strategy;

        public MapData CurrentMap { get; private set; }
        public event Action<MapData> MapGenerated;

        private void Awake()
        {
            objectFactory = objectFactory != null ? objectFactory : GetComponent<MapObjectFactory>();
            strategy = new BSPGenerationStrategy();
        }
        private void Start()
        {
            if (generateOnStart) Generate();
        }

        [ContextMenu("Generate Map")]
        public void Generate()
        {
            objectFactory = objectFactory != null ? objectFactory : GetComponent<MapObjectFactory>();
            if (objectFactory == null || !objectFactory.IsConfigured)
            {
                Debug.LogError("Assign both prefab fields on MapObjectFactory.", this);
                return;
            }
            try
            {
                settings.Validate();
                int seed = settings.randomSeed ? Environment.TickCount : settings.seed;
                if (strategy == null) strategy = new BSPGenerationStrategy();
                // Calculate and validate before deleting the previous map.
                MapData newMap = strategy.Generate(settings, seed);
                Clear();
                CurrentMap = newMap;
                GameObject container = new GameObject("GeneratedMap");
                generatedRoot = container.transform;
                generatedRoot.SetParent(transform, false);
                BuildMap(newMap);
                if (logDiagnostics)
                    Debug.Log($"BSP Map: seed={seed}, rooms={newMap.Rooms.Count}, " +
                              $"graphEdges={newMap.Graph.Edges.Count}, BFS=PASS", this);
                MapGenerated?.Invoke(newMap);
            }
            catch (Exception ex)
            {
                Debug.LogError("Map generation failed: " + ex.Message, this);
            }
        }

        private void BuildMap(MapData map)
        {
            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.IsFloor(x, y)) objectFactory.CreateFloor(x, y, generatedRoot);
                    else if (AdjacentToFloor(map, x, y)) objectFactory.CreateWall(x, y, generatedRoot);
                }
        }
        private static bool AdjacentToFloor(MapData map, int x, int y)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (map.IsFloor(x + dx, y + dy)) return true;
            return false;
        }
        public Vector3 GetPlayerSpawnPosition(float yOffset = 1f)
        {
            if (CurrentMap == null || CurrentMap.Rooms.Count == 0)
                return transform.position;
            Vector2Int cell = CurrentMap.Rooms[0].Center;
            return transform.TransformPoint(new Vector3(
                cell.x * objectFactory.TileSize, yOffset, cell.y * objectFactory.TileSize));
        }

        [ContextMenu("Clear Map")]
        public void Clear()
        {
            // Context menu in edit mode and repeated play-mode regeneration supported.
            if (generatedRoot == null)
            {
                Transform existing = transform.Find("GeneratedMap");
                if (existing != null) generatedRoot = existing;
            }
            if (generatedRoot != null)
            {
                if (Application.isPlaying) Destroy(generatedRoot.gameObject);
                else DestroyImmediate(generatedRoot.gameObject);
                generatedRoot = null;
            }
            CurrentMap = null;
        }
    }
}
