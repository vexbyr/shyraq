using UnityEngine;

// One place that creates every particle effect in the game.
// The effect prefab removes itself when it finishes (ParticleSystem Stop Action = Destroy).
public static class Fx
{
    public static void Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;   // no effect assigned in the Inspector: just skip it
        Object.Instantiate(prefab, position, Quaternion.identity);
    }
}
