
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class TrafficSignalPuzzle : MonoBehaviour
{
    public enum Route
    {
        Left,
        Right
    }

    [Header("Puzzle Settings")]
    [Tooltip("Enable for the trigger on the LEFT approach. Disable for RIGHT.")]
    public bool approachFromLeft = true;

    // Retained for compatibility with the existing Inspector setup.
    [HideInInspector]
    public Route correctRoute = Route.Left;

    private const int CorrectAnswer = 2;

    [Header("UI")]
    public TMP_Text messageText;

    [Header("GPS Navigation")]
    public GPSMapMarker gpsMapMarker;
    public Transform deliveryTarget;
    public DeliveryPoint deliveryPoint;

    [Header("Cargo Pickup Reference")]
    public CargoPickup cargoPickup;

    private bool bikeInside = false;

    // Shared state: solving either approach solves the entire puzzle.
    private static bool puzzleSolved = false;

    private Coroutine messageCoroutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPuzzleState()
    {
        puzzleSolved = false;
    }

    private void Start()
    {
        if (messageText != null && !puzzleSolved)
            messageText.gameObject.SetActive(false);
    }

    private bool IsPlayerVehicle(Collider other)
    {
        return other.GetComponentInParent<VehicleController>() != null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerVehicle(other))
            return;

        bikeInside = true;

        if (!puzzleSolved)
            ShowInstructions();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayerVehicle(other))
            return;

        bikeInside = false;

        if (!puzzleSolved && messageText != null)
        {
            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
                messageCoroutine = null;
            }

            messageText.gameObject.SetActive(false);
        }
    }

    private void ShowInstructions()
    {
        if (messageText == null || puzzleSolved)
            return;

        messageText.gameObject.SetActive(true);

        if (approachFromLeft)
        {
            messageText.text =
                "TRAFFIC SIGNAL AHEAD!\n" +
                "Press 1 - TURN LEFT\n" +
                "Press 2 - GO STRAIGHT";
        }
        else
        {
            messageText.text =
                "TRAFFIC SIGNAL AHEAD!\n" +
                "Press 1 - GO STRAIGHT\n" +
                "Press 2 - TURN RIGHT";
        }
    }

    private void Update()
    {
        if (!bikeInside || puzzleSolved)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame ||
            Keyboard.current.numpad1Key.wasPressedThisFrame)
        {
            CheckAnswer(1);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame ||
            Keyboard.current.numpad2Key.wasPressedThisFrame)
        {
            CheckAnswer(2);
        }
    }

    private void CheckAnswer(int selectedAnswer)
    {
        if (puzzleSolved)
            return;

        if (selectedAnswer == CorrectAnswer)
        {
            SolvePuzzle();
        }
        else
        {
            if (messageText != null)
            {
                messageText.gameObject.SetActive(true);
                messageText.text =
                    "WRONG ROUTE!\nTry again!";
            }

            if (messageCoroutine != null)
                StopCoroutine(messageCoroutine);

            messageCoroutine = StartCoroutine(RestoreInstructions());
        }
    }

    private void SolvePuzzle()
    {
        // Prevent either trigger from solving the puzzle twice.
        puzzleSolved = true;

        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
            messageCoroutine = null;
        }

        // Show success message for 3 seconds.
        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text =
                "CORRECT ROUTE!\nPuzzle Solved!";

            messageCoroutine = StartCoroutine(HideSolvedMessage());
        }

        // Preserve existing CargoPickup functionality.
        if (cargoPickup != null)
        {
            cargoPickup.RegisterPuzzleSolved();
            Debug.Log("CargoPickup notified: Puzzle solved!");
        }
        else
        {
            Debug.LogWarning(
                "CargoPickup reference is missing in TrafficSignalPuzzle!"
            );
        }

        // Preserve existing GPS destination update.
        if (gpsMapMarker != null && deliveryTarget != null)
        {
            gpsMapMarker.gameObject.SetActive(true);
            gpsMapMarker.SetTarget(deliveryTarget);

            Debug.Log("GPS now points to the final delivery point.");
        }

        // Preserve existing delivery activation.
        if (deliveryPoint != null)
        {
            deliveryPoint.ActivateDelivery();
            Debug.Log("Final delivery is now activated!");
        }
    }

    private IEnumerator RestoreInstructions()
    {
        yield return new WaitForSeconds(1.5f);

        if (bikeInside && !puzzleSolved)
            ShowInstructions();

        messageCoroutine = null;
    }

    private IEnumerator HideSolvedMessage()
    {
        yield return new WaitForSeconds(3f);

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        messageCoroutine = null;
    }
}
