using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Загрузка сцены по имени. Сцена должна быть в Build Settings.</summary>
public class SceneLoader : MonoBehaviour
{
    public void Load(string sceneName) => SceneManager.LoadScene(sceneName);
}
