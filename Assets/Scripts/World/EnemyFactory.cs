
using System.Collections.Generic;
using UnityEngine;
using ZENGGame.AI;
using ZENGGame.Character;

namespace ZENGGame.World
{
    public sealed class EnemyFactory : MonoBehaviour
    {
        [SerializeField] private Creature[] enemyPrefabs;
        [SerializeField] private Transform playerTarget;

        private readonly List<Creature> spawnedEnemies =
            new List<Creature>();

        public void SetPlayerTarget(Transform target)
        {
            playerTarget = target;
        }

        public Creature Create(int prefabIndex, Vector3 position)
        {
            if (enemyPrefabs == null ||
                prefabIndex < 0 ||
                prefabIndex >= enemyPrefabs.Length ||
                enemyPrefabs[prefabIndex] == null)
            {
                Debug.LogWarning(
                    "EnemyFactory: Invalid enemy prefab index.", this);
                return null;
            }

            Creature enemy = Instantiate(
                enemyPrefabs[prefabIndex],
                position,
                Quaternion.identity);

            EnemyAIController ai =
                enemy.GetComponent<EnemyAIController>();

            if (ai != null)
                ai.SetTarget(playerTarget);

            spawnedEnemies.Add(enemy);

            return enemy;
        }

        public void ClearSpawnedEnemies()
        {
            foreach (Creature enemy in spawnedEnemies)
            {
                if (enemy != null)
                    Destroy(enemy.gameObject);
            }

            spawnedEnemies.Clear();
        }
    }
}
