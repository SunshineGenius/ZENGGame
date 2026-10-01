using UnityEngine;

namespace ZENGGame.AI.States
{
    public class RetreatState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        private const float
            RetreatDistance = 8f;

        public RetreatState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
            if (controller.Target == null)
                return;

            Vector3 direction =
                (
                    controller.transform.position
                    -
                    controller.Target.position
                ).normalized;

            Vector3 retreatPosition =
                controller.transform.position
                +
                direction
                *
                RetreatDistance;

            controller.Navigation.MoveTo(
                retreatPosition
            );
        }

        public void Tick()
        {
            // 和玩家拉开距离以后
            // 重新回到巡逻状态

            if (controller
                    .DistanceToTarget()
                >
                RetreatDistance)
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