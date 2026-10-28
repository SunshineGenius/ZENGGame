using UnityEngine;

namespace ZENGGame.Player
{
    // Attach to the same GameObject as Animator if Animator lives on a visual child.
    public sealed class AttackAnimationEventRelay : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;

        private void Awake()
        {
            if (playerController == null)
                playerController = GetComponentInParent<PlayerController>();
        }

        // Add an Animation Event with this exact function name at the hit frame.
        public void AnimationAttackHit()
        {
            if (playerController != null) playerController.AnimationAttackHit();
        }
    }
}
