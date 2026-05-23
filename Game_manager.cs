using UnityEngine;
using TMPro;  // Change from UnityEngine.UI to TMPro
using UnityEngine.SceneManagement;
using UnityEditor.AdaptivePerformance;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject gameOverPanel;

    [Header("UI Text")]
    public TMP_Text scoreText;      // Changed to TMP_Text
    public TMP_Text timerText;      // Changed to TMP_Text
    public TMP_Text finalScoreText; // Changed to TMP_Text

    [Header("Game State")]
    public int score = 0;
    private float timer = 0f;
    private bool isGameOver = false;
    private bool gameStarted = false;


    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (startPanel != null)
            startPanel.SetActive(true);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);


        score = 0;
        timer = 0f;
        UpdateScoreText();
        UpdateTimerText();

        Time.timeScale = 0;
    }

    void Update()
    {
        if (gameStarted && !isGameOver)
        {
            timer += Time.deltaTime;
            UpdateTimerText();
        }
    }

    public void StartGame()
    {
        startPanel.SetActive(false);

        if (scoreText != null)
            scoreText.gameObject.SetActive(true);

        if (timerText != null)
            timerText.gameObject.SetActive(true);

        gameStarted = true;
        Time.timeScale = 1;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            int minutes = (int)timer / 60;
            int seconds = (int)timer % 60;
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;
    }


    public void Exit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
