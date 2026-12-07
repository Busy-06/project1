
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private CropTracker cropTracker;

    [Header("UI References")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text cropText;

    [Header("Water References")]
    [SerializeField] private WaterSprayer waterSprayer;
    [SerializeField] private TMP_Text waterText;
    [SerializeField] private Slider waterSlider;

    private void Update()
    {
        UpdateTimer();
        UpdatePoints();
        UpdateCropRate();
        UpdateWater();
    }

    private void UpdateTimer()
    {
        int seconds = Mathf.CeilToInt(gameManager.RemainingTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text = $"{minutes:00}:{remainingSeconds:00}";

        timerText.color = seconds <= 30
            ? new Color32(255, 100, 100, 255)
            : Color.white;
    }

    private void UpdatePoints()
    {
        pointsText.text = scoreManager.AvailablePoints.ToString();
    }

    private void UpdateCropRate()
    {
        if (!cropTracker.IsInitialized)
            return;

        float rate = gameManager.CurrentState == GameManager.GameState.Finished
            ? gameManager.FinalHealthyRate
            : cropTracker.HealthyRate;

        cropText.text = $"{rate:F1}%";

        if (rate >= 85f)
            cropText.color = new Color32(168, 223, 148, 255);
        else if (rate >= 70f)
            cropText.color = new Color32(255, 218, 119, 255);
        else
            cropText.color = new Color32(255, 100, 100, 255);
    }

    private void UpdateWater()
    {
        if (waterSprayer == null || waterText == null || waterSlider == null)
            return;

        int currentWater = Mathf.CeilToInt(waterSprayer.Water);
        int maxWater = Mathf.CeilToInt(waterSprayer.maxWater);

        waterText.text = $"{currentWater} / {maxWater}";
        waterSlider.value = waterSprayer.WaterPercent;
    }
}
