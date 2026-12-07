using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static int Score { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private string prefix = "Score: ";
    [SerializeField] private string resetInScene = "";

    private void Awake()
    {
        if (!string.IsNullOrEmpty(resetInScene) && SceneManager.GetActiveScene().name == resetInScene)
            Score = 0;

        UpdateText();
    }

    private void OnEnable()
    {
        EnemyBehaviour.Killed += OnEnemyKilled;
        Coin.Collected += OnCoinCollected;
    }

    private void OnDisable()
    {
        EnemyBehaviour.Killed -= OnEnemyKilled;
        Coin.Collected -= OnCoinCollected;
    }

    private void OnEnemyKilled(int points)
    {
        AddPoints(points);
    }

    private void OnCoinCollected(int points)
    {
        AddPoints(points);
    }

    public void AddPoints(int amount)
    {
        Score += amount;
        UpdateText();
    }

    public static void ResetScore()
    {
        Score = 0;
    }

    private void UpdateText()
    {
        if (scoreText != null)
            scoreText.text = prefix + Score;
    }
}
