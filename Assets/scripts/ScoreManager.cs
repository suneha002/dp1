using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public AudioSource hitSFX;
    public AudioSource missSFX;
    public TMPro.TextMeshPro scoreText;

    static int score             = 0;
    static int streak            = 0;
    static int hitCount          = 0;
    static int missCount_static  = 0;
    static int totalMoney        = 0;

    int missCount    = 0;
    public int maxMisses = 5;

    // ── Public getters for UIManager ──────────────────────────────────────
    public static int GetScore()  => score;
    public static int GetHits()   => hitCount;
    public static int GetMisses() => missCount_static;
    public static int GetMoney()  => totalMoney;

    void Awake()
    {
        Instance = this;
        hitSFX.playOnAwake  = false;
        missSFX.playOnAwake = false;
        hitSFX.Stop();
        missSFX.Stop();
    }

    void Start()
    {
        score            = 0;
        streak           = 0;
        hitCount         = 0;
        missCount_static = 0;
        totalMoney       = 0;
        missCount        = 0;
        UpdateScoreText();
    }

    public static void Hit()
    {
        if (!SongManager.Instance.IsSongStarted())
            return;

        streak++;
        StreakBar.Instance.UpdateBar(streak);
        hitCount++;

        int points = 100;

        if      (streak % 15 == 0) points += 300;
        else if (streak % 10 == 0) points += 250;
        else if (streak % 5  == 0) points += 200;

        score += points;

        if      (streak % 15 == 0) totalMoney += 300;
        else if (streak % 10 == 0) totalMoney += 200;
        else if (streak % 5  == 0) totalMoney += 100;

        Instance.hitSFX.Play();
        Instance.UpdateScoreText();
        ClapEffect.Instance.PlayClap();
    }

    public static void Miss()
    {
        if (!SongManager.Instance.IsSongStarted())
            return;

        streak = 0;
        StreakBar.Instance.ResetBar();
        missCount_static++;
        Instance.missCount++;
        Instance.missSFX.Play();

        if (Instance.missCount >= Instance.maxMisses)
        {
            FindObjectOfType<UIManager>().ShowRetryMenu(); // ← fixed: was ShowEndMenu()
            SongManager.Instance.StopSong();
        }

        Instance.UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }
}