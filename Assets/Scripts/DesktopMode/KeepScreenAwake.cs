using UnityEngine;

/// <summary>AR-сессия приостанавливается, когда экран гаснет. Не даём ему гаснуть.</summary>
public class KeepScreenAwake : MonoBehaviour
{
    private void OnEnable() => Screen.sleepTimeout = SleepTimeout.NeverSleep;
    private void OnDisable() => Screen.sleepTimeout = SleepTimeout.SystemSetting;
}