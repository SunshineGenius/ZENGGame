using UnityEngine;

namespace ZENGGame.AI.States
{
    public class DeadState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        public DeadState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
            controller.Navigation.Stop();

            Debug.Log(
                controller.name +
                " entered Dead State."
            );
        }

        public void Tick()
        {
            // Dead State 不做任何事情
        }

        public void Exit()
        {
        }
    }
}