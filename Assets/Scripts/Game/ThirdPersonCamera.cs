using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;       // Player transform
    public float distance = 4f;    // Camera distance from player
    public float heightOffset = 1.5f; // Look at player head height

    [Header("Rotation Settings")]
    public float sensitivity = 1.5f;
    public float minPitch = -40f;
    public float maxPitch = 70f;

    public LookZone lookZone;   // assign in inspector

    float yaw;
    float pitch;

    void Update()
    {
        if (target == null) return;

        Vector2 look = lookZone.LookDelta;

        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rot * new Vector3(0, 0, -distance);

        transform.position = target.position + Vector3.up * heightOffset + offset;
        transform.LookAt(target.position + Vector3.up * heightOffset);
    }
}