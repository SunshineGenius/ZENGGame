using UnityEngine;
using UnityEngine.UI;
using ZENGGame.Character;

namespace ZENGGame.UI
{
    public sealed class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] private Creature enemy;
        [SerializeField] private Image healthFill;
        [SerializeField] private Transform worldCanvas;

        private void Awake()
        {
            if (enemy == null) enemy = GetComponentInParent<Creature>();
            if (worldCanvas == null) worldCanvas = transform;
        }

        private void LateUpdate()
        {
            if (enemy == null || enemy.Health == null) return;
            if (healthFill != null)
                healthFill.fillAmount = enemy.Health.MaxHealth > 0f
                    ? Mathf.Clamp01(enemy.Health.CurrentHealth / enemy.Health.MaxHealth) : 0f;
            if (Camera.main != null && worldCanvas != null)
                worldCanvas.rotation = Camera.main.transform.rotation;
        }
    }
}
