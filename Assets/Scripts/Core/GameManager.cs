
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        Finished,
        Upgrading
    }

    public enum GameResult
    {
        None,
        Victory,
        Defeat
    }

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 300f;
    [SerializeField] private float requiredHealthyRate = 70f;

    [Header("References")]
    [SerializeField] private CropTracker cropTracker;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Runtime Status")]
    [SerializeField] private GameState currentState = GameState.Ready;
    [SerializeField] private float remainingTime;
    [SerializeField] private GameResult result = GameResult.None;
    [SerializeField] private float finalHealthyRate;

    public GameState CurrentState => currentState;
    public float RemainingTime => remainingTime;
    public GameResult Result => result;
    public float FinalHealthyRate => finalHealthyRate;

    public CropTracker Crops => cropTracker;
    public ScoreManager Score => scoreManager;

    public bool IsPlaying => currentState == GameState.Playing;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private IEnumerator Start()
    {
        if (cropTracker == null)
        {
            Debug.LogError("CropTracker is not assigned.");
            yield break;
        }

        yield return new WaitUntil(() => cropTracker.IsInitialized);

        StartGame();
    }

    private void Update()
    {
        if (!IsPlaying)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }
    }

    public void StartGame()
    {
        if (currentState != GameState.Ready)
            return;

        if (!cropTracker.IsInitialized || cropTracker.TotalCrops == 0)
        {
            Debug.LogError("Crops are not initialized.");
            return;
        }

        remainingTime = gameDuration;
        result = GameResult.None;
        finalHealthyRate = 0f;

        currentState = GameState.Playing;

        Debug.Log("Game Started!");
    }

    public void EndGame()
    {
        if (!IsPlaying)
            return;

        currentState = GameState.Finished;

        finalHealthyRate = cropTracker.HealthyRate;

        result = finalHealthyRate >= requiredHealthyRate
            ? GameResult.Victory
            : GameResult.Defeat;

        Debug.Log($"Game Finished: {result}");
        Debug.Log($"Healthy Crops: {finalHealthyRate:F1}%");

        Time.timeScale = 0f;
    }

    public bool BeginUpgrade()
    {
        if (!IsPlaying)
            return false;

        currentState = GameState.Upgrading;
        Time.timeScale = 0f;

        return true;
    }

    public void EndUpgrade()
    {
        if (currentState != GameState.Upgrading)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }
}
