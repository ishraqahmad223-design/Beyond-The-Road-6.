
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectionUI : MonoBehaviour
{
    public TMP_Text coinsText;

    void Start()
    {
        UpdateCoins();
    }

    public void UpdateCoins()
    {
        if (coinsText != null)
        {
            coinsText.text = CoinManager.TotalCoins.ToString();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("BeyondTheRoad");
    }

    public void OpenVehicleShop()
    {
        SceneManager.LoadScene("VehicleShop");
    }
}
