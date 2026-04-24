using UnityEngine;

public class LoopMover : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Destroy when off screen
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}