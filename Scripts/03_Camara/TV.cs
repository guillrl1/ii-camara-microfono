using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// Ejercicios 3, 4 y 5: muestra en la pantalla lo que capta la cámara (WebCamTexture),
/// escribe el nombre de la cámara en consola y permite capturar fotogramas como imágenes fijas
/// (se guardan en memoria como Texture2D y en disco como PNG).
///
///  - S: iniciar la captura y mostrarla en la pantalla
///  - Espacio: pausar / reanudar (WebCamTexture.Pause)
///  - P: parar la captura (WebCamTexture.Stop)
///  - X: tomar un fotograma
///  - C: cambiar de cámara (si hay varias)
/// </summary>
[RequireComponent(typeof(Renderer))]
public class TV : MonoBehaviour
{
    [Header("Cámara")]
    [Tooltip("Índice de la cámara en WebCamTexture.devices. -1 = elegir automáticamente la primera física.")]
    public int indiceCamara = -1;
    public int anchoSolicitado = 1280;
    public int altoSolicitado = 720;
    public int fpsSolicitados = 30;

    [Header("Fotogramas")]
    [Tooltip("Pantalla pequeña donde se muestra la última foto tomada (opcional).")]
    public Renderer pantallaUltimaFoto;
    [Tooltip("Carpeta de las capturas. Vacío = <proyecto>/Capturas en el editor o persistentDataPath en una build.")]
    public string carpetaCapturas = "";

    [Header("Teclas")]
    public KeyCode teclaIniciar = KeyCode.S;
    public KeyCode teclaParar = KeyCode.P;
    public KeyCode teclaPausa = KeyCode.Space;
    public KeyCode teclaFoto = KeyCode.X;
    public KeyCode teclaCambiar = KeyCode.C;

    /// <summary>Fotogramas capturados, conservados en memoria como imágenes fijas.</summary>
    public readonly List<Texture2D> capturas = new List<Texture2D>();

    Material tvMaterial;
    Texture texturaApagada;
    WebCamTexture webcamTexture;
    WebCamDevice[] camaras = new WebCamDevice[0];
    string savePath;
    int captureCounter = 1;
    bool pausada;
    Vector3 rotacionBase;

    public string NombreCamara { get { return webcamTexture != null ? webcamTexture.deviceName : "(ninguna)"; } }
    public string Estado { get; private set; }
    public string UltimaRuta { get; private set; }

    IEnumerator Start()
    {
        Estado = "Iniciando...";
        // Material del objeto sobre el que se pinta (la pantalla)
        tvMaterial = GetComponent<Renderer>().material;
        texturaApagada = tvMaterial.mainTexture;
        rotacionBase = transform.localEulerAngles;

        // Directorio donde se guardan las imágenes
        string carpeta = carpetaCapturas;
        if (string.IsNullOrEmpty(carpeta))
        {
#if UNITY_EDITOR
            carpeta = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Capturas");
#else
            carpeta = Path.Combine(Application.persistentDataPath, "Capturas");
#endif
        }
        Directory.CreateDirectory(carpeta);
        savePath = Path.Combine(carpeta, "captura_");

        yield return PedirPermiso();

        // Buena práctica: recuperar los dispositivos disponibles (puede haber varios o ninguno)
        camaras = WebCamTexture.devices;
        if (camaras.Length == 0)
        {
            Estado = "No se ha encontrado ninguna cámara";
            Debug.LogWarning("[TV] " + Estado);
            yield break;
        }
        // Ejercicio 4: mostrar el nombre de la(s) cámara(s) en la consola
        for (int i = 0; i < camaras.Length; i++)
            Debug.Log("[TV] Cámara " + i + ": " + camaras[i].name + (camaras[i].isFrontFacing ? " (frontal)" : ""));

        if (indiceCamara < 0)
        {
            string[] nombres = new string[camaras.Length];
            for (int i = 0; i < camaras.Length; i++) nombres[i] = camaras[i].name;
            indiceCamara = Dispositivos.PrimeroFisico(nombres);
        }
        CrearWebcamTexture(Mathf.Clamp(indiceCamara, 0, camaras.Length - 1));
        Estado = "Lista. Pulsa S para encender";
    }

