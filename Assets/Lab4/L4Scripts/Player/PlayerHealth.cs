using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibilityTime = 1f;
    [SerializeField] private bool flashWhenInvincible = true;

    [Header("Events")]
    public UnityEvent onDamaged;
    public UnityEvent onDied;
    public event Action<int, int> HealthChanged;

    private PlayerRespawn respawn;
    private SpriteRenderer spriteRenderer;
    private int currentHealth;
    private float invincibleUntil;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsInvincible => Time.time < invincibleUntil;
    public bool IsFull => currentHealth >= maxHealth;

    private void Awake()
    {
        respawn = GetComponent<PlayerRespawn>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (!flashWhenInvincible || spriteRenderer == null)
            return;

        spriteRenderer.enabled = !IsInvincible || Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
    }

    public bool Heal(int amount)
    {
        if (amount <= 0 || IsFull)
            return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        HealthChanged?.Invoke(currentHealth, maxHealth);
        return true;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsInvincible)
            return;

        currentHealth = Mathf.Max(currentHealth - amount, 0);
        invincibleUntil = Time.time + invincibilityTime;
        HealthChanged?.Invoke(currentHealth, maxHealth);
        onDamaged?.Invoke();

        if (currentHealth == 0)
        {
            onDied?.Invoke();
            respawn.Respawn();
            currentHealth = maxHealth;
            HealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}
