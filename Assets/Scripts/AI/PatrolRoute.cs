using UnityEngine;

namespace ZENGGame.AI
{
    public class PatrolRoute :
        MonoBehaviour
    {
        [SerializeField]
        private Transform[] patrolPoints;

        private int currentIndex;

        public Transform GetCurrentPoint()
        {
            if (patrolPoints == null ||
                patrolPoints.Length == 0)
                return null;

            return patrolPoints[
                currentIndex
            ];
        }

        public Transform GetNextPoint()
        {
            if (patrolPoints == null ||
                patrolPoints.Length == 0)
                return null;

            currentIndex++;

            if (currentIndex >=
                patrolPoints.Length)
            {
                currentIndex = 0;
            }

            return patrolPoints[
                currentIndex
            ];
        }
    }
}