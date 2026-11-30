using UnityEngine;

// Ejercicio 2: graba con el micrófono y, al pulsar R, lo reproduce por los altavoces.
// T: parar el micrófono · G: volver a grabar · N: cambiar de micrófono
public class Recorder : MonoBehaviour
{
    public AudioSource[] altavoces;
    public int duracion = 10;
    public int frecuencia = 44100;

    string[] microfonos = new string[0];
    int indice;
    AudioClip clipMicrofono;
    int ultimaPosicion;
    bool dioLaVuelta;   // el buffer circular ya se ha llenado al menos una vez

    public float NivelEntrada { get; private set; }
    public string Estado { get; private set; } = "No se ha encontrado ningún micrófono";
    public string Dispositivo => microfonos.Length > 0 ? microfonos[indice] : "(ninguno)";

    void Start()
    {
#if UNITY_ANDROID
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
#endif
        // Buena práctica: recuperar los dispositivos disponibles (puede haber varios o ninguno)
        microfonos = Microphone.devices;
        for (int i = 0; i < microfonos.Length; i++) Debug.Log("[Recorder] Micrófono " + i + ": " + microfonos[i]);
        if (microfonos.Length == 0) return;
        indice = PrimeroFisico(microfonos);
        Grabar();
    }

    void Update()
    {
        if (microfonos.Length == 0) return;
        if (Input.GetKeyDown(KeyCode.R)) Reproducir();
        if (Input.GetKeyDown(KeyCode.T)) Parar();
        if (Input.GetKeyDown(KeyCode.G)) Grabar();
        if (Input.GetKeyDown(KeyCode.N)) { Microphone.End(Dispositivo); indice = (indice + 1) % microfonos.Length; Grabar(); }
        if (Microphone.IsRecording(Dispositivo)) ActualizarNivel();
    }

    void Grabar()
    {
        Microphone.End(Dispositivo);
        Microphone.GetDeviceCaps(Dispositivo, out int minFrec, out int maxFrec);   // 0,0 = cualquiera
        int frec = maxFrec > 0 ? Mathf.Clamp(frecuencia, minFrec, maxFrec) : frecuencia;
        clipMicrofono = Microphone.Start(Dispositivo, true, duracion, frec);
        dioLaVuelta = false;
        ultimaPosicion = 0;
        Estado = "Grabando (buffer de " + duracion + " s)";
        Debug.Log("[Recorder] Usando '" + Dispositivo + "' a " + frec + " Hz");
    }

    void Parar()
    {
        if (!Microphone.IsRecording(Dispositivo)) return;
        ultimaPosicion = Microphone.GetPosition(Dispositivo);   // hasta dónde se grabó
        Microphone.End(Dispositivo);
        NivelEntrada = 0f;
        Estado = "Micrófono detenido (G para volver a grabar)";
    }

    // Al grabar en bucle el clip es un buffer circular, así que se copia en orden cronológico
    // (de la muestra más antigua a la más reciente) a un clip nuevo antes de reproducirlo.
    void Reproducir()
    {
        if (Microphone.IsRecording(Dispositivo)) ultimaPosicion = Microphone.GetPosition(Dispositivo);
        int canales = clipMicrofono.channels;
        float[] datos = new float[clipMicrofono.samples * canales];
        clipMicrofono.GetData(datos, 0);

        int inicio = dioLaVuelta ? ultimaPosicion * canales : 0;
        int total = dioLaVuelta ? datos.Length : ultimaPosicion * canales;
        if (total == 0) return;
        float[] ordenados = new float[total];
        for (int i = 0; i < total; i++) ordenados[i] = datos[(inicio + i) % datos.Length];

        AudioClip clip = AudioClip.Create("GrabacionMicrofono", total / canales, canales, clipMicrofono.frequency, false);
        clip.SetData(ordenados, 0);
        foreach (AudioSource altavoz in altavoces)
        {
            altavoz.clip = clip;
            altavoz.Play();
        }
        Debug.Log("[Recorder] Reproduciendo " + clip.length.ToString("0.0") + " s por " + altavoces.Length + " altavoces");
    }

    // Vúmetro: RMS de las últimas 256 muestras grabadas
    void ActualizarNivel()
    {
        int pos = Microphone.GetPosition(Dispositivo);
        if (pos < ultimaPosicion) dioLaVuelta = true;
        ultimaPosicion = pos;
        if (pos < 256) return;
        float[] muestras = new float[256];
        clipMicrofono.GetData(muestras, pos - 256);
        float suma = 0f;
        foreach (float m in muestras) suma += m * m;
        NivelEntrada = Mathf.Clamp01(Mathf.Sqrt(suma / muestras.Length) * 6f);
    }

    // Con varios dispositivos se prefiere el primero físico: los virtuales (NVIDIA Broadcast,
    // OBS...) no dan señal si su aplicación está cerrada. También lo usa TV.cs para las cámaras.
    public static int PrimeroFisico(string[] nombres)
    {
        for (int i = 0; i < nombres.Length; i++)
            if (!nombres[i].Contains("Broadcast") && !nombres[i].Contains("OBS") && !nombres[i].Contains("Virtual")) return i;
        return 0;
    }

    void OnDisable()
    {
        if (microfonos.Length > 0) Microphone.End(Dispositivo);
    }
}
