
using UnityEngine;
using TMPro;

public class DeliveryPoint : MonoBehaviour
{
    [Header("Delivery Visual")]
    public GameObject deliveryVisual;

    [Header("UI")]
    public GameObject missionMessage;
    public TMP_Text coinText;

    [Header("Mission")]
    public DeliveryTimer deliveryTimer;
    public int rewardCoins = 100;

    private bool missionStarted = false;
    private bool deliveryCompleted = false;

    private void Start()
    {
        if (missionMessage != null)
            missionMessage.SetActive(false);

        // Hide the visible delivery point until the puzzle is solved.
        if (deliveryVisual != null)
            deliveryVisual.SetActive(false);

        CoinManager.ResetLevelCoins();
        UpdateCoinText();
    }

    public void ActivateDelivery()
    {
        if (deliveryCompleted)
            return;

        missionStarted = true;

        // Show the delivery point only after the puzzle is solved.
        if (deliveryVisual != null)
            deliveryVisual.SetActive(true);

        Debug.Log("Final delivery point activated!");
    }

    private void OnTriggerStay(Collider other)
    {
        VehicleController vehicle =
            other.GetComponentInParent<VehicleController>();

        if (vehicle == null)
            return;

        if (!missionStarted || deliveryCompleted)
            return;

        CompleteDelivery();
    }

    private void CompleteDelivery()
    {
        deliveryCompleted = true;
        missionStarted = false;

        if (deliveryTimer != null)
            deliveryTimer.StopTimer();

        if (missionMessage != null)
            missionMessage.SetActive(true);

        CoinManager.AddCoins(rewardCoins);

        UpdateCoinText();

        Debug.Log("DELIVERY COMPLETED! +100 COINS");
    }

    private void UpdateCoinText()
    {
        if (coinText != null)
            coinText.text = "Coins: " + CoinManager.LevelCoins;
    }
}
