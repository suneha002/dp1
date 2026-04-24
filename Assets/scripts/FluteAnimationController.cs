using UnityEngine;

public class FluteAnimationController : MonoBehaviour
{
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();

        // ✅ Freeze animation until game starts
        animator.enabled = false;
    }

    void Update()
    {
        // ✅ Enable animation only once song starts
        if (!animator.enabled && SongManager.Instance != null
            && SongManager.Instance.IsSongStarted())
        {
            animator.enabled = true;
        }
    }
}