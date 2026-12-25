using UnityEngine;

/// <summary>Кнопка Exit: закрывает приложение (в редакторе ничего не делает).</summary>
public class AppQuit : MonoBehaviour
{
    public void Quit() => Application.Quit();
}
