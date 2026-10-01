using UnityEngine;

namespace ZENGGame.Character.Components
{
    public class DetectionComponent : MonoBehaviour
    {
        [Header("Detection Settings")]

        [SerializeField]
        private float detectionRange = 12f;

        [SerializeField]
        [Range(0f, 360f)]
        private float fieldOfView = 120f;

        [SerializeField]
        private LayerMask obstacleMask;

        public float DetectionRange => detectionRange;

        public bool CanDetect(Transform target)
        {
            if (target == null)
                return false;

            Vector3 direction =
                target.position - transform.position;

            float distance = direction.magnitude;

            // 距离检测
            if (distance > detectionRange)
                return false;

            // 视野角检测
            float angle = Vector3.Angle(
                transform.forward,
                direction.normalized
            );

            if (angle > fieldOfView / 2f)
                return false;

            // 障碍物检测
            if (!HasLineOfSight(target))
                return false;

            return true;
        }

        public bool HasLineOfSight(Transform target)
        {
            if (target == null)
                return false;

            Vector3 origin =
                transform.position + Vector3.up;

            Vector3 targetPosition =
                target.position + Vector3.up;

            Vector3 direction =
                targetPosition - origin;

            float distance = direction.magnitude;

            if (Physics.Raycast(
                    origin,
                    direction.normalized,
                    out RaycastHit hit,
                    distance,
                    obstacleMask))
            {
                return false;
            }

            return true;
        }
    }
}