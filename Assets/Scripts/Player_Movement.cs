using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 14f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Death Settings")]
    public LayerMask deathLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        // Record the exact position where the player started
        startPosition = transform.position;
    }

    void Update()
    {
        // Get left/right input (A/D or Left/Right arrows)
        moveInput = Input.GetAxisRaw("Horizontal");

        // Jump when Space is pressed and player is touching the ground
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        // Check if the GroundCheck circle overlaps with the Ground layer
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Apply horizontal movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // Triggers if the death object has "Is Trigger" checked
    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckDeathCollision(collision.gameObject);
    }

    // Triggers if the death object is a solid collider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDeathCollision(collision.gameObject);
    }

    private void CheckDeathCollision(GameObject hitObject)
    {
        if (((1 << hitObject.layer) & deathLayer) != 0)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        // Stop all falling/moving momentum
        rb.linearVelocity = Vector2.zero;

        // Move player back to their initial starting position
        transform.position = startPosition;
    }
}
