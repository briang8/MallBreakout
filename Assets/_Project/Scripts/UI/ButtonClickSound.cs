using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Used on any Button to play the standard UI click sound, plus a soft tick when the mouse
// moves onto it. Keeps audio wiring out of every individual button-handler method.
[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour, IPointerEnterHandler
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() => { if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick(); });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_button.interactable && AudioManager.Instance != null) AudioManager.Instance.PlayUiHover();
    }
}
