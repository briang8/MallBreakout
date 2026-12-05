using UnityEngine;
using System.IO;
using Newtonsoft.Json;

// Singleton responsible for all save/load I/O. Nothing outside this class
// should touch the save file directly — other systems read/write through
// the in-memory CurrentSave reference and call Save()/Load() explicitly.
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    public SaveData CurrentSave { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    // Browser builds keep the save in PlayerPrefs, which the browser stores in IndexedDB.
    // A file under persistentDataPath isn't reliably kept between visits there.
    private const string WebSaveKey = "MallBreakout.Save";

    public void Save()
    {
        string json = JsonConvert.SerializeObject(CurrentSave, Formatting.Indented);
#if UNITY_WEBGL && !UNITY_EDITOR
        PlayerPrefs.SetString(WebSaveKey, json);
        PlayerPrefs.Save();
#else
        File.WriteAllText(SavePath, json);
#endif
    }

    public void Load()
    {
        string json = null;
#if UNITY_WEBGL && !UNITY_EDITOR
        if (PlayerPrefs.HasKey(WebSaveKey)) json = PlayerPrefs.GetString(WebSaveKey);
#else
        if (File.Exists(SavePath)) json = File.ReadAllText(SavePath);
#endif
        SaveData loaded = null;
        if (!string.IsNullOrEmpty(json))
        {
            try { loaded = JsonConvert.DeserializeObject<SaveData>(json); }
            catch (JsonException) { loaded = null; } // corrupted save: start fresh
        }
        CurrentSave = loaded ?? CreateNewSave();
    }

    // Builds a fresh save with level 1 unlocked and everything else locked.
    // Called on first-ever launch or if the save file is missing/corrupted.
    private SaveData CreateNewSave()
    {
        SaveData data = new SaveData();
        for (int i = 1; i <= 5; i++)
        {
            data.levels.Add(new LevelProgress
            {
                levelIndex = i,
                isCompleted = false,
                isUnlocked = (i == 1) // only level 1 starts unlocked
            });
        }
        return data;
    }

    public void MarkLevelCompleted(int levelIndex)
    {
        LevelProgress progress = CurrentSave.levels.Find(l => l.levelIndex == levelIndex);
        if (progress == null) return;

        progress.isCompleted = true;

        // unlock the next level, if one exists
        LevelProgress nextLevel = CurrentSave.levels.Find(l => l.levelIndex == levelIndex + 1);
        if (nextLevel != null)
        {
            nextLevel.isUnlocked = true;
        }

        Save();
    }

    public bool HasAnyProgress()
    {
        return CurrentSave.levels.Exists(l => l.isCompleted);
    }

    public void ResetProgress()
    {
        // A new run wipes progress and stats, but keeps the player's volume settings.
        GameSettings settings = CurrentSave != null ? CurrentSave.settings : null;
        CurrentSave = CreateNewSaveForReset();
        if (settings != null) CurrentSave.settings = settings;
        Save();
    }

    private SaveData CreateNewSaveForReset()
    {
        SaveData data = new SaveData();
        for (int i = 1; i <= 5; i++)
        {
            data.levels.Add(new LevelProgress { levelIndex = i, isCompleted = false, isUnlocked = (i == 1) });
        }
        return data;
    }
}