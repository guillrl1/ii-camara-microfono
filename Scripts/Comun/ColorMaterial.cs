using UnityEngine;

/// <summary>Lee/escribe el color de un material sea Built-in (_Color) o URP/HDRP (_BaseColor).</summary>
public static class ColorMaterial
{
    static readonly int idBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int idColor = Shader.PropertyToID("_Color");

    public static Color Obtener(Material m)
    {
        if (m.HasProperty(idBaseColor)) return m.GetColor(idBaseColor);
        if (m.HasProperty(idColor)) return m.GetColor(idColor);
        return Color.white;
    }

    public static void Poner(Material m, Color c)
    {
        if (m.HasProperty(idBaseColor)) m.SetColor(idBaseColor, c);
        if (m.HasProperty(idColor)) m.SetColor(idColor, c);
    }
}
