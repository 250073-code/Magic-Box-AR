using UnityEngine;

/// <summary>Spaceship: включает и выключает дочерние VFX-объекты.</summary>
public class ObjectsToggle : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;

    private bool isOn;

    private void Awake() => Apply();

    public void Toggle()
    {
        isOn = !isOn;
        Apply();
    }

    private void Apply()
    {
        foreach (GameObject target in targets)
            target.SetActive(isOn);
    }
}
