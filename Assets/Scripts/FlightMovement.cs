using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FlightMovement : MonoBehaviour
{
    [Header("Flight Speed Settings")]
    [SerializeField] private float maxSpeed = 100f;        // Maximum flight speed (m/s)
    [SerializeField] private float acceleration = 15f;     // Acceleration rate (m/s²)
    [SerializeField] private float deceleration = 10f;     // Deceleration rate (m/s²)
    
    [Header("Flight Control Settings")]
    [SerializeField] private float pitchSpeed = 50f;       // Pitch rotation speed (deg/s)
    [SerializeField] private float yawSpeed = 40f;         // Yaw/turn rotation speed (deg/s)
    [SerializeField] private float rollSpeed = 80f;        // Roll rotation speed (deg/s)
    
    [Header("Physics Settings")]
    [SerializeField] private float liftForce = 300f;       // Upward lift force
    [SerializeField] private float minSpeedForLift = 10f;  // Minimum speed to generate lift

    private Rigidbody rb;
    public float currentSpeed = 0f;  // Public to share with GroundMovement

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            Debug.LogError("FlightMovement requires a Rigidbody component.");
    }

    void OnEnable()
    {
        // Transfer speed from ground control when taking off
        GroundMovement groundControl = GetComponent<GroundMovement>();
        if (groundControl != null)
        {
            currentSpeed = groundControl.currentSpeed;
            Debug.Log($"✈️ Taking off with speed: {currentSpeed:F1} m/s");
        }
        
        // Adjust physics for flight
        rb.useGravity = true;
        rb.linearDamping = 0.3f;
        rb.angularDamping = 2f;
    }

    void FixedUpdate()
    {
        HandleFlightSpeed();
        HandleFlightControls();
        ApplyLift();
    }

    void HandleFlightSpeed()
    {
        // W/S for forward/backward speed control
        float forwardInput = 0f;
        if (Input.GetKey(KeyCode.W))
            forwardInput = 1f;
        else if (Input.GetKey(KeyCode.S))
            forwardInput = -1f;

        // Accelerate or decelerate
        if (forwardInput > 0)
        {
            currentSpeed += acceleration * Time.fixedDeltaTime;
        }
        else if (forwardInput < 0)
        {
            currentSpeed -= acceleration * Time.fixedDeltaTime;
        }
        else
        {
            // Natural deceleration
            if (currentSpeed > 0)
            {
                currentSpeed -= deceleration * Time.fixedDeltaTime;
                if (currentSpeed < 0) currentSpeed = 0;
            }
            else if (currentSpeed < 0)
            {
                currentSpeed += deceleration * Time.fixedDeltaTime;
                if (currentSpeed > 0) currentSpeed = 0;
            }
        }

        // Clamp speed
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed * 0.5f, maxSpeed);

        // Apply forward movement
        Vector3 move = transform.forward * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);
    }

    void HandleFlightControls()
    {
        float pitch = 0f;  // U/P keys
        float yaw = 0f;    // A/D keys
        float roll = 0f;   // Q/E keys

        // Pitch control (U = pitch up, P = pitch down)
        if (Input.GetKey(KeyCode.U))
            pitch = 1f;  // Nose up
        else if (Input.GetKey(KeyCode.P))
            pitch = -1f; // Nose down

        // Yaw control (A/D = turn left/right)
        if (Input.GetKey(KeyCode.A))
            yaw = -1f;  // Turn left
        else if (Input.GetKey(KeyCode.D))
            yaw = 1f;   // Turn right

        // Roll control (Q/E = roll left/right)
        if (Input.GetKey(KeyCode.Q))
            roll = -1f;  // Roll left
        else if (Input.GetKey(KeyCode.E))
            roll = 1f;   // Roll right

        // Apply rotations
        Vector3 rotation = new Vector3(
            pitch * pitchSpeed * Time.fixedDeltaTime,
            yaw * yawSpeed * Time.fixedDeltaTime,
            roll * rollSpeed * Time.fixedDeltaTime
        );

        Quaternion deltaRotation = Quaternion.Euler(rotation);
        rb.MoveRotation(rb.rotation * deltaRotation);
    }

    void ApplyLift()
    {
        // Generate lift based on forward speed
        if (currentSpeed >= minSpeedForLift)
        {
            float liftFactor = Mathf.Clamp01((currentSpeed - minSpeedForLift) / 20f);
            float lift = liftForce * liftFactor;
            rb.AddForce(Vector3.up * lift * Time.fixedDeltaTime, ForceMode.Force);
        }
    }

    void OnDisable()
    {
        Debug.Log("🛬 Switching to ground mode");
    }
}
