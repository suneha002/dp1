using System.Collections;
using UnityEngine;

public class SnakeController : RCharacterController
{
    public SpriteRenderer spriteRenderer;

    public Sprite defaultSprite;
    public Sprite upSprite;
    public Sprite downSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;
    public Sprite missSprite;

    public float displayTime = 0.15f;

    Coroutine currentRoutine;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer.sprite = defaultSprite;
    }

    public override void ShowUp()
    {
        ShowSprite(upSprite);
    }

    public override void ShowDown()
    {
        ShowSprite(downSprite);
    }

    public override void ShowLeft()
    {
        ShowSprite(leftSprite);
    }

    public override void ShowRight()
    {
        ShowSprite(rightSprite);
    }

    public override void ShowMiss()
    {
        ShowSprite(missSprite);
    }

    void ShowSprite(Sprite sprite)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine =
            StartCoroutine(SpriteRoutine(sprite));
    }

    IEnumerator SpriteRoutine(Sprite sprite)
    {
        spriteRenderer.sprite = sprite;

        yield return new WaitForSeconds(displayTime);

        spriteRenderer.sprite = defaultSprite;
    }
}