using UnityEngine;
using UnityEngine.AI;

namespace ZENGGame.AI
{
    public class NavigationAgent :
        MonoBehaviour
    {
        private NavMeshAgent agent;

        public bool HasArrived
        {
            get
            {
                if (agent == null)
                    return false;

                if (agent.pathPending)
                    return false;

                return
                    agent.remainingDistance <=
                    agent.stoppingDistance;
            }
        }

        private void Awake()
        {
            agent =
                GetComponent<NavMeshAgent>();
        }

        public void Configure()
        {
            if (agent == null)
            {
                agent =
                    GetComponent<NavMeshAgent>();
            }
        }

        public void MoveTo(
            Vector3 position)
        {
            if (agent == null)
                return;

            if (!agent.isOnNavMesh)
                return;

            agent.isStopped = false;

            agent.SetDestination(
                position
            );
        }

        public void Stop()
        {
            if (agent == null)
                return;

            if (!agent.isOnNavMesh)
                return;

            agent.isStopped = true;
        }
    }
}