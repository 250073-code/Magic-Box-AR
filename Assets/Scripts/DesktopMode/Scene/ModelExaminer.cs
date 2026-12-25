using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>Режим осмотра: перенос модели к камере и обратно, Action и Delete.</summary>
public class ModelExaminer : MonoBehaviour
{
    [SerializeField] private Transform examineTarget;
    [SerializeField] private ModelRegistry registry;
    [SerializeField] private ModelSelection selection;
    [Tooltip("Запас по краям кадра: 1.15 = 15% свободного места.")]
    [SerializeField] private float framingMargin = 1.15f;
    [SerializeField] private UnityEvent onEntered;
    [SerializeField] private UnityEvent onExited;

    private Camera viewCamera;
    private PhysicsRaycaster raycaster;
    private PlacedModel examined;
    private Transform homeParent;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private Vector3 homeScale;

    private void Awake()
    {
        viewCamera = examineTarget.GetComponentInParent<Camera>();

        // PhysicsRaycaster нужен только в осмотре. В остальное время он выключен,
        // чтобы не мешать постановке и AR-жестам (они проверяют касания через EventSystem).
        raycaster = viewCamera.GetComponent<PhysicsRaycaster>();
        SetRaycasting(false);
    }

    private void SetRaycasting(bool value)
    {
        if (raycaster != null) raycaster.enabled = value;
    }

    // Button.onClick кнопки Examine.
    public void Enter()
    {
        PlacedModel model = selection.Current;
        if (examined != null || model == null) return;

        examined = model;
        Transform t = model.transform;
        homeParent = t.parent;
        homePosition = t.localPosition;
        homeRotation = t.localRotation;
        homeScale = t.localScale;

        selection.Clear();       // прячет кнопку Examine
        SetAllGestures(false);   // чтобы жесты не двигали модели во время осмотра

        t.SetParent(examineTarget, false);
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        t.localScale = Vector3.one;
        t.position += FramePosition(model) - model.Center; // центр модели в центр кадра

        model.Manipulator.Tapped += Exit;
        model.Manipulator.enabled = true;
        SetRaycasting(true);
        onEntered.Invoke();
    }

    public void Exit()
    {
        if (examined == null) return;

        examined.Manipulator.Tapped -= Exit;
        examined.Manipulator.enabled = false;
        SetRaycasting(false);

        Transform t = examined.transform;
        t.SetParent(homeParent, false);
        t.localPosition = homePosition;
        t.localRotation = homeRotation;
        t.localScale = homeScale;

        examined = null;
        StartCoroutine(EnableGesturesNextFrame());
        onExited.Invoke();
    }

    // Button.onClick кнопки Action.
    public void PerformAction()
    {
        if (examined != null) examined.PerformAction();
    }

    // Button.onClick кнопки Delete.
    public void Delete()
    {
        if (examined == null) return;

        PlacedModel model = examined;
        Exit();                 // сначала вернуть под якорь
        registry.Remove(model);
        model.DestroyWithAnchor();
    }

    // Где должен оказаться центр модели: на оси ExamineTarget, но не ближе,
    // чем нужно, чтобы модель целиком поместилась в кадр. Scale при этом остаётся (1,1,1).
    private Vector3 FramePosition(PlacedModel model)
    {
        Transform cam = viewCamera.transform;

        // Из матрицы проекции: m00 = 1/tan(пол-угла по горизонтали), m11 = 1/tan(пол-угла по вертикали).
        // Берём меньший угол (на телефоне в портрете это горизонталь). Так верно и для AR-камеры.
        Matrix4x4 p = viewCamera.projectionMatrix;
        float tanHalf = Mathf.Min(1f / Mathf.Abs(p.m00), 1f / Mathf.Abs(p.m11));
        float sinHalf = tanHalf / Mathf.Sqrt(1f + tanHalf * tanHalf);

        float current = Vector3.Dot(examineTarget.position - cam.position, cam.forward);
        float needed = model.BoundingRadius * framingMargin / sinHalf;

        return examineTarget.position + cam.forward * Mathf.Max(0f, needed - current);
    }

    // Пауза в кадр: тап, закрывший осмотр, не должен тут же сработать как AR-выбор.
    private IEnumerator EnableGesturesNextFrame()
    {
        yield return null;
        if (examined == null) SetAllGestures(true);
    }

    private void SetAllGestures(bool value)
    {
        foreach (PlacedModel model in registry.All)
            model.Gestures.SetGesturesEnabled(value);
    }
}