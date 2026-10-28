using UnityEngine;
using UnityEngine.UI;
using ZENGGame.Character;
using ZENGGame.Character.Components;

namespace ZENGGame.UI
{
    public sealed class PlayerCombatHUD : MonoBehaviour
    {
        [SerializeField] private Creature player;
        [SerializeField] private Image healthFill;
        [SerializeField] private Image staminaFill;
        private StaminaComponent stamina;

        private void Awake()
        {
            if (player != null) stamina = player.GetComponent<StaminaComponent>();
        }

        // The current HealthComponent API exposes values, but its change-event
        // signature is not known. Polling is intentionally used for compatibility.
        private void LateUpdate()
        {
            if (player == null) return;
            if (healthFill != null && player.Health != null)
                healthFill.fillAmount = player.Health.MaxHealth > 0f
                    ? Mathf.Clamp01(player.Health.CurrentHealth / player.Health.MaxHealth) : 0f;
            if (stamina == null) stamina = player.GetComponent<StaminaComponent>();
            if (staminaFill != null && stamina != null)
                staminaFill.fillAmount = stamina.MaxStamina > 0f
                    ? Mathf.Clamp01(stamina.CurrentStamina / stamina.MaxStamina) : 0f;
        }
    }
}
