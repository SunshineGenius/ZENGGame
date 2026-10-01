using UnityEngine;
using ZENGGame.Character.Components;

namespace ZENGGame.UI
{
    public sealed class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private HealthComponent observedHealth;
        [SerializeField] private Vector2 position = new Vector2(20f, 20f);
        [SerializeField] private Vector2 size = new Vector2(240f, 24f);

        private float normalizedHealth = 1f;

        private void OnEnable()
        {
            if (observedHealth != null)
            {
                observedHealth.HealthChanged += OnHealthChanged;
                OnHealthChanged(observedHealth.CurrentHealth, observedHealth.MaxHealth);
            }
        }

        private void OnDisable()
        {
            if (observedHealth != null) observedHealth.HealthChanged -= OnHealthChanged;
        }

        private void OnHealthChanged(float current, float maximum)
        {
            normalizedHealth = maximum <= 0f ? 0f : current / maximum;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(position, size), string.Empty);
            Color previous = GUI.color;
            GUI.color = Color.Lerp(Color.red, Color.green, normalizedHealth);
            GUI.Box(new Rect(position.x + 2f, position.y + 2f, (size.x - 4f) * normalizedHealth, size.y - 4f), string.Empty);
            GUI.color = previous;
            GUI.Label(new Rect(position.x + 8f, position.y, size.x, size.y), "HP " + Mathf.RoundToInt(normalizedHealth * 100f) + "%");
        }
    }
}
