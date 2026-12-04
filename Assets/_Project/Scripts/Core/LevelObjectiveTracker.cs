using UnityEngine;

// Tracks completion conditions for the current level. Requirements can be set
// in the Inspector; any left at zero default to everything placed in the scene.
public class LevelObjectiveTracker : MonoBehaviour
{
    [SerializeField] private Door exitDoor;
    [SerializeField] private int requiredEnemies = 0;
    [SerializeField] private int requiredCollectibles = 0;
    [SerializeField] private int requiredChests = 0;

    private int _enemiesDefeated;
    private int _collectiblesCollected;
    private int _chestsOpened;
    private bool _completed;

    // The tracker in the currently loaded level (one per level scene).
    public static LevelObjectiveTracker Current { get; private set; }
    public static event System.Action<LevelObjectiveTracker> OnProgressChanged;
    public static event System.Action<LevelObjectiveTracker> OnObjectivesCompleted;

    public int EnemiesDefeated => _enemiesDefeated;
    public int RequiredEnemies => requiredEnemies;
    public int CollectiblesCollected => _collectiblesCollected;
    public int RequiredCollectibles => requiredCollectibles;
    public int ChestsOpened => _chestsOpened;
    public int RequiredChests => requiredChests;
    public bool IsComplete => _completed;
    public Door ExitDoor => exitDoor;

    private void OnEnable()
    {
        Current = this;
        EnemyBase.OnEnemyDefeated += OnEnemyDefeated;
        Collectible.OnCollected += OnItemCollected;
        Chest.OnChestOpened += OnChestOpened;
    }

    private void OnDisable()
    {
        if (Current == this) Current = null;
        EnemyBase.OnEnemyDefeated -= OnEnemyDefeated;
        Collectible.OnCollected -= OnItemCollected;
        Chest.OnChestOpened -= OnChestOpened;
    }

    private void Start()
    {
        ApplyDefaultObjectivesIfNeeded();

        if (exitDoor == null)
        {
            foreach (Door door in FindObjectsByType<Door>(FindObjectsSortMode.None))
            {
                if (door.IsLevelExit) { exitDoor = door; break; }
            }
        }

        if (exitDoor != null)
        {
            exitDoor.SetLocked(true); // exit starts locked until objectives are met
        }

        CheckObjectives();
    }

    // Any requirement left at zero means "all of them in this level", counted from the scene,
    // so adding or removing enemies, collectibles or chests never breaks level completion.
    private void ApplyDefaultObjectivesIfNeeded()
    {
        if (requiredEnemies <= 0)
            requiredEnemies = EnemyBase.ActiveEnemies.Count;
        if (requiredCollectibles <= 0)
            requiredCollectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
        if (requiredChests <= 0)
            requiredChests = FindObjectsByType<Chest>(FindObjectsSortMode.None).Length;
    }

    private void OnEnemyDefeated(EnemyBase enemy)
    {
        _enemiesDefeated++;
        CheckObjectives();
    }

    private void OnItemCollected(string itemId)
    {
        _collectiblesCollected++;
        CheckObjectives();
    }

    private void OnChestOpened()
    {
        _chestsOpened++;
        CheckObjectives();
    }

    private void CheckObjectives()
    {
        Debug.Log("Progress: " + _enemiesDefeated + "/" + requiredEnemies + " enemies, " +
                   _collectiblesCollected + "/" + requiredCollectibles + " collectibles, chests opened: " +
                   _chestsOpened + "/" + requiredChests);

        bool enemiesComplete = _enemiesDefeated >= requiredEnemies;
        bool collectiblesComplete = _collectiblesCollected >= requiredCollectibles;
        bool chestComplete = _chestsOpened >= requiredChests;

        OnProgressChanged?.Invoke(this);

        if (!_completed && enemiesComplete && collectiblesComplete && chestComplete)
        {
            _completed = true;
            if (exitDoor != null) exitDoor.SetLocked(false);
            Debug.Log("Objectives complete, exit unlocked");
            OnObjectivesCompleted?.Invoke(this);
        }
    }
}