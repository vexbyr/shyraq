using UnityEngine;

// Camera shake: a small random offset that gets weaker until it is zero.
// CameraFollow adds Offset() after it follows Aru, so the shake never breaks the following.
// On the Main Camera, next to CameraFollow.
public class CameraShake : MonoBehaviour
{
    [SerializeField] float strength = 0.2f;   // biggest offset, in units
    [SerializeField] float duration = 0.2f;   // seconds

    float timer;                              // > 0 - shaking now
    Vector3 offset;

    // Strong events call this: boss hit, Aru hurt or dead, enemy defeated
    public static void Shake()
    {
        if (!SaveSystem.Current.effectsOn) return;   // "Effects" toggle is off
        if (Camera.main == null) return;
        CameraShake shake = Camera.main.GetComponent<CameraShake>();
        if (shake != null) shake.timer = shake.duration;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;     // pause or hit stop: the picture stands still

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            float power = Mathf.Max(timer, 0f) / duration;   // 1 at the start, 0 at the end
            offset = Random.insideUnitCircle * strength * power;   // random direction, inside a circle
        }
        else
        {
            offset = Vector3.zero;
        }
    }

    public Vector3 Offset()
    {
        return offset;
    }
}
