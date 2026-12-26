
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Erlik : MonoBehaviour
{
    [Header("Walking")]
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private bool startMovingRight = false;
    [SerializeField] private bool turnAtLedges = false;
    [SerializeField] private LayerMask obstacleLayers;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private int direction; // -1 = left, 1 = right
    private bool isSquashed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); // Empty until Part 7; that is fine.
        direction = startMovingRight ? 1 : -1;
    }

    private void FixedUpdate()
    {
        if (isSquashed) return;

        if (WallAhead() || (turnAtLedges && LedgeAhead()))
        {
            direction = -direction;
        }

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        // Face the way we walk. If it walks backwards, change > to <.
        spriteRenderer.flipX = direction > 0;
    }

    // Is there a wall or another enemy just in front?
    private bool WallAhead()
    {
        Bounds b = col.bounds;
        float frontX = direction > 0 ? b.max.x + 0.02f : b.min.x - 0.02f;
        Vector2 origin = new Vector2(frontX, b.center.y);
        return Physics2D.Raycast(origin, Vector2.right * direction, 0.1f, obstacleLayers);
    }

    // Is there no ground just in front of our feet?
    private bool LedgeAhead()
    {
        Bounds b = col.bounds;
        float frontX = direction > 0 ? b.max.x + 0.05f : b.min.x - 0.05f;
        Vector2 origin = new Vector2(frontX, b.min.y + 0.05f);
        return !Physics2D.Raycast(origin, Vector2.down, 0.3f, obstacleLayers);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isSquashed || !collision.gameObject.CompareTag("Player")) return;

        // If the player's feet are higher than our middle, it landed on top.
        float playerFeet = collision.collider.bounds.min.y;
        if (playerFeet > col.bounds.center.y)
        {
            Squash();
            collision.gameObject.GetComponent<PlayerController>().Bounce();
        }
        else
        {
            GameManager.Instance.PlayerHit();
        }
    }

    private void Squash()
    {
        isSquashed = true;

        // Stop moving and stop colliding.
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;
        if (animator != null) animator.enabled = false;

        // Flatten to half height, keeping the feet on the ground.
        float height = spriteRenderer.bounds.size.y;
        transform.localScale = new Vector3(1f, 0.5f, 1f);
        rb.position += Vector2.down * (height * 0.25f);

        Destroy(gameObject, 0.5f);
    }
}
