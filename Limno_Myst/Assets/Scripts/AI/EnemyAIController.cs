using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyAIAnimationController))]
public class EnemyAIController : AIController
{
    [SerializeField] private Transform player;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField, Min(1f)] private float patrolRadius = 8f; // Radius within which to sample random patrol points if no patrol points are defined
    [SerializeField, Min(1)] private int patrolSampleAttempts = 8; // Number of attempts to find a valid patrol point if no patrol points are defined

    public Transform Player => player;
    public float AttackRange => attackRange;
    public EnemyAIAnimationController AnimationController { get; private set; }
    private PlayerMovement playerMovement;
    private int nextPatrolPointIndex;

    protected override void Awake()
    {
        base.Awake();
        AnimationController = GetComponent<EnemyAIAnimationController>();
        StateMachine.StateChanged += AnimationController.SetAIState;

        if (player == null)
        {
            PlayerMovement playerComponent = FindAnyObjectByType<PlayerMovement>();
            if (playerComponent != null)
            {
                player = playerComponent.transform;
            }
        }

        if (player != null)
        {
            playerMovement = player.GetComponent<PlayerMovement>();
        }
    }

    protected override void RegisterStates()
    {
        StateMachine.AddState(new IdleState(this));
        StateMachine.AddState(new PatrolState(this));
        StateMachine.AddState(new ChaseState(this));
        StateMachine.AddState(new AttackState(this));
    }

    protected override void SetInitialState()
    {
        StateMachine.TransitionToState(StateTypes.Idle);
    }

    public bool CanDetectTarget()
    {
        if (player == null || (playerMovement != null && playerMovement.IsHidden))
        {
            return false;
        }

        return (player.position - transform.position).sqrMagnitude <= detectionRadius * detectionRadius;
    }

    public void MoveToPlayer()
    {
        if (Agent.isOnNavMesh && player != null)
        {
            Agent.isStopped = false;
            Agent.SetDestination(player.position);
        }
    }

    public void MoveToNextPatrolPoint()
    {
        if (!Agent.isOnNavMesh)
        {
            return;
        }

        Agent.isStopped = false;

        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            for (int attempt = 0; attempt < patrolPoints.Length; attempt++)
            {
                Transform point = patrolPoints[nextPatrolPointIndex % patrolPoints.Length];
                nextPatrolPointIndex++;
                if (point != null)
                {
                    Agent.SetDestination(point.position);
                    return;
                }
            }
        }

        for (int attempt = 0; attempt < patrolSampleAttempts; attempt++)
        {
            Vector3 randomOffset = Random.insideUnitSphere * patrolRadius;
            randomOffset.y = 0f;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position + randomOffset, out hit, patrolRadius, Agent.areaMask))
            {
                Agent.SetDestination(hit.position);
                return;
            }
        }
    }

    public void StopMoving()
    {
        if (Agent.isOnNavMesh)
        {
            Agent.isStopped = true;
            Agent.ResetPath();
        }
    }
}
