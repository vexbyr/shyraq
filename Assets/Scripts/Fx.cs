using UnityEngine;

// One place that creates every particle effect in the game.
// The effect prefab removes itself when it finishes (ParticleSystem Stop Action = Destroy).
public static class Fx
{
    // Returns the new effect, or null if there is no effect to show
    public static GameObject Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return null;   // no effect assigned in the Inspector: just skip it
        if (!SaveSystem.Current.effectsOn) return null;   // "Effects" toggle is off
        return Object.Instantiate(prefab, position, Quaternion.identity);
    }
}
