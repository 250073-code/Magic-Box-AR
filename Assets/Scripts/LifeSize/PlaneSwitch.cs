using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Полностью включает и выключает AR-плоскости: и поиск новых, и уже найденные.
/// Выключенный ARPlaneManager не тратит ресурсы и не рисует плоскости.
/// </summary>
public class PlaneSwitch : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;

    public void Enable() => SetPlanes(true);
    public void Disable() => SetPlanes(false);

    private void SetPlanes(bool value)
    {
        planeManager.enabled = value;

        // Менеджер при выключении сам прячет плоскости, но явная проверка надёжнее.
        foreach (ARPlane plane in planeManager.trackables)
            plane.gameObject.SetActive(value);
    }
}
