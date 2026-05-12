using UnityEngine;

public class EnemyWeaponHitbox : MonoBehaviour
{
    public int damage = 20;
    public LayerMask playerLayer;

    void OnTriggerEnter(Collider other)
    {
        int otherLayer = other.gameObject.layer;

        Debug.Log("[DAGGER] Hit: " + other.name + " | Layer: " + LayerMask.LayerToName(otherLayer));

        // Check if the collided object is on the Player layer
        if (((1 << otherLayer) & playerLayer) != 0)
        {
            Debug.Log("[DAGGER] Player layer detected! Applying damage...");

            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damage);
            }
            else
            {
                Debug.Log("[DAGGER] PlayerHealth not found on Player object");
            }
        }
        else
        {
            Debug.Log("[DAGGER] Not the Player layer, ignoring");
        }
    }
}