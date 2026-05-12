using UnityEngine;
using UnityEngine.AI;

public class EnemyMeleeAI : MonoBehaviour
{
    [Header("Player & Vision")]
    public Transform player;
    public float sightRange = 12f;
    public float attackRange = 2.2f;

    [Header("Wandering")]
    public float wanderRadius = 6f;

    [Header("Movement Speeds (Realistic)")]
    public float walkSpeed = 1.6f;
    public float runSpeed = 3.2f;

    [Header("State Timing")]
    public float minStateTime = 0.2f;
    public float attackCooldown = 1.4f;

    private NavMeshAgent agent;
    private Animator anim;

    private float idleTimer = 0f;
    private float idleDuration = 4f;
    private float stateTimer = 0f;
    private float attackTimer = 0f;

    private enum State { Idle, Wander, Chase, Attack }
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

        // Equip axe immediately
        anim.SetBool("IsArmed", true);
    }

    void Update()
    {
        stateTimer += Time.deltaTime;
        attackTimer += Time.deltaTime;

        HandleLocomotion();

        float dist = Vector3.Distance(transform.position, player.position);
        bool seesPlayer = dist < sightRange;

        if (seesPlayer)
        {
            if (dist <= attackRange)
                TrySwitchState(State.Attack);
            else
                TrySwitchState(State.Chase);
        }
        else
        {
            if (currentState == State.Chase || currentState == State.Attack)
                TrySwitchState(State.Idle);

            if (currentState == State.Idle)
                HandleIdle();
            else if (currentState == State.Wander)
                HandleWander();
        }

        if (currentState == State.Chase)
            HandleChase();

        if (currentState == State.Attack)
            HandleAttack();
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

        rawSpeed = Mathf.Clamp(localVel.z, -1f, 2f);
        rawDirection = Mathf.Clamp(localVel.x, -2f, 2f);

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
        agent.speed = walkSpeed;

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
        agent.speed = runSpeed;
        agent.SetDestination(player.position);
    }

    void HandleAttack()
    {
        agent.isStopped = true;

        // Face the player
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            anim.SetTrigger("Attack"); // correct trigger
        }

        if (Vector3.Distance(transform.position, player.position) > attackRange)
            TrySwitchState(State.Chase);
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

    // -----------------------------
    // Public Hit Reaction
    // -----------------------------

    public void TakeHit()
    {
        anim.SetTrigger("BeenHit");
    }

    // -----------------------------
    // Damage Event (called from animation)
    // -----------------------------

    public int damageAmount = 20;

    void DealDamage()
    {
        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damageAmount);
            }
        }
    }
}