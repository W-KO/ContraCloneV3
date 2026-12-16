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

    // audio source
    public AudioSource runAudio;

    // animation
    public SpriteRenderer spriteRenderer; // set inspector
    public Animator animator;

    private void Start()
    {
        terrainLayerMask = LayerMask.GetMask("Terrain");
        rb = GetComponent<Rigidbody2D>(); // Method to find the Rigidbody2D component attached to the GameObject
        animator = GetComponent<Animator>();
    }

    void Update() // Each frame e.g. 60 Hz
    {

        //want footsteps to play when running
        if (moveInput.x != 0)
        {
            if (runAudio)
            {
                if (!runAudio.isPlaying)
                {
                    runAudio.Play();
                }
            }
        }

        //flip movement
        if (moveInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x > 0) 
        {
            spriteRenderer.flipX = false;
        }
        // animation for movement
        if (animator)
        {
            if (isGrounded)
            {
                if (moveInput.x != 0)
                {
                    animator.Play("Run");
                }
                else
                {
                    animator.Play("Idle");
                }

            }
            else
            {
                animator.Play("Jump");
            }
            
        }
       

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
