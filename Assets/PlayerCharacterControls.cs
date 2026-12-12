using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterControls : MonoBehaviour
{
    public Camera camera;
    public Spawner gun = null; // by default a null reference. 
    public CharacterMovement movecomponent;

    // These variables are to hold the Action references
    InputAction attackAction;
    InputAction moveAimAction;
    InputAction jumpAction;

    private void Start()
    { 
        // Find the references to the "Move" and "Jump" and "Attack" actions
        attackAction = InputSystem.actions.FindAction("Attack");
        moveAimAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");

        movecomponent = GetComponent<CharacterMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        gun.isSpawning = attackAction.IsPressed();
        Vector2 moveAimValue = moveAimAction.ReadValue<Vector2>();
        gun.transform.right = moveAimValue;
        Debug.DrawRay(gun.transform.position, moveAimValue * 2, Color.red); // draw the input vector

        movecomponent.moveInput = moveAimValue;
        if (jumpAction.WasPressedThisFrame())
        {
            movecomponent.Jump();
        }
    }
}
