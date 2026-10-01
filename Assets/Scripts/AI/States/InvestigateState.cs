using UnityEngine;

namespace ZENGGame.AI.States
{
    public class InvestigateState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        private float searchTimer;

        private const float
            SearchDuration = 4f;

        public InvestigateState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
            searchTimer = 0f;

            controller.Navigation.MoveTo(
                controller
                    .LastKnownPosition
            );
        }

        public void Tick()
        {
            // 再次发现玩家
            if (controller.CanSeeTarget())
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.ChaseState
                    );

                return;
            }

            searchTimer +=
                Time.deltaTime;

            if (searchTimer >=
                SearchDuration)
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