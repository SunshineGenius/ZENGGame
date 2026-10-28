using System.Collections;
using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Combat
{
    [RequireComponent(typeof(CombatComponent))]
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private Renderer characterRenderer;
        [SerializeField] private Animator animator;
        [SerializeField] private string normalTrigger = "Attack";
        [SerializeField] private string heavyTrigger = "HeavyAttack";
        [SerializeField] private bool animateOnAttackEvent = false;
        [SerializeField] private Color hitColor = Color.red;
        [SerializeField, Min(0.03f)] private float flashDuration = 0.2f;

        private CombatComponent combat;
        private Coroutine flashRoutine;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            combat = GetComponent<CombatComponent>();
            if (characterRenderer == null) characterRenderer = GetComponentInChildren<Renderer>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (combat == null) combat = GetComponent<CombatComponent>();
            combat.AttackPerformed += NormalAttack;
            combat.HeavyAttackPerformed += HeavyAttack;
        }

        private void OnDisable()
        {
            if (combat == null) return;
            combat.AttackPerformed -= NormalAttack;
            combat.HeavyAttackPerformed -= HeavyAttack;
        }

        private void NormalAttack(Creature target) => Show(target, false);
        private void HeavyAttack(Creature target) => Show(target, true);

        private void Show(Creature target, bool heavy)
        {
            Debug.Log($"{name}: {(heavy ? "HEAVY" : "NORMAL")} attack -> {(target != null ? target.name : "none")}", this);
            if (animateOnAttackEvent && animator != null && animator.runtimeAnimatorController != null)
                animator.SetTrigger(heavy ? heavyTrigger : normalTrigger);
            if (target != null)
            {
                CombatFeedback targetFeedback = target.GetComponent<CombatFeedback>();
                if (targetFeedback != null) targetFeedback.Flash();
            }
        }

        public void Flash()
        {
            if (characterRenderer == null) return;
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            characterRenderer.GetPropertyBlock(block);
            Color previous = characterRenderer.sharedMaterial != null &&
                             characterRenderer.sharedMaterial.HasProperty("_BaseColor")
                ? characterRenderer.sharedMaterial.GetColor("_BaseColor") : Color.white;
            block.SetColor("_BaseColor", hitColor);
            block.SetColor("_Color", hitColor);
            characterRenderer.SetPropertyBlock(block);
            yield return new WaitForSeconds(flashDuration);
            if (characterRenderer != null)
            {
                block.SetColor("_BaseColor", previous);
                block.SetColor("_Color", previous);
                characterRenderer.SetPropertyBlock(block);
            }
            flashRoutine = null;
        }
    }
}
