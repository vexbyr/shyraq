using UnityEngine;
using UnityEngine.Rendering;

// Effects that live all the time (not made by Fx.Spawn) follow the "Effects" toggle here:
// the fireflies around the lantern and the post-processing Volume. Leave a field empty if not needed.
public class EffectsSwitch : MonoBehaviour
{
    [SerializeField] ParticleSystem particles;   // fireflies
    [SerializeField] Volume volume;              // post-processing

    // Runs while paused too, so switching in the pause window works at once
    void Update()
    {
        bool on = SaveSystem.Current.effectsOn;

        if (particles != null)
        {
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = on;               // off: no new fireflies
            if (!on) particles.Clear();          // and the old ones disappear
        }

        if (volume != null) volume.weight = on ? 1f : 0f;   // weight 0 = the Volume does nothing
    }
}
