using UnityEngine;

// Moverse por el escenario: flechas arriba/abajo para andar, izquierda/derecha para girar
// y Re Pág / Av Pág para subir y bajar (no se usa WASD porque S y P son teclas de la cámara).
public class CamaraLibre : MonoBehaviour
{
    public float velocidad = 6f;
    public float velocidadGiro = 70f;

    void Update()
    {
        float avance = Eje(KeyCode.UpArrow, KeyCode.DownArrow);
        float giro = Eje(KeyCode.RightArrow, KeyCode.LeftArrow);
        float subir = Eje(KeyCode.PageUp, KeyCode.PageDown);

        Vector3 adelante = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        transform.position += (adelante * avance + Vector3.up * subir) * velocidad * Time.deltaTime;
        transform.Rotate(0f, giro * velocidadGiro * Time.deltaTime, 0f, Space.World);
    }

    static float Eje(KeyCode positiva, KeyCode negativa) =>
        (Input.GetKey(positiva) ? 1f : 0f) - (Input.GetKey(negativa) ? 1f : 0f);
}
