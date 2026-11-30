using System.Collections;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// Ejercicio 2: captura de audio por el micrófono y reproducción por los altavoces de la pantalla.
///
///  - Al iniciar: se listan los micrófonos disponibles (consola) y se empieza a grabar
///    con Microphone.Start(dispositivo, bucle = true, duración, frecuencia).
///  - R: reproduce por los altavoces lo captado por el micrófono (los últimos segundos).
///  - T: finaliza la captación de audio (Microphone.End).
///  - G: vuelve a iniciar la captación.
/// </summary>
public class Recorder : MonoBehaviour
{
    [Header("Altavoces (AudioSource) por los que se reproduce")]
    public AudioSource[] altavoces;

    [Header("Micrófono")]
    [Tooltip("Índice del micrófono en Microphone.devices (si hay varios).")]
    public int indiceDispositivo = 0;
    [Tooltip("Duración máxima en segundos del AudioClip generado por Microphone.Start.")]
    public int duracion = 10;
    [Tooltip("Frecuencia de muestreo recomendada: 44100 Hz.")]
    public int frecuencia = 44100;

    [Header("Teclas")]
    public KeyCode teclaReproducir = KeyCode.R;
    public KeyCode teclaParar = KeyCode.T;
    public KeyCode teclaGrabar = KeyCode.G;

    // Variable de tipo AudioClip con lo que devuelve Microphone.Start
    AudioClip clipMicrofono;
    string dispositivo;            // nombre del micrófono ("" = por defecto)
    bool hayMicrofono;
    bool haDadoLaVuelta;           // el buffer circular ya se ha llenado al menos una vez
    int ultimaPosicion;            // última posición de escritura conocida
    float[] bufferNivel = new float[256];

    public float NivelEntrada { get; private set; }   // 0..1 aprox., para el vúmetro
    public bool Grabando { get { return hayMicrofono && Microphone.IsRecording(dispositivo); } }
    public string NombreDispositivo { get { return hayMicrofono ? dispositivo : "(ninguno)"; } }
    public string Estado { get; private set; }

    IEnumerator Start()
    {
        Estado = "Iniciando...";
        // Recuperar el componente AudioSource de los altavoces si no se asignaron en el inspector
        if (altavoces == null || altavoces.Length == 0)
            altavoces = GetComponentsInChildren<AudioSource>();

        yield return PedirPermiso();

        // Buena práctica: comprobar los dispositivos disponibles (puede haber varios o ninguno)
        string[] dispositivos = Microphone.devices;
        if (dispositivos.Length == 0)
        {
            Estado = "No se ha encontrado ningún micrófono";
            Debug.LogWarning("[Recorder] " + Estado);
            yield break;
        }
        for (int i = 0; i < dispositivos.Length; i++)
            Debug.Log("[Recorder] Micrófono " + i + ": " + dispositivos[i]);

        indiceDispositivo = Mathf.Clamp(indiceDispositivo, 0, dispositivos.Length - 1);
        dispositivo = dispositivos[indiceDispositivo];
        hayMicrofono = true;

        // Ajustar la frecuencia a lo que soporte el dispositivo (0,0 = cualquiera)
        int minFrec, maxFrec;
        Microphone.GetDeviceCaps(dispositivo, out minFrec, out maxFrec);
        if (maxFrec > 0) frecuencia = Mathf.Clamp(frecuencia, minFrec, maxFrec);
        Debug.Log("[Recorder] Usando '" + dispositivo + "' a " + frecuencia + " Hz");

        // Iniciar la recogida de audio por el micrófono
        EmpezarGrabacion();
    }

    void Update()
    {
        // Comprobar si se ha pulsado la tecla para reproducir lo captado por el micrófono
        if (Teclado.Pulsada(teclaReproducir)) Reproducir();

        // Comprobar si el usuario ha decidido parar el micrófono
        if (Teclado.Pulsada(teclaParar)) PararGrabacion();

        if (Teclado.Pulsada(teclaGrabar)) EmpezarGrabacion();

        ActualizarPosicionYNivel();
    }

