using System.Collections;
using UnityEngine;

/// <summary>
/// Objetivo (estandarte) al que se dirigen los guerreros. Necesita un Collider marcado
/// como Trigger. Cuando un guerrero lo alcanza, la bandera parpadea y se cuenta el impacto.
/// </summary>
public class Objetivo : MonoBehaviour
{
    [Tooltip("Renderer de la bandera que parpadea al ser alcanzado (opcional).")]
    public Renderer bandera;
    public Color colorDestello = Color.white;
    public float duracionDestello = 0.35f;

    public int VecesAlcanzado { get; private set; }

    Color colorOriginal;
    Coroutine destello;

    void Awake()
    {
        Collider zona = GetComponent<Collider>();
        if (zona != null) zona.isTrigger = true;
        else Debug.LogWarning(name + ": el Objetivo necesita un Collider (se usará como Trigger).");
        if (bandera != null) colorOriginal = ColorMaterial.Obtener(bandera.material);
    }

    /// <summary>Lo llama el guerrero al llegar.</summary>
    public void Alcanzado(Guerrero quien)
    {
        VecesAlcanzado++;
        if (bandera == null) return;
        if (destello != null) StopCoroutine(destello);
        destello = StartCoroutine(Destellar());
    }

    IEnumerator Destellar()
    {
        float t = 0f;
        while (t < duracionDestello)
        {
            t += Time.deltaTime;
            ColorMaterial.Poner(bandera.material, Color.Lerp(colorDestello, colorOriginal, t / duracionDestello));
            yield return null;
        }
        ColorMaterial.Poner(bandera.material, colorOriginal);
    }
}
