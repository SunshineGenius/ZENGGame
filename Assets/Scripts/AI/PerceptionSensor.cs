using UnityEngine;

namespace ZENGGame.AI
{
    public sealed class PerceptionSensor : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float sightRange = 12f;
        [SerializeField, Range(1f, 360f)] private float fieldOfView = 120f;
        [SerializeField, Min(0.1f)] private float attackRange = 2f;
        [SerializeField] private LayerMask obstacleMask;

        public Transform Target { get { return target; } }
        public float DistanceToTarget { get { return target == null ? float.PositiveInfinity : Vector3.Distance(transform.position, target.position); } }
        public bool IsInAttackRange { get { return target != null && DistanceToTarget <= attackRange; } }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public bool CanSeeTarget()
        {
            if (target == null || DistanceToTarget > sightRange) return false;

            Vector3 origin = transform.position + Vector3.up;
            Vector3 destination = target.position + Vector3.up;
            Vector3 direction = destination - origin;
            if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f) return false;

            return !Physics.Linecast(origin, destination, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, sightRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
