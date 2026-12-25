using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>"Паспорт" модели на корне префаба: кто она и что о ней можно сообщить.</summary>
[RequireComponent(typeof(ModelGestures), typeof(ExamineManipulator))]
public class PlacedModel : MonoBehaviour
{
    // Так называет якорь сам XRI (ARPlacementInteractable и ARTranslationInteractable).
    private const string AnchorName = "PlacementAnchor";

    [SerializeField] private ModelId id;
    [Tooltip("Действие кнопки Action: подключите метод скрипта этой же модели.")]
    [SerializeField] private UnityEvent onAction;

    public event Action<PlacedModel> Selected;
    public event Action<PlacedModel> Deselected;

    private BoxCollider box;

    public ModelId Id => id;
    public Vector3 Center => box.transform.TransformPoint(box.center);
    /// <summary>Радиус сферы, описанной вокруг коллайдера, в мировых единицах.</summary>
    public float BoundingRadius => 0.5f * Vector3.Scale(box.size, box.transform.lossyScale).magnitude;
    public ModelGestures Gestures { get; private set; }
    public ExamineManipulator Manipulator { get; private set; }

    private void Awake()
    {
        box = GetComponentInChildren<BoxCollider>(); // на корне или на меше, не важно
        Gestures = GetComponent<ModelGestures>();
        Manipulator = GetComponent<ExamineManipulator>();
    }

    // Подключаются в Inspector к selectEntered / selectExited у ARSelectionInteractable.
    public void NotifySelected() => Selected?.Invoke(this);
    public void NotifyDeselected() => Deselected?.Invoke(this);

    public void PerformAction() => onAction.Invoke();

    /// <summary>Удаляет модель вместе с якорем, чтобы в сцене не копились пустые объекты.</summary>
    public void DestroyWithAnchor()
    {
        Transform parent = transform.parent;
        bool hasAnchor = parent != null && parent.name == AnchorName;
        Destroy(hasAnchor ? parent.gameObject : gameObject);
    }
}