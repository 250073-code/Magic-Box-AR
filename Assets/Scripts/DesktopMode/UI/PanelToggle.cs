using UnityEngine;

/// <summary>Открывает и закрывает панель (список моделей).</summary>
public class PanelToggle : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    public void Toggle() => panel.SetActive(!panel.activeSelf);
    public void Hide() => panel.SetActive(false);
}
