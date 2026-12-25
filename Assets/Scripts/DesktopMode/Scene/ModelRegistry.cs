using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Единственный список поставленных моделей.</summary>
public class ModelRegistry : MonoBehaviour
{
    [SerializeField] private UnityEvent onBecameEmpty;

    private readonly Dictionary<ModelId, PlacedModel> models = new Dictionary<ModelId, PlacedModel>();

    public event Action<PlacedModel> Added;
    public event Action<PlacedModel> Removed;
    public event Action Changed;

    public IEnumerable<PlacedModel> All => models.Values;
    public bool Contains(ModelId id) => models.ContainsKey(id);

    public void Add(PlacedModel model)
    {
        models.Add(model.Id, model);
        Added?.Invoke(model);
        Changed?.Invoke();
    }

    public void Remove(PlacedModel model)
    {
        if (!models.Remove(model.Id)) return;

        Removed?.Invoke(model);
        Changed?.Invoke();
        if (models.Count == 0) onBecameEmpty.Invoke();
    }
}