    public void EmpezarGrabacion()
    {
        if (!hayMicrofono) return;
        if (Microphone.IsRecording(dispositivo)) Microphone.End(dispositivo);
        clipMicrofono = Microphone.Start(dispositivo, true, duracion, frecuencia);
        haDadoLaVuelta = false;
        ultimaPosicion = 0;
        Estado = "Grabando (buffer de " + duracion + " s)";
        Debug.Log("[Recorder] Grabación iniciada");
    }

    public void PararGrabacion()
    {
        if (!Grabando) return;
        ultimaPosicion = Microphone.GetPosition(dispositivo);   // guardar hasta dónde se grabó
        Microphone.End(dispositivo);                            // finalizar la captación de audio
        NivelEntrada = 0f;
        Estado = "Micrófono detenido (G para volver a grabar)";
        Debug.Log("[Recorder] Grabación detenida");
    }

    /// <summary>Reproduce por todos los altavoces el audio captado por el micrófono.</summary>
    public void Reproducir()
    {
        if (clipMicrofono == null)
        {
            Debug.LogWarning("[Recorder] Todavía no hay audio del micrófono que reproducir.");
            return;
        }
        if (Grabando) ultimaPosicion = Microphone.GetPosition(dispositivo);

        AudioClip clip = ClipCronologico();
        if (clip == null) { Debug.LogWarning("[Recorder] El clip grabado está vacío."); return; }

        foreach (AudioSource altavoz in altavoces)
        {
            if (altavoz == null) continue;
            altavoz.Stop();
            altavoz.clip = clip;      // vincular el clip al AudioSource
            altavoz.loop = false;
            altavoz.Play();           // reproducir
        }
        Debug.Log(string.Format("[Recorder] Reproduciendo {0:0.0} s por {1} altavoces", clip.length, altavoces.Length));
    }

    /// <summary>
    /// Como Microphone.Start graba en bucle (buffer circular), el contenido del clip no está en
    /// orden temporal si ya ha dado la vuelta. Se copia a un clip nuevo ordenado: del más antiguo
    /// al más reciente. Si aún no ha dado la vuelta, se toma solo lo grabado hasta ahora.
    /// </summary>
    AudioClip ClipCronologico()
    {
        int canales = clipMicrofono.channels;
        int total = clipMicrofono.samples;
        float[] datos = new float[total * canales];
        clipMicrofono.GetData(datos, 0);

        int muestras = haDadoLaVuelta ? total : ultimaPosicion;
        if (muestras <= 0) return null;

        float[] ordenados = new float[muestras * canales];
        if (haDadoLaVuelta)
        {
            int inicio = ultimaPosicion * canales;            // la muestra más antigua
            int cola = datos.Length - inicio;
            System.Array.Copy(datos, inicio, ordenados, 0, cola);
            System.Array.Copy(datos, 0, ordenados, cola, inicio);
        }
        else
        {
            System.Array.Copy(datos, 0, ordenados, 0, ordenados.Length);
        }

        AudioClip clip = AudioClip.Create("GrabacionMicrofono", muestras, canales, clipMicrofono.frequency, false);
        clip.SetData(ordenados, 0);
        return clip;
    }

    void ActualizarPosicionYNivel()
    {
        if (!Grabando || clipMicrofono == null) return;
        int pos = Microphone.GetPosition(dispositivo);
        if (pos < ultimaPosicion) haDadoLaVuelta = true;
        ultimaPosicion = pos;

        // Vúmetro: RMS de las últimas muestras
        int inicio = pos - bufferNivel.Length;
        if (inicio < 0) return;
        clipMicrofono.GetData(bufferNivel, inicio);
        float suma = 0f;
        for (int i = 0; i < bufferNivel.Length; i++) suma += bufferNivel[i] * bufferNivel[i];
        float rms = Mathf.Sqrt(suma / bufferNivel.Length);
        NivelEntrada = Mathf.Lerp(NivelEntrada, Mathf.Clamp01(rms * 6f), 0.5f);
    }

    IEnumerator PedirPermiso()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            float limite = Time.time + 10f;
            while (!Permission.HasUserAuthorizedPermission(Permission.Microphone) && Time.time < limite)
                yield return null;
        }
#elif (UNITY_IOS || UNITY_WEBGL) && !UNITY_EDITOR
        yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
#endif
        yield break;
    }

    void OnDisable()
    {
        if (hayMicrofono && Microphone.IsRecording(dispositivo)) Microphone.End(dispositivo);
    }
}
