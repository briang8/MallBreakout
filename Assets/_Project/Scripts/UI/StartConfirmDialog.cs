using UnityEngine;
// Shown only when the player has existing progress and clicks Start,
// to prevent accidentally overwriting a completed run.
public class StartConfirmDialog : MonoBehaviour
{
    public void OnConfirmYes()
    {
        SaveManager.Instance.ResetProgress();
        // A fresh run starts in the mall corridor, outside the Supermarket.
        LevelManager.Instance.LoadHubAt(1);
    }

    public void OnConfirmNo()
    {
        gameObject.SetActive(false);
    }
}