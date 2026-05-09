using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Manages all UI elements: timer, speed display, ready text,
/// finish overlay, pause menu, and level info.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("State Overlays")]
    [SerializeField] private TextMeshProUGUI readyText;
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TextMeshProUGUI finishTimeText;
    [SerializeField] private TextMeshProUGUI bestTimeText;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button restartButton;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Controls Info")]
    [SerializeField] private TextMeshProUGUI controlsText;

    private CarController playerCar;
    private GameManager gm;

    private void Start()
    {
        gm = GameManager.Instance;
        playerCar = FindFirstObjectByType<CarController>();

        // Subscribe to events
        if (gm != null)
        {
            gm.OnStateChanged += HandleStateChange;
            gm.OnTimerUpdated += UpdateTimer;
        }

        // Setup buttons
        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(() => gm?.LoadNextLevel());
        if (restartButton != null)
            restartButton.onClick.AddListener(() => gm?.RestartLevel());
        if (resumeButton != null)
            resumeButton.onClick.AddListener(() => gm?.ResumeGame());
        if (pauseRestartButton != null)
            pauseRestartButton.onClick.AddListener(() => gm?.RestartLevel());
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(() => gm?.LoadMainMenu());

        // Initial setup
        if (finishPanel != null) finishPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        if (levelText != null && gm != null)
            levelText.text = "Level " + gm.CurrentLevel;

        if (controlsText != null)
            controlsText.text = "WASD / Arrows - Drive\nR - Restart\nEsc - Pause";

        UpdateTimer();
    }

    private void Update()
    {
        // Update speed display
        if (speedText != null && playerCar != null)
        {
            float speed = Mathf.Abs(playerCar.CurrentSpeed) * 3.6f; // Convert to km/h
            speedText.text = Mathf.RoundToInt(speed) + " km/h";
        }
    }

    private void HandleStateChange(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Ready:
                ShowReady();
                break;
            case GameManager.GameState.Playing:
                HideReady();
                if (pausePanel != null) pausePanel.SetActive(false);
                break;
            case GameManager.GameState.Finished:
                ShowFinish();
                break;
            case GameManager.GameState.Paused:
                ShowPause();
                break;
        }
    }

    private void ShowReady()
    {
        if (readyText != null)
        {
            readyText.gameObject.SetActive(true);
            readyText.text = "READY";
            StartCoroutine(AnimateReadyText());
        }
    }

    private IEnumerator AnimateReadyText()
    {
        if (readyText == null) yield break;

        // Scale up animation
        float elapsed = 0f;
        float duration = 0.5f;
        readyText.transform.localScale = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = Mathf.Sin(t * Mathf.PI * 0.5f) * 1.2f;
            if (t > 0.7f) scale = Mathf.Lerp(1.2f, 1f, (t - 0.7f) / 0.3f);
            readyText.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        readyText.transform.localScale = Vector3.one;

        // Wait then change to GO
        yield return new WaitForSeconds(1f);
        readyText.text = "GO!";

        yield return new WaitForSeconds(0.5f);

        // Fade out
        elapsed = 0f;
        duration = 0.3f;
        Color startColor = readyText.color;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            readyText.color = new Color(startColor.r, startColor.g, startColor.b, 1f - elapsed / duration);
            yield return null;
        }

        readyText.gameObject.SetActive(false);
        readyText.color = startColor;
    }

    private void HideReady()
    {
        // Handled by coroutine
    }

    private void ShowFinish()
    {
        if (finishPanel != null)
        {
            finishPanel.SetActive(true);

            if (finishTimeText != null)
                finishTimeText.text = "Time: " + GameManager.FormatTime(gm.ElapsedTime);

            string key = "BestTime_Level" + gm.CurrentLevel;
            float best = PlayerPrefs.GetFloat(key, float.MaxValue);
            if (bestTimeText != null)
                bestTimeText.text = "Best: " + (best < float.MaxValue ? GameManager.FormatTime(best) : "--:--.-");

            // Hide next level button on last level
            if (nextLevelButton != null)
                nextLevelButton.gameObject.SetActive(gm.CurrentLevel < gm.TotalLevels);
        }
    }

    private void ShowPause()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    private void UpdateTimer()
    {
        if (timerText != null && gm != null)
        {
            timerText.text = GameManager.FormatTime(gm.ElapsedTime);
        }
    }

    private void OnDestroy()
    {
        if (gm != null)
        {
            gm.OnStateChanged -= HandleStateChange;
            gm.OnTimerUpdated -= UpdateTimer;
        }
    }
}
