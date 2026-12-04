using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Victory screen after the last store. Shows the run's totals and lets the player start a fresh
// run from the first store, go back to the main menu, or quit (hidden in browser builds).
public class GameCompletePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsText;
    [Tooltip("Hidden in WebGL builds, where a browser tab can't be quit.")]
    [SerializeField] private GameObject quitButton;

    public void Show()
    {
        if (statsText != null)
        {
            int kills = 0, deaths = 0;
            if (SaveManager.Instance != null)
            {
                kills = SaveManager.Instance.CurrentSave.playerStats.totalEnemiesDefeated;
                deaths = SaveManager.Instance.CurrentSave.playerStats.totalDeaths;
            }
            statsText.text = $"ZOMBIES DEFEATED  <color=#40F0FF>{kills}</color>      DEATHS  <color=#FF4FA8>{deaths}</color>";
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        if (quitButton != null) quitButton.SetActive(false);
#endif
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnPlayAgainClicked()
    {
        Time.timeScale = 1f;
        if (SaveManager.Instance != null) SaveManager.Instance.ResetProgress();
        if (LevelManager.Instance != null) LevelManager.Instance.LoadHubAt(1);
        else SceneManager.LoadScene(LevelManager.HubScene);
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null) LevelManager.Instance.LoadMainMenu();
        else SceneManager.LoadScene(LevelManager.MainMenuScene);
    }

    public void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
