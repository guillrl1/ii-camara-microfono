using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Guerrero que se desplaza hacia objetivos. Al alcanzar un objetivo reproduce su sonido
/// (espada o katana) mediante su AudioSource, blande el arma y avisa con un evento.
///  - Modo automático: patrulla entre los objetivos asignados en orden aleatorio.
///  - Modo jugador: se controla con WASD / flechas.
/// </summary>
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody))]
public class Guerrero : MonoBehaviour
{
    /// <summary>Evento global: un guerrero ha alcanzado un objetivo.</summary>
    public static event Action<Guerrero, Objetivo> ObjetivoAlcanzado;

    [Header("Movimiento")]
    public bool controladoPorJugador = false;
    public float velocidad = 4f;
    public float velocidadGiro = 540f;
    [Tooltip("Pausa tras alcanzar un objetivo antes de ir al siguiente (modo automático).")]
    public float pausaEnObjetivo = 0.6f;
    public Objetivo[] objetivos;

    [Header("Sonido al alcanzar un objetivo")]
    [Tooltip("Clip que se reproduce al llegar a un objetivo. Si está vacío se usa el clip del AudioSource.")]
    public AudioClip sonidoAlcanzar;
    [Range(0f, 1f)] public float volumen = 1f;
    [Tooltip("Variación aleatoria del tono para que no suene siempre igual.")]
    [Range(0f, 0.3f)] public float variacionTono = 0.1f;

    [Header("Animación del arma (modelo de primitivas, opcional)")]
    public Transform arma;

    [Header("Animator del modelo (Mini Legion, opcional)")]
    [Tooltip("Animator con estados Idle / Walk / Run / Attack01 (se buscan sin distinguir mayúsculas).")]
    public Animator animador;
    public string estadoParado = "Idle";
    public string estadoAndando = "Walk";
    public string estadoAtaque = "Attack01";
    public float duracionAtaque = 0.8f;

    AudioSource fuenteAudio;
    Rigidbody cuerpo;
    Objetivo destino;
    float esperaHasta;
    Vector3 direccionJugador;
    Quaternion rotacionArmaReposo;
    Coroutine golpe;
    bool moviendose;
    float atacandoHasta;
    int estadoAnimActual;

    public Objetivo Destino { get { return destino; } }

