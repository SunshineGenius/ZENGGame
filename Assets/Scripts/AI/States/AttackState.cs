using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.AI.States
{
    public class AttackState :
        IEnemyState
    {
        private readonly
            EnemyAIController controller;

        private float attackTimer;

        private const float
            AttackCooldown = 1.2f;

        public AttackState(
            EnemyAIController controller)
        {
            this.controller =
                controller;
        }

        public void Enter()
        {
            attackTimer =
                AttackCooldown;
        }

        public void Tick()
        {
            if (!controller.CanSeeTarget())
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller
                            .InvestigateState
                    );

                return;
            }

            if (!controller
                .IsTargetInAttackRange())
            {
                controller
                    .StateMachine
                    .ChangeState(
                        controller.ChaseState
                    );

                return;
            }

            attackTimer +=
                Time.deltaTime;

            if (attackTimer <
                AttackCooldown)
                return;

            Creature targetCreature =
                controller
                    .GetTargetCreature();

            if (targetCreature == null)
                return;

            controller
                .ControlledCreature
                .Combat
                .TryAttack(
                    targetCreature
                );

            attackTimer = 0f;
        }

        public void Exit()
        {
        }
    }
}