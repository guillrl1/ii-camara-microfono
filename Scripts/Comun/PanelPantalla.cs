using UnityEngine;

/// <summary>HUD de la escena de la pantalla: controles, estado del micrófono, vúmetro y cámara.</summary>
public class PanelPantalla : MonoBehaviour
{
    public Recorder recorder;
    public TV tv;

    GUIStyle estilo, titulo;
    Texture2D blanco;

    void OnGUI()
    {
        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label) { fontSize = 14 };
            estilo.normal.textColor = Color.white;
            titulo = new GUIStyle(estilo) { fontSize = 15, fontStyle = FontStyle.Bold };
            blanco = Texture2D.whiteTexture;
        }

        GUILayout.BeginArea(new Rect(10, 10, 420, 370), GUI.skin.box);

        GUILayout.Label("Micrófono (ejercicio 2)", titulo);
        if (recorder != null)
        {
            GUILayout.Label("Dispositivo: " + recorder.NombreDispositivo, estilo);
            GUILayout.Label("Estado: " + recorder.Estado, estilo);
            Rect barra = GUILayoutUtility.GetRect(380, 12);
            GUI.color = new Color(0.2f, 0.2f, 0.2f);
            GUI.DrawTexture(barra, blanco);
            GUI.color = Color.Lerp(Color.green, Color.red, recorder.NivelEntrada);
            GUI.DrawTexture(new Rect(barra.x, barra.y, barra.width * recorder.NivelEntrada, barra.height), blanco);
            GUI.color = Color.white;
            GUILayout.Label("R: reproducir · T: parar micro · G: grabar · N: cambiar micro", estilo);
        }

        GUILayout.Space(8);
        GUILayout.Label("Cámara (ejercicios 3-5)", titulo);
        if (tv != null)
        {
            GUILayout.Label("Cámara: " + tv.NombreCamara, estilo);
            GUILayout.Label("Estado: " + tv.Estado, estilo);
            GUILayout.Label("Fotogramas en memoria: " + tv.capturas.Count, estilo);
            if (!string.IsNullOrEmpty(tv.UltimaRuta)) GUILayout.Label("Última: " + tv.UltimaRuta, estilo);
            GUILayout.Label("S: encender · Espacio: pausa · P: parar · X: foto · C: cambiar", estilo);
        }

        GUILayout.Space(8);
        GUILayout.Label("Moverse: flechas · Re Pág / Av Pág: subir / bajar", estilo);
        GUILayout.EndArea();
    }
}
