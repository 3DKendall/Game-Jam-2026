using UnityEngine;

[CreateAssetMenu(fileName = "NewMask", menuName = "Game/Masks")]
public class MaskData : ScriptableObject
{
    public string maskName;      // Optional: display name
    public Sprite icon;          // The icon to show in UI
    [TextArea] public string description; // The text description
    public float abilityDuration;   // Duration of the ability
    public float abilityCooldown;   // Cooldown of the ability
    // Add other fields you need (like behavior type, etc.)
}
