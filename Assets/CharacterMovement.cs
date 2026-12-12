//Responsible for any character that can run and jump e.g. enemies that run, player character
using UnityEngine;

public class CharacterMovement : MonoBehaviour
    
{
    public Rigidbody2D rb;
    public float moveSpeed = 6;
    public float jumpSpeed = 10;
    public bool isGrounded = false;
    public Vector2 moveInput;
    public Transform groundCheck;
    public int terrainLayerMask;

    private void Start()
    {
        terrainLayerMask = LayerMask.GetMask("Terrain");
        rb = GetComponent<Rigidbody2D>(); // Method to find the Rigidbody2D component attached to the GameObject
    }

    void Update() // Each frame e.g. 60 Hz
    {
        rb.linearVelocityX = moveInput.x * moveSpeed;

        Collider2D groundCollision = Physics2D.OverlapCircle(
            (Vector2)groundCheck.position,
            0.2f,
            terrainLayerMask
            );
        isGrounded = groundCollision != null;
    }

    public void Jump()
    {       
        //if (boolean expression) {CONTENTS} will execute statements following if the bool expression evaluates to true
        if (isGrounded)
        {
            rb.linearVelocityY = jumpSpeed;
        }
    }
}
