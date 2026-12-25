using UnityEngine;

/// <summary>Decal: красит модель в случайный цвет, не создавая копий материала.</summary>
public class RandomColor : MonoBehaviour
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // URP
    private static readonly int LegacyColor = Shader.PropertyToID("_Color");        // Built-in

    [SerializeField] private Renderer[] renderers;

    private MaterialPropertyBlock block;

    public void Apply()
    {
        block ??= new MaterialPropertyBlock();
        Color color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);

        foreach (Renderer target in renderers)
        {
            target.GetPropertyBlock(block);
            block.SetColor(BaseColor, color);
            block.SetColor(LegacyColor, color);
            target.SetPropertyBlock(block);
        }
    }
}
