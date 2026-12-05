using UnityEngine;

public class ShooterEnemy : EnemyBehaviour
{
    private PlayerDetector detector;

    protected override void Awake()
    {
        base.Awake();

        detector = GetComponent<PlayerDetector>();
        if (detector == null)
        {
            Debug.LogWarning($"{name}: AdvancedEnemy needs a PlayerDetector component.", this);
            return;
        }

        detector.PlayerDetected += OnPlayerDetected;
        detector.PlayerLost += OnPlayerLost;
    }

    private void OnDestroy()
    {
        if (detector != null)
        {
            detector.PlayerDetected -= OnPlayerDetected;
            detector.PlayerLost -= OnPlayerLost;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    protected override void Move()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
    }

    protected override bool ShouldTurn()
    {
        return false;
    }

    protected override void OnTouchPlayer(PlayerHealth player)
    {
        base.OnTouchPlayer(player);
    }

    private void OnPlayerDetected()
    {
        Debug.Log($"{name} detected the player!", this);
    }

    private void OnPlayerLost()
    {
        Debug.Log($"{name} lost sight of the player.", this);
    }

  /*  protected override void OnDrawGizmosSelected() 
    {

    }*/
}
