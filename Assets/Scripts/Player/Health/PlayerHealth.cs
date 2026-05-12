using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Hit Reaction")]
    public Animator anim;

    [Header("UI")]
    public Slider healthSlider;   // assign in Inspector

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (anim == null)
            anim = GetComponent<Animator>();

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player took damage: " + amount + " | Current HP: " + currentHealth);

        if (anim != null)
            anim.SetTrigger("Hit");

        // Update UI ONCE — no Update() loop needed
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
            Die();

        Debug.Log("been hit");
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player died!");

        if (anim != null)
            anim.SetTrigger("Die");

        var move = GetComponent<PlayerMovement>();
        if (move != null)
            move.enabled = false;
    }
}