using UnityEngine;

// The opposite of MobileControlsVisibility: hides keyboard-only HUD pieces (like the Q/F ability
// slots) on phones and tablets, where the touch buttons show the same information.
public class HideOnMobile : MonoBehaviour
{
    private void Awake()
    {
        if (UnityEngine.Device.Application.isMobilePlatform) gameObject.SetActive(false);
    }
}
