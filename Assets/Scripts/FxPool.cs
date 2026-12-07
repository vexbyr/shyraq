using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// Pools for particle effects, one pool per effect prefab.
// On the LevelManager object (tag GameController): the pools disappear together with the scene.
public class FxPool : MonoBehaviour
{
    [SerializeField] GameObject[] prewarmPrefabs;   // frequent effects, created at the start of the level
    [SerializeField] int startSize = 3;             // how many copies of each to create at the start
    [SerializeField] int maxSize = 10;              // the pool does not keep more than this

    // Key = effect prefab, value = its pool
    readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    // Create the copies in advance: take them from the pool and give them back at once
    void Start()
    {
        foreach (GameObject prefab in prewarmPrefabs)
        {
            ObjectPool<GameObject> pool = PoolFor(prefab);
            GameObject[] first = new GameObject[startSize];
            for (int i = 0; i < first.Length; i++) first[i] = pool.Get();
            for (int i = 0; i < first.Length; i++) pool.Release(first[i]);
        }
    }

    public GameObject Spawn(GameObject prefab, Vector3 position)
    {
        GameObject effect = PoolFor(prefab).Get();
        effect.GetComponent<PooledFx>().Play(position);
        return effect;
    }

    // The pool of this prefab; made the first time it is needed
    ObjectPool<GameObject> PoolFor(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new ObjectPool<GameObject>(
                createFunc: () => CreateEffect(prefab),   // () => ... : a function with no parameters that remembers prefab
                actionOnGet: OnGetEffect,
                actionOnRelease: OnReleaseEffect,
                actionOnDestroy: OnDestroyEffect,
                defaultCapacity: startSize,
                maxSize: maxSize);
        }
        return pools[prefab];
    }

    GameObject CreateEffect(GameObject prefab)
    {
        GameObject effect = Instantiate(prefab);
        effect.AddComponent<PooledFx>().Setup(pools[prefab]);
        effect.SetActive(false);
        return effect;
    }

    void OnGetEffect(GameObject effect)
    {
        effect.SetActive(true);
    }

    void OnReleaseEffect(GameObject effect)
    {
        effect.SetActive(false);
    }

    // Called for extra copies above maxSize
    void OnDestroyEffect(GameObject effect)
    {
        Destroy(effect);
    }
}
