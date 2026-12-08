using UnityEngine;
using TMPro;

public class FruitBox : MonoBehaviour
{
    public int totalFruitInBox = 0;
    public TMP_Text counterText; 

    public void DepositFruit(int amount)
    {
        if (amount <= 0) return;
        totalFruitInBox += amount;
        UpdateUI(0);
    }

    public void UpdateUI(int carriedAmount)
    {
        if (counterText != null)
        {
            counterText.text = $"Carrying Corn: {carriedAmount}  |  Stored in Box: {totalFruitInBox}";
        }
    }
}