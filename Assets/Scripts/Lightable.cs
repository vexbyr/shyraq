using UnityEngine;

// Базовый класс для всего, что реагирует на луч фонаря.
// Тайные тропы и духи будут наследниками: class SecretPath : Lightable
public class Lightable : MonoBehaviour
{
    // Sparks of light when the beam or a Flash hits (enemies and boss). Empty on secret paths: no sparks
    [SerializeField] protected GameObject sparksFx;

    float lastLitTime = -10f;   // когда луч касался нас в последний раз

    // Луч вызывает этот метод каждый кадр, пока касается объекта
    public void Lit()
    {
        if (!IsLit()) SpawnSparks();   // only the first frame of light, not every frame
        lastLitTime = Time.time;
    }

    // Sparks in the middle of the body: the sprite pivot is at the feet, the collider center is not
    protected void SpawnSparks()
    {
        if (sparksFx == null) return;
        Fx.Spawn(sparksFx, GetComponent<Collider2D>().bounds.center);
    }

    // Освещён ли объект прямо сейчас (луч касался меньше 0,1 сек назад)
    public bool IsLit()
    {
        return Time.time - lastLitTime < 0.1f;
    }
}
