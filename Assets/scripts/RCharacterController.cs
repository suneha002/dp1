using UnityEngine;

public class RCharacterController : MonoBehaviour
{
    public static RCharacterController Instance;

    protected virtual void Awake()
    {
        Instance = this;
    }

    public virtual void ShowUp() { }

    public virtual void ShowDown() { }

    public virtual void ShowLeft() { }

    public virtual void ShowRight() { }

    public virtual void ShowMiss() { }
}