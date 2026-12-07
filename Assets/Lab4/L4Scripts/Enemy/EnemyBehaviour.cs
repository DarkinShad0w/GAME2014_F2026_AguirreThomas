using System;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public static event Action<int> Killed;
    [Header("Movement")]
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected bool startMovingRight = true;

    [Header("Detection")]
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected float edgeCheckDistance = 0.5f;
    [SerializeField] protected float wallCheckDistance = 0.1f;
    [SerializeField] protected float turnCooldown = 0.2f;

    [Header("Damage")]
    [SerializeField] protected bool damagePlayerOnTouch = true;
    [SerializeField] protected int damageAmount = 1;

    [Header("Stomp")]
    [SerializeField] protected bool canBeStomped = true;
    [SerializeField] protected float stompBounce = 10f;

    [Header("Score")]
    [SerializeField] protected int scoreValue = 10;

    [Header("Visuals")]
    [SerializeField] protected bool flipSprite = true;
    [SerializeField] protected bool spriteFacesRight = true;

    protected Rigidbody2D rb;
    protected Collider2D col;
    protected SpriteRenderer spriteRenderer;
    protected int direction;
    protected float lastTurnTime;

    public int Direction => direction != 0 ? direction : (startMovingRight ? 1 : -1);
    public bool IsGrounded { get; private set; }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.freezeRotation = true;
        direction = startMovingRight ? 1 : -1;
        UpdateSprite();
    }
    protected virtual void FixedUpdate()
    {
        IsGrounded = CheckGrounded();

        if (ShouldTurn())
            Turn();

        Move();
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        TryTouchPlayer(other);
    }

    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        TryTouchPlayer(other);
    }

    private void TryTouchPlayer(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        if (IsStomp(other))
            OnStomped(other.attachedRigidbody);
        else
            OnTouchPlayer(player);
    }

    private bool IsStomp(Collider2D playerCollider)
    {
        if (!canBeStomped)
            return false;

        Rigidbody2D playerBody = playerCollider.attachedRigidbody;
        bool falling = playerBody != null && playerBody.linearVelocityY < 0f;
        bool above = playerCollider.bounds.min.y > col.bounds.center.y;

        return falling && above;
    }

    protected virtual void Move()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocityY);
    }

    protected virtual bool ShouldTurn()
    {
        if (Time.time < lastTurnTime + turnCooldown)
            return false;

        if (IsWallAhead())
            return true;

        return IsGrounded && !IsGroundAhead();
    }

    public virtual void Turn()
    {
        direction = -direction;
        lastTurnTime = Time.time;
        UpdateSprite();
    }

    protected virtual void OnTouchPlayer(PlayerHealth player)
    {
        if (damagePlayerOnTouch)
            player.TakeDamage(damageAmount);
    }

    protected virtual void OnStomped(Rigidbody2D playerBody)
    {
        if (playerBody != null)
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocityX, stompBounce);

        Die();
    }

    public virtual void Die()
    {
        Killed?.Invoke(scoreValue);
        EnemyLoot loot = GetComponent<EnemyLoot>();

        if (loot != null)
            loot.DropLoot();

        Destroy(gameObject);
    }

    protected virtual void UpdateSprite()
    {
        if (flipSprite && spriteRenderer != null)
            spriteRenderer.flipX = spriteFacesRight ? direction < 0 : direction > 0;
    }

    protected bool IsWallAhead()
    {
        Bounds wBounds = col.bounds;
        Vector2 origin = new Vector2(FrontX(wBounds), wBounds.center.y);
        return Physics2D.Raycast(origin, Vector2.right * direction, wallCheckDistance, groundLayer);
    }

    protected bool IsGroundAhead()
    {
        Bounds gBounds = col.bounds;
        Vector2 origin = new Vector2(FrontX(gBounds), gBounds.min.y + 0.05f);
        return Physics2D.Raycast(origin, Vector2.down, edgeCheckDistance, groundLayer);
    }

    protected bool CheckGrounded()
    {
        Bounds cBounds = col.bounds;
        Vector2 origin = new Vector2(cBounds.center.x, cBounds.min.y + 0.05f);
        return Physics2D.Raycast(origin, Vector2.down, 0.15f, groundLayer);
    }

    private float FrontX(Bounds bounds) => direction > 0 ? bounds.max.x : bounds.min.x;

    protected Collider2D GetBodyCollider()
    {
        foreach (Collider2D c in GetComponents<Collider2D>())
        {
            if (!c.isTrigger)
                return c;
        }
        return GetComponent<Collider2D>();
    }

    // ------ Gizmos ------
    protected virtual void OnDrawGizmosSelected()
    {
        Collider2D c = col != null ? col : GetComponent<Collider2D>();

        if (c == null)
            return;

        int dir = Application.isPlaying ? direction : (startMovingRight ? 1 : -1);
        Bounds b = c.bounds;
        float frontX = dir > 0 ? b.max.x : b.min.x;

        // Edge check (yellow)
        Gizmos.color = Color.yellow;
        Vector3 edgeOrigin = new Vector3(frontX, b.min.y + 0.05f, 0f);
        Gizmos.DrawLine(edgeOrigin, edgeOrigin + Vector3.down * edgeCheckDistance);

        // Wall check (red)
        Gizmos.color = Color.red;
        Vector3 wallOrigin = new Vector3(frontX, b.center.y, 0f);
        Gizmos.DrawLine(wallOrigin, wallOrigin + Vector3.right * dir * wallCheckDistance);
    }
}
