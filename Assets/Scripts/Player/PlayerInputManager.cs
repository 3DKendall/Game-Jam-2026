using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    private PlayerControls controls;
    private PlayerMovement movement;
    private PlayerLook look;
    private PlayerCombat combat;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private void Awake()
    {
        controls = new PlayerControls();
        movement = GetComponent<PlayerMovement>();
        look = GetComponent<PlayerLook>();
        combat = GetComponent<PlayerCombat>();
    }

    private void OnEnable()
    {
        controls.Enable();
        var onFoot = controls.OnFoot;

        // Movement
        onFoot.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        onFoot.Movement.canceled += ctx => moveInput = Vector2.zero;

        // Look
        onFoot.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        onFoot.Look.canceled += ctx => lookInput = Vector2.zero;

        // Jump
        if (onFoot.Jump != null)
            onFoot.Jump.performed += ctx => movement.Jump();

        // Attack
        if (onFoot.Attack != null)
            onFoot.Attack.performed += ctx => combat.Swing();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        movement.Movement(moveInput);
        look.Look(lookInput);
    }
}