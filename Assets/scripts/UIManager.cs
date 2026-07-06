using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject endPanel;
    public GameObject retryPanel; // ← ADD THIS

    [Header("Streak Bar")]
    public GameObject streakBar;

    [Header("End Screen Text Fields")]
    public TMP_Text hitsText;
    public TMP_Text missText;
    public TMP_Text scoreText;
    public TMP_Text moneyText;

    void Start()
    {
        streakBar.SetActive(false);
        retryPanel.SetActive(false); // ← ADD THIS
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        streakBar.SetActive(true);
        SongManager.Instance.BeginSong();
    }

    public void ShowEndMenu()
    {
        streakBar.SetActive(false);

        hitsText.text  = ScoreManager.GetHits().ToString();
        missText.text  = ScoreManager.GetMisses().ToString();
        scoreText.text = ScoreManager.GetScore().ToString();
        moneyText.text = ScoreManager.GetMoney() + " p";

        endPanel.SetActive(true);
    }

    public void ShowRetryMenu() // ← ADD THIS
    {
        streakBar.SetActive(false);
        retryPanel.SetActive(true);
    }

    public void RetryGame() // ← ADD THIS (for retry button)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}