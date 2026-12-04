using UnityEngine;
using UnityEngine.EventSystems;

// On-screen virtual joystick for touch input. It only shows on phones and tablets
// (see MobileControlsVisibility); everywhere else the keyboard drives movement.
public class MobileInputProvider : MonoBehaviour, IDragHandler, IBeginDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public static MobileInputProvider Instance { get; private set; }

    [SerializeField] private RectTransform joystickBackground;
    [SerializeField] private RectTransform joystickHandle;

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {

        Vector2 direction = eventData.position - (Vector2)joystickBackground.position;
        direction = Vector2.ClampMagnitude(direction, joystickBackground.sizeDelta.x / 2);
        joystickHandle.anchoredPosition = direction;

        Horizontal = direction.x / (joystickBackground.sizeDelta.x / 2);
        Vertical = direction.y / (joystickBackground.sizeDelta.x / 2);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Horizontal = 0f;
        Vertical = 0f;
        joystickHandle.anchoredPosition = Vector2.zero;
    }
}