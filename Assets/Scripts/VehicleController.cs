
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 18f;
    public float maxSpeed = 12f;
    public float reverseSpeed = 4f;
    public float turnSpeed = 100f;
    public float brakingStrength = 25f;

    [Header("Fuel System")]
    public float maxFuel = 100f;
    public float fuelConsumptionRate = 1f;
    public TMP_Text fuelText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    private float currentFuel;
    private Rigidbody rb;

    private float moveInput;
    private float steerInput;
    private bool brakeInput;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool gameOver = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation =
            RigidbodyInterpolation.Interpolate;
    }

    void Start()
    {
        Time.timeScale = 1f;

        currentFuel = maxFuel;

        startPosition = transform.position;
        startRotation = transform.rotation;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateFuelText();
    }

    void Update()
    {
        if (gameOver)
            return;

        moveInput = 0f;
        steerInput = 0f;
        brakeInput = false;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetVehicle();
        }

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            moveInput = 1f;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            moveInput = -1f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            steerInput = -1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            steerInput = 1f;

        brakeInput = Keyboard.current.spaceKey.isPressed;
    }

    void FixedUpdate()
    {
        if (rb == null || gameOver)
            return;

        Vector3 velocity = rb.linearVelocity;

        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;

        if (forward.sqrMagnitude < 0.01f)
            return;

        Vector3 horizontalVelocity =
            new Vector3(velocity.x, 0f, velocity.z);

        // Calculate forward and backward speed
        float forwardSpeed = Vector3.Dot(
            horizontalVelocity,
            forward
        );

        // Fuel consumption
        if (horizontalVelocity.magnitude > 0.1f &&
            currentFuel > 0f)
        {
            currentFuel -= fuelConsumptionRate *
                           Time.fixedDeltaTime;

            currentFuel = Mathf.Max(0f, currentFuel);

            UpdateFuelText();

            // Check if fuel is empty
            if (currentFuel <= 0f)
            {
                GameOver();
                return;
            }
        }

        // Stop when fuel is empty
        if (currentFuel <= 0f)
        {
            GameOver();
            return;
        }

        // Brake
        if (brakeInput)
        {
            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                Vector3.zero,
                brakingStrength * Time.fixedDeltaTime
            );

            rb.linearVelocity = new Vector3(
                horizontalVelocity.x,
                velocity.y,
                horizontalVelocity.z
            );
        }
        else
        {
            // Forward movement
            if (moveInput > 0f && forwardSpeed < maxSpeed)
            {
                rb.AddForce(
                    forward * acceleration,
                    ForceMode.Acceleration
                );
            }

            // Reverse movement
            if (moveInput < 0f && forwardSpeed > -reverseSpeed)
            {
                rb.AddForce(
                    -forward * acceleration,
                    ForceMode.Acceleration
                );
            }
        }

        // Steering in forward and reverse directions
        float speedFactor = Mathf.Clamp01(
            Mathf.Abs(forwardSpeed) / 2f
        );

        if (Mathf.Abs(moveInput) > 0.01f &&
            Mathf.Abs(steerInput) > 0.01f &&
            speedFactor > 0.01f)
        {
            float direction = forwardSpeed >= 0f ? 1f : -1f;

            Quaternion turn = Quaternion.Euler(
                0f,
                steerInput * turnSpeed *
                direction * speedFactor *
                Time.fixedDeltaTime,
                0f
            );

            rb.MoveRotation(rb.rotation * turn);
        }
    }

    // GAME OVER
    void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        // Stop all bike movement
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Clear movement inputs
        moveInput = 0f;
        steerInput = 0f;
        brakeInput = false;

        // Show Game Over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;

        Debug.Log("GAME OVER! FUEL EMPTY!");
    }

    // EXISTING VEHICLE RESET (R KEY)
    void ResetVehicle()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = startPosition;
        rb.rotation = startRotation;
    }

    // RESTART GAME BUTTON
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // UPDATE FUEL TEXT
    void UpdateFuelText()
    {
        if (fuelText != null && maxFuel > 0f)
        {
            float percentage = (currentFuel / maxFuel) * 100f;

            fuelText.text = "Fuel: " +
                Mathf.RoundToInt(percentage) + "%";
        }
    }
}
