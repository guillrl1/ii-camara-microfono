using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Lectura de teclado compatible con los dos sistemas de entrada de Unity.
/// Usa el Input Manager clásico (Input.GetKey / Input.GetKeyDown, como en el guion).
/// Si el proyecto tiene activado SOLO el nuevo Input System, Input.GetKey lanza
/// InvalidOperationException; en ese caso se pasa automáticamente a leer el teclado
/// del Input System por reflexión (así el proyecto compila aunque el paquete no esté).
/// </summary>
public static class Teclado
{
    static bool usarInputClasico = true;

    /// <summary>True solo en el frame en que se pulsa la tecla (equivale a Input.GetKeyDown).</summary>
    public static bool Pulsada(KeyCode tecla)
    {
        if (usarInputClasico)
        {
            try { return Input.GetKeyDown(tecla); }
            catch (InvalidOperationException) { CambiarANuevoInput(); }
        }
        return LeerNuevoInput(tecla, true);
    }

    /// <summary>True mientras la tecla está pulsada (equivale a Input.GetKey).</summary>
    public static bool Mantenida(KeyCode tecla)
    {
        if (usarInputClasico)
        {
            try { return Input.GetKey(tecla); }
            catch (InvalidOperationException) { CambiarANuevoInput(); }
        }
        return LeerNuevoInput(tecla, false);
    }

    // ---------------------------------------------------------------------
    // Soporte para el nuevo Input System (por reflexión)
    // ---------------------------------------------------------------------
    static Type tipoTeclado, tipoKey;
    static PropertyInfo propCurrent, propIndexador, propPulsadaEsteFrame, propPulsada;
    static readonly Dictionary<KeyCode, object> cacheTeclas = new Dictionary<KeyCode, object>();

    static void CambiarANuevoInput()
    {
        usarInputClasico = false;
        tipoTeclado = Type.GetType("UnityEngine.InputSystem.Keyboard, Unity.InputSystem");
        tipoKey = Type.GetType("UnityEngine.InputSystem.Key, Unity.InputSystem");
        if (tipoTeclado == null || tipoKey == null)
        {
            Debug.LogError("[Teclado] El Input Manager clásico está desactivado y no se encuentra el paquete Input System. " +
                           "Ve a Edit > Project Settings > Player > Active Input Handling y elige 'Both' o 'Input Manager (Old)'.");
            return;
        }
        propCurrent = tipoTeclado.GetProperty("current", BindingFlags.Public | BindingFlags.Static);
        propIndexador = tipoTeclado.GetProperty("Item", new[] { tipoKey });
        Debug.Log("[Teclado] Usando el nuevo Input System para leer el teclado.");
    }

    static bool LeerNuevoInput(KeyCode tecla, bool soloEsteFrame)
    {
        if (propCurrent == null || propIndexador == null) return false;
        object teclado = propCurrent.GetValue(null, null);
        if (teclado == null) return false;

        object key;
        if (!cacheTeclas.TryGetValue(tecla, out key))
        {
            key = ConvertirTecla(tecla);
            cacheTeclas[tecla] = key;
        }
        if (key == null) return false;

        object control = propIndexador.GetValue(teclado, new[] { key });
        if (control == null) return false;
        if (propPulsadaEsteFrame == null)
        {
            Type t = control.GetType();
            propPulsadaEsteFrame = t.GetProperty("wasPressedThisFrame");
            propPulsada = t.GetProperty("isPressed");
        }
        PropertyInfo p = soloEsteFrame ? propPulsadaEsteFrame : propPulsada;
        return p != null && (bool)p.GetValue(control, null);
    }

    static object ConvertirTecla(KeyCode tecla)
    {
        string nombre = tecla.ToString();
        if (nombre.StartsWith("Alpha")) nombre = "Digit" + nombre.Substring(5);
        else if (tecla == KeyCode.Return) nombre = "Enter";
        else if (tecla == KeyCode.KeypadEnter) nombre = "NumpadEnter";
        try { return Enum.Parse(tipoKey, nombre, true); }
        catch (ArgumentException)
        {
            Debug.LogWarning("[Teclado] Tecla no soportada en el nuevo Input System: " + tecla);
            return null;
        }
    }
}
