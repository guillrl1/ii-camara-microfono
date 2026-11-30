using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Ejercicios 3, 4 y 5: muestra la cámara en la pantalla, escribe su nombre en consola y guarda fotogramas.
// S: encender · Espacio: pausa · P: parar · X: foto · C: cambiar de cámara
public class TV : MonoBehaviour
{
    public Renderer pantallaUltimaFoto;
    public List<Texture2D> capturas = new List<Texture2D>();   // fotogramas conservados en memoria

    Material tvMaterial;
    Color colorApagada;
    WebCamTexture webcamTexture;
    WebCamDevice[] camaras = new WebCamDevice[0];
    int indice;
    bool pausada;
    string savePath;
    int captureCounter = 1;

    public string Estado { get; private set; } = "No se ha encontrado ninguna cámara";
    public string UltimaRuta { get; private set; }
    public string NombreCamara => webcamTexture != null ? webcamTexture.deviceName : "(ninguna)";

    void Start()
    {
#if UNITY_ANDROID
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera);
#endif
        // Material del objeto que hace de pantalla
        tvMaterial = GetComponent<Renderer>().material;
        colorApagada = tvMaterial.color;

        // En el editor las fotos van a <proyecto>/Capturas; en una build, a persistentDataPath/Capturas
        string carpeta = Path.Combine(Application.isEditor ? Directory.GetParent(Application.dataPath).FullName
                                                           : Application.persistentDataPath, "Capturas");
        Directory.CreateDirectory(carpeta);
        savePath = Path.Combine(carpeta, "captura_");

        // Ejercicio 4: recuperar las cámaras disponibles y mostrar su nombre en consola
        camaras = WebCamTexture.devices;
        string[] nombres = new string[camaras.Length];
        for (int i = 0; i < camaras.Length; i++)
        {
            nombres[i] = camaras[i].name;
            Debug.Log("[TV] Cámara " + i + ": " + camaras[i].name + (camaras[i].isFrontFacing ? " (frontal)" : ""));
        }
        if (camaras.Length == 0) return;
        indice = Recorder.PrimeroFisico(nombres);
        CrearWebcamTexture();
        Estado = "Lista. Pulsa S para encender";
    }

    void CrearWebcamTexture()
    {
        webcamTexture = new WebCamTexture(camaras[indice].name, 1280, 720, 30);
        Debug.Log("[TV] Cámara seleccionada: " + webcamTexture.deviceName);
    }

    void Update()
    {
        if (webcamTexture == null) return;
        if (Input.GetKeyDown(KeyCode.S)) Encender();
        if (Input.GetKeyDown(KeyCode.Space)) Pausar();
        if (Input.GetKeyDown(KeyCode.P)) Parar();
        if (Input.GetKeyDown(KeyCode.X)) TomarFotograma();
        if (Input.GetKeyDown(KeyCode.C)) CambiarCamara();

        // En móviles la imagen puede venir girada o espejada
        if (webcamTexture.isPlaying)
        {
            bool espejo = webcamTexture.videoVerticallyMirrored;
            tvMaterial.mainTextureScale = new Vector2(1f, espejo ? -1f : 1f);
            tvMaterial.mainTextureOffset = new Vector2(0f, espejo ? 1f : 0f);
            transform.localEulerAngles = new Vector3(0f, 0f, -webcamTexture.videoRotationAngle);
        }
    }

    void Encender()
    {
        // Asignar a la mainTexture del material lo que capta la cámara e iniciar la captura
        tvMaterial.mainTexture = webcamTexture;
        tvMaterial.color = Color.white;
        webcamTexture.Play();
        pausada = false;
        Estado = "Emitiendo";
        Debug.Log("[TV] Emitiendo desde: " + webcamTexture.deviceName);
    }

    void Pausar()
    {
        if (webcamTexture.isPlaying) { webcamTexture.Pause(); pausada = true; Estado = "En pausa"; }
        else if (pausada) { webcamTexture.Play(); pausada = false; Estado = "Emitiendo"; }
    }

    void Parar()
    {
        webcamTexture.Stop();
        pausada = false;
        tvMaterial.mainTexture = null;
        tvMaterial.color = colorApagada;
        Estado = "Apagada";
    }

    // Ejercicio 5: fotograma aislado -> Texture2D en memoria -> fichero PNG
    void TomarFotograma()
    {
        if (!webcamTexture.isPlaying && !pausada)
        {
            Debug.LogWarning("[TV] Enciende la cámara (S) antes de tomar un fotograma.");
            return;
        }
        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();
        capturas.Add(snapshot);

        UltimaRuta = savePath + captureCounter.ToString() + ".png";
        File.WriteAllBytes(UltimaRuta, snapshot.EncodeToPNG());
        Debug.Log("[TV] Fotograma " + captureCounter + " guardado en " + UltimaRuta);
        captureCounter++;

        pantallaUltimaFoto.material.mainTexture = snapshot;
        pantallaUltimaFoto.material.color = Color.white;
    }

    void CambiarCamara()
    {
        bool encendida = webcamTexture.isPlaying;
        webcamTexture.Stop();
        indice = (indice + 1) % camaras.Length;
        CrearWebcamTexture();
        if (encendida) Encender();
    }

    void OnDisable()
    {
        if (webcamTexture != null) webcamTexture.Stop();
    }
}
