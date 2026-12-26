using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 14f;

    [Header("Jump feel")]
    [SerializeField] private float fallGravityMultiplier = 1.5f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float bounceForce = 10f;

    [Header("Ground check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.6f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private InputAction moveAction;
    private InputAction jumpAction;

    private float normalGravity;
    private float moveInput;
    private bool jumpPressed;
    private bool jumpReleased;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        normalGravity = rb.gravityScale;

        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
    }

    // Update runs every frame: read the input here.
    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>().x;

        if (jumpAction.WasPressedThisFrame()) jumpPressed = true;
        if (jumpAction.WasReleasedThisFrame()) jumpReleased = true;

        // Face the direction of movement.
        if (moveInput > 0.01f) spriteRenderer.flipX = true;
        else if (moveInput < -0.01f) spriteRenderer.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsGrounded", isGrounded);
    }

    // FixedUpdate runs with the physics: move the Rigidbody here.
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput * moveSpeed;

        if (jumpPressed && isGrounded)
        {
            velocity.y = jumpForce;
        }

        // Letting go of jump early gives a shorter jump.
        if (jumpReleased && velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
        }

        rb.linearVelocity = velocity;

        // Fall faster than you rise, like Mario.
        rb.gravityScale = velocity.y < 0f ? normalGravity * fallGravityMultiplier : normalGravity;

        jumpPressed = false;
        jumpReleased = false;
    }

    public void Bounce(){
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
    }

    // Draws the ground check box in the Scene view when Player is selected.
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
