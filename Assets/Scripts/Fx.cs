using UnityEngine;

// One place that starts every particle effect in the game.
// The effects come from FxPool (on the GameController object) and go back to it when they finish.
public static class Fx
{
    // Returns the effect, or null if there is no effect to show
    public static GameObject Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return null;   // no effect assigned in the Inspector: just skip it
        if (!SaveSystem.Current.effectsOn) return null;   // "Effects" toggle is off
        GameObject manager = GameObject.FindWithTag("GameController");
        if (manager == null) return null;   // not a level scene
        return manager.GetComponent<FxPool>().Spawn(prefab, position);
    }
}
