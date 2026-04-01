using UnityEngine;

public class PlaneFlightManager : MonoBehaviour
{
    private GroundMovement groundMovement;
    private FlightMovement flightMovement;

    private bool isFlying = false;

    void Awake()
    {
        // Get both movement scripts
        groundMovement = GetComponent<GroundMovement>();
        flightMovement = GetComponent<FlightMovement>();

        if (groundMovement == null || flightMovement == null)
        {
            Debug.LogError("Both GroundMovement and FlightMovement scripts must be attached to the plane GameObject.");
            return;
        }

        // Start in Ground Mode
        groundMovement.enabled = true;
        flightMovement.enabled = false;
        
        Debug.Log("🛬 Ground Mode - Press M to take off");
    }

    void Update()
    {
        // Toggle between ground and flight mode with 'M' key
        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleFlightMode();
        }
    }

    void ToggleFlightMode()
    {
        isFlying = !isFlying;

        if (isFlying)
        {
            // Switch to Flight Mode
            groundMovement.enabled = false;
            flightMovement.enabled = true;
            Debug.Log("✈️ FLIGHT MODE - Controls: W/S=Speed, A/D=Yaw, Q/E=Roll, U/P=Pitch");
        }
        else
        {
            // Switch to Ground Mode
            flightMovement.enabled = false;
            groundMovement.enabled = true;
            Debug.Log("🛬 GROUND MODE - Controls: W/S=Forward/Back, A/D=Turn, Space=Brake");
        }
    }
}
