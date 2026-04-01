using UnityEngine;

public class TyreRotation : MonoBehaviour
{
    [Header("Tyre Settings")]
    [SerializeField] private Transform[] tyreWheels;      // Array of tyre wheel transforms
    [SerializeField] private float tyreRadius = 0.5f;     // Radius of the tyre in meters
    
    [Header("References")]
    [SerializeField] private GroundMovement groundMovement;
    [SerializeField] private FlightMovement flightMovement;

    private float rotationAngle = 0f;

    void Start()
    {
        // Auto-find movement scripts if not assigned
        if (groundMovement == null)
            groundMovement = GetComponentInParent<GroundMovement>();
        
        if (flightMovement == null)
            flightMovement = GetComponentInParent<FlightMovement>();

        if (groundMovement == null && flightMovement == null)
        {
            Debug.LogError("TyreRotation: Could not find GroundMovement or FlightMovement script!");
        }

        if (tyreWheels.Length == 0)
        {
            Debug.LogWarning("TyreRotation: No tyre wheels assigned!");
        }
    }

    void Update()
    {
        // Get current speed from active movement script
        float currentSpeed = GetCurrentSpeed();

        // Calculate rotation based on speed and tyre circumference
        // Distance = Speed * Time
        // Rotation (degrees) = (Distance / Circumference) * 360
        float circumference = 2f * Mathf.PI * tyreRadius;
        float distanceTraveled = currentSpeed * Time.deltaTime;
        float rotationDegrees = (distanceTraveled / circumference) * 360f;

        // Accumulate rotation
        rotationAngle += rotationDegrees;

        // Apply rotation to all tyres around their X-axis (forward rolling)
        foreach (Transform tyre in tyreWheels)
        {
            if (tyre != null)
            {
                tyre.localRotation = Quaternion.Euler(rotationAngle, tyre.localEulerAngles.y, tyre.localEulerAngles.z);
            }
        }
    }

    float GetCurrentSpeed()
    {
        // Check which mode is active and get speed
        if (groundMovement != null && groundMovement.enabled)
        {
            return groundMovement.currentSpeed;
        }
        else if (flightMovement != null && flightMovement.enabled)
        {
            return flightMovement.currentSpeed;
        }

        return 0f;
    }
}
