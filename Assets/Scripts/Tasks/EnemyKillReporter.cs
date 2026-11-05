using UnityEngine;
using ZENGGame.Character;
namespace ZENGGame.Tasks
{
    // Attach to the Enemy prefab root, the same object as Creature.
    // A kill is counted once per enemy, not once per attack.
    public sealed class EnemyKillReporter : MonoBehaviour
    {
        [SerializeField] private Creature creature;
        [SerializeField] private string eliminationTaskId = "eliminate_enemies";
        private bool reported;
        private bool wasAlive;
        private void Awake()
        {
            if(creature == null) creature = GetComponent<Creature>();
            if(creature == null) creature = GetComponentInParent<Creature>();
        }
        private void Start() { wasAlive = creature != null && creature.IsAlive; }
        private void Update()
        {
            if(reported || creature == null || !wasAlive) return;
            if(creature.IsAlive) return;
            reported = true;
            TaskManager manager = FindFirstObjectByType<TaskManager>();
            if(manager != null) manager.AddProgress(eliminationTaskId,1);
        }
    }
}
