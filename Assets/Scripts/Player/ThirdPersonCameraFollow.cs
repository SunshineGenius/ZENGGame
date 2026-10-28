
using UnityEngine;

namespace ZENGGame.Player
{
    public sealed class ThirdPersonCameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Camera Settings")]
        [SerializeField, Min(1f)]
        private float distance = 10f;

        [SerializeField, Min(0.5f)]
        private float height = 8f;

        [SerializeField, Min(0f)]
        private float lookAtHeight = 1f;

        [SerializeField, Min(0.1f)]
        private float followSpeed = 8f;

        [Header("Rotation Settings")]
        [SerializeField, Min(1f)]
        private float rotationSpeed = 90f;

        [SerializeField] private KeyCode rotateLeft = KeyCode.Q;
        [SerializeField] private KeyCode rotateRight = KeyCode.E;

        private float currentAngle;

        private void LateUpdate()
        {
            if (target == null)
                return;

            if (Time.timeScale == 0f)
                return;

            float rotationInput = 0f;

            if (Input.GetKey(rotateLeft))
                rotationInput -= 1f;

            if (Input.GetKey(rotateRight))
                rotationInput += 1f;

            currentAngle +=
                rotationInput * rotationSpeed * Time.deltaTime;

            Quaternion rotation =
                Quaternion.Euler(0f, currentAngle, 0f);

            Vector3 offset = rotation *
                new Vector3(0f, height, -distance);

            Vector3 desiredPosition = target.position + offset;

            float smoothFactor =
                1f - Mathf.Exp(-followSpeed * Time.deltaTime);

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothFactor);

            Vector3 lookTarget =
                target.position + Vector3.up * lookAtHeight;

            transform.rotation = Quaternion.LookRotation(
                lookTarget - transform.position,
                Vector3.up);
        }
    }
}
