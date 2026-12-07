using UnityEngine;
using UnityEngine.Pool;

// One pooled particle effect: restarts when taken from the pool, goes back when all particles are gone.
// FxPool adds this component itself, the effect prefabs stay unchanged.
public class PooledFx : MonoBehaviour
{
    ObjectPool<GameObject> pool;
    ParticleSystem particles;      // root system of the effect, the others are its children
    Vector3 startScale;            // PlayerController makes the landing dust bigger: we put it back

    // Once, when the object is created for the pool
    public void Setup(ObjectPool<GameObject> newPool)
    {
        pool = newPool;
        particles = GetComponent<ParticleSystem>();
        startScale = transform.localScale;

        // The prefabs have Stop Action = Destroy: turn it off, the object must stay alive
        ParticleSystem.MainModule main = particles.main;
        main.stopAction = ParticleSystemStopAction.None;
    }

    public void Play(Vector3 position)
    {
        transform.position = position;
        transform.localScale = startScale;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);   // true = with children
        particles.Play(true);
    }

    // After Release the object is inactive, so Update does not run and cannot release twice
    void Update()
    {
        if (!particles.IsAlive(true)) pool.Release(gameObject);
    }
}
