using System;
using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    [Header("Sensing")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField, Range(1f, 360f)] private float viewAngle = 120f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Vector2 eyeOffset = new Vector2(0f, 0.5f);

    [Header("Line of Sight")]
    [SerializeField] private bool requireLineOfSight = true;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Timing")]
    [SerializeField] private float checkInterval = 0.1f;
    [SerializeField] private float loseSightDelay = 0.5f;

    public event Action PlayerDetected;
    public event Action PlayerLost;

    public bool CanSeePlayer { get; private set; }
    public Transform Player { get; private set; }
    public Vector2 TargetPoint { get; private set; }

    private EnemyBehaviour enemy;
    private float checkTimer;
    private float lastSeenTime;

    // Debug info for gizmos
    private Vector2 lastTargetPoint;
    private bool hasTarget;
    private bool lastCheckSaw;

    private void Awake()
    {
        enemy = GetComponent<EnemyBehaviour>();
    }

    private void Update()
    {
        checkTimer -= Time.deltaTime;

        if (checkTimer > 0f)
            return;

        checkTimer = checkInterval;
        bool seesNow = CheckForPlayer();

        if (seesNow)
        {
            lastSeenTime = Time.time;

            if (!CanSeePlayer)
            {
                CanSeePlayer = true;
                PlayerDetected?.Invoke();
            }
        }
        else if (CanSeePlayer && Time.time >= lastSeenTime + loseSightDelay)
        {
            CanSeePlayer = false;
            Player = null;
            PlayerLost?.Invoke();
        }
    }

    private bool CheckForPlayer()
    {
        Vector2 eye = EyePosition();
        Collider2D hit = Physics2D.OverlapCircle(eye, detectionRadius, playerLayer);

        hasTarget = hit != null;
        lastCheckSaw = false;

        if (!hasTarget)
            return false;

        lastTargetPoint = hit.bounds.center;
        Vector2 toPlayer = lastTargetPoint - eye;

        // Sensing: inside the view cone
        if (!IsInViewAngle(toPlayer))
            return false;

        // Line of sight
        if (requireLineOfSight && Physics2D.Raycast(eye, toPlayer.normalized, toPlayer.magnitude, obstacleLayer))
            return false;

        Player = hit.attachedRigidbody != null ? hit.attachedRigidbody.transform : hit.transform;
        TargetPoint = lastTargetPoint;
        lastCheckSaw = true;
        return true;
    }

    private bool IsInViewAngle(Vector2 toTarget)
    {
        if (viewAngle >= 360f)
            return true;

        Vector2 forward = Vector2.right * Facing();
        return Vector2.Angle(forward, toTarget) <= viewAngle / 2f;
    }

    private int Facing()
    {
        EnemyBehaviour e = enemy != null ? enemy : GetComponent<EnemyBehaviour>();   // GetComponent for gizmos in edit mode
        return e != null ? e.Direction : 1;
    }

    private Vector2 EyePosition()
    {
        return (Vector2)transform.position + new Vector2(eyeOffset.x * Facing(), eyeOffset.y);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 eye = EyePosition();
        int facing = Facing();

        // Detection radius
        UnityEditor.Handles.color = new Color(1f, 1f, 0f, 0.6f);
        UnityEditor.Handles.DrawWireDisc(eye, Vector3.forward, detectionRadius);

        // View cone
        if (viewAngle < 360f)
        {
            Vector3 forward = Vector3.right * facing;
            Vector3 from = Quaternion.Euler(0f, 0f, -viewAngle / 2f) * forward;
            UnityEditor.Handles.color = new Color(1f, 1f, 0f, 0.1f);
            UnityEditor.Handles.DrawSolidArc(eye, Vector3.forward, from, viewAngle, detectionRadius);
        }

        // Line to the player while playing: green = seen, red = blocked or outside the cone
        if (Application.isPlaying && hasTarget)
        {
            Gizmos.color = lastCheckSaw ? Color.green : Color.red;
            Gizmos.DrawLine(eye, lastTargetPoint);
        }
    }
}
