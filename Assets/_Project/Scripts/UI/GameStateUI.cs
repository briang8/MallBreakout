using UnityEngine;

// Central listener for game-over/level-complete/pause panel visibility.
// Each panel is a plain UI GameObject toggled on/off — no separate scene
// loads for these, since they're overlays on top of active gameplay.
public class GameStateUI : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [Tooltip("Optional volume settings opened from the pause menu.")]
    [SerializeField] private GameObject settingsPanel;
    [Tooltip("Optional line under the Level Complete title, e.g. 'SUPERMARKET CLEARED'.")]
    [SerializeField] private TMPro.TextMeshProUGUI levelCompleteSubtitle;
    [Tooltip("Victory screen shown instead of Level Complete after the final store. Found automatically if left empty.")]
    [SerializeField] private GameCompletePanel gameCompletePanel;
    [Tooltip("Seconds between the player dying and the Game Over panel appearing (real time).")]
    [SerializeField] private float gameOverDelay = 1.2f;

    private bool _isPaused;

    private void Awake()
    {
        // The HUD prefab carries these inside its panels, so every level picks them up without scene wiring.
        if (settingsPanel == null && pausePanel != null)
        {
            SettingsPanel sp = pausePanel.GetComponentInChildren<SettingsPanel>(true);
            if (sp != null) settingsPanel = sp.gameObject;
        }
        if (gameCompletePanel == null) gameCompletePanel = FindFirstObjectByType<GameCompletePanel>(FindObjectsInactive.Include);
        if (levelCompleteSubtitle == null && levelCompletePanel != null)
        {
            foreach (TMPro.TextMeshProUGUI t in levelCompletePanel.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (t.name == "Subtitle") { levelCompleteSubtitle = t; break; }
        }
    }

    private void OnEnable()
    {
        PlayerHealth.OnPlayerDied += ShowGameOver;
        LevelManager.OnLevelCompleted += ShowLevelComplete;
    }

    private void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= ShowGameOver;
        LevelManager.OnLevelCompleted -= ShowLevelComplete;
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // Esc closes the settings first, then un-pauses.
        if (settingsPanel != null && settingsPanel.activeSelf) { settingsPanel.SetActive(false); return; }
        // No pausing on top of the game over or level complete screens.
        if (gameOverPanel.activeSelf || levelCompletePanel.activeSelf) return;
        if (gameCompletePanel != null && gameCompletePanel.gameObject.activeSelf) return;
        TogglePause();
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;
        if (!_isPaused && settingsPanel != null) settingsPanel.SetActive(false);
        pausePanel.SetActive(_isPaused);
        Time.timeScale = _isPaused ? 0f : 1f;
    }

    private void ShowGameOver()
    {
        // Let the death animation play before freezing the game behind the panel.
        StartCoroutine(ShowGameOverAfterDelay());
    }

    private System.Collections.IEnumerator ShowGameOverAfterDelay()
    {
        yield return new WaitForSecondsRealtime(gameOverDelay);
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLevelComplete()
    {
        // The last store ends the game: show the victory screen instead.
        if (gameCompletePanel != null && IsFinalLevel())
        {
            gameCompletePanel.Show();
            return;
        }

        if (levelCompleteSubtitle != null)
        {
            string store = CurrentStoreName();
            levelCompleteSubtitle.text = string.IsNullOrEmpty(store) ? "STORE CLEARED" : store.ToUpperInvariant() + " CLEARED";
        }
        levelCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        // When a level is played directly (without Bootstrap) there is no LevelManager; just reload the scene.
        if (LevelManager.Instance != null) LevelManager.Instance.RestartCurrentLevel();
        else UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void OnSettingsClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    private static bool IsFinalLevel() =>
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == LevelManager.SceneName(LevelManager.LevelCount);

    private static string CurrentStoreName()
    {
        string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        for (int i = 1; i <= LevelManager.LevelCount; i++)
            if (LevelManager.SceneName(i) == scene) return LevelManager.StoreName(i);
        return "";
    }

    public void OnResumeClicked()
    {
        TogglePause();
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null) LevelManager.Instance.LoadMainMenu();
        else UnityEngine.SceneManagement.SceneManager.LoadScene(LevelManager.MainMenuScene);
    }

    // "Back to Mall" on the level-complete panel: return to the corridor outside the store just cleared,
    // where the next store's door is now unlocked.
    public void OnNextLevelClicked()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null) LevelManager.Instance.LoadHub();
        else UnityEngine.SceneManagement.SceneManager.LoadScene(LevelManager.HubScene);
    }
}