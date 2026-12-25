using System.Collections.Generic;
using UnityEngine;

/// <summary>Chandelier: включает и выключает эмиссию лампочек.</summary>
public class EmissionToggle : MonoBehaviour
{
    private const string Keyword = "_EMISSION";

    [Tooltip("Только лампочки. Emission в их материале должен быть включён.")]
    [SerializeField] private Renderer[] bulbs;

    private readonly List<Material> materials = new List<Material>();
    private bool isOn;

    private void Awake()
    {
        foreach (Renderer bulb in bulbs)
            materials.AddRange(bulb.materials); // копии: ассет в проекте не меняется
        Apply();
    }

    public void Toggle()
    {
        isOn = !isOn;
        Apply();
    }

    private void Apply()
    {
        foreach (Material material in materials)
        {
            if (isOn) material.EnableKeyword(Keyword);
            else material.DisableKeyword(Keyword);
        }
    }

    private void OnDestroy()
    {
        foreach (Material material in materials)
            Destroy(material);
    }
}
