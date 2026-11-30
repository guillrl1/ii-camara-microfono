using UnityEngine;

// HUD de la escena de la pantalla: controles, estado del micrófono (con vúmetro) y de la cámara.
public class PanelPantalla : MonoBehaviour
{
    public Recorder recorder;
    public TV tv;

    void OnGUI()
    {
        GUI.skin.label.fontSize = 14;
        GUILayout.BeginArea(new Rect(10, 10, 420, 370), GUI.skin.box);

        GUILayout.Label("Micrófono (ejercicio 2): " + recorder.Dispositivo);
        GUILayout.Label("Estado: " + recorder.Estado);
        Rect barra = GUILayoutUtility.GetRect(380, 12);
        GUI.color = Color.Lerp(Color.green, Color.red, recorder.NivelEntrada);
        GUI.DrawTexture(new Rect(barra.x, barra.y, barra.width * recorder.NivelEntrada, barra.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUILayout.Label("R: reproducir · T: parar micro · G: grabar · N: cambiar micro");

        GUILayout.Space(8);
        GUILayout.Label("Cámara (ejercicios 3-5): " + tv.NombreCamara);
        GUILayout.Label("Estado: " + tv.Estado);
        GUILayout.Label("Fotogramas en memoria: " + tv.capturas.Count);
        if (tv.UltimaRuta != null) GUILayout.Label("Última: " + tv.UltimaRuta);
        GUILayout.Label("S: encender · Espacio: pausa · P: parar · X: foto · C: cambiar");

        GUILayout.Space(8);
        GUILayout.Label("Moverse: flechas · Re Pág / Av Pág: subir / bajar");
        GUILayout.EndArea();
    }
}
