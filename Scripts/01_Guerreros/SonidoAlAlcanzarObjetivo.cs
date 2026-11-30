using UnityEngine;

/// <summary>
/// Versión genérica del ejercicio 1, para añadir a CUALQUIER guerrero de una escena existente
/// (por ejemplo, la escena de los guerreros de prácticas anteriores).
///
/// Uso:
///  1. Añade este componente al guerrero (añade también un AudioSource automáticamente).
///  2. Arrastra uno de los clips de Assets/Audio al campo "Sonido".
///  3. Marca los objetivos con la etiqueta indicada en "Etiqueta Objetivo" o añádeles el componente Objetivo.
///  4. Para que salten OnTriggerEnter/OnCollisionEnter, uno de los dos objetos necesita un Rigidbody
///     (o un CharacterController en el guerrero) y ambos un Collider.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SonidoAlAlcanzarObjetivo : MonoBehaviour
{
    public AudioClip sonido;
    [Range(0f, 1f)] public float volumen = 1f;
    [Tooltip("Etiqueta de los objetivos. Vacío = solo objetos con el componente Objetivo.")]
    public string etiquetaObjetivo = "Objetivo";
    [Tooltip("Tiempo mínimo entre dos reproducciones, para evitar repeticiones al rozar el objetivo.")]
    public float enfriamiento = 0.25f;

    AudioSource fuenteAudio;
    float ultimaVez = -10f;

    void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        if (sonido == null) sonido = fuenteAudio.clip;
    }

    void OnTriggerEnter(Collider other) { Comprobar(other.gameObject); }
    void OnCollisionEnter(Collision collision) { Comprobar(collision.gameObject); }
    void OnControllerColliderHit(ControllerColliderHit hit) { Comprobar(hit.gameObject); }

    void Comprobar(GameObject otro)
    {
        if (!EsObjetivo(otro) || Time.time - ultimaVez < enfriamiento) return;
        ultimaVez = Time.time;
        if (sonido != null) fuenteAudio.PlayOneShot(sonido, volumen);
        else Debug.LogWarning(name + ": asigna un AudioClip en SonidoAlAlcanzarObjetivo.");
    }

    bool EsObjetivo(GameObject otro)
    {
        if (otro.GetComponentInParent<Objetivo>() != null) return true;
        // Comparación por cadena: no da error si la etiqueta no existe en el proyecto
        return !string.IsNullOrEmpty(etiquetaObjetivo) && otro.tag == etiquetaObjetivo;
    }
}
