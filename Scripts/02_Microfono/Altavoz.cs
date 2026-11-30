using UnityEngine;

/// <summary>
/// Efecto visual: el cono del altavoz vibra según el volumen que está reproduciendo su AudioSource.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Altavoz : MonoBehaviour
{
    public Transform cono;
    public float intensidad = 1.5f;

    AudioSource fuente;
    Vector3 escalaBase;
    readonly float[] muestras = new float[256];

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        if (cono != null) escalaBase = cono.localScale;
    }

    void Update()
    {
        if (cono == null) return;
        float nivel = 0f;
        if (fuente.isPlaying)
        {
            fuente.GetOutputData(muestras, 0);
            float suma = 0f;
            for (int i = 0; i < muestras.Length; i++) suma += muestras[i] * muestras[i];
            nivel = Mathf.Sqrt(suma / muestras.Length);
        }
        float factor = 1f + Mathf.Clamp01(nivel * intensidad * 4f) * 0.35f;
        cono.localScale = Vector3.Lerp(cono.localScale, escalaBase * factor, 0.6f);
    }
}
