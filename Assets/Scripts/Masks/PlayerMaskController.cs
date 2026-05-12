using UnityEngine;
using System;

public class PlayerMaskController : MonoBehaviour
{
    public MaskData currentMask { get; private set; }

    // Event fired whenever the player equips a new mask
    public static event Action<MaskData> OnMaskChanged;

    // Call this when picking up a mask
    public void EquipMask(MaskData newMask)
    {
        if (newMask == null) return;

        currentMask = newMask;

        // Broadcast the event so UI or other systems can react
        OnMaskChanged?.Invoke(newMask);

        Debug.Log($"Player equipped mask: {newMask.name}");
    }
}
