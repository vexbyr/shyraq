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
        if (!IsLit()) ShowHit();   // only the first frame of light, not every frame
        lastLitTime = Time.time;
    }

    // Light or a Flash hit us: sparks and a short flash of the sprite
    protected void ShowHit()
    {
        // Sparks in the middle of the body: the sprite pivot is at the feet, the collider center is not
        if (sparksFx != null) Fx.Spawn(sparksFx, GetComponent<Collider2D>().bounds.center);

        HitFlash flash = GetComponent<HitFlash>();   // secret paths have no HitFlash
        if (flash != null) flash.Flash();
    }

    // Освещён ли объект прямо сейчас (луч касался меньше 0,1 сек назад)
    public bool IsLit()
    {
        return Time.time - lastLitTime < 0.1f;
    }
}
