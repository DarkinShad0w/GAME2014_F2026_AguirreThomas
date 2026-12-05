using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image[] hearts;

    [Header("Optional sprites")]
    [SerializeField] private Sprite fullHeart;
    private Sprite emptyHeart;

    private Sprite[] originalSprites;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        originalSprites = new Sprite[hearts.Length];

        for (int i = 0; i < hearts.Length; i++)
            originalSprites[i] = hearts[i] != null ? hearts[i].sprite : null;
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged += UpdateHearts;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHearts;
    }

    void Start()
    {
        if (playerHealth != null)
            UpdateHearts(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void UpdateHearts(int current, int max)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            Image heart = hearts[i];
            if (heart == null)
                continue;

            bool isFull = i < current;

            if (emptyHeart != null)
            {
                heart.enabled = i < max;
                heart.sprite = isFull ? (fullHeart != null ? fullHeart : originalSprites[i]) : emptyHeart;
            }
            else
            {
                heart.enabled = isFull;
            }
        }
    }
}
