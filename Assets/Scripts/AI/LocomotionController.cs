using UnityEngine;
using UnityEngine.AI;

public class LocomotionController : MonoBehaviour
{
    private Animator anim;
    private NavMeshAgent agent;

    [Header("Debug Locomotion Values (Read Only)")]
    public float speed;
    public float direction;

    [Header("Override Controls")]
    public bool overrideValues = false;
    public float overrideSpeed = 0f;
    public float overrideDirection = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // If override mode is enabled, use manual values
        if (overrideValues)
        {
            anim.SetFloat("Speed", overrideSpeed);
            anim.SetFloat("Direction", overrideDirection);
            return;
        }

        // Normal AI-driven locomotion
        Vector3 localVel = transform.InverseTransformDirection(agent.velocity);

        // Forward/backward movement
        speed = localVel.z;

        // Left/right strafing
        direction = localVel.x;

        // Clamp values for stability
        speed = Mathf.Clamp(speed, -1f, 3f);
        direction = Mathf.Clamp(direction, -1f, 1f);

        // Push values into Animator
        anim.SetFloat("Speed", speed);
        anim.SetFloat("Direction", direction);
    }
}