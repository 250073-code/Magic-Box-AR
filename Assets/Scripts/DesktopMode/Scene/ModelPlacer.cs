using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.AR;

/// <summary>Включает ARPlacementInteractable только на время постановки одной модели.</summary>
public class ModelPlacer : MonoBehaviour
{
    [SerializeField] private ARPlacementInteractable placement;
    [SerializeField] private ModelRegistry registry;
    [SerializeField] private UnityEvent onPlacingStarted;
    [SerializeField] private UnityEvent onPlacingEnded;

    private void Start() => placement.enabled = false;

    // Button.onClick кнопки модели, аргумент: префаб.
    public void Choose(PlacedModel prefab)
    {
        if (registry.Contains(prefab.Id)) return;

        placement.placementPrefab = prefab.gameObject;
        placement.enabled = true;
        onPlacingStarted.Invoke();
    }

    public void Cancel()
    {
        if (!placement.enabled) return;

        placement.enabled = false;
        onPlacingEnded.Invoke();
    }

    // ARPlacementInteractable.objectPlaced (выбрать в списке "Dynamic").
    public void HandleObjectPlaced(ARObjectPlacementEventArgs args)
    {
        PlacedModel model = args.placementObject.GetComponent<PlacedModel>();
        Cancel(); // один тап = одна модель
        registry.Add(model);
    }
}
