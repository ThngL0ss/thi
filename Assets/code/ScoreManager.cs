using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int coinCount = 0;
    public int coinRequired = 30;

    public TMP_Text coinText;

    private void Awake()
    {
        instance = this;
    }

    public void AddCoin(int amount)
    {
        coinCount += amount;
        coinText.text = "Coins: " + coinCount + "/" + coinRequired;
    }

    public bool CanFinish()
    {
        return coinCount >= coinRequired;
    }
}