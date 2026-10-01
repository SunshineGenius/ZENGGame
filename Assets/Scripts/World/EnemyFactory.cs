using UnityEngine;
using ZENGGame.AI;
using ZENGGame.Character;

namespace ZENGGame.World
{
    public sealed class EnemyFactory : MonoBehaviour
    {
        [SerializeField] private Creature[] enemyPrefabs;
        [SerializeField] private Transform playerTarget;

        public Creature Create(int prefabIndex, Vector3 position)
        {
            if (enemyPrefabs == null || prefabIndex < 0 || prefabIndex >= enemyPrefabs.Length || enemyPrefabs[prefabIndex] == null)
                return null;

            Creature enemy = Instantiate(enemyPrefabs[prefabIndex], position, Quaternion.identity);
            EnemyAIController ai = enemy.GetComponent<EnemyAIController>();
            if (ai != null) ai.SetTarget(playerTarget);
            return enemy;
        }
    }
}
