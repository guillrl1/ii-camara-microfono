using UnityEngine;

/// <summary>
/// Movimiento sencillo por el espacio abierto con el teclado:
/// flechas para andar (arriba/abajo) y girar (izquierda/derecha),
/// Re Pág / Av Pág para subir y bajar. Se usan flechas para no chocar con las teclas S, P, X, R, T, G.
/// </summary>
public class CamaraLibre : MonoBehaviour
{
    public float velocidad = 6f;
    public float velocidadGiro = 70f;
    public float alturaMinima = 0.5f;

    void Update()
    {
        float avance = 0f, giro = 0f, subir = 0f;
        if (Teclado.Mantenida(KeyCode.UpArrow)) avance += 1f;
        if (Teclado.Mantenida(KeyCode.DownArrow)) avance -= 1f;
        if (Teclado.Mantenida(KeyCode.RightArrow)) giro += 1f;
        if (Teclado.Mantenida(KeyCode.LeftArrow)) giro -= 1f;
        if (Teclado.Mantenida(KeyCode.PageUp)) subir += 1f;
        if (Teclado.Mantenida(KeyCode.PageDown)) subir -= 1f;

        Vector3 adelante = transform.forward;
        adelante.y = 0f;
        adelante.Normalize();
        Vector3 pos = transform.position + (adelante * avance + Vector3.up * subir) * velocidad * Time.deltaTime;
        pos.y = Mathf.Max(alturaMinima, pos.y);
        transform.position = pos;
        transform.Rotate(0f, giro * velocidadGiro * Time.deltaTime, 0f, Space.World);
    }
}
