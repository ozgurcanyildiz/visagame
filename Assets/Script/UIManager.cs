using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public GameObject deathScreenPanel;
    private int totalScore = 0;
    public GameObject pauseMenuPanel;
    private bool isPaused = false;
    void Start()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        isPaused = false;
        Time.timeScale = 1f;


        totalScore = 0;
        UpdateScoreText();
        bool isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        AudioListener.volume = isMuted ? 0f : 1f;
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }
    public void ShowDeathScreen()
    {
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(true);
        }
        CheckAndSaveHighScore(totalScore);
    }
    public void TogglePause()
    {
        if (deathScreenPanel != null && deathScreenPanel.activeInHierarchy)
        {
            return;
        }

        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            pauseMenuPanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            pauseMenuPanel.SetActive(false);
        }
    }
    public void ResumeGame()
    {
        if (isPaused)
        {
            TogglePause();
        }
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void CheckAndSaveHighScore(int currentScore)
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (currentScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            Debug.Log($"YENÝ YÜKSEK SKOR: {currentScore}");
        }
    }
    public void QuitGame()
    {
        Debug.Log("Oyundan Çýkýldý!"); 
        Application.Quit();
    }
    public void AddScore(int pointsToAdd)
    {
        totalScore += pointsToAdd;
        UpdateScoreText();
    }
    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"puan: {totalScore}";
        }
    }
}