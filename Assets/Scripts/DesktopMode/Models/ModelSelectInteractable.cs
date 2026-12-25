using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.AR;

/// <summary>
/// ARSelectionInteractable, который забывает выбор после отключения.
/// Без этого модель после осмотра выбралась бы снова без тапа.
/// </summary>
public class ModelSelectInteractable : ARSelectionInteractable
{
    private bool waitingForTap;

    public override bool IsSelectableBy(IXRSelectInteractor interactor) =>
        !waitingForTap && base.IsSelectableBy(interactor);

    protected override void OnEndManipulation(TapGesture gesture)
    {
        base.OnEndManipulation(gesture); // обновляет внутренний флаг выбора
        waitingForTap = false;
    }

    protected override void OnDisable()
    {
        waitingForTap = true;
        base.OnDisable();
    }
}
