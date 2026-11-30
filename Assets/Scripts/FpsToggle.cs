using UnityEngine;
using UnityEngine.UI;

// "FPS" toggle. Used in the pause window and in the settings window.
// Both toggles read and write the same saved value, so they always show the same state.
public class FpsToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    // The window just opened: show the saved value right away
    void OnEnable()
    {
        ShowSaved();
    }

    // Runs while paused too (Update does not depend on Time.timeScale).
    // The other toggle may have changed the value, so we check every frame
    void Update()
    {
        ShowSaved();
    }

    void ShowSaved()
    {
        // WithoutNotify: do not call OnChanged again
        toggle.SetIsOnWithoutNotify(SaveSystem.Current.showFps);
    }

    // Toggle -> On Value Changed
    public void OnChanged(bool value)
    {
        SaveSystem.Current.showFps = value;
        SaveSystem.Save();   // keep the choice after the game restarts
    }
}
