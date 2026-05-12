using UnityEngine;
using UnityEngine.AI;

public class BasicLocomotionWithAI: MonoBehaviour
{
    [Header("Player & Vision")]
    public Transform player;
    public float sightRange = 12f;

    [Header("Wandering")]
    public float wanderRadius = 6f;

    [Header("Movement Speeds (Realistic)")]
    public float walkSpeed = 1.6f;   // Matches Speed = 1 in blend tree
    public float runSpeed = 3.2f;    // Matches Speed = 2 in blend tree

    [Header("State Timing")]
    public float minStateTime = 0.2f;

    private NavMeshAgent agent;
    private Animator anim;

    private float idleTimer = 0f;
    private float idleDuration = 4f;
    private float stateTimer = 0f;

    private enum State { Idle, Wander, Chase }
    private State currentState = State.Idle;

    // -----------------------------
    // Locomotion System
    // -----------------------------

    [Header("Locomotion Debug (Raw Values)")]
    public float rawSpeed;
    public float rawDirection;

    [Header("Locomotion Debug (Smoothed Values)")]
    public float smoothedSpeed;
    public float smoothedDirection;

    [Header("Smoothing Settings")]
    public float speedSmoothTime = 0.15f;
    public float directionSmoothTime = 0.1f;

    private float speedSmoothVelocity;
    private float directionSmoothVelocity;

    [Header("Override Controls")]
    public bool overrideValues = false;
    public float overrideSpeed = 0f;
    public float overrideDirection = 0f;

    // -----------------------------
    // Unity Methods
    // -----------------------------

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        stateTimer += Time.deltaTime;

        HandleLocomotion();

        bool seesPlayer = Vector3.Distance(transform.position, player.position) < sightRange;

        if (seesPlayer)
        {
            TrySwitchState(State.Chase);
        }
        else
        {
            if (currentState == State.Chase)
                TrySwitchState(State.Idle);

            if (currentState == State.Idle)
                HandleIdle();
            else if (currentState == State.Wander)
                HandleWander();
        }

        if (currentState == State.Chase)
            HandleChase();
    }

    // -----------------------------
    // Locomotion System
    // -----------------------------

    void HandleLocomotion()
    {
        if (overrideValues)
        {
            anim.SetFloat("Speed", overrideSpeed);
            anim.SetFloat("Direction", overrideDirection);

            rawSpeed = overrideSpeed;
            rawDirection = overrideDirection;
            smoothedSpeed = overrideSpeed;
            smoothedDirection = overrideDirection;
            return;
        }

        Vector3 localVel = transform.InverseTransformDirection(agent.velocity);

        // Match EXACT locomotion blend tree ranges
        rawSpeed = Mathf.Clamp(localVel.z, -1f, 2f);     // Backwards → Walk → Run
        rawDirection = Mathf.Clamp(localVel.x, -2f, 2f); // Run Left → Walk → Run Right

        smoothedSpeed = Mathf.SmoothDamp(smoothedSpeed, rawSpeed, ref speedSmoothVelocity, speedSmoothTime);
        smoothedDirection = Mathf.SmoothDamp(smoothedDirection, rawDirection, ref directionSmoothVelocity, directionSmoothTime);

        anim.SetFloat("Speed", smoothedSpeed);
        anim.SetFloat("Direction", smoothedDirection);
    }

    // -----------------------------
    // AI Behaviour
    // -----------------------------

    void HandleIdle()
    {
        agent.isStopped = true;
        idleTimer += Time.deltaTime;

        if (idleTimer >= idleDuration)
        {
            idleTimer = 0f;
            TrySwitchState(State.Wander);
        }
    }

    void HandleWander()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed; // 1.6f

        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
            randomDir += transform.position;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDir, out hit, wanderRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    void HandleChase()
    {
        agent.isStopped = false;
        agent.speed = runSpeed; // 3.2f
        agent.SetDestination(player.position);
    }

    void TrySwitchState(State newState)
    {
        if (currentState == newState)
            return;

        if (stateTimer < minStateTime)
            return;

        stateTimer = 0f;
        currentState = newState;
    }
}