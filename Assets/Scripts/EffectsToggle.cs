using UnityEngine;
using UnityEngine.UI;

// "Effects" toggle, made the same way as FpsToggle. Lives in the settings window (menu and pause use the same prefab).
// Off = no particles, no sprite flash, no camera shake, no hit stop, no post-processing.
// It reads and writes the saved value, so it always shows the current state.
public class EffectsToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    // The window just opened: show the saved value right away
    void OnEnable()
    {
        ShowSaved();
    }

    // Runs while paused too. The value may change while the window is open, so we check every frame
    void Update()
    {
        ShowSaved();
    }

    void ShowSaved()
    {
        // WithoutNotify: do not call OnChanged again
        toggle.SetIsOnWithoutNotify(SaveSystem.Current.effectsOn);
    }

    // Toggle -> On Value Changed
    public void OnChanged(bool value)
    {
        SaveSystem.Current.effectsOn = value;
        SaveSystem.Save();   // keep the choice after the game restarts
    }
}
