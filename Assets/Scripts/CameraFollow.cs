using UnityEngine;

// Камера плавно едет за игроком и не выходит за края уровня.
public class CameraFollow : MonoBehaviour
{
    public Transform target;                          // Ару
    public Vector3 offset = new Vector3(0f, 2f, -10f);   // позиция Ару = ноги, поэтому камеру поднимаем на 2; z = -10, чтобы камера видела сцену
    public float smooth = 5f;                         // больше = быстрее догоняет

    [Header("Края уровня по X (левый и правый край земли)")]
    public float minX = -10f;
    public float maxX = 100f;
    [Header("Центр камеры не ниже")]
    public float minY = -100f;                        // ниже не опускаемся, чтобы не показывать пустоту под землёй

    Camera cam;
    CameraShake shake;                                // can be missing: then no shake
    Vector3 followPosition;                           // where the camera is without the shake

    void Awake()
    {
        cam = GetComponent<Camera>();
        shake = GetComponent<CameraShake>();
        followPosition = transform.position;
    }

    // Сразу ставим камеру на место, чтобы в первом кадре не было видно пустоты за краем
    void Start()
    {
        if (target != null) followPosition = Goal();
        transform.position = followPosition;
    }

    // LateUpdate идёт после движения игрока, поэтому камера не дрожит
    void LateUpdate()
    {
        if (target == null) return;
        followPosition = Vector3.Lerp(followPosition, Goal(), smooth * Time.deltaTime);

        // Shake on top of the following: the offset never gets into followPosition
        if (shake != null) transform.position = followPosition + shake.Offset();
        else transform.position = followPosition;
    }

    // Куда камере надо встать
    Vector3 Goal()
    {
        Vector3 goal = target.position + offset;

        // Половина ширины кадра в единицах: высота кадра / 2 = orthographicSize, ширина = высота * aspect.
        // На широком экране (19:9) кадр шире, поэтому центр камеры держим дальше от краёв.
        float halfWidth = cam.orthographicSize * cam.aspect;
        goal.x = Mathf.Clamp(goal.x, minX + halfWidth, maxX - halfWidth);   // Clamp: держим число между min и max
        goal.y = Mathf.Max(goal.y, minY);             // Max: не меньше minY

        return goal;
    }
}
