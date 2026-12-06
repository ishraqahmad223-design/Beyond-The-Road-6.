
using UnityEngine;
using UnityEngine.InputSystem;

public class CargoPickup : MonoBehaviour
{
    [Header("GPS and Mini-Map")]
    public GameObject deliveryMarker;
    public GPSMapMarker gpsMapMarker;
    public Transform deliveryDestination;
    public Transform puzzleTarget;

    [Header("Mission")]
    public DeliveryTimer deliveryTimer;
    public DeliveryPoint deliveryPoint;

    [Header("Cargo Collected UI")]
    public GameObject cargoCollectedMessage;

    private bool playerNearby = false;
    private bool collected = false;

    // Mission conditions
    private bool cargoCollected = false;
    private bool puzzleSolved = false;

    private void Start()
    {
        // Show GPS marker and point to delivery station initially.
        if (gpsMapMarker != null)
        {
            gpsMapMarker.gameObject.SetActive(true);

            if (deliveryDestination != null)
            {
                gpsMapMarker.SetTarget(deliveryDestination);
                Debug.Log("GPS now points to the delivery station.");
            }
        }

        // Keep physical delivery marker hidden initially.
        if (deliveryMarker != null)
            deliveryMarker.SetActive(false);

        // Keep cargo collected message hidden initially.
        if (cargoCollectedMessage != null)
            cargoCollectedMessage.SetActive(false);
    }

    private bool IsPlayerVehicle(Collider other)
    {
        return other.GetComponentInParent<VehicleController>() != null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsPlayerVehicle(other) && !collected)
        {
            playerNearby = true;
            Debug.Log("Press E to collect the cargo.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsPlayerVehicle(other))
            playerNearby = false;
    }

    private void Update()
    {
        if (playerNearby &&
            !collected &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectCargo();
        }
    }

    private void CollectCargo()
    {
        collected = true;
        playerNearby = false;

        // Confirm cargo collection.
        RegisterCargoPickup();

        // Show cargo collected banner.
        if (cargoCollectedMessage != null)
        {
            cargoCollectedMessage.SetActive(true);
        }

        // GPS points to the traffic puzzle.
        if (gpsMapMarker != null && puzzleTarget != null)
        {
            gpsMapMarker.gameObject.SetActive(true);
            gpsMapMarker.SetTarget(puzzleTarget);

            Debug.Log("GPS now points to the traffic puzzle.");
        }

        // Start the delivery countdown.
        if (deliveryTimer != null)
            deliveryTimer.StartTimer();

        // Delivery marker stays hidden until puzzle is solved.

        Debug.Log("CARGO COLLECTED! Deliver it to the Bakery.");

        gameObject.SetActive(false);
    }

    // Called when cargo is collected.
    public void RegisterCargoPickup()
    {
        cargoCollected = true;
        UpdateDeliveryMarker();
    }

    // Called when traffic puzzle is solved.
    public void RegisterPuzzleSolved()
    {
        puzzleSolved = true;
        UpdateDeliveryMarker();
    }

    // Activate physical delivery marker only when BOTH conditions are true.
    private void UpdateDeliveryMarker()
    {
        if (deliveryMarker != null)
        {
            deliveryMarker.SetActive(cargoCollected && puzzleSolved);

            if (cargoCollected && puzzleSolved)
                Debug.Log("Delivery marker activated!");
        }
    }
}
