using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public AudioSource hitSFX;
    public AudioSource missSFX;
    public TMPro.TextMeshPro scoreText;

    static int score = 0;
    static int streak = 0;

    float bonusPercent = 0f;

    void Awake()
    {
        Instance = this;

        // ✅ Prevent SFX from auto-playing on scene load
        hitSFX.playOnAwake = false;
        missSFX.playOnAwake = false;
        hitSFX.Stop();
        missSFX.Stop();
    }

    void Start()
    {
        score = 0;
        streak = 0;
        bonusPercent = 0f;

        UpdateScoreText();
    }

    public static void Hit()
    {
        // ✅ Ignore hits before the song has started
        if (!SongManager.Instance.IsSongStarted())
            return;

        streak++;

        Instance.UpdateBonus();

        float basePoints = 10f;
        float bonusPoints = basePoints * Instance.bonusPercent;

        score += Mathf.RoundToInt(basePoints + bonusPoints);

        Instance.hitSFX.Play();

        Instance.UpdateScoreText();
    }

    public static void Miss()
    {
        // ✅ Ignore misses before the song has started
        if (!SongManager.Instance.IsSongStarted())
            return;

        streak = 0;
        Instance.bonusPercent = 0f;

        Instance.missSFX.Play();

        Instance.UpdateScoreText();
    }

    void UpdateBonus()
    {
        if (streak >= 10)
            bonusPercent = 0.10f;
        else if (streak >= 5)
            bonusPercent = 0.05f;
        else
            bonusPercent = 0f;
    }

    void UpdateScoreText()
    {
        scoreText.text =
            "Score: " + score +
            "\nStreak: " + streak +
            "\nBonus: " + (bonusPercent * 100) + "%";
    }
}