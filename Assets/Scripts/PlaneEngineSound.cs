using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlaneEngineSound : MonoBehaviour
{
    [Header("Assign Your Engine Sound Clip")]
    public AudioClip engineSound;

    [Header("Pitch Settings")]
    public float minPitch = 0.8f;     // Idle pitch
    public float maxPitch = 2.0f;     // Max pitch at full speed

    [Header("Speed Settings")]
    public float maxPlaneSpeed = 100f; // Match with your FlightControl maxSpeed

    [Header("Smoothing")]
    public float pitchSmoothSpeed = 2f; // Smooth pitch transition

    private AudioSource audioSource;

    [Header("References")]
    // Optional: assign these in the Inspector, otherwise the script will try to find them in parents
    public GroundMovement groundMovement;
    public FlightMovement flightMovement;

    [Tooltip("Current speed (auto-updated from movement scripts if available)")]
    public float currentSpeed = 0f;   // Will be updated from movement scripts if present

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.clip = engineSound;

        audioSource.pitch = minPitch;
        audioSource.Play();

        // Try to auto-find movement scripts in parents if not assigned
        if (groundMovement == null)
            groundMovement = GetComponentInParent<GroundMovement>();
        if (flightMovement == null)
            flightMovement = GetComponentInParent<FlightMovement>();
    }

    void Update()
    {
        // Auto-update currentSpeed from the active movement script if available
        currentSpeed = GetCurrentSpeed();

        // Normalize speed (0 → 1)
        float speedPercent = Mathf.Clamp01(Mathf.Abs(currentSpeed) / maxPlaneSpeed);

        // Target pitch based on speed
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedPercent);

        // Smooth pitch change
        audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetPitch, Time.deltaTime * pitchSmoothSpeed);
    }

    // Returns the current speed reported by GroundMovement or FlightMovement (prefers active/enabled script)
    private float GetCurrentSpeed()
    {
        // Prefer the enabled movement script so it matches current mode
        if (groundMovement != null && groundMovement.enabled)
            return groundMovement.currentSpeed;
        if (flightMovement != null && flightMovement.enabled)
            return flightMovement.currentSpeed;

        // Fallback: if references weren't set earlier, try to find them now
        GroundMovement gm = groundMovement == null ? GetComponentInParent<GroundMovement>() : null;
        if (gm != null && gm.enabled)
            return gm.currentSpeed;
        FlightMovement fm = flightMovement == null ? GetComponentInParent<FlightMovement>() : null;
        if (fm != null && fm.enabled)
            return fm.currentSpeed;

        // Final fallback: keep whatever value is already in currentSpeed (could be manually set)
        return currentSpeed;
    }
}
