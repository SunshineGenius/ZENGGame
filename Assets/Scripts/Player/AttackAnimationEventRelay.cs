
using UnityEngine;

namespace ZENGGame.Player
{
    public sealed class AttackAnimationEventRelay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private PlayerController playerController;

        [Header("Debug")]
        [SerializeField]
        private bool logAnimationEvents = false;

        private void Awake()
        {
            if (playerController == null)
            {
                playerController =
                    GetComponentInParent<PlayerController>();
            }
        }

        // Add this exact function name as an
        // Animation Event at the attack impact frame.
        public void AnimationAttackHit()
        {
            if (logAnimationEvents)
            {
                Debug.Log(
                    "Attack animation reached hit frame.",
                    this);
            }

            if (playerController != null)
            {
                playerController.AnimationAttackHit();
            }
        }
    }
}
