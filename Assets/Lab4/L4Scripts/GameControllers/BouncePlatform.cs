using UnityEngine;
using UnityEngine.Events;

public class BouncePlatform : MonoBehaviour
{
    [SerializeField] private float bounceForce = 15f;
    [SerializeField] private bool refillJumps = true;

    [Header("Events")]
    public UnityEvent onBounce;

    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (collision.collider.bounds.min.y < col.bounds.max.y - 0.1f)
            return;

        Rigidbody2D body = collision.rigidbody;

        if (body == null)
            return;

        body.linearVelocity = new Vector2(body.linearVelocityX, bounceForce);

        if (refillJumps)
            player.ResetJumps();

        onBounce?.Invoke();
    }

}
