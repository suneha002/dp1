using UnityEngine;
using UnityEngine.UI;

public class StreakBar : MonoBehaviour
{
    public static StreakBar Instance;

    public Image fillImage;
    public int maxVisualStreak = 30;

    void Awake()
    {
        Instance = this;
        fillImage.fillAmount = 0f;
    }

    public void UpdateBar(int streak)
    {
        Debug.Log("StreakBar UpdateBar called, streak: " + streak); // ← ADD THIS
        float fill = Mathf.Clamp01((float)streak / maxVisualStreak);
        fillImage.fillAmount = fill;
    }

    public void ResetBar()
    {
        fillImage.fillAmount = 0f;
    }
}