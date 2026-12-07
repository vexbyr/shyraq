using UnityEngine;
using UnityEngine.Pool;

// Жарқыл — вспышка-снаряд света. Летит прямо и возвращается в пул.
// Скорость, время жизни и урон — в ассете Player_Stats. Пул создаёт Lantern.
// На префабе: Rigidbody2D (Gravity Scale 0) + CircleCollider2D (Is Trigger).
public class Flash : MonoBehaviour
{
    [SerializeField] PlayerStats stats;

    Rigidbody2D rb;
    ObjectPool<Flash> pool;        // пул, куда вернуться

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Один раз, когда фонарь создаёт объект для пула
    public void SetPool(ObjectPool<Flash> newPool)
    {
        pool = newPool;
    }

    // Выстрел: вызывает Lantern сразу после pool.Get()
    public void Launch(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        if (stats == null)
        {
            Debug.LogError(name + ": не назначен ассет Player Stats", this);
            ReturnToPool();
            return;
        }
        // transform.right — «вперёд» с учётом поворота, который дал фонарь
        rb.linearVelocity = transform.right * stats.flashSpeed;
        rb.angularVelocity = 0f;
        Invoke(nameof(ReturnToPool), stats.flashLifetime);   // не долетела ни до чего — вернётся сама
    }

    void ReturnToPool()
    {
        if (!gameObject.activeSelf) return;   // уже в пуле: второй раз не возвращаем
        CancelInvoke();                       // старый таймер не должен сработать на следующем выстреле
        pool.Release(this);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf || stats == null) return;   // уже в пуле — второе касание не считается

        // Попала во врага (дух или любой наследник Enemy) — ранит его и исчезает
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeHit(stats.flashDamage);
            ReturnToPool();
            return;
        }

        // Попала в босса: проявлен — урон и исчезает; в тени — отскакивает назад без урона
        Boss boss = other.GetComponent<Boss>();
        if (boss != null)
        {
            if (boss.TakeHit(stats.flashDamage))
            {
                ReturnToPool();
            }
            else
            {
                rb.linearVelocity = -rb.linearVelocity;   // минус = летит обратно
            }
            return;
        }

        // Ударилась о землю или стену — исчезает
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            ReturnToPool();
        }
    }
}
