using UnityEngine;

namespace ZENGGame.World
{
    // Factory-style centralized creation of tile GameObjects.
    public sealed class MapObjectFactory : MonoBehaviour
    {
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject wallPrefab;
        [SerializeField, Min(0.1f)] private float tileSize = 1f;
        public float TileSize => tileSize;

        public bool IsConfigured => floorPrefab != null && wallPrefab != null;

        public GameObject CreateFloor(int x, int y, Transform parent)
            => Create(floorPrefab, x, y, parent);
        public GameObject CreateWall(int x, int y, Transform parent)
            => Create(wallPrefab, x, y, parent);

        private GameObject Create(GameObject prefab, int x, int y, Transform parent)
        {
            if (prefab == null) return null;
            // Parent origin is the map origin; prefabs must be 1x1 grid aligned.
            var instance = Instantiate(prefab, parent);
            instance.transform.localPosition = new Vector3(x * tileSize, 0f, y * tileSize);
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }
    }
}
