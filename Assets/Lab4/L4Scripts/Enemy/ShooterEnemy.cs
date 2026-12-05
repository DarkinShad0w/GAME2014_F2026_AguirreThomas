using System;
using UnityEngine;

public class ShooterEnemy : EnemyBehaviour
{
    public static event Action Shot;

    [Header("Shooting")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 8f;
    [SerializeField] private float timeBetweenShots = 1.5f;
    [SerializeField] private float firstShotDelay = 0.3f;
    [SerializeField] private bool aimAtPlayer = true;
    [SerializeField] private bool facePlayer = true;

    private PlayerDetector detector;
    private Vector3 firePointLocal;
    private float shootTimer;

    protected override void Awake()
    {
        base.Awake();

        if (firePoint != null)
            firePointLocal = firePoint.localPosition;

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

    private void Update()
    {
        if (detector == null || !detector.CanSeePlayer || detector.Player == null)
            return;

        if (facePlayer)
            FacePlayer();

        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = timeBetweenShots;
        }
    }

    protected override void Move()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocityY);
    }

    protected override bool ShouldTurn()
    {
        return false;
    }

    private void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning($"{name}: no Bullet Prefab assigned.", this);
            return;
        }

        Vector2 spawn = FirePosition();
        Vector2 dir = aimAtPlayer ? (detector.TargetPoint - spawn).normalized
            : Vector2.right * direction;

        Bullet bullet = Instantiate(bulletPrefab, spawn, Quaternion.identity);
        bullet.Launch(dir, bulletSpeed);

        Shot?.Invoke();
    }

    private Vector2 FirePosition()
    {
        if (firePoint == null)
            return transform.position;

        Vector3 local = new Vector3(Mathf.Abs(firePointLocal.x) * direction, firePointLocal.y, 0f);
        return transform.TransformPoint(local);
    }

    private void FacePlayer()
    {
        float dx = detector.Player.position.x - transform.position.x;
        int wanted = dx >= 0f ? 1 : -1;

        if (wanted != direction)
            Turn();
    }

    private void OnPlayerDetected()
    {
        Debug.Log($"{name} detected the player!", this);
        shootTimer = firstShotDelay;
    }

    private void OnPlayerLost()
    {
        Debug.Log($"{name} lost sight of the player.", this);
    }

    protected override void OnDrawGizmosSelected()
    {
        if (firePoint == null)
            return;

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(firePoint.position, 0.1f);
    }
}
