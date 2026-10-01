using UnityEngine;

namespace ZENGGame.Character.Components
{
    public sealed class MovementComponent : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void Configure(float speed)
        {
            moveSpeed = Mathf.Max(0.1f, speed);
        }

        public void Move(Vector3 worldDirection)
        {
            Vector3 planar = Vector3.ClampMagnitude(worldDirection, 1f);
            if (planar.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(planar, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            if (controller == null)
            {
                transform.position += planar * moveSpeed * Time.deltaTime;
                return;
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = planar * moveSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
