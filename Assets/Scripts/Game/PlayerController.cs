using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float acceleration = 10f;
    public float rotationSpeed = 10f; // how fast the player rotates

    [Header("Jump")]
    public float jumpForce = 7f;    
    public float gravityModifier = 2.5f;
    public float jumpModifier = 2.5f;    
    public float groundCheckDistance = 0.9f;
    public LayerMask groundMask;

    [Header("Dive")]
    public float forwardDiveForce = 2.5f;
    public float upwardDiveForce = 2.5f;

    [Header("Collision")]
    public float knockbackForce = 15f;   // tweak
    public float upwardBoost = 2f;       // optional vertical lift
    public float recoveryTime = 2f;
    public float collisionTimeout = 0.25f;

    [Header("Animator")]
    public Animator animator;

    [Header("Camera")]
    public Transform cameraTransform;

    private Rigidbody rb;
    private InputSystem_Actions controls;
    private Vector2 moveInput;
    private bool jumpQueued = false;
    private bool diveQueued = false;
    private bool attemptingJump = false;
    private bool isJumping = false;
    private bool didDive = false;

    private bool isDamaged = false;
    private bool canRecover = false;
    private bool canCollide = true;
    private Tween recoverTimeout = null;

    /*[SerializeField]
    private Rigidbody[] ragdollRigidbodies;
    [SerializeField]
    private Collider[] ragdollColliders;*/

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // Initialize input
        controls = new InputSystem_Actions();

        // Movement input
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        // Jump input
        controls.Player.Jump.performed += ctx =>
        {
            Jump();
        };

        /*ragdollRigidbodies = GetComponentsInChildren<Rigidbody>(true);
        ragdollColliders = GetComponentsInChildren<Collider>(true);

        DisableRagdoll();*/
    }

    public void Jump()
    {
        if (isDamaged) return;

        if (IsGrounded())
            jumpQueued = true;

        if (isJumping && didDive == false && moveInput.Equals(Vector3.zero) == false)
            diveQueued = true;
    }

    /*[ContextMenu("Enable Ragdoll")]
    void EnableRagdoll()
    {
        ragdollColliders[0].enabled = false;
        ragdollRigidbodies[0].isKinematic = true;

        for (int i = 1; i < ragdollColliders.Length; i++)
        {
            ragdollColliders[i].enabled = true;
            ragdollRigidbodies[i].isKinematic = false;
        }
    }

    [ContextMenu("Disable Ragdoll")]
    void DisableRagdoll()
    {
        ragdollColliders[0].enabled = true;
        ragdollRigidbodies[0].isKinematic = false;

    

        //0th collider and rigidbody is the main one and is not a part of ragdoll
        for (int i = 1;i < ragdollColliders.Length;i++)
        {
            ragdollColliders[i].enabled = false;
            ragdollRigidbodies[i].isKinematic = true;
        }
    }*/

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void FixedUpdate()
    {
        if (cameraTransform == null) return;

        if(isDamaged && canRecover == false && recoverTimeout == null && IsGrounded())
        {
            recoverTimeout = DOVirtual.DelayedCall(recoveryTime, () =>
            {
                canRecover = true;
                recoverTimeout = null;
            });
        }

        if(isDamaged && canRecover && IsGrounded())
        {
            if(rb.linearVelocity.sqrMagnitude < 2)
            {
                isDamaged = false;
                canRecover = false;
                animator.SetTrigger("IsGrounded");
            }
        }

        // --- Camera-relative axes ---
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f; // flatten to horizontal plane
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        // --- Movement direction relative to camera ---
        Vector3 inputDir = (camForward * moveInput.y + camRight * moveInput.x).normalized;

        if(isDamaged) inputDir = Vector3.zero;

        // --- Rotate player toward movement direction ---
        if (inputDir.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(inputDir);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
        }

        // --- Horizontal velocity ---
        Vector3 targetVel = inputDir * moveSpeed;
        Vector3 vel = rb.linearVelocity;

        Vector3 velChange = new Vector3(
            targetVel.x - vel.x,
            0,
            targetVel.z - vel.z
        );

        if(didDive == false) rb.AddForce(velChange * acceleration, ForceMode.Acceleration);

        // --- Jump ---
        if (jumpQueued)
        {
            ResetJumpVelocity();

            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            jumpQueued = false;
            attemptingJump = true;
            animator.SetTrigger("DidJump");
        }

        if(diveQueued && didDive == false)
        {
            didDive = true;
            diveQueued = false;

            rb.AddForce((inputDir * forwardDiveForce) + (Vector3.up * upwardDiveForce), ForceMode.Impulse);

            animator.SetTrigger("DidDive");
        }

        if (attemptingJump && IsGrounded() == false)
        {
            attemptingJump = false;
            isJumping = true;
        }

        if (rb.linearVelocity.y < 0 && isJumping)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (gravityModifier - 1) * Time.fixedDeltaTime;
        }
        // Rising but player IS holding jump
        else if (rb.linearVelocity.y > 0 && isJumping)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (jumpModifier - 1) * Time.fixedDeltaTime;
        }

        if (isJumping && IsGrounded())
        {
            isJumping = false;
            didDive = false;
            diveQueued = false;
            if(isDamaged == false) animator.SetTrigger("IsGrounded");
        }

        if(isJumping == false)
        {
            animator.SetBool("IsMoving", (Mathf.Abs(rb.linearVelocity.x) < 0.1f && Mathf.Abs(rb.linearVelocity.z) < 0.1f) == false || inputDir.magnitude > 0.1f);
        }
    }

    //Used for reseting y velocity to prevent compounding jumps when player jump up onto a platform
    void ResetJumpVelocity()
    {
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
    }

    void Hit(Vector3 hitPoint)
    {
        if (canCollide == false) return;

        //rb.linearVelocity = Vector3.zero;

        hitPoint.y = transform.position.y;
        Vector3 direction = (transform.position - hitPoint).normalized;

        // Compose knockback vector
        Vector3 force = direction * knockbackForce;// + Vector3.up * upwardBoost;

        // Apply knockback
        rb.AddForce(force, ForceMode.VelocityChange);


        isDamaged = true;
        canCollide = false;
        animator.SetTrigger("DidDive");

        if(recoverTimeout != null)
        {
            recoverTimeout.Kill();
            recoverTimeout = null;
        }
        /*DOVirtual.DelayedCall(recoveryTime, () =>
        {
            canRecover = true;
        });*/

        DOVirtual.DelayedCall(collisionTimeout, () =>
        {
            canCollide = true;
        });
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.collider.CompareTag("Obstacle"))
        {
            Hit(collision.GetContact(0).point);
        }


    }
}
