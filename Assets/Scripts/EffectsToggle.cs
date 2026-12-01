using UnityEngine;
using UnityEngine.UI;

// "Effects" toggle, made the same way as FpsToggle. Used in the pause window and in the settings window.
// Off = no particles, no sprite flash, no camera shake, no hit stop, no post-processing.
// Both toggles read and write the same saved value, so they always show the same state.
public class EffectsToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    // The window just opened: show the saved value right away
    void OnEnable()
    {
        ShowSaved();
    }

    // Runs while paused too. The other toggle may have changed the value, so we check every frame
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
