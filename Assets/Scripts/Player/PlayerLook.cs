using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody; // assign your player capsule here
    public Camera playerCamera;  // assign your camera here

    [Header("Look Settings")]
    public float mouseSensitivity = 1f;
    public float controllerSensitivity = 100f;
    public float verticalClampMin = -85f;
    public float verticalClampMax = 85f;

    private float xRotation = 0f;

    // This function receives the Vector2 from InputManager
    public void Look(Vector2 input)
    {
        float deltaX;
        float deltaY;

        if (Gamepad.current != null) // controller stick
        {
            // scale stick input by sensitivity and frame time
            deltaX = input.x * controllerSensitivity * Time.deltaTime;
            deltaY = input.y * controllerSensitivity * Time.deltaTime;
        }
        else // mouse
        {
            // scale mouse input directly (already per frame)
            deltaX = input.x * mouseSensitivity;
            deltaY = input.y * mouseSensitivity;
        }

        // vertical rotation
        xRotation -= deltaY;
        xRotation = Mathf.Clamp(xRotation, verticalClampMin, verticalClampMax);
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // horizontal rotation
        playerBody.Rotate(Vector3.up * deltaX);
    }


}
