using UnityEngine;
using ZENGGame.World;

namespace ZENGGame.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GridMapGenerator mapGenerator;
        [SerializeField] private SpawnManager spawnManager;
        [SerializeField] private bool generateMapOnStart = true;
        [SerializeField] private bool spawnEnemiesOnStart = true;

        private void Start()
        {
            if (generateMapOnStart && mapGenerator != null) mapGenerator.Generate();
            if (spawnEnemiesOnStart && spawnManager != null) spawnManager.SpawnAll();
        }
    }
}
