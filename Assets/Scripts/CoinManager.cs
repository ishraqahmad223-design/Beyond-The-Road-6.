
using UnityEngine;

public static class CoinManager
{
    private const string CoinKey = "TotalCoins";
    private const string LevelCoinKey = "LevelCoins";

    // Permanent coins for the Shop
    public static int TotalCoins
    {
        get { return PlayerPrefs.GetInt(CoinKey, 0); }
    }

    // Coins earned in the current level
    public static int LevelCoins
    {
        get { return PlayerPrefs.GetInt(LevelCoinKey, 0); }
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        int newTotal = TotalCoins + amount;
        int newLevelTotal = LevelCoins + amount;

        PlayerPrefs.SetInt(CoinKey, newTotal);
        PlayerPrefs.SetInt(LevelCoinKey, newLevelTotal);
        PlayerPrefs.Save();

        Debug.Log("Level Coins: " + newLevelTotal +
                  " | Total Coins: " + newTotal);
    }

    public static void ResetLevelCoins()
    {
        PlayerPrefs.SetInt(LevelCoinKey, 0);
        PlayerPrefs.Save();
    }
}
