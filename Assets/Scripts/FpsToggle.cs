using UnityEngine;
using UnityEngine.UI;

// "Show FPS" toggle. Lives in the settings window (menu and pause use the same prefab).
// It reads and writes the saved value, so it always shows the current state.
public class FpsToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    // The window just opened: show the saved value right away
    void OnEnable()
    {
        ShowSaved();
    }

    // Runs while paused too (Update does not depend on Time.timeScale).
    // The value may change while the window is open, so we check every frame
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
