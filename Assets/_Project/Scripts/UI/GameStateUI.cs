using UnityEngine;

// Central listener for game-over/level-complete/pause panel visibility.
// Each panel is a plain UI GameObject toggled on/off — no separate scene
// loads for these, since they're overlays on top of active gameplay.
public class GameStateUI : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [Tooltip("Seconds between the player dying and the Game Over panel appearing (real time).")]
    [SerializeField] private float gameOverDelay = 1.2f;

    private bool _isPaused;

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
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;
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