using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Genera las dos escenas de la práctica (Assets/Scenes) la primera vez que se abre el proyecto.
// Se pueden volver a generar desde el menú Práctica > Reconstruir escenas.
[InitializeOnLoad]
public static class ConstructorEscenas
{
    const string EscenaGuerreros = "Assets/Scenes/Guerreros.unity";
    const string EscenaPantalla = "Assets/Scenes/PantallaCamaraMicro.unity";
    const string Footman = "Assets/Mini Legion Footman PBR HP Polyart/Prefabs/FootmanHP.prefab";
    const string Lich = "Assets/Mini Legion Lich PBR HP Polyart/Prefabs/FreeLichHP.prefab";

    static ConstructorEscenas()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(EscenaGuerreros) || !File.Exists(EscenaPantalla)) Construir();
        };
    }

    [MenuItem("Práctica/Reconstruir escenas")]
    static void Construir()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Materiales")) AssetDatabase.CreateFolder("Assets", "Materiales");
        ConstruirGuerreros();
        ConstruirPantalla();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(EscenaPantalla, true), new EditorBuildSettingsScene(EscenaGuerreros, true) };
        EditorSceneManager.OpenScene(EscenaGuerreros);
    }

    // ---------------- Ejercicio 1: guerreros y estandartes ----------------
    static void ConstruirGuerreros()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 15f, -19.5f), Quaternion.Euler(45f, 0f, 0f));

        Pieza(PrimitiveType.Plane, "Suelo", null, Vector3.zero, new Vector3(4f, 1f, 4f), Mat("Cesped", new Color(0.32f, 0.52f, 0.25f)));
        Pieza(PrimitiveType.Cylinder, "Plaza", null, new Vector3(0f, 0.01f, 0f), new Vector3(30f, 0.01f, 30f), Mat("Tierra", new Color(0.45f, 0.36f, 0.25f)));
        System.Random rnd = new System.Random(7);
        for (int i = 0; i < 14; i++)
            Roca(EnCirculo(rnd, 17f, 19f), 0.8f + (float)rnd.NextDouble() * 1.4f);

        string[] nombres = { "Estandarte Norte", "Estandarte Este", "Estandarte Sur", "Estandarte Oeste" };
        Vector3[] posiciones = { new Vector3(0f, 0f, 11f), new Vector3(12f, 0f, 0f), new Vector3(0f, 0f, -11f), new Vector3(-12f, 0f, 0f) };
        Color[] colores = { new Color(0.85f, 0.15f, 0.15f), new Color(0.15f, 0.45f, 0.9f), new Color(0.95f, 0.8f, 0.15f), new Color(0.6f, 0.2f, 0.8f) };
        Objetivo[] objetivos = new Objetivo[4];
        for (int i = 0; i < 4; i++)
        {
            GameObject o = new GameObject(nombres[i]);
            o.transform.position = posiciones[i];
            SphereCollider zona = o.AddComponent<SphereCollider>();
            zona.isTrigger = true;
            zona.radius = 1.6f;
            zona.center = Vector3.up;
            Pieza(PrimitiveType.Cylinder, "Base", o.transform, new Vector3(0f, 0.08f, 0f), new Vector3(1.4f, 0.08f, 1.4f), Mat("Piedra", Color.gray));
            Pieza(PrimitiveType.Cylinder, "Mastil", o.transform, new Vector3(0f, 1.6f, 0f), new Vector3(0.15f, 1.6f, 0.15f), Mat("Madera", new Color(0.4f, 0.26f, 0.13f)));
            objetivos[i] = o.AddComponent<Objetivo>();
            objetivos[i].bandera = Pieza(PrimitiveType.Cube, "Bandera", o.transform, new Vector3(0.65f, 2.6f, 0f), new Vector3(1.2f, 0.8f, 0.05f), Mat("Bandera_" + i, colores[i])).GetComponent<Renderer>();
        }

        AudioClip espada = Clip("espada"), katana = Clip("katana");
        CrearGuerrero("Soldado Rojo", new Vector3(-3f, 0f, 3f), new Color(0.8f, 0.15f, 0.15f), Footman, espada, 3.2f, false, objetivos);
        CrearGuerrero("Soldado Azul", new Vector3(3f, 0f, 3f), new Color(0.15f, 0.35f, 0.85f), Footman, espada, 2.8f, false, objetivos);
        CrearGuerrero("Lich Morado", new Vector3(-3f, 0f, -3f), new Color(0.55f, 0.2f, 0.75f), Lich, katana, 3.0f, false, objetivos);
        CrearGuerrero("Lich Verde", new Vector3(3f, 0f, -3f), new Color(0.15f, 0.6f, 0.25f), Lich, katana, 2.6f, false, objetivos);
        CrearGuerrero("Jugador", Vector3.zero, new Color(1f, 0.8f, 0.2f), Footman, espada, 4.5f, true, objetivos);

        AudioSource musica = new GameObject("Musica de fondo").AddComponent<AudioSource>();
        musica.clip = Clip("musica_cuerno_vikingo");
        musica.loop = true;
        musica.volume = 0.3f;

        PanelGuerreros hud = new GameObject("HUD").AddComponent<PanelGuerreros>();
        hud.musicaFondo = musica;
        hud.objetivos = objetivos;
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), EscenaGuerreros);
    }

    static void CrearGuerrero(string nombre, Vector3 pos, Color color, string prefab, AudioClip sonido, float velocidad, bool jugador, Objetivo[] objetivos)
    {
        GameObject g = new GameObject(nombre);
        g.transform.position = pos;
        CapsuleCollider col = g.AddComponent<CapsuleCollider>();
        col.center = Vector3.up;
        col.height = 2f;
        col.radius = 0.45f;
        g.AddComponent<Rigidbody>().isKinematic = true;
        g.AddComponent<AudioSource>();

        GameObject modelo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), g.transform);
        modelo.transform.localScale = Vector3.one * 1.7f;
        Pieza(PrimitiveType.Cylinder, "Aro", g.transform, new Vector3(0f, 0.02f, 0f), new Vector3(1.3f, 0.01f, 1.3f), Mat("Guerrero_" + nombre.Replace(" ", ""), color));

        Guerrero guerrero = g.AddComponent<Guerrero>();
        guerrero.controladoPorJugador = jugador;
        guerrero.velocidad = velocidad;
        guerrero.objetivos = objetivos;
        guerrero.sonidoAlcanzar = sonido;
    }

    // ---------------- Ejercicios 2-5: espacio abierto con pantalla y altavoces ----------------
    static void ConstruirPantalla()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        Camera cam = Camera.main;
        cam.transform.SetPositionAndRotation(new Vector3(0f, 3.2f, -15f), Quaternion.Euler(4f, 0f, 0f));
        cam.farClipPlane = 400f;
        cam.gameObject.AddComponent<CamaraLibre>();

        Pieza(PrimitiveType.Plane, "Suelo", null, Vector3.zero, new Vector3(25f, 1f, 25f), Mat("Cesped", new Color(0.32f, 0.52f, 0.25f)));
        System.Random rnd = new System.Random(42);
        for (int i = 0; i < 70; i++)
        {
            Vector3 p = EnCirculo(rnd, 22f, 102f);
            if (p.z < 0f && Mathf.Abs(p.x) < 10f) continue;   // dejar libre la vista hacia la pantalla
            float alto = 2.5f + (float)rnd.NextDouble() * 3f, copa = 2f + (float)rnd.NextDouble() * 2f;
            Pieza(PrimitiveType.Cylinder, "Tronco", null, p + Vector3.up * alto / 2f, new Vector3(0.4f, alto / 2f, 0.4f), Mat("Madera", new Color(0.4f, 0.26f, 0.13f)));
            Pieza(PrimitiveType.Sphere, "Copa", null, p + Vector3.up * (alto + copa * 0.35f), Vector3.one * copa, Mat("Hojas", new Color(0.18f, 0.42f, 0.17f)));
        }
        for (int i = 0; i < 20; i++)
            Roca(EnCirculo(rnd, 15f, 75f), 0.6f + (float)rnd.NextDouble() * 1.8f);

        Material carcasa = Mat("Carcasa", new Color(0.09f, 0.09f, 0.1f));
        Material metal = Mat("Metal", new Color(0.35f, 0.36f, 0.38f));
        Color apagada = new Color(0.04f, 0.05f, 0.08f);

        // Pantalla central y pantalla pequeña con la última foto
        Pieza(PrimitiveType.Cube, "Pata Izq", null, new Vector3(-3f, 1.1f, 0.3f), new Vector3(0.35f, 2.2f, 0.35f), metal);
        Pieza(PrimitiveType.Cube, "Pata Der", null, new Vector3(3f, 1.1f, 0.3f), new Vector3(0.35f, 2.2f, 0.35f), metal);
        Pieza(PrimitiveType.Cube, "Marco", null, new Vector3(0f, 5.1f, 0.2f), new Vector3(10.3f, 5.9f, 0.3f), carcasa);
        TV tv = Pieza(PrimitiveType.Quad, "PantallaTV", null, new Vector3(0f, 5.1f, 0.03f), new Vector3(9.6f, 5.4f, 1f), Mat("PantallaTV", apagada, true)).AddComponent<TV>();
        Pieza(PrimitiveType.Cube, "Marco Foto", null, new Vector3(0f, 9.1f, 0.2f), new Vector3(3.6f, 2.2f, 0.25f), carcasa);
        Pieza(PrimitiveType.Cube, "Soporte Foto", null, new Vector3(0f, 8.2f, 0.25f), new Vector3(0.25f, 0.6f, 0.2f), metal);
        tv.pantallaUltimaFoto = Pieza(PrimitiveType.Quad, "UltimaFoto", null, new Vector3(0f, 9.1f, 0.05f), new Vector3(3.2f, 1.8f, 1f), Mat("UltimaFoto", apagada, true)).GetComponent<Renderer>();

        Recorder recorder = new GameObject("Sistema de audio").AddComponent<Recorder>();
        recorder.altavoces = new[] { CrearAltavoz("Altavoz Izquierdo", -7f, carcasa), CrearAltavoz("Altavoz Derecho", 7f, carcasa) };

        PanelPantalla hud = new GameObject("HUD").AddComponent<PanelPantalla>();
        hud.recorder = recorder;
        hud.tv = tv;
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), EscenaPantalla);
    }

    static AudioSource CrearAltavoz(string nombre, float x, Material carcasa)
    {
        GameObject a = new GameObject(nombre);
        a.transform.position = new Vector3(x, 0f, 0f);
        Material membrana = Mat("Membrana", new Color(0.2f, 0.2f, 0.22f));
        Pieza(PrimitiveType.Cube, "Caja", a.transform, new Vector3(0f, 1.9f, 0f), new Vector3(1.9f, 3.8f, 1.4f), carcasa);
        GameObject woofer = Pieza(PrimitiveType.Cylinder, "Woofer", a.transform, new Vector3(0f, 1.35f, -0.72f), new Vector3(1.35f, 0.06f, 1.35f), membrana);
        GameObject tweeter = Pieza(PrimitiveType.Cylinder, "Tweeter", a.transform, new Vector3(0f, 3f, -0.72f), new Vector3(0.6f, 0.06f, 0.6f), membrana);
        woofer.transform.localRotation = tweeter.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        AudioSource fuente = a.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0.8f;
        fuente.minDistance = 10f;
        a.AddComponent<Altavoz>().cono = woofer.transform;
        return fuente;
    }

    // ---------------- Utilidades ----------------
    static GameObject Pieza(PrimitiveType tipo, string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static void Roca(Vector3 pos, float s) =>
        Pieza(PrimitiveType.Sphere, "Roca", null, pos + Vector3.up * s * 0.25f, new Vector3(s, s * 0.6f, s * 0.9f), Mat("Piedra", Color.gray));

    static Vector3 EnCirculo(System.Random rnd, float radioMin, float radioMax)
    {
        float angulo = (float)(rnd.NextDouble() * Mathf.PI * 2f), radio = radioMin + (float)rnd.NextDouble() * (radioMax - radioMin);
        return new Vector3(Mathf.Cos(angulo) * radio, 0f, Mathf.Sin(angulo) * radio);
    }

    static Material Mat(string nombre, Color color, bool unlit = false)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            m = new Material(Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, ruta);
        }
        m.color = color;
        m.SetFloat("_Smoothness", 0.15f);
        return m;
    }

    static AudioClip Clip(string nombre) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + nombre + ".mp3");
}
