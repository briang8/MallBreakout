using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject startConfirmPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [Tooltip("Hidden in WebGL builds, where a browser tab can't be quit.")]
    [SerializeField] private GameObject exitButton;

    private void Start()
    {
        // Continue only makes sense if there's existing progress;
        // hiding it otherwise avoids a dead button confusing the player
        if (continueButton != null)
            continueButton.SetActive(SaveManager.Instance != null && SaveManager.Instance.HasAnyProgress());

#if UNITY_WEBGL && !UNITY_EDITOR
        if (exitButton != null) exitButton.SetActive(false);
#endif
    }

    public void OnStartGameClicked()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.HasAnyProgress())
        {
            startConfirmPanel.SetActive(true);
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadHubAt(1);
        }
        else
        {
            SceneManager.LoadScene(LevelManager.HubScene);
        }
    }

    public void OnContinueGameClicked()
    {
        // Back into the mall corridor, standing outside the next store to clear.
        LevelManager.Instance.LoadHubAt(LevelManager.Instance.LastUnlockedLevel());
    }

    public void OnLevelSelectionClicked()
    {
        SceneManager.LoadScene("LevelSelection");
    }

    public void OnSettingsClicked()
    {
        settingsPanel.SetActive(true);
    }

    public void OnCreditsClicked()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
