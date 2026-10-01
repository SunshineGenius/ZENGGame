using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.World
{
    public sealed class GridMapGenerator : MonoBehaviour
    {
        [SerializeField, Range(3, 31)] private int width = 11;
        [SerializeField, Range(3, 31)] private int height = 11;
        [SerializeField, Min(1f)] private float cellSize = 2f;
        [SerializeField] private int seed = 12345;
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject wallPrefab;

        private bool[,] passages;
        private readonly List<GameObject> generatedObjects = new List<GameObject>();

        [ContextMenu("Generate Map")]
        public void Generate()
        {
            Clear();
            int mapWidth = Mathf.Max(3, width | 1);
            int mapHeight = Mathf.Max(3, height | 1);
            passages = new bool[mapWidth, mapHeight];
            CarveMaze(mapWidth, mapHeight);
            BuildGeometry(mapWidth, mapHeight);
        }

        [ContextMenu("Clear Map")]
        public void Clear()
        {
            for (int i = generatedObjects.Count - 1; i >= 0; i--)
            {
                if (generatedObjects[i] == null) continue;
                if (Application.isPlaying) Destroy(generatedObjects[i]);
                else DestroyImmediate(generatedObjects[i]);
            }
            generatedObjects.Clear();
        }

        private void CarveMaze(int mapWidth, int mapHeight)
        {
            System.Random random = new System.Random(seed);
            Stack<Vector2Int> stack = new Stack<Vector2Int>();
            Vector2Int start = new Vector2Int(1, 1);
            passages[start.x, start.y] = true;
            stack.Push(start);

            Vector2Int[] directions =
            {
                new Vector2Int(2, 0), new Vector2Int(-2, 0),
                new Vector2Int(0, 2), new Vector2Int(0, -2)
            };

            while (stack.Count > 0)
            {
                Vector2Int current = stack.Peek();
                List<Vector2Int> candidates = new List<Vector2Int>();
                foreach (Vector2Int direction in directions)
                {
                    Vector2Int next = current + direction;
                    if (next.x > 0 && next.y > 0 && next.x < mapWidth - 1 && next.y < mapHeight - 1 && !passages[next.x, next.y])
                        candidates.Add(next);
                }

                if (candidates.Count == 0)
                {
                    stack.Pop();
                    continue;
                }

                Vector2Int chosen = candidates[random.Next(candidates.Count)];
                Vector2Int between = new Vector2Int((current.x + chosen.x) / 2, (current.y + chosen.y) / 2);
                passages[between.x, between.y] = true;
                passages[chosen.x, chosen.y] = true;
                stack.Push(chosen);
            }
        }

        private void BuildGeometry(int mapWidth, int mapHeight)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                for (int z = 0; z < mapHeight; z++)
                {
                    Vector3 position = transform.position + new Vector3(x * cellSize, 0f, z * cellSize);
                    if (passages[x, z]) CreateCell(floorPrefab, PrimitiveType.Cube, position + Vector3.down * 0.05f, new Vector3(cellSize, 0.1f, cellSize), "Floor");
                    else CreateCell(wallPrefab, PrimitiveType.Cube, position + Vector3.up, new Vector3(cellSize, 2f, cellSize), "Wall");
                }
            }
        }

        private void CreateCell(GameObject prefab, PrimitiveType fallbackType, Vector3 position, Vector3 scale, string objectName)
        {
            GameObject instance = prefab != null ? Instantiate(prefab, position, Quaternion.identity, transform) : GameObject.CreatePrimitive(fallbackType);
            instance.name = objectName;
            instance.transform.SetParent(transform);
            instance.transform.position = position;
            if (prefab == null) instance.transform.localScale = scale;
            generatedObjects.Add(instance);
        }
    }
}
