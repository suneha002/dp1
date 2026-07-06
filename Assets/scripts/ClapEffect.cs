using System.Collections;
using UnityEngine;

public class ClapEffect : MonoBehaviour
{
    public static ClapEffect Instance;

    [Header("Clap Sprite")]
    public Sprite clapSprite;

    [Header("Left Spawn Zone (world space)")]
    public Vector2 leftZoneMin  = new Vector2(-8f, -1f);
    public Vector2 leftZoneMax  = new Vector2(-3f,  2f);

    [Header("Right Spawn Zone (world space)")]
    public Vector2 rightZoneMin = new Vector2( 3f, -1f);
    public Vector2 rightZoneMax = new Vector2( 8f,  2f);

    [Header("Size")]
    public float spriteScale = 0.01f;

    [Header("Sorting")]
    public int sortingOrder = 0;

    [Header("Timing")]
    public float fadeInDuration  = 0.15f;
    public float holdDuration    = 0.25f;
    public float fadeOutDuration = 0.4f;

    [Header("Scale Punch")]
    public float punchScale = 1.5f;

    void Awake()
    {
        Instance = this;
    }

    public void PlayClap()
    {
        // Randomly pick left or right zone
        Vector2 min, max;
        if (Random.value > 0.5f) { min = leftZoneMin;  max = leftZoneMax; }
        else                     { min = rightZoneMin; max = rightZoneMax; }

        float x = Random.Range(min.x, max.x);
        float y = Random.Range(min.y, max.y);

        GameObject clap = new GameObject("ClapFX");
        clap.transform.position = new Vector3(x, y, 0f);
        clap.transform.localScale = Vector3.one * spriteScale;

        SpriteRenderer sr = clap.AddComponent<SpriteRenderer>();
        sr.sprite = clapSprite;
        sr.sortingOrder = sortingOrder;

        Color c = sr.color;
        c.a = 0f;
        sr.color = c;

        StartCoroutine(AnimateClap(clap, sr));
    }

    IEnumerator AnimateClap(GameObject clap, SpriteRenderer sr)
    {
        float baseScale = spriteScale;

        // Fade IN + scale punch
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);
            SetAlpha(sr, t);
            float scale = Mathf.Lerp(baseScale * punchScale, baseScale, t);
            clap.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        SetAlpha(sr, 1f);
        clap.transform.localScale = Vector3.one * baseScale;

        // Hold
        yield return new WaitForSeconds(holdDuration);

        // Fade OUT
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            SetAlpha(sr, 1f - t);
            yield return null;
        }

        Destroy(clap);
    }

    void SetAlpha(SpriteRenderer sr, float alpha)
    {
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }
}