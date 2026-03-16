using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform[] points;
    public float speed = 3f;
    private int currentPoint = 0;

    public bool isJumpable = false;  // true when platform is in jumpable zone

    void Update()
    {
        if (points.Length == 0) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            points[currentPoint].position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, points[currentPoint].position) < 0.1f)
        {
            currentPoint = (currentPoint + 1) % points.Length;
        }
    }

    // Optional: use a trigger collider to define jumpable zone
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlatformJumpZone"))
        {
            isJumpable = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlatformJumpZone"))
        {
            isJumpable = false;
        }
    }
}
