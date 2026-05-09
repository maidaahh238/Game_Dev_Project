using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Central game manager (singleton) controlling game flow:
/// level loading, timer, ready countdown, win/lose states.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float readyDuration = 2f;

    // Game State
    public enum GameState { Ready, Playing, Finished, Paused }
    public GameState CurrentState { get; private set; } = GameState.Ready;

    // Timer
    public float ElapsedTime { get; private set; }
    public float BestTime { get; private set; } = float.MaxValue;
    public int CurrentLevel { get; private set; } = 1;
    public int TotalLevels => 3;

    // Events
    public System.Action<GameState> OnStateChanged;
    public System.Action OnTimerUpdated;

    private CarController playerCar;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        playerCar = FindFirstObjectByType<CarController>();
        StartCoroutine(ReadySequence());
    }

    private void Update()
    {
        if (CurrentState == GameState.Playing)
        {
            ElapsedTime += Time.deltaTime;
            OnTimerUpdated?.Invoke();
        }

        // Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Playing)
                PauseGame();
            else if (CurrentState == GameState.Paused)
                ResumeGame();
        }

        // Restart level
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    private IEnumerator ReadySequence()
    {
        CurrentState = GameState.Ready;
        OnStateChanged?.Invoke(CurrentState);
        ElapsedTime = 0f;

        if (playerCar != null)
            playerCar.EnableControl(false);

        yield return new WaitForSeconds(readyDuration);

        CurrentState = GameState.Playing;
        OnStateChanged?.Invoke(CurrentState);

        if (playerCar != null)
            playerCar.EnableControl(true);
    }

    public void OnCheckpointReached(Vector3 position, Quaternion rotation)
    {
        if (playerCar != null)
            playerCar.SetSpawnPoint(position, rotation);
    }

    public void OnFinishLineReached()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Finished;
        OnStateChanged?.Invoke(CurrentState);

        if (ElapsedTime < BestTime)
            BestTime = ElapsedTime;

        if (playerCar != null)
            playerCar.EnableControl(false);

        // Save best time
        string key = "BestTime_Level" + CurrentLevel;
        float savedBest = PlayerPrefs.GetFloat(key, float.MaxValue);
        if (ElapsedTime < savedBest)
        {
            PlayerPrefs.SetFloat(key, ElapsedTime);
            PlayerPrefs.Save();
        }
    }

    public void LoadNextLevel()
    {
        if (CurrentLevel < TotalLevels)
        {
            CurrentLevel++;
            SceneManager.LoadScene("Level" + CurrentLevel);
        }
        else
        {
            // All levels complete
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
            OnStateChanged?.Invoke(CurrentState);
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
            OnStateChanged?.Invoke(CurrentState);
        }
    }

    public void OnPlayerRespawn()
    {
        // Reset timer on respawn (optional - can comment out to keep time running)
        // ElapsedTime = 0f;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public static string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        int tenths = (int)((time * 10f) % 10f);
        return string.Format("{0}:{1:00}.{2}", minutes, seconds, tenths);
    }
}
