using System.Linq;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.AR;

/// <summary>
/// ВРЕМЕННЫЙ экран диагностики для Development Build: показывает состояние постановки
/// и ошибки прямо на экране телефона. После отладки удалить.
/// </summary>
public class PlacementDiagnostics : MonoBehaviour
{
    [SerializeField] private ARPlacementInteractable placement;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private ModelRegistry registry;

    private string errors = "";
    private GUIStyle style;

    private void OnEnable() => Application.logMessageReceived += OnLog;
    private void OnDisable() => Application.logMessageReceived -= OnLog;

    private void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Log) return; // только предупреждения и ошибки
        errors = type + ": " + message + "\n" + errors;
        if (errors.Length > 700) errors = errors.Substring(0, 700);
    }

    // Существует ли модель, активна ли и как далеко от камеры: отличает "удалена" от "улетела".
    private string ModelsReport()
    {
        Camera cam = Camera.main;
        string report = "";
        foreach (PlacedModel model in registry.All)
        {
            if (model == null) { report += "модель уничтожена\n"; continue; }

            string distance = cam != null
                ? Vector3.Distance(cam.transform.position, model.transform.position).ToString("F1") + " м"
                : "?";
            report += model.Id + ": " + (model.gameObject.activeInHierarchy ? "активна" : "выключена") + ", " + distance + "\n";
        }
        return report;
    }

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 26 };
            style.normal.textColor = Color.yellow;
        }

        string prefab = placement.placementPrefab != null ? placement.placementPrefab.name : "НЕТ";
        string text =
            "placement включён: " + placement.enabled + "\n" +
            "prefab: " + prefab + "\n" +
            "плоскостей найдено: " + planeManager.trackables.count + "\n" +
            "AR: " + ARSession.state + " / " + ARSession.notTrackingReason + "\n" +
            "моделей в реестре: " + registry.All.Count() + "\n" + ModelsReport() + errors;

        GUI.Label(new Rect(20, 20, Screen.width - 40, Screen.height * 0.5f), text, style);
    }
}