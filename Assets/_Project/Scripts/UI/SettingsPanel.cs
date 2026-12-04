using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Volume settings. The same panel lives in the main menu and in the in-game pause menu;
// both read and write the SaveManager settings.
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI musicValue;
    [SerializeField] private TextMeshProUGUI sfxValue;

    private void OnEnable()
    {
        if (SaveManager.Instance != null)
        {
            musicSlider.SetValueWithoutNotify(SaveManager.Instance.CurrentSave.settings.musicVolume);
            sfxSlider.SetValueWithoutNotify(SaveManager.Instance.CurrentSave.settings.sfxVolume);
        }
        ShowValues();
    }

    public void OnMusicChanged(float value)
    {
        if (SaveManager.Instance != null) SaveManager.Instance.CurrentSave.settings.musicVolume = value;
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        ShowValues();
    }

    public void OnSfxChanged(float value)
    {
        if (SaveManager.Instance != null) SaveManager.Instance.CurrentSave.settings.sfxVolume = value;
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        ShowValues();
    }

    public void OnCloseClicked()
    {
        if (SaveManager.Instance != null) SaveManager.Instance.Save();
        gameObject.SetActive(false);
    }

    private void ShowValues()
    {
        if (musicValue != null) musicValue.text = Mathf.RoundToInt(musicSlider.value * 100f) + "%";
        if (sfxValue != null) sfxValue.text = Mathf.RoundToInt(sfxSlider.value * 100f) + "%";
    }
}
