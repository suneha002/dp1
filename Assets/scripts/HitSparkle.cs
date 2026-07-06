using System.Collections;
using UnityEngine;

public class HitSparkle : MonoBehaviour
{
    public static HitSparkle Instance;

    [Header("Spike Settings")]
    public int spikeCount = 8;
    public float spikeLength = 0.5f;
    public float spikeWidth = 0.05f;
    public Color spikeColor = Color.yellow;

    [Header("Center Pop")]
    public float centerSize = 0.2f;
    public Color centerColor = Color.white;

    [Header("Timing")]
    public float duration = 0.25f;
    public float spreadDistance = 0.3f; // how far spikes shoot out

    [Header("Sorting")]
    public int sortingOrder = 5; // above arrows

    void Awake() => Instance = this;

    public void Spawn(Vector3 position)
    {
        StartCoroutine(SpawnRoutine(position));
    }

    IEnumerator SpawnRoutine(Vector3 pos)
    {
        // --- Center circle pop ---
        GameObject center = new GameObject("SparkleCenter");
        center.transform.position = pos;
        SpriteRenderer centerSR = center.AddComponent<SpriteRenderer>();
        centerSR.sprite = CreateCircleSprite();
        centerSR.color = centerColor;
        centerSR.sortingOrder = sortingOrder;
        center.transform.localScale = Vector3.zero;

        // --- Spikes ---
        GameObject[] spikes = new GameObject[spikeCount];
        for (int i = 0; i < spikeCount; i++)
        {
            float angle = i * (360f / spikeCount);
            spikes[i] = CreateSpike(pos, angle);
        }

        // --- Animate ---
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float eased = 1f - Mathf.Pow(1f - t, 3f); // ease out cubic

            // Center: pop up then shrink
            float centerScale = t < 0.4f
                ? Mathf.Lerp(0f, centerSize, t / 0.4f)
                : Mathf.Lerp(centerSize, 0f, (t - 0.4f) / 0.6f);
            center.transform.localScale = Vector3.one * centerScale;

            // Spikes: shoot out and fade
            for (int i = 0; i < spikeCount; i++)
            {
                float angle = i * (360f / spikeCount) * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                spikes[i].transform.position = pos + dir * (eased * spreadDistance);

                SpriteRenderer sr = spikes[i].GetComponent<SpriteRenderer>();
                Color c = sr.color;
                c.a = 1f - t;
                sr.color = c;
            }

            yield return null;
        }

        // Cleanup
        Destroy(center);
        foreach (var s in spikes) Destroy(s);
    }

    GameObject CreateSpike(Vector3 pos, float angleDeg)
    {
        GameObject spike = new GameObject("Spike");
        spike.transform.position = pos;
        spike.transform.rotation = Quaternion.Euler(0, 0, angleDeg);

        SpriteRenderer sr = spike.AddComponent<SpriteRenderer>();
        sr.sprite = CreateQuadSprite();
        sr.color = spikeColor;
        sr.sortingOrder = sortingOrder;
        spike.transform.localScale = new Vector3(spikeWidth, spikeLength, 1f);

        return spike;
    }

    // Generates a simple 1x1 white quad sprite at runtime
    Sprite CreateQuadSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    // Generates a simple circle sprite at runtime
    Sprite CreateCircleSprite()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius
                    ? Color.white
                    : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}