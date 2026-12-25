using UnityEngine;

/// <summary>Включает и выключает AR-жесты модели (выбор, перемещение, масштаб, поворот).</summary>
public class ModelGestures : MonoBehaviour
{
    [Tooltip("ModelSelectInteractable первым, затем Translation, Scale, Rotation.")]
    [SerializeField] private Behaviour[] gestureComponents;

    public void SetGesturesEnabled(bool value)
    {
        foreach (Behaviour component in gestureComponents)
            component.enabled = value;
    }
}
