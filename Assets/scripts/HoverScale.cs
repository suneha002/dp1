using UnityEngine;
using UnityEngine.EventSystems;

public class HoverScale : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public float scaleMultiplier = 1.08f;
    public float speed = 12f;

    Vector3 originalScale;
    Vector3 targetScale;

    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        transform.localScale =
            Vector3.Lerp(
                transform.localScale,
                targetScale,
                Time.deltaTime * speed
            );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale =
            originalScale * scaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }
}