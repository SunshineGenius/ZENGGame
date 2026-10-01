using UnityEngine;

namespace ZENGGame.AI.States
{
    public class IdleState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        private float idleTimer;

        private float idleDuration;

        public IdleState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
            controller.Navigation.Stop();

            idleTimer = 0f;

            idleDuration =
                Random.Range(
                    1.5f,
                    3.5f
                );
        }

        public void Tick()
        {
            if (controller.CanSeeTarget())
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.ChaseState
                    );

                return;
            }

            idleTimer +=
                Time.deltaTime;

            if (idleTimer >=
                idleDuration)
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.PatrolState
                    );
            }
        }

        public void Exit()
        {
        }
    }
}