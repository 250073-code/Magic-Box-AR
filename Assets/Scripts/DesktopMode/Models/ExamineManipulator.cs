using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Ввод в режиме осмотра: свайп крутит модель, короткий тап выходит из осмотра.
/// Нужен PhysicsRaycaster на камере. UI сам перекрывает такие нажатия.
/// </summary>
public class ExamineManipulator : MonoBehaviour, IDragHandler, IPointerClickHandler
{
    [SerializeField] private float degreesPerPixel = 0.25f;

    public event Action Tapped;

    private PlacedModel model;

    private void Awake()
    {
        model = GetComponent<PlacedModel>();
        enabled = false; // работает только во время осмотра
    }

    public void OnDrag(PointerEventData eventData)
    {
        Camera cam = eventData.pressEventCamera;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        Vector2 delta = eventData.delta * degreesPerPixel;

        // Крутим вокруг центра коллайдера, а не вокруг pivot (у люстры pivot обычно сверху).
        transform.RotateAround(model.Center, cam.transform.up, -delta.x);
        transform.RotateAround(model.Center, cam.transform.right, delta.y);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // После свайпа Unity тоже может прислать click, его игнорируем.
        if (!eventData.dragging)
            Tapped?.Invoke();
    }
}