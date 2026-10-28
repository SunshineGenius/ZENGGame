
using UnityEngine;

namespace ZENGGame.AI.States
{
    public class PatrolState : IEnemyState
    {
        private readonly EnemyAIController controller;
        private Transform patrolTarget;

        public PatrolState(EnemyAIController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
            if (controller.PatrolRoute == null ||
                !controller.PatrolRoute.HasPoints ||
                controller.Navigation == null ||
                !controller.Navigation.IsReady)
            {
                patrolTarget = null;
                return;
            }

            patrolTarget =
                controller.PatrolRoute.GetCurrentPoint();

            if (patrolTarget != null)
                controller.Navigation.MoveTo(
                    patrolTarget.position);
        }

        public void Tick()
        {
            if (controller.CanSeeTarget())
            {
                controller.StateMachine.ChangeState(
                    controller.ChaseState);
                return;
            }

            if (controller.Navigation == null ||
                !controller.Navigation.IsReady)
                return;

            if (patrolTarget == null)
            {
                if (controller.PatrolRoute == null ||
                    !controller.PatrolRoute.HasPoints)
                {
                    controller.StateMachine.ChangeState(
                        controller.IdleState);
                    return;
                }

                patrolTarget =
                    controller.PatrolRoute.GetCurrentPoint();

                if (patrolTarget != null)
                    controller.Navigation.MoveTo(
                        patrolTarget.position);

                return;
            }

            if (controller.Navigation.HasArrived)
            {
                controller.PatrolRoute.GetNextPoint();

                controller.StateMachine.ChangeState(
                    controller.IdleState);
            }
        }

        public void Exit()
        {
            patrolTarget = null;
        }
    }
}
