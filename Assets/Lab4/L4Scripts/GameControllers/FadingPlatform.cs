using System.Collections;
using UnityEngine;

public class FadingPlatform : MonoBehaviour
{
    public enum Mode { Timed, OnTouch }

    [SerializeField] private Mode mode = Mode.Timed;

    [Header("Timing")]
    [SerializeField] private float visibleTime = 2f;
    [SerializeField] private float touchDelay = 0.5f;
    [SerializeField] private float hiddenTime = 1.5f;
    [SerializeField] private float startDelay = 0f;

    [Header("Warning")]
    [SerializeField] private float warningTime = 0.5f;
    [SerializeField] private float blinkSpeed = 10f;

    private SpriteRenderer[] spriteRenderers;
    private Collider2D col;
    private Bounds solidBounds;
    private bool busy;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        if (mode == Mode.Timed)
            StartCoroutine(TimedLoop());
    }

    private IEnumerator TimedLoop()
    {
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(visibleTime - warningTime, 0f));
            yield return Disappear();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (mode != Mode.OnTouch || busy)
            return;

        if (collision.collider.GetComponentInParent<PlayerController>() == null)
            return;

        if (collision.collider.bounds.min.y >= col.bounds.max.y - 0.1f)
            StartCoroutine(TouchRoutine());
    }

    private IEnumerator TouchRoutine()
    {
        busy = true;
        yield return new WaitForSeconds(Mathf.Max(touchDelay - warningTime, 0f));
        yield return Disappear();
        busy = false;
    }

    private IEnumerator Disappear()
    {
        yield return Blink(warningTime);

        SetSolid(false);
        yield return new WaitForSeconds(hiddenTime);

        while (PlayerInside())
            yield return null;

        SetSolid(true);
    }

    private IEnumerator Blink(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            SetSpritesVisible(Mathf.Repeat(t * blinkSpeed, 1f) > 0.5f);
            t += Time.deltaTime;
            yield return null;
        }

        SetSpritesVisible(true);
    }

    private void SetSolid(bool solid)
    {
        if (!solid)
            solidBounds = col.bounds;

        SetSpritesVisible(solid);
        col.enabled = solid;
    }

    private void SetSpritesVisible(bool visible)
    {
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (sr != null)
                sr.enabled = visible;
        }
    }

    private bool PlayerInside()
    {
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(solidBounds.center, solidBounds.size, 0f))
        {
            if (hit.GetComponentInParent<PlayerController>() != null)
                return true;
        }

        return false;
    }
}
