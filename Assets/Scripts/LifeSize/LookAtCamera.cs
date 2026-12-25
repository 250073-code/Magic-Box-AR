using UnityEngine;

/// <summary>Поворачивает подпись лицом к игроку (только вокруг вертикальной оси).</summary>
public class LookAtCamera : MonoBehaviour
{
    [Tooltip("Пусто = Camera.main.")]
    [SerializeField] private Camera viewCamera;

    private void LateUpdate()
    {
        Camera source = viewCamera != null ? viewCamera : Camera.main;
        if (source == null) return;

        // Лицевая сторона World Space Canvas смотрит против оси Z,
        // поэтому ось Z направляем от камеры.
        Vector3 away = transform.position - source.transform.position;
        away.y = 0f;
        if (away.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(away);
    }
}
