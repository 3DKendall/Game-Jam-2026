using UnityEngine;
using UnityEngine.UI;

public class MaskUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image maskIcon;        // The UI image to show the mask icon
    [SerializeField] private Text maskDescription;  // The text to show the mask description

    private void OnEnable()
    {
        // Subscribe to mask change event
        PlayerMaskController.OnMaskChanged += UpdateMaskUI;
    }

    private void OnDisable()
    {
        PlayerMaskController.OnMaskChanged -= UpdateMaskUI;
    }

    private void UpdateMaskUI(MaskData newMask)
    {
        if (newMask == null)
        {
            maskIcon.gameObject.SetActive(false);
            maskDescription.text = "";
            return;
        }

        // Show icon and description
        maskIcon.gameObject.SetActive(true);
        maskIcon.sprite = newMask.icon;
        maskDescription.text = newMask.description;

        Debug.Log($"Mask UI updated: {newMask.maskName}");
    }
}
