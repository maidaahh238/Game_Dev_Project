using UnityEngine;

/// <summary>
/// Main car controller using Rigidbody physics.
/// Handles acceleration, braking, steering, and exhaust particles.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed = 25f;
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float brakeForce = 25f;
    [SerializeField] private float turnSpeed = 80f;
    [SerializeField] private float reverseSpeed = 10f;
    [SerializeField] private float downForce = 50f;

    [Header("Ground Detection")]
    [SerializeField] private float groundCheckDistance = 0.6f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Respawn")]
    [SerializeField] private float fallThreshold = -50f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem exhaustParticles;
    [SerializeField] private TrailRenderer[] tireTrails;

    private Rigidbody rb;
    private float currentSpeed;
    private float steerInput;
    private float throttleInput;
    private bool isGrounded;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private bool canControl = false;

    public float CurrentSpeed => currentSpeed;
    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.3f, 0);
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    private void Update()
    {
        if (!canControl) return;

        throttleInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");

        // Manage exhaust particles
        if (exhaustParticles != null)
        {
            var emission = exhaustParticles.emission;
            emission.rateOverTime = Mathf.Abs(throttleInput) > 0.1f ? 30f : 5f;
        }

        // Tire trails
        if (tireTrails != null)
        {
            foreach (var trail in tireTrails)
            {
                if (trail != null)
                    trail.emitting = isGrounded && Mathf.Abs(steerInput) > 0.5f && currentSpeed > 5f;
            }
        }

        // Respawn if fallen
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    private void FixedUpdate()
    {
        if (!canControl)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            return;
        }

        CheckGround();
        ApplyMovement();
        ApplyDownForce();
    }

    private void CheckGround()
    {
        isGrounded = Physics.Raycast(transform.position, -transform.up, groundCheckDistance, groundLayer);
    }

    private void ApplyMovement()
    {
        currentSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        // Throttle
        if (throttleInput > 0)
        {
            if (currentSpeed < maxSpeed)
                rb.AddForce(transform.forward * throttleInput * acceleration, ForceMode.Acceleration);
        }
        else if (throttleInput < 0)
        {
            if (currentSpeed > 0.5f)
            {
                // Braking
                rb.AddForce(-transform.forward * brakeForce, ForceMode.Acceleration);
            }
            else if (currentSpeed > -reverseSpeed)
            {
                // Reverse
                rb.AddForce(transform.forward * throttleInput * acceleration * 0.5f, ForceMode.Acceleration);
            }
        }
        else
        {
            // Drag when no input
            if (isGrounded && Mathf.Abs(currentSpeed) > 0.5f)
            {
                rb.AddForce(-rb.linearVelocity.normalized * 5f, ForceMode.Acceleration);
            }
        }

        // Steering (only when moving and grounded)
        if (isGrounded && Mathf.Abs(currentSpeed) > 1f)
        {
            float turnAmount = steerInput * turnSpeed * Time.fixedDeltaTime;
            if (currentSpeed < 0) turnAmount = -turnAmount; // Reverse steering

            Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
    }

    private void ApplyDownForce()
    {
        if (isGrounded)
        {
            rb.AddForce(-transform.up * downForce * rb.mass);
        }
    }

    public void Respawn()
    {
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        GameManager.Instance?.OnPlayerRespawn();
    }

    public void SetSpawnPoint(Vector3 position, Quaternion rotation)
    {
        spawnPosition = position;
        spawnRotation = rotation;
    }

    public void EnableControl(bool enable)
    {
        canControl = enable;
        if (!enable)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public void ResetCar()
    {
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        canControl = false;
    }
}
