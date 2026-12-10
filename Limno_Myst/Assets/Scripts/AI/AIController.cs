using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class AIController : MonoBehaviour
{
    [Header("Movement and Detection")]
    [SerializeField] protected float detectionRadius = 28f;
    [SerializeField] protected float moveSpeed = 4f;
    public NavMeshAgent Agent { get; private set; }
    public StateMachine StateMachine { get; private set; }

    protected virtual void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Agent.speed = moveSpeed;
        StateMachine = new StateMachine();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        RegisterStates();
        SetInitialState();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        StateMachine.Update();
    }

    protected abstract void RegisterStates();
    protected abstract void SetInitialState();

    public virtual void TransitionToState(StateTypes type)
    {
        StateMachine.TransitionToState(type);
    }

    public bool CheckHandsCollision(out GameObject objectHit, string targetTag, float radius = 1f)
    {
        objectHit = null;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position + Vector3.up, radius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag(targetTag))
            {
                objectHit = hitCollider.gameObject;
                return true;
            }
        }
        return false;
    }
}
