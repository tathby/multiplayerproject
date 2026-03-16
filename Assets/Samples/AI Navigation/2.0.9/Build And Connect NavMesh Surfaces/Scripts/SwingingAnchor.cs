using UnityEngine;

public class SwingingAnchor : MonoBehaviour
{
    [Header("Swing Settings")]
    public float leftAngle = -45f;     // degrees relative to rest
    public float rightAngle = 45f;     // degrees relative to rest
    public float speed = 1.5f;         // swing speed multiplier

    float centerAngle;

    void Start()
    {
        // Store the starting rotation as the center point
        centerAngle = transform.localEulerAngles.z;
    }

    void Update()
    {
        // t will oscillate from -1 to 1
        float t = Mathf.Sin(Time.time * speed);

        // Lerp between the two limits
        float angle = Mathf.Lerp(leftAngle, rightAngle, (t + 1f) / 2f);

        // Apply rotation around Z axis (side swing)
        Vector3 rot = transform.localEulerAngles;
        rot.z = centerAngle + angle;
        transform.localEulerAngles = rot;
    }
}