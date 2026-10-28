
using UnityEngine;

namespace ZENGGame.AI
{
    public class PatrolRoute : MonoBehaviour
    {
        [SerializeField]
        private Transform[] patrolPoints;

        private int currentIndex;
        private Transform runtimeRoot;

        public bool HasPoints =>
            patrolPoints != null &&
            patrolPoints.Length > 0;

        public Transform GetCurrentPoint()
        {
            if (!HasPoints)
                return null;

            return patrolPoints[currentIndex];
        }

        public Transform GetNextPoint()
        {
            if (!HasPoints)
                return null;

            currentIndex =
                (currentIndex + 1) % patrolPoints.Length;

            return patrolPoints[currentIndex];
        }

        public void SetRuntimePoints(Vector3[] positions)
        {
            if (runtimeRoot != null)
            {
                Destroy(runtimeRoot.gameObject);
                runtimeRoot = null;
            }

            currentIndex = 0;

            if (positions == null || positions.Length == 0)
            {
                patrolPoints = new Transform[0];
                return;
            }

            GameObject root =
                new GameObject("RuntimePatrolPoints");

            runtimeRoot = root.transform;

            // These positions are in world coordinates.
            patrolPoints = new Transform[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject point =
                    new GameObject("PatrolPoint_" + i);

                point.transform.SetParent(runtimeRoot);
                point.transform.position = positions[i];

                patrolPoints[i] = point.transform;
            }
        }

        private void OnDestroy()
        {
            if (runtimeRoot != null)
                Destroy(runtimeRoot.gameObject);
        }
    }
}
