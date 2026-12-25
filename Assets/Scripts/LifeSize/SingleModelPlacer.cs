using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.AR;

/// <summary>
/// Ставит ровно одну модель. Постановка включена только после выбора модели в списке
/// и выключается сразу после тапа. Clear() убирает модель и возвращает исходное состояние.
/// </summary>
public class SingleModelPlacer : MonoBehaviour
{
    [SerializeField] private ARPlacementInteractable placement;
    [SerializeField] private UnityEvent onPlacingStarted;
    [SerializeField] private UnityEvent onModelPlaced;
    [SerializeField] private UnityEvent onModelRemoved;

    private Transform anchor;

    public LifeSizeModel Current { get; private set; }
    public bool HasModel => Current != null;

    private void Start() => placement.enabled = false;

    // Button.onClick кнопки модели, аргумент: префаб.
    public void Choose(LifeSizeModel prefab)
    {
        if (HasModel) return; // вторую модель поставить нельзя

        placement.placementPrefab = prefab.gameObject;
        placement.enabled = true;
        onPlacingStarted.Invoke();
    }

    // ARPlacementInteractable.objectPlaced (выбрать в списке "Dynamic").
    public void HandleObjectPlaced(ARObjectPlacementEventArgs args)
    {
        placement.enabled = false; // один тап = одна модель

        GameObject placed = args.placementObject;
        Current = placed.GetComponent<LifeSizeModel>();
        anchor = placed.transform.parent; // XRI кладёт модель под объект-якорь
        onModelPlaced.Invoke();
    }

    // Button.onClick кнопки Reset. Работает и если модель только выбрали, но ещё не поставили.
    public void Clear()
    {
        placement.enabled = false;

        if (HasModel)
        {
            // Удаляем якорь вместе с моделью. Только если это именно якорь,
            // а не общий объект Trackables: его удалять нельзя.
            GameObject target = Current.gameObject;
            if (anchor != null && anchor.name.Contains("Anchor"))
                target = anchor.gameObject;

            Destroy(target);
            Current = null;
            anchor = null;
        }

        onModelRemoved.Invoke();
    }
}
