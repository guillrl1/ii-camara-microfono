using System;
using UnityEngine;

// Ejercicio 1: el guerrero va de un objetivo a otro (o lo mueve el jugador con WASD/flechas)
// y, al alcanzar uno, reproduce su sonido con el AudioSource y lanza un evento.
[RequireComponent(typeof(AudioSource), typeof(Rigidbody))]
public class Guerrero : MonoBehaviour
{
    public static event Action<Guerrero, Objetivo> ObjetivoAlcanzado;

    public bool controladoPorJugador;
    public float velocidad = 3f;
    public Objetivo[] objetivos;
    public AudioClip sonidoAlcanzar;   // asset de Assets/Audio arrastrado desde el editor

    AudioSource fuenteAudio;
    Rigidbody cuerpo;
    Animator animador;
    Objetivo destino;
    Vector3 direccion;
    float atacandoHasta;
    string estadoActual;

    void Start()
    {
        fuenteAudio = GetComponent<AudioSource>();
        cuerpo = GetComponent<Rigidbody>();
        cuerpo.isKinematic = true;   // lo movemos nosotros; los triggers siguen funcionando
        animador = GetComponentInChildren<Animator>();
        animador.applyRootMotion = false;
        SiguienteObjetivo();
    }

    void Update()
    {
        if (controladoPorJugador)
            direccion = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
        else if (Time.time > atacandoHasta)
            direccion = Vector3.ProjectOnPlane(destino.transform.position - transform.position, Vector3.up).normalized;
        else
            direccion = Vector3.zero;

        if (Time.time > atacandoHasta) Animar(direccion == Vector3.zero ? "Idle" : "Walk");
    }

    void FixedUpdate()
    {
        if (direccion == Vector3.zero) return;
        cuerpo.MovePosition(cuerpo.position + direccion * velocidad * Time.fixedDeltaTime);
        cuerpo.MoveRotation(Quaternion.RotateTowards(cuerpo.rotation, Quaternion.LookRotation(direccion), 540f * Time.fixedDeltaTime));
    }

    void OnTriggerEnter(Collider other)
    {
        Objetivo objetivo = other.GetComponent<Objetivo>();
        if (objetivo == null || (!controladoPorJugador && objetivo != destino)) return;

        fuenteAudio.PlayOneShot(sonidoAlcanzar);   // sonido al alcanzar el objetivo
        objetivo.Alcanzado();
        ObjetivoAlcanzado?.Invoke(this, objetivo);

        estadoActual = null;
        Animar("Attack01");
        atacandoHasta = Time.time + 0.8f;
        SiguienteObjetivo();
    }

    void SiguienteObjetivo()
    {
        if (controladoPorJugador) return;
        Objetivo anterior = destino;
        do destino = objetivos[UnityEngine.Random.Range(0, objetivos.Length)];
        while (destino == anterior && objetivos.Length > 1);
    }

    // El Animator de los modelos Mini Legion no tiene parámetros: se cambia de estado por nombre.
    // El Footman usa "Walk" y el Lich "walk", por eso se prueba también en minúsculas.
    void Animar(string estado)
    {
        if (estado == estadoActual) return;
        estadoActual = estado;
        if (!animador.HasState(0, Animator.StringToHash(estado))) estado = estado.ToLower();
        animador.CrossFadeInFixedTime(estado, 0.15f);
    }
}
