using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Objective checklist in the corner of the HUD. Each row ticks when done; once everything
// is ticked it shows "Find the EXIT" and an arrow that points at the exit door
// (above the door when it's on screen, pinned to the screen edge when it isn't).
public class ObjectiveHUD : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public TextMeshProUGUI label;
        public Image checkFill;
    }

    [SerializeField] private Row enemiesRow;
    [SerializeField] private Row collectiblesRow;
    [SerializeField] private Row chestsRow;
    [SerializeField] private GameObject exitPrompt;
    [SerializeField] private RectTransform exitArrow;
    [SerializeField] private Color doneColor = new Color(0.35f, 1f, 0.55f);
    [SerializeField] private Color todoColor = Color.white;
    [Tooltip("How far above the door (in world units) the arrow sits when the door is on screen.")]
    [SerializeField] private float arrowHeightAboveDoor = 2.6f;
    [Tooltip("Gap between the arrow and the screen edge, as a fraction of the screen.")]
    [SerializeField] private float edgePadding = 0.06f;

    private Transform _exitTarget;
    private Camera _cam;

    private void OnEnable()
    {
        LevelObjectiveTracker.OnProgressChanged += Refresh;
        LevelObjectiveTracker.OnObjectivesCompleted += OnCompleted;
    }

    private void OnDisable()
    {
        LevelObjectiveTracker.OnProgressChanged -= Refresh;
        LevelObjectiveTracker.OnObjectivesCompleted -= OnCompleted;
    }

    private void Start()
    {
        if (exitPrompt != null) exitPrompt.SetActive(false);
        if (exitArrow != null) exitArrow.gameObject.SetActive(false);

        // Scenes without a tracker (menus, the hub) don't need the checklist.
        LevelObjectiveTracker tracker = LevelObjectiveTracker.Current;
        if (tracker == null) { gameObject.SetActive(false); return; }
        Refresh(tracker);
        if (tracker.IsComplete) OnCompleted(tracker);
    }

    private void Refresh(LevelObjectiveTracker t)
    {
        SetRow(enemiesRow, "Zombies", t.EnemiesDefeated, t.RequiredEnemies);
        SetRow(collectiblesRow, "Health Packs", t.CollectiblesCollected, t.RequiredCollectibles);
        SetRow(chestsRow, "Chests", t.ChestsOpened, t.RequiredChests);
    }

    private void SetRow(Row row, string name, int have, int need)
    {
        if (row == null || row.label == null) return;
        bool done = have >= need;
        row.label.gameObject.SetActive(need > 0);
        row.label.text = $"{name}  {Mathf.Min(have, need)}/{need}";
        row.label.color = done ? doneColor : todoColor;
        if (row.checkFill != null) row.checkFill.enabled = done;
    }

    private void OnCompleted(LevelObjectiveTracker t)
    {
        Refresh(t);
        if (exitPrompt != null) exitPrompt.SetActive(true);
        _exitTarget = t.ExitDoor != null ? t.ExitDoor.transform : null;
        if (exitArrow != null) exitArrow.gameObject.SetActive(_exitTarget != null);
    }

    private void LateUpdate()
    {
        if (_exitTarget == null || exitArrow == null) return;
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;

        Vector3 vp = _cam.WorldToViewportPoint(_exitTarget.position + Vector3.up * arrowHeightAboveDoor);
        bool onScreen = vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f;
        float bob = Mathf.Sin(Time.unscaledTime * 6f) * 0.012f;

        Vector2 pos;
        float angle;
        if (onScreen)
        {
            pos = new Vector2(vp.x, vp.y + bob);
            angle = 0f; // arrow art points down at the door
        }
        else
        {
            Vector2 dir = new Vector2(vp.x - 0.5f, vp.y - 0.5f);
            float half = 0.5f - edgePadding;
            float scale = half / Mathf.Max(Mathf.Abs(dir.x), Mathf.Abs(dir.y));
            pos = new Vector2(0.5f, 0.5f) + dir * scale;
            angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
        }

        exitArrow.anchorMin = exitArrow.anchorMax = pos;
        exitArrow.anchoredPosition = Vector2.zero;
        exitArrow.localEulerAngles = new Vector3(0f, 0f, angle);
    }
}
