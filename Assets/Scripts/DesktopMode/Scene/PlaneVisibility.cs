using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>Прячет только визуал плоскостей. Трекинг продолжает работать.</summary>
public class PlaneVisibility : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;

    private bool visible = true;

    private void OnEnable() => planeManager.planesChanged += OnPlanesChanged;
    private void OnDisable() => planeManager.planesChanged -= OnPlanesChanged;

    public void Show() => SetVisible(true);
    public void Hide() => SetVisible(false);

    private void SetVisible(bool value)
    {
        visible = value;
        foreach (ARPlane plane in planeManager.trackables)
            Apply(plane);
    }

    // Новые плоскости появляются и после Hide(), им нужно то же состояние.
    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        foreach (ARPlane plane in args.added)
            Apply(plane);
    }

    private void Apply(ARPlane plane)
    {
        if (plane.TryGetComponent(out ARPlaneMeshVisualizer visualizer))
            visualizer.enabled = visible;
    }
}
