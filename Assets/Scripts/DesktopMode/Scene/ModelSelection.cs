using UnityEngine;
using UnityEngine.Events;

/// <summary>Помнит, какая из поставленных моделей сейчас выбрана.</summary>
public class ModelSelection : MonoBehaviour
{
    [SerializeField] private ModelRegistry registry;
    [SerializeField] private UnityEvent onSelected;
    [SerializeField] private UnityEvent onDeselected;

    public PlacedModel Current { get; private set; }

    // Префаб не может ссылаться на объекты сцены, поэтому эта связь делается в коде.
    private void OnEnable()
    {
        registry.Added += Watch;
        registry.Removed += Unwatch;
    }

    private void OnDisable()
    {
        registry.Added -= Watch;
        registry.Removed -= Unwatch;
    }

    public void Clear()
    {
        if (Current == null) return;

        Current = null;
        onDeselected.Invoke();
    }

    private void Watch(PlacedModel model)
    {
        model.Selected += Select;
        model.Deselected += Deselect;
    }

    private void Unwatch(PlacedModel model)
    {
        model.Selected -= Select;
        model.Deselected -= Deselect;
        Deselect(model);
    }

    private void Select(PlacedModel model)
    {
        Current = model;
        onSelected.Invoke();
    }

    private void Deselect(PlacedModel model)
    {
        if (Current == model) Clear();
    }
}
