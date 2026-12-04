using UnityEngine;
using UnityEngine.SceneManagement;

// Central point for all level-loading decisions. UI and gameplay code should
// call through here rather than calling SceneManager directly, so unlock
// checks and the fade transition live in one place.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public static event System.Action OnLevelCompleted;

    public const string HubScene = "MallCorridor";
    public const string MainMenuScene = "MainMenu";

    public int CurrentLevelIndex { get; private set; }

    // The store door the player should be standing at when the mall corridor loads (0 = the default spawn).
    public int ReturnDoorLevel { get; private set; }

    private static readonly string[] LevelSceneNames =
    {
        "", // index 0 unused, levels are 1-indexed to match design docs
        "Level1_Supermarket",
        "Level2_FoodCourt",
        "Level3_ClothingStore",
        "Level4_Electronics",
        "Level5_ParkingRoof"
    };

    private static readonly string[] StoreNames =
    {
        "",
        "Supermarket",
        "Food Court",
        "Clothing Store",
        "Tech Store",
        "Parking Lot"
    };

    public static int LevelCount => LevelSceneNames.Length - 1;
    public static string SceneName(int levelIndex) => levelIndex > 0 && levelIndex <= LevelCount ? LevelSceneNames[levelIndex] : "";
    public static string StoreName(int levelIndex) => levelIndex > 0 && levelIndex <= LevelCount ? StoreNames[levelIndex] : "";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private static LevelProgress Progress(int levelIndex) =>
        SaveManager.Instance != null ? SaveManager.Instance.CurrentSave.levels.Find(l => l.levelIndex == levelIndex) : null;

    public bool IsUnlocked(int levelIndex)
    {
        LevelProgress p = Progress(levelIndex);
        return p != null && p.isUnlocked;
    }

    public bool IsCompleted(int levelIndex)
    {
        LevelProgress p = Progress(levelIndex);
        return p != null && p.isCompleted;
    }

    public void LoadLevel(int levelIndex)
    {
        if (!IsUnlocked(levelIndex))
        {
            Debug.Log("Level " + levelIndex + " is locked, cannot load");
            return;
        }

        CurrentLevelIndex = levelIndex;
        ReturnDoorLevel = levelIndex;
        LoadScene(LevelSceneNames[levelIndex]);
    }

    // Back to the mall corridor, standing at the door of the store just played.
    public void LoadHub() => LoadScene(HubScene);

    // Into the mall corridor, standing at a chosen store's door (used by Start/Continue).
    public void LoadHubAt(int doorLevel)
    {
        ReturnDoorLevel = doorLevel;
        LoadScene(HubScene);
    }

    public void LoadMainMenu()
    {
        ReturnDoorLevel = 0;
        LoadScene(MainMenuScene);
    }

    public void CompleteCurrentLevel()
    {
        SaveManager.Instance.MarkLevelCompleted(CurrentLevelIndex);
        Debug.Log("Level " + CurrentLevelIndex + " marked completed");
        OnLevelCompleted?.Invoke();
    }

    public void RestartCurrentLevel() => LoadScene(LevelSceneNames[CurrentLevelIndex]);

    public void LoadNextLevel() => LoadLevel(CurrentLevelIndex + 1);

    // The highest level the player can play right now.
    public int LastUnlockedLevel()
    {
        int last = 1;
        for (int i = 1; i <= LevelCount; i++)
            if (IsUnlocked(i)) last = i;
        return last;
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        if (ScreenFader.Instance != null) ScreenFader.Instance.FadeToScene(sceneName);
        else SceneManager.LoadScene(sceneName);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            CompleteCurrentLevel();
        }
    }
}
