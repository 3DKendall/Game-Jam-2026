using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Components")]
    private Animator anim;
    private NavMeshAgent agent;
    private EnemyMeleeAI ai;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<EnemyMeleeAI>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Enemy took damage: " + amount + " | HP: " + currentHealth);

        // Play hit reaction
        if (anim != null)
            anim.SetTrigger("BeenHit");

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Enemy died!");

        // Stop AI + movement
        if (agent != null)
            agent.isStopped = true;

        if (ai != null)
            ai.enabled = false;

        // Play death animation
        if (anim != null)
            anim.SetTrigger("Die");

        // Disable collider so player can walk through
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        // Optional: destroy after animation
        Destroy(gameObject, 5f);
    }
}