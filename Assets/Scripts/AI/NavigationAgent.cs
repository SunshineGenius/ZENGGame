
using UnityEngine;
using UnityEngine.AI;

namespace ZENGGame.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavigationAgent : MonoBehaviour
    {
        private NavMeshAgent agent;

        // Check whether the agent is ready to navigate.
        public bool IsReady
        {
            get
            {
                return agent != null &&
                       agent.isActiveAndEnabled &&
                       agent.isOnNavMesh;
            }
        }

        // Check whether the agent has reached its destination.
        public bool HasArrived
        {
            get
            {
                if (!IsReady)
                    return false;

                if (agent.pathPending)
                    return false;

                if (!agent.hasPath)
                    return false;

                if (agent.pathStatus !=
                    NavMeshPathStatus.PathComplete)
                    return false;

                return agent.remainingDistance <=
                       agent.stoppingDistance;
            }
        }

        private void Awake()
        {
            Configure();
        }

        // Initialize the NavMeshAgent component.
        public void Configure()
        {
            if (agent == null)
            {
                agent = GetComponent<NavMeshAgent>();
            }
        }

        // Move the enemy to a destination.
        // Returns true if the destination request is accepted.
        public bool MoveTo(Vector3 position)
        {
            if (!IsReady)
                return false;

            agent.isStopped = false;

            return agent.SetDestination(position);
        }

        // Stop the enemy's movement.
        public void Stop()
        {
            if (!IsReady)
                return;

            agent.isStopped = true;
        }

        // Move an existing agent to another valid NavMesh position.
        public bool TryWarp(Vector3 position)
        {
            if (!IsReady)
                return false;

            return agent.Warp(position);
        }
    }
}
