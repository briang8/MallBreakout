using UnityEngine;

// Touch joystick and buttons only make sense on a phone or tablet. Checked at runtime so a WebGL
// build opened in a phone browser still gets them, while desktop browsers, standalone builds and
// the Editor hide them. Uses UnityEngine.Device so the Device Simulator counts as mobile.
public class MobileControlsVisibility : MonoBehaviour
{
    private void Awake()
    {
        gameObject.SetActive(UnityEngine.Device.Application.isMobilePlatform);
    }
}
