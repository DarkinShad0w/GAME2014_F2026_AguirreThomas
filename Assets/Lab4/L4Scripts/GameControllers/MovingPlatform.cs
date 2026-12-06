using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public enum MoveDirection { Vertical, Horizontal }

    [SerializeField] private MoveDirection direction = MoveDirection.Vertical;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTime = 0.5f;
    [SerializeField] private float startDelay = 0f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 startPos;
    private Vector2 endPos;
    private Vector2 target;
    private float waitTimer;

    private readonly HashSet<Collider2D> touching = new HashSet<Collider2D>();
    private readonly HashSet<Rigidbody2D> carriedThisStep = new HashSet<Rigidbody2D>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        startPos = rb.position;
        endPos = startPos + Axis() * moveDistance;
        target = endPos;
        waitTimer = startDelay;
    }

    private void FixedUpdate()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 current = rb.position;
        Vector2 next = Vector2.MoveTowards(current, target, speed * Time.fixedDeltaTime);
        Vector2 delta = next - current;

        rb.MovePosition(next);
        CarryRiders(delta);

        if ((next - target).sqrMagnitude < 0.0001f)
        {
            target = target == endPos ? startPos : endPos;
            waitTimer = waitTime;
        }
    }

    private void CarryRiders(Vector2 delta)
    {
        if (delta == Vector2.zero || touching.Count == 0)
            return;

        float top = col.bounds.max.y;
        carriedThisStep.Clear();

        foreach (Collider2D other in touching)
        {
            if (other == null)
                continue;

            Rigidbody2D body = other.attachedRigidbody;
            if (body == null || carriedThisStep.Contains(body))
                continue;

            if (other.bounds.min.y >= top - 0.1f)
            {
                body.position += delta;
                carriedThisStep.Add(body);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody != null && collision.rigidbody.bodyType == RigidbodyType2D.Dynamic)
            touching.Add(collision.collider);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        touching.Remove(collision.collider);
    }

    private Vector2 Axis()
    {
        return direction == MoveDirection.Horizontal ? Vector2.right : Vector2.up;
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D c = col != null ? col : GetComponent<Collider2D>();
        Vector3 start = Application.isPlaying ? (Vector3)startPos : transform.position;
        Vector3 end = start + (Vector3)Axis() * moveDistance;
        Vector3 size = c != null ? c.bounds.size : Vector3.one;
        Vector3 offset = c != null ? c.bounds.center - transform.position : Vector3.zero;

        if (Application.isPlaying) 
            offset = c.bounds.center - (Vector3)rb.position;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(start + offset, end + offset);
        Gizmos.DrawWireCube(start + offset, size);
        Gizmos.DrawWireCube(end + offset, size);
    }
}