    void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        cuerpo = GetComponent<Rigidbody>();
        cuerpo.isKinematic = true;          // lo movemos nosotros; los triggers siguen funcionando
        cuerpo.useGravity = false;
        if (sonidoAlcanzar == null) sonidoAlcanzar = fuenteAudio.clip;
        if (arma != null) rotacionArmaReposo = arma.localRotation;
        if (animador == null) animador = GetComponentInChildren<Animator>();
        if (animador != null) animador.applyRootMotion = false;   // el movimiento lo hace el script
    }

    void Start()
    {
        if (!controladoPorJugador) ElegirSiguienteObjetivo();
    }

    void Update()
    {
        ActualizarAnimacion();
        if (!controladoPorJugador) return;
        float x = 0f, z = 0f;
        if (Teclado.Mantenida(KeyCode.W) || Teclado.Mantenida(KeyCode.UpArrow)) z += 1f;
        if (Teclado.Mantenida(KeyCode.S) || Teclado.Mantenida(KeyCode.DownArrow)) z -= 1f;
        if (Teclado.Mantenida(KeyCode.D) || Teclado.Mantenida(KeyCode.RightArrow)) x += 1f;
        if (Teclado.Mantenida(KeyCode.A) || Teclado.Mantenida(KeyCode.LeftArrow)) x -= 1f;
        direccionJugador = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
    }

    void FixedUpdate()
    {
        Vector3 direccion;
        moviendose = false;
        if (controladoPorJugador)
        {
            direccion = direccionJugador;
        }
        else
        {
            if (destino == null || Time.time < esperaHasta) return;
            direccion = destino.transform.position - cuerpo.position;
            direccion.y = 0f;
            if (direccion.sqrMagnitude > 1f) direccion.Normalize();
        }

        if (direccion.sqrMagnitude < 0.0001f) return;
        moviendose = true;
        cuerpo.MovePosition(cuerpo.position + direccion * velocidad * Time.fixedDeltaTime);
        Quaternion mirar = Quaternion.LookRotation(new Vector3(direccion.x, 0f, direccion.z));
        cuerpo.MoveRotation(Quaternion.RotateTowards(cuerpo.rotation, mirar, velocidadGiro * Time.fixedDeltaTime));
    }

    void OnTriggerEnter(Collider other)
    {
        Objetivo objetivo = other.GetComponentInParent<Objetivo>();
        if (objetivo == null) return;
        // En modo automático solo cuenta el objetivo hacia el que se dirige
        if (!controladoPorJugador && objetivo != destino) return;

        ReproducirSonido();
        if (arma != null)
        {
            if (golpe != null) StopCoroutine(golpe);
            golpe = StartCoroutine(Blandir());
        }
        Atacar();
        objetivo.Alcanzado(this);
        if (ObjetivoAlcanzado != null) ObjetivoAlcanzado(this, objetivo);

        if (!controladoPorJugador)
        {
            esperaHasta = Time.time + pausaEnObjetivo;
            ElegirSiguienteObjetivo();
        }
    }

    /// <summary>Ejercicio 1: reproducir el AudioClip con el AudioSource del guerrero.</summary>
    public void ReproducirSonido()
    {
        if (sonidoAlcanzar == null)
        {
            Debug.LogWarning(name + ": no hay AudioClip asignado para reproducir.");
            return;
        }
        fuenteAudio.pitch = 1f + UnityEngine.Random.Range(-variacionTono, variacionTono);
        fuenteAudio.PlayOneShot(sonidoAlcanzar, volumen);
    }

    void ElegirSiguienteObjetivo()
    {
        if (objetivos == null || objetivos.Length == 0) return;
        if (objetivos.Length == 1) { destino = objetivos[0]; return; }
        Objetivo nuevo;
        do { nuevo = objetivos[UnityEngine.Random.Range(0, objetivos.Length)]; }
        while (nuevo == destino);
        destino = nuevo;
    }

    // --- Animaciones del modelo (Animator sin parámetros: se cambia de estado por nombre) ---
    void ActualizarAnimacion()
    {
        if (animador == null || Time.time < atacandoHasta) return;
        CambiarEstado(moviendose ? estadoAndando : estadoParado, 0.15f);
    }

    void Atacar()
    {
        if (animador == null) return;
        estadoAnimActual = 0;               // forzar el cambio aunque ya estuviera atacando
        if (CambiarEstado(estadoAtaque, 0.05f)) atacandoHasta = Time.time + duracionAtaque;
    }

    bool CambiarEstado(string nombre, float transicion)
    {
        int hash = BuscarEstado(nombre);
        if (hash == 0) return false;
        if (hash == estadoAnimActual) return true;
        animador.CrossFadeInFixedTime(hash, transicion, 0);
        estadoAnimActual = hash;
        return true;
    }

    int BuscarEstado(string nombre)
    {
        string[] variantes = { nombre, nombre.ToLowerInvariant(), char.ToUpperInvariant(nombre[0]) + nombre.Substring(1).ToLowerInvariant() };
        foreach (string v in variantes)
        {
            int h = Animator.StringToHash(v);
            if (animador.HasState(0, h)) return h;
        }
        return 0;
    }

    IEnumerator Blandir()
    {
        const float duracion = 0.3f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float angulo = Mathf.Sin(Mathf.Clamp01(t / duracion) * Mathf.PI) * 110f;
            arma.localRotation = rotacionArmaReposo * Quaternion.Euler(angulo, 0f, 0f);
            yield return null;
        }
        arma.localRotation = rotacionArmaReposo;
    }
}
