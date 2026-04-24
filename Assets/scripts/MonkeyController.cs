using System.Collections;
using UnityEngine;

public class MonkeyController : RCharacterController
{
    SpriteRenderer sr;

    [Header("Direction Sprites")]
    public Sprite idleSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;
    public Sprite upSprite;
    public Sprite downSprite;
    public Sprite missSprite;

    [Header("Stick Positions")]
    public Transform leftStick;
    public Transform upStick;
    public Transform downStick;
    public Transform rightStick;

    [Header("Movement Settings")]
    public float jumpHeight = 1.2f;
    public float moveDuration = 0.15f;

    [Header("Landing Offset")]
    public float landingOffsetY = 0.6f;

    [Header("Reset Settings")]
    public float spriteResetTime = 1f;

    protected override void Awake()
    {
        base.Awake();

        sr = GetComponent<SpriteRenderer>();

        sr.sprite = idleSprite;
    }

    void MoveAndHop(Sprite newSprite, Transform targetStick)
    {
        sr.sprite = newSprite;

        StopAllCoroutines();

        if (targetStick != null)
        {
            StartCoroutine(HopToStick(targetStick));
        }
        else
        {
            StartCoroutine(ReturnToIdle());
        }
    }

    IEnumerator HopToStick(Transform targetStick)
    {
        Vector3 startPos = transform.position;

        Vector3 endPos =
            targetStick.position +
            Vector3.up * landingOffsetY;

        Vector3 peakPos =
            endPos + Vector3.up * jumpHeight;

        float timer = 0;

        // Move to peak
        while (timer < moveDuration)
        {
            transform.position =
                Vector3.Lerp(
                    startPos,
                    peakPos,
                    timer / moveDuration
                );

            timer += Time.deltaTime;
            yield return null;
        }

        timer = 0;

        // Fall to stick
        while (timer < moveDuration)
        {
            transform.position =
                Vector3.Lerp(
                    peakPos,
                    endPos,
                    timer / moveDuration
                );

            timer += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;

        yield return new WaitForSeconds(spriteResetTime);

        sr.sprite = idleSprite;
    }

    IEnumerator ReturnToIdle()
    {
        yield return new WaitForSeconds(spriteResetTime);

        sr.sprite = idleSprite;
    }

    public override void ShowLeft()
    {
        MoveAndHop(leftSprite, leftStick);
    }

    public override void ShowRight()
    {
        MoveAndHop(rightSprite, rightStick);
    }

    public override void ShowUp()
    {
        MoveAndHop(upSprite, upStick);
    }

    public override void ShowDown()
    {
        MoveAndHop(downSprite, downStick);
    }

    public override void ShowMiss()
    {
        MoveAndHop(missSprite, null);
    }
}