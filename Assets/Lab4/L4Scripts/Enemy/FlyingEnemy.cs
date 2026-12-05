using UnityEngine;

public class FlyingEnemy : EnemyBehaviour
{
    [Header("Vertical Patrol")]
    [SerializeField] private float upDistance = 2f;
    [SerializeField] private float downDistance = 2f;
    [SerializeField] private bool startMovingUp = true;
    //[SerializeField] private bool turnAtObstacles = true;

    private Vector2 startPosition;

    private float TopY => startPosition.y + upDistance;
    private float BottomY => startPosition.y - downDistance;

    protected override void Awake()
    {
        base.Awake();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        startPosition = transform.position;
        direction = startMovingUp ? 1 : -1;
    }

    protected override void Move()
    {
        rb.linearVelocity = new Vector2(0f, direction * moveSpeed);
    }

    protected override bool ShouldTurn()
    {
        float y = rb.position.y;

        if (direction > 0 && y >= TopY) return true;
        if (direction < 0 && y <= BottomY) return true;

        return false;
    }

    protected override void UpdateSprite() { }

    protected override void OnDrawGizmosSelected()
    {
        Vector2 center = Application.isPlaying ? startPosition : (Vector2)transform.position;
        Vector3 top = new Vector3(center.x, center.y + upDistance, 0f);
        Vector3 bottom = new Vector3(center.x, center.y - downDistance, 0f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(bottom, top);
        Gizmos.DrawLine(top + Vector3.left * 0.3f, top + Vector3.right * 0.3f);
        Gizmos.DrawLine(bottom + Vector3.left * 0.3f, bottom + Vector3.right * 0.3f);
    }
}
