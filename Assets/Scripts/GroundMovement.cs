using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GroundMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed = 25f;        // Maximum speed (m/s)
    [SerializeField] private float acceleration = 10f;    // Acceleration rate (m/s²)
    [SerializeField] private float deceleration = 8f;     // Deceleration rate (m/s²)
    [SerializeField] private float brakeForce = 20f;      // Braking force (m/s²)
    [SerializeField] private KeyCode brakeKey = KeyCode.Space; // Brake key
    
    [Header("Turning Settings")]
    [SerializeField] private float baseTurnSpeed = 120f;  // Base turning rate (deg/s)
    [SerializeField] private float minTurnFactor = 0.3f;  // Minimum turning ability at top speed (0-1)
    [SerializeField] private float minSpeedToTurn = 0.5f; // Minimum speed required to turn (m/s)

    private Rigidbody rb;
    public float currentSpeed = 0f;  // Public to share with FlightMovement

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            Debug.LogError("Movement requires a Rigidbody on the same GameObject.");
    }

    void FixedUpdate()
    {
        // Vertical: W/S or Up/Down -> forward/back
        float moveInput = Input.GetAxis("Vertical");
        // Horizontal: A/D or Left/Right -> steer
        float turnInput = Input.GetAxis("Horizontal");
        // Brake input
        bool isBraking = Input.GetKey(brakeKey);

        if (rb != null)
        {
            // --- Handle braking ---
            if (isBraking)
            {
                // Apply strong brake force
                if (currentSpeed > 0)
                {
                    currentSpeed -= brakeForce * Time.fixedDeltaTime;
                    if (currentSpeed < 0) currentSpeed = 0;
                }
                else if (currentSpeed < 0)
                {
                    currentSpeed += brakeForce * Time.fixedDeltaTime;
                    if (currentSpeed > 0) currentSpeed = 0;
                }
            }
            // --- Handle acceleration and deceleration ---
            else if (moveInput > 0)
            {
                // Accelerate forward
                currentSpeed += acceleration * Time.fixedDeltaTime;
            }
            else if (moveInput < 0)
            {
                // Accelerate backward / reverse
                currentSpeed -= acceleration * Time.fixedDeltaTime;
            }
            else
            {
                // Natural deceleration when no input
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

            // Clamp speed to maximum limits
            currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

            // --- Apply forward/backward movement ---
            Vector3 move = transform.forward * currentSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);

            // --- Speed-dependent turning (only turn if moving) ---
            if (Mathf.Abs(currentSpeed) >= minSpeedToTurn)
            {
                // Calculate turn factor based on speed (faster = harder to turn)
                float speedRatio = Mathf.Abs(currentSpeed) / maxSpeed; // 0 to 1
                float turnFactor = Mathf.Lerp(1f, minTurnFactor, speedRatio);
                
                // Apply adjusted turn speed
                float adjustedTurnSpeed = baseTurnSpeed * turnFactor;
                float turn = turnInput * adjustedTurnSpeed * Time.fixedDeltaTime;
                
                Quaternion turnRot = Quaternion.Euler(0f, turn, 0f);
                rb.MoveRotation(rb.rotation * turnRot);
            }
        }
    }
}
