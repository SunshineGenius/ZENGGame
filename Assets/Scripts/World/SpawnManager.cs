using UnityEngine;

namespace ZENGGame.World
{
    public sealed class SpawnManager : MonoBehaviour
    {
        [SerializeField] private EnemyFactory factory;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField, Min(0)] private int enemyPrefabIndex;

        [ContextMenu("Spawn Enemies")]
        public void SpawnAll()
        {
            if (factory == null || spawnPoints == null) return;
            foreach (Transform point in spawnPoints)
                if (point != null) factory.Create(enemyPrefabIndex, point.position);
        }
    }
}
