using UnityEngine;
using UnityEngine.UI;

/// <summary>Делает кнопку модели неактивной, пока такая модель уже стоит в сцене.</summary>
[RequireComponent(typeof(Button))]
public class ModelButton : MonoBehaviour
{
    [SerializeField] private ModelId id;
    [SerializeField] private ModelRegistry registry;

    private Button button;

    private void Awake() => button = GetComponent<Button>();

    private void OnEnable()
    {
        registry.Changed += Refresh;
        Refresh();
    }

    private void OnDisable() => registry.Changed -= Refresh;

    private void Refresh() => button.interactable = !registry.Contains(id);
}
