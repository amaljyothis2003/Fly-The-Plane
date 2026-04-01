using UnityEngine;

public class PropellerRotation : MonoBehaviour
{
    [Header("Propeller Settings")]
    [SerializeField] private Transform[] propellerBlades;     // Array of propeller transforms
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;  // Axis to rotate around (default: Z-axis)
    
    [Header("Rotation Speed Settings")]
    [SerializeField] private float idleRPM = 500f;            // RPM when engine is idle
    [SerializeField] private float maxRPM = 2500f;            // Maximum RPM at full speed
    [SerializeField] private float accelerationRate = 1000f;  // How fast RPM changes
    
    [Header("References")]
    [SerializeField] private GroundMovement groundMovement;
    [SerializeField] private FlightMovement flightMovement;
    
    [Header("Optional Settings")]
    [SerializeField] private bool alwaysRotate = true;        // Rotate even when stationary
    [SerializeField] private float maxSpeedThreshold = 50f;   // Speed at which max RPM is reached

    private float currentRPM = 0f;

    void Start()
    {
        // Auto-find movement scripts if not assigned
        if (groundMovement == null)
            groundMovement = GetComponentInParent<GroundMovement>();
        
        if (flightMovement == null)
            flightMovement = GetComponentInParent<FlightMovement>();

        if (propellerBlades.Length == 0)
        {
            Debug.LogWarning("PropellerRotation: No propeller blades assigned!");
        }

        // Start with idle RPM
        currentRPM = alwaysRotate ? idleRPM : 0f;
    }

    void Update()
    {
        // Get current speed from active movement script
        float currentSpeed = GetCurrentSpeed();

        // Calculate target RPM based on speed
        float targetRPM = CalculateTargetRPM(currentSpeed);

        // Smoothly adjust current RPM towards target
        currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, accelerationRate * Time.deltaTime);

        // Convert RPM to degrees per second
        // RPM = Rotations Per Minute
        // Degrees per second = (RPM / 60) * 360
        float degreesPerSecond = (currentRPM / 60f) * 360f;

        // Rotate all propeller blades
        foreach (Transform propeller in propellerBlades)
        {
            if (propeller != null)
            {
                propeller.Rotate(rotationAxis, degreesPerSecond * Time.deltaTime, Space.Self);
            }
        }
    }

    float GetCurrentSpeed()
    {
        // Check which mode is active and get speed
        if (groundMovement != null && groundMovement.enabled)
        {
            return Mathf.Abs(groundMovement.currentSpeed);
        }
        else if (flightMovement != null && flightMovement.enabled)
        {
            return Mathf.Abs(flightMovement.currentSpeed);
        }

        return 0f;
    }

    float CalculateTargetRPM(float speed)
    {
        if (alwaysRotate)
        {
            // Blend between idle and max RPM based on speed
            float speedFactor = Mathf.Clamp01(speed / maxSpeedThreshold);
            return Mathf.Lerp(idleRPM, maxRPM, speedFactor);
        }
        else
        {
            // Only rotate when moving
            if (speed > 0.1f)
            {
                float speedFactor = Mathf.Clamp01(speed / maxSpeedThreshold);
                return Mathf.Lerp(idleRPM, maxRPM, speedFactor);
            }
            return 0f;
        }
    }

    // Optional: Public method to set custom RPM (e.g., for engine startup animations)
    public void SetRPM(float rpm)
    {
        currentRPM = Mathf.Clamp(rpm, 0f, maxRPM);
    }

    // Optional: Get current RPM for UI or other scripts
    public float GetCurrentRPM()
    {
        return currentRPM;
    }
}
