using System.Xml;
using UnityEngine;
using ZENGGame.AI.States;
using ZENGGame.Character;
using ZENGGame.Character.Components;

namespace ZENGGame.AI
{
    public class EnemyAIController :
        MonoBehaviour
    {
        [Header("References")]

        [SerializeField]
        private Creature controlledCreature;

        [SerializeField]
        private Transform target;

        [SerializeField]
        private NavigationAgent navigation;

        [SerializeField]
        private PatrolRoute patrolRoute;

        [Header("AI Settings")]

        [SerializeField]
        private float attackRange = 2f;

        [SerializeField]
        private float retreatHealthPercentage =
            0.2f;

        public Creature ControlledCreature =>
            controlledCreature;

        public Transform Target =>
            target;

        public NavigationAgent Navigation =>
            navigation;

        public PatrolRoute PatrolRoute =>
            patrolRoute;

        public Vector3 LastKnownPosition
        {
            get;
            set;
        }

        public EnemyStateMachine StateMachine
        {
            get;
            private set;
        }

        public IdleState IdleState
        {
            get;
            private set;
        }

        public PatrolState PatrolState
        {
            get;
            private set;
        }

        public InvestigateState InvestigateState
        {
            get;
            private set;
        }

        public ChaseState ChaseState
        {
            get;
            private set;
        }

        public AttackState AttackState
        {
            get;
            private set;
        }

        public RetreatState RetreatState
        {
            get;
            private set;
        }

        public StunnedState StunnedState
        {
            get;
            private set;
        }

        public DeadState DeadState
        {
            get;
            private set;
        }

        private void Awake()
        {
            if (controlledCreature == null)
            {
                controlledCreature =
                    GetComponent<Creature>();
            }

            if (navigation == null)
            {
                navigation =
                    GetComponent<
                        NavigationAgent
                    >();
            }

            if (patrolRoute == null)
            {
                patrolRoute =
                    GetComponent<
                        PatrolRoute
                    >();
            }

            StateMachine =
                new EnemyStateMachine();

            IdleState =
                new IdleState(this);

            PatrolState =
                new PatrolState(this);

            InvestigateState =
                new InvestigateState(this);

            ChaseState =
                new ChaseState(this);

            AttackState =
                new AttackState(this);

            RetreatState =
                new RetreatState(this);

            StunnedState =
                new StunnedState(this);

            DeadState =
                new DeadState(this);
        }

        private void Start()
        {
            StateMachine.ChangeState(
                IdleState
            );
        }

        private void Update()
        {
            // 死亡优先级最高
            if (controlledCreature != null &&
                !controlledCreature.IsAlive)
            {
                if (StateMachine.CurrentState
                    != DeadState)
                {
                    StateMachine.ChangeState(
                        DeadState
                    );
                }

                return;
            }

            // 低血量撤退
            if (ShouldRetreat())
            {
                if (StateMachine.CurrentState
                    != RetreatState)
                {
                    StateMachine.ChangeState(
                        RetreatState
                    );
                }
            }

            StateMachine.Tick();
        }

        public void SetTarget(
            Transform newTarget)
        {
            target = newTarget;
        }

        public bool CanSeeTarget()
        {
            if (target == null)
                return false;

            DetectionComponent detection =
                controlledCreature.Detection;

            if (detection == null)
                return false;

            return detection.CanDetect(
                target
            );
        }

        public float DistanceToTarget()
        {
            if (target == null)
                return float.MaxValue;

            return Vector3.Distance(
                transform.position,
                target.position
            );
        }

        public bool IsTargetInAttackRange()
        {
            return
                DistanceToTarget()
                <= attackRange;
        }

        public bool ShouldRetreat()
        {
            if (controlledCreature == null ||
                controlledCreature.Health == null)
                return false;

            float percentage =
                controlledCreature
                    .Health
                    .CurrentHealth
                /
                controlledCreature
                    .Health
                    .MaxHealth;

            return percentage
                   <= retreatHealthPercentage;
        }

        public Creature GetTargetCreature()
        {
            if (target == null)
                return null;

            return target.GetComponent<
                Creature
            >();
        }

        public void Stun(
            float duration)
        {
            StunnedState.SetDuration(
                duration
            );

            StateMachine.ChangeState(
                StunnedState
            );
        }

        //后续完成项目将其删除 从这段开始
        private void OnGUI()
        {
            if (StateMachine == null ||
                StateMachine.CurrentState == null)
                return;

            Vector3 screenPosition =
                Camera.main != null
                ? Camera.main.WorldToScreenPoint(
                    transform.position + Vector3.up * 2.5f)
                : Vector3.zero;

            if (screenPosition.z <= 0f)
                return;

            GUI.Label(
                new Rect(
                    screenPosition.x - 50f,
                    Screen.height - screenPosition.y,
                    120f,
                    25f),
                StateMachine.CurrentState.GetType().Name
            );
        }

        //后续完成项目将其删除 到这段结束
    }
}