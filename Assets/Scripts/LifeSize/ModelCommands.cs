using UnityEngine;

/// <summary>
/// Мост между кнопками сцены и моделью, которая появилась уже во время игры.
/// Кнопка не может ссылаться на объект префаба, поэтому вызывает этот скрипт.
/// </summary>
public class ModelCommands : MonoBehaviour
{
    [SerializeField] private SingleModelPlacer placer;

    // Button.onClick кнопки Action.
    public void PerformAction()
    {
        if (placer.HasModel) placer.Current.PerformAction();
    }

    // Button.onClick кнопки смены палитры.
    public void NextVariant()
    {
        if (placer.HasModel) placer.Current.NextVariant();
    }
}
