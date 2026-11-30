using System.Collections;
using UnityEngine;

// Estandarte con un Collider "Is Trigger": cuenta las veces que lo alcanzan y su bandera parpadea.
public class Objetivo : MonoBehaviour
{
    public Renderer bandera;
    public int VecesAlcanzado { get; private set; }

    Color colorOriginal;

    void Start() => colorOriginal = bandera.material.color;

    public void Alcanzado()
    {
        VecesAlcanzado++;
        StopAllCoroutines();
        StartCoroutine(Parpadear());
    }

    IEnumerator Parpadear()
    {
        for (float t = 0f; t < 0.35f; t += Time.deltaTime)
        {
            bandera.material.color = Color.Lerp(Color.white, colorOriginal, t / 0.35f);
            yield return null;
        }
        bandera.material.color = colorOriginal;
    }
}
