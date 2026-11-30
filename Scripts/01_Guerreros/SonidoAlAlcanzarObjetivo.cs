using UnityEngine;

// Versión genérica del ejercicio 1 para añadir a cualquier guerrero (por ejemplo, los de la P04):
// reproduce el clip al tocar un objeto con la etiqueta indicada o con el componente Objetivo.
[RequireComponent(typeof(AudioSource))]
public class SonidoAlAlcanzarObjetivo : MonoBehaviour
{
    public AudioClip sonido;
    public string etiquetaObjetivo = "Objetivo";

    void OnTriggerEnter(Collider other) => Comprobar(other.gameObject);
    void OnCollisionEnter(Collision collision) => Comprobar(collision.gameObject);

    void Comprobar(GameObject otro)
    {
        if (otro.tag == etiquetaObjetivo || otro.GetComponent<Objetivo>() != null)
            GetComponent<AudioSource>().PlayOneShot(sonido);
    }
}
