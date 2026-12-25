using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Бонус: переключение готовых раскрасок. Палитра = набор материалов, по одному на слот.
/// Материалы берутся из проекта, поэтому копии не создаются.
/// </summary>
public class PaletteSwitcher : MonoBehaviour
{
    [Serializable]
    private struct Slot
    {
        public Renderer renderer;
        [Tooltip("Номер материала у этого Renderer (0 для одного материала).")]
        public int materialIndex;
    }

    [Serializable]
    private class Palette
    {
        public string title;
        [Tooltip("Материалы по порядку слотов: размер как у списка Slots.")]
        public Material[] materials;
    }

    [SerializeField] private Slot[] slots;
    [Tooltip("Палитра 0 применяется при появлении модели: сделайте её исходным видом.")]
    [SerializeField] private Palette[] palettes;
    [Tooltip("Название новой палитры: можно подключить к тексту на кнопке.")]
    [SerializeField] private UnityEvent<string> onPaletteChanged;

    private int index;

    private void Start() => Apply(0);

    public void Next()
    {
        if (palettes.Length > 0) Apply((index + 1) % palettes.Length);
    }

    public void Apply(int paletteIndex)
    {
        if (paletteIndex < 0 || paletteIndex >= palettes.Length) return;

        Palette palette = palettes[paletteIndex];
        if (palette.materials.Length < slots.Length)
        {
            Debug.LogWarning($"Палитра '{palette.title}': материалов меньше, чем слотов.", this);
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            Material[] current = slots[i].renderer.sharedMaterials;
            if (slots[i].materialIndex >= current.Length) continue;

            current[slots[i].materialIndex] = palette.materials[i];
            slots[i].renderer.sharedMaterials = current;
        }

        index = paletteIndex;
        onPaletteChanged.Invoke(palette.title);
    }
}
