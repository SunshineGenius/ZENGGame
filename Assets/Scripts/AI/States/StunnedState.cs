using UnityEngine;

namespace ZENGGame.AI.States
{
    public class StunnedState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        private float duration;

        private float timer;

        public StunnedState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void SetDuration(
            float stunDuration)
        {
            duration =
                stunDuration;
        }

        public void Enter()
        {
            timer = 0f;

            controller.Navigation.Stop();
        }

        public void Tick()
        {
            timer +=
                Time.deltaTime;

            if (timer >= duration)
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.ChaseState
                    );
            }
        }

        public void Exit()
        {
        }
    }
}