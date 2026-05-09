using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Main menu screen with level selection and best times display.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private TextMeshProUGUI[] bestTimeTexts;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (titleText != null)
            titleText.text = "SKY ROAD RACER";

        // Setup level buttons
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i + 1;
            if (levelButtons[i] != null)
            {
                levelButtons[i].onClick.AddListener(() => LoadLevel(levelIndex));
            }

            // Display best times
            if (bestTimeTexts != null && i < bestTimeTexts.Length && bestTimeTexts[i] != null)
            {
                float best = PlayerPrefs.GetFloat("BestTime_Level" + levelIndex, float.MaxValue);
                bestTimeTexts[i].text = best < float.MaxValue
                    ? "Best: " + GameManager.FormatTime(best)
                    : "Best: --:--.--";
            }
        }

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    public void LoadLevel(int level)
    {
        SceneManager.LoadScene("Level" + level);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ClearAllData()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
