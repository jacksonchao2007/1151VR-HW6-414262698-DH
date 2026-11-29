using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI 元件")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("遊戲規則")]
    [SerializeField] private float gameDuration = 60.0f;

    private float remainingTime;
    private int currentScore = 0;
    public bool IsGameOver { get; private set; } = false;

    private void Start()
    {
        remainingTime = gameDuration;
        UpdateUI();
    }

    private void Update()
    {
        if (IsGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;
        currentScore = Mathf.Max(0, currentScore + points); // 防止分數為負
        UpdateUI();
    }

    private void UpdateUI()
    {
        timerText.text = $"Time: {remainingTime:F1}s";
        scoreText.text = $"Score: {currentScore}";
    }

    private void EndGame()
    {
        IsGameOver = true;
        timerText.text = "Time: 0.0s (Game Over)";
        
        // 清除場上殘留的掉落物
        GameObject[] apples = GameObject.FindGameObjectsWithTag("Apple");
        GameObject[] bombs = GameObject.FindGameObjectsWithTag("Bomb");
        foreach (var obj in apples) Destroy(obj);
        foreach (var obj in bombs) Destroy(obj);
    }
}