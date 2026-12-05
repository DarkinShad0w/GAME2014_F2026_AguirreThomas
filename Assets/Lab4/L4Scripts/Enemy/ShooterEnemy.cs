using UnityEngine;

public class ShooterEnemy : EnemyBehaviour
{
    protected override void Awake()
    {
        base.Awake();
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

    protected override void OnDrawGizmosSelected() 
    {

    }
}
