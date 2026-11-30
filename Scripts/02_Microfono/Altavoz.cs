using UnityEngine;

// El cono del altavoz vibra según el volumen que está reproduciendo su AudioSource.
public class Altavoz : MonoBehaviour
{
    public Transform cono;

    AudioSource fuente;
    Vector3 escalaBase;
    readonly float[] muestras = new float[256];

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        escalaBase = cono.localScale;
    }

    void Update()
    {
        fuente.GetOutputData(muestras, 0);
        float suma = 0f;
        foreach (float m in muestras) suma += m * m;
        float nivel = Mathf.Sqrt(suma / muestras.Length);
        cono.localScale = escalaBase * (1f + Mathf.Clamp01(nivel * 6f) * 0.35f);
    }
}
