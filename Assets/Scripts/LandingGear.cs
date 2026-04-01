using UnityEngine;

public class LandingGear : MonoBehaviour
{
    [Header("Landing Gear Settings")]
    [SerializeField] private Transform[] gearParts;           // All landing gear parts to animate
    [SerializeField] private float foldSpeed = 2f;            // How fast the gear folds/unfolds
    [SerializeField] private KeyCode toggleKey = KeyCode.Y;   // Key to toggle gear
    
    [Header("Rotation Settings")]
    [SerializeField] private Vector3 deployedRotation = Vector3.zero;     // Rotation when gear is down
    [SerializeField] private Vector3 foldedRotation = new Vector3(90f, 0f, 0f);  // Rotation when gear is up
    
    [Header("Position Settings (Optional)")]
    [SerializeField] private bool usePositionAnimation = true;
    [SerializeField] private Vector3 deployedPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 foldedPositionOffset = new Vector3(0f, 0.5f, 0f);
    
    [Header("References")]
    [SerializeField] private FlightMovement flightMovement;

    private bool isGearDeployed = true;  // Start with gear down
    private float currentLerpValue = 1f; // 0 = folded, 1 = deployed
    
    // Store initial positions for each gear part
    private Vector3[] initialPositions;

    void Start()
    {
        // Auto-find flight movement script if not assigned
        if (flightMovement == null)
            flightMovement = GetComponentInParent<FlightMovement>();

        if (gearParts.Length == 0)
        {
            Debug.LogWarning("LandingGear: No gear parts assigned!");
            return;
        }

        // Store initial positions
        if (usePositionAnimation)
        {
            initialPositions = new Vector3[gearParts.Length];
            for (int i = 0; i < gearParts.Length; i++)
            {
                if (gearParts[i] != null)
                    initialPositions[i] = gearParts[i].localPosition;
            }
        }
    }

    void Update()
    {
        // Only allow gear toggle in flight mode
        if (flightMovement != null && flightMovement.enabled)
        {
            if (Input.GetKeyDown(toggleKey))
            {
                ToggleGear();
            }
        }

        // Animate gear smoothly
        AnimateGear();
    }

    void ToggleGear()
    {
        isGearDeployed = !isGearDeployed;
        
        if (isGearDeployed)
        {
            Debug.Log("🛬 Landing gear deploying...");
        }
        else
        {
            Debug.Log("✈️ Landing gear retracting...");
        }
    }

    void AnimateGear()
    {
        // Smoothly interpolate between folded and deployed states
        float targetValue = isGearDeployed ? 1f : 0f;
        currentLerpValue = Mathf.MoveTowards(currentLerpValue, targetValue, foldSpeed * Time.deltaTime);

        // Apply animation to all gear parts
        for (int i = 0; i < gearParts.Length; i++)
        {
            if (gearParts[i] == null) continue;

            // Animate rotation
            Quaternion targetRotation = Quaternion.Euler(Vector3.Lerp(foldedRotation, deployedRotation, currentLerpValue));
            gearParts[i].localRotation = targetRotation;

            // Animate position (optional)
            if (usePositionAnimation && initialPositions != null && i < initialPositions.Length)
            {
                Vector3 targetOffset = Vector3.Lerp(foldedPositionOffset, deployedPositionOffset, currentLerpValue);
                gearParts[i].localPosition = initialPositions[i] + targetOffset;
            }
        }
    }

    // Public method to check gear state (useful for other scripts)
    public bool IsGearDeployed()
    {
        return isGearDeployed;
    }

    // Public method to force gear state
    public void SetGearState(bool deployed)
    {
        isGearDeployed = deployed;
    }
}
