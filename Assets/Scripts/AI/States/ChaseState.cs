namespace ZENGGame.AI.States
{
    public class ChaseState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        public ChaseState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
        }

        public void Tick()
        {
            if (controller.Target == null)
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.PatrolState
                    );

                return;
            }

            // 能看到玩家
            if (controller.CanSeeTarget())
            {
                controller.LastKnownPosition =
                    controller.Target.position;

                // 进入攻击距离
                if (controller
                    .IsTargetInAttackRange())
                {
                    controller.Navigation.Stop();

                    controller
                        .StateMachine
                        .ChangeState(
                            controller.AttackState
                        );

                    return;
                }

                controller.Navigation.MoveTo(
                    controller.Target.position
                );
            }
            else
            {
                // 看不到玩家
                // 去最后出现的位置调查

                controller
                    .StateMachine
                    .ChangeState(
                        controller
                            .InvestigateState
                    );
            }
        }

        public void Exit()
        {
        }
    }
}