using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MaskPickup : MonoBehaviour
{
    [Header("Mask Data")]
    [SerializeField] private MaskData maskData;

    [Header("Optional Effects")]
    [SerializeField] private GameObject pickupVFX;
    [SerializeField] private AudioClip pickupSFX;

    private void Reset()
    {
        // Ensure collider is trigger
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerMaskController maskController = other.GetComponent<PlayerMaskController>();
        if (maskController == null)
        {
            Debug.LogWarning("Player entered mask pickup but has no PlayerMaskController.");
            return;
        }

        // Check if player already has this mask (optional if multiple masks allowed later)
        if (maskController.currentMask == maskData)
        {
            Debug.Log("Player already has this mask, ignoring pickup.");
            return;
        }

        // Equip mask
        maskController.EquipMask(maskData);
        Debug.Log($"Mask picked up: {maskData.maskName}");

        // Play VFX if assigned
        if (pickupVFX != null)
            Instantiate(pickupVFX, transform.position, Quaternion.identity);

        // Play SFX if assigned
        if (pickupSFX != null)
            AudioSource.PlayClipAtPoint(pickupSFX, transform.position);

        // Destroy pickup object
        Destroy(gameObject);
    }
}