    void CrearWebcamTexture(int indice)
    {
        indiceCamara = indice;
        // Constructor de WebCamTexture con el nombre del dispositivo elegido
        webcamTexture = new WebCamTexture(camaras[indice].name, anchoSolicitado, altoSolicitado, fpsSolicitados);
        Debug.Log("[TV] Cámara seleccionada: " + webcamTexture.deviceName);
    }

    void Update()
    {
        if (webcamTexture == null) return;

        if (Teclado.Pulsada(teclaIniciar)) Encender();
        if (Teclado.Pulsada(teclaPausa)) AlternarPausa();
        if (Teclado.Pulsada(teclaParar)) Apagar();
        if (Teclado.Pulsada(teclaFoto)) TomarFotograma();
        if (Teclado.Pulsada(teclaCambiar)) CambiarCamara();

        if (webcamTexture.isPlaying) CorregirOrientacion();
    }

    public void Encender()
    {
        // Asignar a la mainTexture del material lo que capta la cámara e iniciar la captura
        tvMaterial.mainTexture = webcamTexture;
        webcamTexture.Play();
        pausada = false;
        Estado = "Emitiendo";
        Debug.Log("[TV] Emitiendo desde: " + webcamTexture.deviceName);
    }

    public void AlternarPausa()
    {
        if (webcamTexture.isPlaying)
        {
            webcamTexture.Pause();
            pausada = true;
            Estado = "En pausa";
        }
        else if (pausada)
        {
            webcamTexture.Play();
            pausada = false;
            Estado = "Emitiendo";
        }
    }

    public void Apagar()
    {
        // Parar la captura de vídeo
        webcamTexture.Stop();
        pausada = false;
        tvMaterial.mainTexture = texturaApagada;
        tvMaterial.mainTextureScale = Vector2.one;
        tvMaterial.mainTextureOffset = Vector2.zero;
        transform.localEulerAngles = rotacionBase;
        Estado = "Apagada";
        Debug.Log("[TV] Captura detenida");
    }

    /// <summary>
    /// Ejercicio 5: capturar un fotograma aislado, conservarlo en memoria (Texture2D)
    /// y guardarlo en un fichero PNG.
    /// </summary>
    public void TomarFotograma()
    {
        if (!(webcamTexture.isPlaying || pausada) || webcamTexture.width <= 16)
        {
            Debug.LogWarning("[TV] Enciende la cámara (S) antes de tomar un fotograma.");
            return;
        }

        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGBA32, false);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();
        snapshot.name = "captura_" + captureCounter;
        capturas.Add(snapshot);   // queda en memoria como imagen fija

        string ruta = savePath + captureCounter.ToString() + ".png";
        File.WriteAllBytes(ruta, snapshot.EncodeToPNG());
        UltimaRuta = ruta;
        Debug.Log("[TV] Fotograma " + captureCounter + " guardado en " + ruta);
        captureCounter++;

        if (pantallaUltimaFoto != null) pantallaUltimaFoto.material.mainTexture = snapshot;
    }

    public void CambiarCamara()
    {
        if (camaras.Length < 2) { Debug.Log("[TV] Solo hay una cámara disponible."); return; }
        bool estabaEncendida = webcamTexture.isPlaying;
        webcamTexture.Stop();
        CrearWebcamTexture((indiceCamara + 1) % camaras.Length);
        if (estabaEncendida) Encender();
    }

    /// <summary>En móviles la imagen puede venir girada o espejada.</summary>
    void CorregirOrientacion()
    {
        bool espejo = webcamTexture.videoVerticallyMirrored;
        tvMaterial.mainTextureScale = new Vector2(1f, espejo ? -1f : 1f);
        tvMaterial.mainTextureOffset = new Vector2(0f, espejo ? 1f : 0f);
        transform.localEulerAngles = rotacionBase + new Vector3(0f, 0f, -webcamTexture.videoRotationAngle);
    }

    IEnumerator PedirPermiso()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
            float limite = Time.time + 10f;
            while (!Permission.HasUserAuthorizedPermission(Permission.Camera) && Time.time < limite)
                yield return null;
        }
#elif (UNITY_IOS || UNITY_WEBGL) && !UNITY_EDITOR
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
#endif
        yield break;
    }

    void OnDisable()
    {
        if (webcamTexture != null) webcamTexture.Stop();
    }

    void OnDestroy()
    {
        foreach (Texture2D t in capturas) if (t != null) Destroy(t);
        capturas.Clear();
    }
}
