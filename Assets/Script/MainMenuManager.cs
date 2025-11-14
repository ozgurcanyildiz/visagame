using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    public Image muteButtonImage;

    public Sprite soundOnSprite;

    public Sprite soundOffSprite;

    private bool isMuted = false;

    void Start()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        highScoreText.text = $"EN YÜKSEK PUAN: {highScore}";


        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;

        AudioListener.volume = isMuted ? 0f : 1f;

        UpdateMuteButtonIcon();
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("ÇIKIÞ BUTONUNA BASILDI!");
        Application.Quit();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted; 

        AudioListener.volume = isMuted ? 0f : 1f;

        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);

        UpdateMuteButtonIcon();
    }

    private void UpdateMuteButtonIcon()
    {
        if (muteButtonImage == null) return;

        if (isMuted)
        {
            muteButtonImage.sprite = soundOffSprite;
        }
        else
        {
            muteButtonImage.sprite = soundOnSprite;
        }
    }
}