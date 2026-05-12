using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator anim;
    public int damage = 10;
    public float attackRange = 2f;

    private void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    public void Swing()
    {
        anim.SetTrigger("AttackTrigger");
        Debug.Log("Swung");
    }

    // Called by animation event
    public void DealDamage()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out hit, attackRange))
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}