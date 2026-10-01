using System.Collections.Generic;
using UnityEngine;

namespace ZENGGame.Character.Components
{
    public class StatusEffectComponent : MonoBehaviour
    {
        private readonly List<StatusEffect> activeEffects =
            new List<StatusEffect>();

        private void Update()
        {
            UpdateEffects(Time.deltaTime);
        }

        public void AddEffect(StatusEffect effect)
        {
            if (effect == null)
                return;

            activeEffects.Add(effect);

            effect.OnApply();
        }

        public void RemoveEffect(StatusEffect effect)
        {
            if (effect == null)
                return;

            effect.OnRemove();

            activeEffects.Remove(effect);
        }

        private void UpdateEffects(float deltaTime)
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                StatusEffect effect = activeEffects[i];

                effect.Tick(deltaTime);

                if (effect.IsFinished)
                {
                    effect.OnRemove();

                    activeEffects.RemoveAt(i);
                }
            }
        }

        public void ClearAllEffects()
        {
            foreach (StatusEffect effect in activeEffects)
            {
                effect.OnRemove();
            }

            activeEffects.Clear();
        }
    }
}