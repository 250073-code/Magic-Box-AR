using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Точка аннотации на модели. Подпись видна, только пока игрок смотрит в сторону точки
/// и стоит не дальше maxDistance. Вешается на пустой объект в нужном месте модели,
/// сама подпись (например, World Space Canvas) лежит у него в детях.
/// </summary>
public class AnnotationPoint : MonoBehaviour
{
    [Tooltip("Дочерний объект с подписью. Скрипт должен висеть НЕ на нём, иначе Update остановится.")]
    [SerializeField] private GameObject content;
    [Tooltip("Камера игрока. Пусто = Camera.main.")]
    [SerializeField] private Camera viewCamera;

    [Header("Когда показывать")]
    [Tooltip("Расстояние от камеры до точки, в метрах.")]
    [SerializeField] private float maxDistance = 3f;
    [Tooltip("Половина угла конуса взгляда, в градусах: 25 = смотрит примерно в сторону точки.")]
    [SerializeField, Range(1f, 90f)] private float viewAngle = 25f;

    [Header("Запас, чтобы подпись не мигала на границе")]
    [SerializeField] private float distanceMargin = 0.3f;
    [SerializeField] private float angleMargin = 8f;

    [SerializeField] private UnityEvent onShown;
    [SerializeField] private UnityEvent onHidden;

    private Transform cam;
    private bool visible;

    private void Awake() => content.SetActive(false);

    private void Update()
    {
        if (!TryGetCamera()) return;

        Vector3 toPoint = transform.position - cam.position;
        float distance = toPoint.magnitude;
        float angle = Vector3.Angle(cam.forward, toPoint);

        // Уже показанную подпись скрываем позже, чем показываем.
        float distanceLimit = visible ? maxDistance + distanceMargin : maxDistance;
        float angleLimit = visible ? viewAngle + angleMargin : viewAngle;
        bool shouldShow = distance <= distanceLimit && angle <= angleLimit;

        if (shouldShow != visible) SetVisible(shouldShow);
    }

    private bool TryGetCamera()
    {
        if (cam != null) return true;

        Camera source = viewCamera != null ? viewCamera : Camera.main;
        if (source == null) return false;

        cam = source.transform;
        return true;
    }

    private void SetVisible(bool value)
    {
        visible = value;
        content.SetActive(value);
        (value ? onShown : onHidden).Invoke();
    }

    // В Scene View показывает радиус, внутри которого подпись может появиться.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}
