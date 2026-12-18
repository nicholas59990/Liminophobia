using System.Runtime.CompilerServices;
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

    [Header("Shadow Light Protection")]
    [SerializeField] private bool lightProtectionEnabled = false; // Enable this only for shadow
    [SerializeField] private float retreatDistanceBeyondLight = 8f; // How far beyond the light range Shadow retreats
    [SerializeField] private float lightRetreatSampleRadius = 10f; // Radius used to find a valid NavMesh retreat position

    [Header("Flashlight Sound Detection")]
    [SerializeField] private bool hearsFlashlight = false; // Enable this only for Entity 0565
    private Vector3 flashlightSoundPosition;
    private bool heardFlashlight;
    private bool investigatingFlashlight;
    private Light[] pointLights; // Stores the Point Lights in the level
    private bool retreatDestinationSet; // Prevents Shadow from repeatedly resetting its retreat destination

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

        // Finds the lights after the level has generated
        pointLights = FindObjectsByType<Light>(FindObjectsSortMode.None);
    }

    // Handles Shadow's light protection & Entity 0565's flashlight hearing
    protected override void Update()
    {
        if (lightProtectionEnabled && IsPlayerProtectedByLight())
        {
            RetreatFromLight();
            return;
        }

        // Allows the normal enemy AI to work when the player is not protected
        retreatDestinationSet = false;

        // Starts inveestigating when Entity 0565 hears the flashlight
        if (hearsFlashlight && heardFlashlight && Agent.isOnNavMesh)
        {
            NavMeshHit hit;

            // Finds a valid position on the NavMesh near the sound
            if (NavMesh.SamplePosition(flashlightSoundPosition, out hit, 3f, Agent.areaMask))
            {
                Agent.isStopped = false;
                Agent.SetDestination(hit.position);

                // Uses the exisiting Patrol state for the investigtion
                if (StateMachine.GetCurrentStateType() != StateTypes.Patrol)
                {
                    TransitionToState(StateTypes.Patrol);
                }

                investigatingFlashlight = true;
            }

            heardFlashlight = false;
        }

        // Prevents normal AI behaviour from overriding the investigation destination
        if (investigatingFlashlight)
        {
            if (!Agent.pathPending && Agent.remainingDistance <= Agent.stoppingDistance)
            {
                investigatingFlashlight = false;

                // Chooses a new patrol destination after investigating
                MoveToNextPatrolPoint();
            }
            
            return;
        }

        base.Update();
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

        // Shadow cannot detect the player while they are inside an active Point Light
        if (lightProtectionEnabled && IsPlayerProtectedByLight())
        {
            return false;
        }

        return (player.position - transform.position).sqrMagnitude <= detectionRadius * detectionRadius;
    }

    // Checks whether the player is inside the range of an active Point Light
    private bool IsPlayerProtectedByLight()
    {
        if (player == null || pointLights == null)
        {
            return false;
        }

        foreach (Light pointLight in pointLights)
        {
            if (pointLight == null || !pointLight.isActiveAndEnabled || pointLight.type != LightType.Point)
            {
                continue;
            }

            float distance = Vector3.Distance(player.position, pointLight.transform.position);

            if (distance <= pointLight.range)
            {
                return true;
            }
        }

        return false;
    }

    // Moves Shadow away from the light instead of allowing it to wait near the player
    private void RetreatFromLight()
    {
        if (!Agent.isOnNavMesh)
        {
            return;
        }

        // Only chooses a retreat destination once while the player stays protected
        if (retreatDestinationSet)
        {
            return;
        }

        Light protectedLight = null;

        // Finds the light currently protecting the player
        foreach (Light pointLight in pointLights)
        {
            if (pointLight == null || !pointLight.isActiveAndEnabled || pointLight.type != LightType.Point)
            {
                continue;
            }

            if (Vector3.Distance(player.position, pointLight.transform.position) <= pointLight.range)
            {
                protectedLight = pointLight;
                break;
            }
        }

        if (protectedLight == null)
        {
            return;
        }

        // Calculates a direction away from the light
        Vector3 retreatDirection = transform.position - protectedLight.transform.position;
        retreatDirection.y = 0f;

        // Uses the direction away from the player if Shadow is at the light's center
        if (retreatDirection.sqrMagnitude < 0.01f)
        {
            retreatDirection = transform.position - player.position;
            retreatDirection.y = 0f;
        }

        // If Shadow & the player are also at the same position
        if (retreatDirection.sqrMagnitude < 0.01f)
        {
            retreatDirection = Vector3.back;
        }

        retreatDirection.Normalize();

        // Sets a destination beyond the light's range
        Vector3 retreatPosition = protectedLight.transform.position + retreatDirection * (protectedLight.range + retreatDistanceBeyondLight);

        NavMeshHit hit;

        Agent.isStopped = false;

        if (NavMesh.SamplePosition(retreatPosition, out hit, lightRetreatSampleRadius, Agent.areaMask))
        {
            Agent.SetDestination(hit.position);
            retreatDestinationSet = true;
        }
        else
        {
            // Stops Shadow if no valid retreat position can be found
            StopMoving();
            retreatDestinationSet = true;
        }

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

    // Called when the player manually switches the flashlight on/off
    public void HearFlashlight(Vector3 soundPosition)
    {
        // Ignore the sound if this enemy can not hear the flashlight
        if (!hearsFlashlight)
        {
            return;
        }

        // Never interrupt chasing or attacking
        StateTypes currentState = StateMachine.GetCurrentStateType();

        if (currentState == StateTypes.Chase || currentState == StateTypes.Attack)
        {
            return;
        }

        // Update the investigation location
        flashlightSoundPosition = soundPosition;
        heardFlashlight = true;
    }

    // Enables or disables flashlight sound detection for this enemy
    public void SetFlashlightHearing(bool enabled)
    {
        hearsFlashlight = enabled;
    }
}
