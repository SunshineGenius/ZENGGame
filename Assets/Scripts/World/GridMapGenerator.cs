
using System;
using UnityEngine;
using ZENGGame.World.Generation;
using ZENGGame.GameSetup;

namespace ZENGGame.World
{
    [RequireComponent(typeof(MapObjectFactory))]
    public sealed class GridMapGenerator : MonoBehaviour
    {
        [Header("Map Generation")]
        [SerializeField]
        private MapGenerationSettings settings =
            new MapGenerationSettings();

        [SerializeField]
        private MapObjectFactory objectFactory;

        [SerializeField]
        private bool generateOnStart = true;

        [SerializeField]
        private bool logDiagnostics = true;

        private Transform generatedRoot;
        private IMapGenerationStrategy strategy;

        public MapData CurrentMap { get; private set; }

        public event Action<MapData> MapGenerated;

        private void Awake()
        {
            objectFactory = objectFactory != null
                ? objectFactory
                : GetComponent<MapObjectFactory>();

            strategy = new BSPGenerationStrategy();
        }

        private void Start()
        {
            if (generateOnStart)
            {
                Generate();
            }
        }

        // =====================================================
        // NEW: Difficulty Configuration
        // =====================================================

        /// <summary>
        /// Applies difficulty-dependent BSP generation settings.
        /// This should be called before Generate().
        /// </summary>
        public void ConfigureDifficulty(
            DifficultyDefinition difficulty,
            bool randomSeed,
            int fixedSeed)
        {
            if (difficulty == null)
            {
                Debug.LogWarning(
                    "GridMapGenerator: DifficultyDefinition is null.",
                    this);

                return;
            }

            if (settings == null)
            {
                settings = new MapGenerationSettings();
            }

            // Configure map dimensions.
            settings.width = difficulty.mapWidth;
            settings.height = difficulty.mapHeight;

            // Configure BSP partitioning.
            settings.maxSplitDepth =
                difficulty.bspSplitDepth;

            // Keep corridors wide enough for the player.
            settings.corridorWidth = 3;

            // Configure random seed.
            settings.randomSeed = randomSeed;
            settings.seed = fixedSeed;

            // Validate configured parameters.
            settings.Validate();

            if (logDiagnostics)
            {
                Debug.Log(
                    "[Difficulty Configuration] " +
                    "Level: " + difficulty.level +
                    " | Map: " +
                    settings.width + "x" + settings.height +
                    " | BSP Depth: " +
                    settings.maxSplitDepth +
                    " | Corridor Width: " +
                    settings.corridorWidth +
                    " | Random Seed: " +
                    settings.randomSeed,
                    this
                );
            }
        }

        // =====================================================
        // Existing BSP Map Generation
        // =====================================================

        [ContextMenu("Generate Map")]
        public void Generate()
        {
            objectFactory = objectFactory != null
                ? objectFactory
                : GetComponent<MapObjectFactory>();

            if (objectFactory == null ||
                !objectFactory.IsConfigured)
            {
                Debug.LogError(
                    "Assign both prefab fields on MapObjectFactory.",
                    this);

                return;
            }

            try
            {
                settings.Validate();

                int seed = settings.randomSeed
                    ? Environment.TickCount
                    : settings.seed;

                if (strategy == null)
                {
                    strategy = new BSPGenerationStrategy();
                }

                // Calculate and validate the new BSP map
                // before deleting the previous map.
                MapData newMap =
                    strategy.Generate(settings, seed);

                Clear();

                CurrentMap = newMap;

                GameObject container =
                    new GameObject("GeneratedMap");

                generatedRoot = container.transform;

                generatedRoot.SetParent(
                    transform,
                    false);

                BuildMap(newMap);

                if (logDiagnostics)
                {
                    Debug.Log(
                        "BSP Map: " +
                        "seed=" + seed +
                        ", size=" +
                        newMap.Width + "x" + newMap.Height +
                        ", rooms=" + newMap.Rooms.Count +
                        ", graphEdges=" +
                        newMap.Graph.Edges.Count +
                        ", BFS=PASS",
                        this
                    );
                }

                // Notify systems such as NavMesh,
                // enemy spawning and pickup spawning.
                MapGenerated?.Invoke(newMap);
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "Map generation failed: " +
                    ex.Message,
                    this);
            }
        }

        private void BuildMap(MapData map)
        {
            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.IsFloor(x, y))
                    {
                        objectFactory.CreateFloor(
                            x,
                            y,
                            generatedRoot);
                    }
                    else if (AdjacentToFloor(map, x, y))
                    {
                        objectFactory.CreateWall(
                            x,
                            y,
                            generatedRoot);
                    }
                }
            }
        }

        private static bool AdjacentToFloor(
            MapData map,
            int x,
            int y)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (map.IsFloor(
                        x + dx,
                        y + dy))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // =====================================================
        // Player Spawn
        // =====================================================

        public Vector3 GetPlayerSpawnPosition(
            float yOffset = 1f)
        {
            if (CurrentMap == null ||
                CurrentMap.Rooms.Count == 0)
            {
                return transform.position;
            }

            Vector2Int cell =
                CurrentMap.Rooms[0].Center;

            return transform.TransformPoint(
                new Vector3(
                    cell.x * objectFactory.TileSize,
                    yOffset,
                    cell.y * objectFactory.TileSize));
        }

        // =====================================================
        // Clear Generated Map
        // =====================================================

        [ContextMenu("Clear Map")]
        public void Clear()
        {
            if (generatedRoot == null)
            {
                Transform existing =
                    transform.Find("GeneratedMap");

                if (existing != null)
                {
                    generatedRoot = existing;
                }
            }

            if (generatedRoot != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(generatedRoot.gameObject);
                }
                else
                {
                    DestroyImmediate(
                        generatedRoot.gameObject);
                }

                generatedRoot = null;
            }

            CurrentMap = null;
        }
    }
}
