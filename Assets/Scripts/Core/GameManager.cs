using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{   
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }
    
    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        Finished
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

    private IEnumerator Start()
    {
        if (cropTracker == null)
        {
            Debug.LogError("CropTracker is not assigned!");
            yield break;
        }

        // Wait until all crops have been registered.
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
            Debug.LogError("Crops are not ready!");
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

        if (finalHealthyRate >= requiredHealthyRate)
        {
            result = GameResult.Victory;
        }
        else
        {
            result = GameResult.Defeat;
        }

        Debug.Log("Game Finished!");
        Debug.Log("Result: " + result);
        Debug.Log("Final Healthy Rate: " +
                  finalHealthyRate.ToString("F2") + "%");
        Time.timeScale = 0f;          
    }
}