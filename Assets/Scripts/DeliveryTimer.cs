
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DeliveryTimer : MonoBehaviour
{
    [Header("Timer UI")]
    public TMP_Text timerText;
    public GameObject timeUpPanel;

    [Header("Delivery Settings")]
    public float deliveryTime = 120f;

    private bool timerRunning = false;
    private bool missionFinished = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (timeUpPanel != null)
            timeUpPanel.SetActive(false);

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (!timerRunning || missionFinished)
            return;

        deliveryTime -= Time.deltaTime;

        if (deliveryTime <= 0)
        {
            deliveryTime = 0;
            timerRunning = false;
            missionFinished = true;

            if (timerText != null)
                timerText.text = "TIME UP!";

            if (timeUpPanel != null)
                timeUpPanel.SetActive(true);

            Time.timeScale = 0f;

            Debug.Log("Delivery Mission Failed!");
            return;
        }

        UpdateTimerDisplay();
    }

    public void StartTimer()
    {
        if (missionFinished || timerRunning)
            return;

        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
        missionFinished = true;

        // Clear timer text to prevent a duplicate delivery message.
        if (timerText != null)
            timerText.text = "";
    }

    public void RestartMission()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(deliveryTime / 60);
        int seconds = Mathf.FloorToInt(deliveryTime % 60);

        timerText.text = string.Format(
            "{0:00}:{1:00}", minutes, seconds
        );
    }
}
