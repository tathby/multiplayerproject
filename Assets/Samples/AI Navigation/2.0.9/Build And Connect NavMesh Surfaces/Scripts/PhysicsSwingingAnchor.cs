using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhysicsSwingingAnchor : MonoBehaviour
{
    [Header("Swing Settings")]
    public float leftAngle = -45f;        // relative to center/rest
    public float rightAngle = 45f;        // relative to center/rest
    public float torqueForce = 50f;       // swing strength
    public float maxAngularVelocity = 5f; // clamp angular velocity
    public bool startRight = true;        // initial swing direction

    [Header("Pendulum Settings")]
    public float pendulumLength = 2f;     // distance from pivot to center of mass

    private Rigidbody rb;
    private float swingDirection = 1f;
    private float centerAngle;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Freeze position and unwanted rotation axes
        rb.constraints = RigidbodyConstraints.FreezePosition
                         | RigidbodyConstraints.FreezeRotationX
                         | RigidbodyConstraints.FreezeRotationY;

        rb.angularDamping = 0.5f; // damping to reduce wiggle

        // Set center of mass under pivot for stability
        rb.centerOfMass = new Vector3(0, -pendulumLength / 2f, 0);

        centerAngle = transform.eulerAngles.z;
        swingDirection = startRight ? 1f : -1f;
    }

    void FixedUpdate()
    {
        // Compute relative angle from center
        float currentZ = transform.eulerAngles.z;
        float relativeAngle = Mathf.DeltaAngle(centerAngle, currentZ);

        // Flip direction at limits
        if (relativeAngle >= rightAngle)
            swingDirection = -1f;
        else if (relativeAngle <= leftAngle)
            swingDirection = 1f;

        // Apply torque along Z axis only
        rb.AddTorque(Vector3.forward * torqueForce * swingDirection, ForceMode.Force);

        // Clamp angular velocity
        rb.angularVelocity = Vector3.ClampMagnitude(rb.angularVelocity, maxAngularVelocity);
    }
}