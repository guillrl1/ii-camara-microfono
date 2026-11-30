using System.Collections.Generic;
using UnityEngine;

// HUD del ejercicio 1: se suscribe al evento Guerrero.ObjetivoAlcanzado. M silencia la música.
public class PanelGuerreros : MonoBehaviour
{
    public AudioSource musicaFondo;
    public Objetivo[] objetivos;

    readonly List<string> mensajes = new List<string>();

    void OnEnable() => Guerrero.ObjetivoAlcanzado += AlAlcanzar;
    void OnDisable() => Guerrero.ObjetivoAlcanzado -= AlAlcanzar;

    void AlAlcanzar(Guerrero guerrero, Objetivo objetivo)
    {
        string texto = guerrero.name + " → " + objetivo.name;
        Debug.Log("[Guerreros] " + texto);
        mensajes.Add(texto);
        if (mensajes.Count > 6) mensajes.RemoveAt(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) musicaFondo.mute = !musicaFondo.mute;
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 14;
        GUILayout.BeginArea(new Rect(10, 10, 380, 330), GUI.skin.box);
        GUILayout.Label("Ejercicio 1 · Sonido al alcanzar objetivos");
        GUILayout.Label("Jugador (aro dorado): WASD / flechas · M: música");
        foreach (Objetivo o in objetivos) GUILayout.Label(o.name + ": " + o.VecesAlcanzado + " veces");
        foreach (string m in mensajes) GUILayout.Label(m);
        GUILayout.EndArea();
    }
}
