using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// HUD de la escena de los guerreros. Se suscribe al evento Guerrero.ObjetivoAlcanzado
/// y muestra en pantalla los últimos objetivos alcanzados y los controles.
/// La tecla M silencia / reactiva la música de fondo.
/// </summary>
public class PanelGuerreros : MonoBehaviour
{
    public AudioSource musicaFondo;
    public Objetivo[] objetivos;
    public int maxMensajes = 6;

    readonly Queue<string> mensajes = new Queue<string>();
    GUIStyle estilo;

    void OnEnable() { Guerrero.ObjetivoAlcanzado += AlAlcanzar; }
    void OnDisable() { Guerrero.ObjetivoAlcanzado -= AlAlcanzar; }

    void AlAlcanzar(Guerrero guerrero, Objetivo objetivo)
    {
        string texto = string.Format("{0:0.0}s  {1} → {2}", Time.time, guerrero.name, objetivo.name);
        Debug.Log("[Guerreros] " + texto);
        mensajes.Enqueue(texto);
        while (mensajes.Count > maxMensajes) mensajes.Dequeue();
    }

    void Update()
    {
        if (musicaFondo != null && Teclado.Pulsada(KeyCode.M)) musicaFondo.mute = !musicaFondo.mute;
    }

    void OnGUI()
    {
        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label);
            estilo.fontSize = 14;
            estilo.normal.textColor = Color.white;
        }
        GUILayout.BeginArea(new Rect(10, 10, 380, 330), GUI.skin.box);
        GUILayout.Label("<b>Ejercicio 1 · Sonido al alcanzar objetivos</b>", Rich());
        GUILayout.Label("Jugador (dorado): WASD / flechas", estilo);
        GUILayout.Label("M: silenciar / activar música" + (musicaFondo != null && musicaFondo.mute ? "  (silenciada)" : ""), estilo);
        GUILayout.Space(6);
        if (objetivos != null)
            foreach (Objetivo o in objetivos)
                if (o != null) GUILayout.Label(o.name + ": " + o.VecesAlcanzado + " veces", estilo);
        GUILayout.Space(6);
        foreach (string m in mensajes) GUILayout.Label(m, estilo);
        GUILayout.EndArea();
    }

    GUIStyle Rich()
    {
        GUIStyle s = new GUIStyle(estilo);
        s.richText = true;
        s.fontSize = 15;
        return s;
    }
}
