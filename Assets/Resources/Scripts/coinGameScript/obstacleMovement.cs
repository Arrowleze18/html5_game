using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class obstacleMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public string wallTag = "Wall";

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void FixedUpdate()
    {
        if (GameManager.IsPaused)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (timer.Instance == null || !timer.Instance.played)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        rb.velocity = Vector2.down * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(wallTag))
        {
            Destroy(gameObject);
        }
    }
}
