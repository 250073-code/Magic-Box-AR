using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Корень префаба модели. Хранит только два события, которые подключаются в Inspector префаба,
/// и даёт кнопкам сцены единый способ их вызвать (через ModelCommands).
/// </summary>
public class LifeSizeModel : MonoBehaviour
{
    [Tooltip("Действие модели: Toggle анимации, эмиссии, VFX или смена цвета.")]
    [SerializeField] private UnityEvent onAction;
    [Tooltip("Следующий вариант раскраски: PaletteSwitcher.Next.")]
    [SerializeField] private UnityEvent onNextVariant;

    public void PerformAction() => onAction.Invoke();
    public void NextVariant() => onNextVariant.Invoke();
}
