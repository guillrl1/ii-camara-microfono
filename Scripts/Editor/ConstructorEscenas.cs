using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Construye las escenas de la práctica a partir de primitivas:
///  - Assets/Scenes/Guerreros.unity          (ejercicio 1)
///  - Assets/Scenes/PantallaCamaraMicro.unity (ejercicios 2-5)
/// Se ejecuta solo la primera vez que se abre el proyecto (si las escenas no existen)
/// y se puede relanzar desde el menú  Práctica > Reconstruir escenas.
/// </summary>
[InitializeOnLoad]
public static class ConstructorEscenas
{
    const string CarpetaEscenas = "Assets/Scenes";
    const string CarpetaMateriales = "Assets/Materiales";
    const string RutaGuerreros = CarpetaEscenas + "/Guerreros.unity";
    const string RutaPantalla = CarpetaEscenas + "/PantallaCamaraMicro.unity";
    const string ClaveSesion = "PracticaCamaraMicro.EscenasComprobadas";

    static ConstructorEscenas()
    {
        EditorApplication.delayCall += ComprobarAlAbrir;
    }

    static void ComprobarAlAbrir()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SessionState.GetBool(ClaveSesion, false)) return;
        SessionState.SetBool(ClaveSesion, true);
        if (File.Exists(RutaGuerreros) && File.Exists(RutaPantalla)) return;
        ConstruirTodo();
    }

    [MenuItem("Práctica/Reconstruir escenas")]
    static void ReconstruirDesdeMenu()
    {
        if (!EditorUtility.DisplayDialog("Reconstruir escenas",
                "Se volverán a generar Guerreros.unity y PantallaCamaraMicro.unity (se perderán los cambios hechos en ellas).",
                "Reconstruir", "Cancelar")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ConstruirTodo();
    }

    [MenuItem("Práctica/Abrir escena Guerreros")]
    static void AbrirGuerreros() { AbrirEscena(RutaGuerreros); }

    [MenuItem("Práctica/Abrir escena Pantalla cámara y micrófono")]
    static void AbrirPantalla() { AbrirEscena(RutaPantalla); }

    [MenuItem("Práctica/Abrir carpeta de capturas")]
    static void AbrirCapturas()
    {
        string carpeta = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Capturas");
        Directory.CreateDirectory(carpeta);
        EditorUtility.RevealInFinder(carpeta);
    }

    static void AbrirEscena(string ruta)
    {
        if (!File.Exists(ruta)) { Debug.LogWarning("No existe " + ruta + ". Usa Práctica > Reconstruir escenas."); return; }
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ruta);
    }

    static void ConstruirTodo()
    {
        CrearCarpeta(CarpetaEscenas);
        CrearCarpeta(CarpetaMateriales);

        ConstruirGuerreros();
        ConstruirPantalla();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(RutaPantalla, true),
            new EditorBuildSettingsScene(RutaGuerreros, true),
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(RutaGuerreros);
        Debug.Log("[Práctica] Escenas creadas en " + CarpetaEscenas + ". Menú 'Práctica' para abrirlas o reconstruirlas.");
    }

    // =====================================================================
    // Ejercicio 1: escena de los guerreros
    // =====================================================================
    static void ConstruirGuerreros()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 15f, -19.5f);
        cam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

        Material cesped = Mat("Cesped", new Color(0.32f, 0.52f, 0.25f));
        Material tierra = Mat("Tierra", new Color(0.45f, 0.36f, 0.25f));
        Material piedra = Mat("Piedra", new Color(0.5f, 0.5f, 0.52f));
        Material madera = Mat("Madera", new Color(0.4f, 0.26f, 0.13f));

        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Suelo";
        suelo.transform.localScale = new Vector3(4f, 1f, 4f);
        Pintar(suelo, cesped);

        Decorado(PrimitiveType.Cylinder, "Plaza", null, new Vector3(0f, 0.01f, 0f), new Vector3(30f, 0.01f, 30f), tierra);

        System.Random rnd = new System.Random(7);
        GameObject rocas = new GameObject("Rocas");
        for (int i = 0; i < 14; i++)
        {
            float ang = (float)(rnd.NextDouble() * Mathf.PI * 2);
            float r = 17f + (float)rnd.NextDouble() * 2f;
            float s = 0.8f + (float)rnd.NextDouble() * 1.4f;
            Decorado(PrimitiveType.Sphere, "Roca", rocas.transform,
                new Vector3(Mathf.Cos(ang) * r, s * 0.25f, Mathf.Sin(ang) * r), new Vector3(s, s * 0.6f, s * 0.9f), piedra);
        }

        // --- Objetivos (estandartes) ---
        AudioClip espada = Clip("Assets/Audio/espada.mp3");
        AudioClip katana = Clip("Assets/Audio/katana.mp3");
        AudioClip musica = Clip("Assets/Audio/musica_cuerno_vikingo.mp3");

        string[] nombres = { "Estandarte Norte", "Estandarte Este", "Estandarte Sur", "Estandarte Oeste" };
        Vector3[] posiciones = { new Vector3(0f, 0f, 11f), new Vector3(12f, 0f, 0f), new Vector3(0f, 0f, -11f), new Vector3(-12f, 0f, 0f) };
        Color[] colores = { new Color(0.85f, 0.15f, 0.15f), new Color(0.15f, 0.45f, 0.9f), new Color(0.95f, 0.8f, 0.15f), new Color(0.6f, 0.2f, 0.8f) };
        Objetivo[] objetivos = new Objetivo[4];
        GameObject grupoObjetivos = new GameObject("Objetivos");
        for (int i = 0; i < 4; i++)
        {
            GameObject o = new GameObject(nombres[i]);
            o.transform.SetParent(grupoObjetivos.transform);
            o.transform.position = posiciones[i];
            SphereCollider zona = o.AddComponent<SphereCollider>();
            zona.isTrigger = true;
            zona.radius = 1.6f;
            zona.center = new Vector3(0f, 1f, 0f);

            Decorado(PrimitiveType.Cylinder, "Base", o.transform, new Vector3(0f, 0.08f, 0f), new Vector3(1.4f, 0.08f, 1.4f), piedra);
            Decorado(PrimitiveType.Cylinder, "Mastil", o.transform, new Vector3(0f, 1.6f, 0f), new Vector3(0.15f, 1.6f, 0.15f), madera);
            GameObject bandera = Decorado(PrimitiveType.Cube, "Bandera", o.transform, new Vector3(0.65f, 2.6f, 0f), new Vector3(1.2f, 0.8f, 0.05f),
                Mat("Bandera_" + i, colores[i]));

            Objetivo obj = o.AddComponent<Objetivo>();
            obj.bandera = bandera.GetComponent<Renderer>();
            objetivos[i] = obj;
        }

        // --- Guerreros ---
        GameObject grupoGuerreros = new GameObject("Guerreros");
        CrearGuerrero("Soldado Rojo", new Vector3(-3f, 0f, 3f), new Color(0.8f, 0.15f, 0.15f), espada, objetivos, false, false, 3.2f, grupoGuerreros.transform);
        CrearGuerrero("Soldado Azul", new Vector3(3f, 0f, 3f), new Color(0.15f, 0.35f, 0.85f), espada, objetivos, false, false, 2.8f, grupoGuerreros.transform);
        CrearGuerrero("Lich Morado", new Vector3(-3f, 0f, -3f), new Color(0.55f, 0.2f, 0.75f), katana, objetivos, true, false, 3.0f, grupoGuerreros.transform);
        CrearGuerrero("Lich Verde", new Vector3(3f, 0f, -3f), new Color(0.15f, 0.6f, 0.25f), katana, objetivos, true, false, 2.6f, grupoGuerreros.transform);
        CrearGuerrero("Jugador", new Vector3(0f, 0f, 0f), new Color(1f, 0.8f, 0.2f), espada, objetivos, false, true, 4.5f, grupoGuerreros.transform);

        // --- Música de fondo ---
        GameObject goMusica = new GameObject("Musica de fondo");
        AudioSource fuenteMusica = goMusica.AddComponent<AudioSource>();
        fuenteMusica.clip = musica;
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = true;
        fuenteMusica.volume = 0.3f;
        fuenteMusica.spatialBlend = 0f;

        // --- HUD ---
        PanelGuerreros panel = new GameObject("HUD").AddComponent<PanelGuerreros>();
        panel.musicaFondo = fuenteMusica;
        panel.objetivos = objetivos;

        EditorSceneManager.SaveScene(escena, RutaGuerreros);
    }

    // Modelos de la escena de los guerreros (P04). Si no están, se usan primitivas.
    const string PrefabSoldado = "Assets/Mini Legion Footman PBR HP Polyart/Prefabs/FootmanHP.prefab";
    const float EscalaModelo = 1.7f;
    const string PrefabLich = "Assets/Mini Legion Lich PBR HP Polyart/Prefabs/FreeLichHP.prefab";

    static void CrearGuerrero(string nombre, Vector3 pos, Color color, AudioClip sonido, Objetivo[] objetivos,
                              bool samurai, bool jugador, float velocidad, Transform padre)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(samurai ? PrefabLich : PrefabSoldado);
        Material matCuerpo = Mat("Guerrero_" + nombre.Replace(" ", ""), color);
        Material piel = Mat("Piel", new Color(0.96f, 0.8f, 0.65f));
        Material acero = Mat("Acero", new Color(0.82f, 0.84f, 0.88f), 0.85f);
        Material oscuro = Mat("Oscuro", new Color(0.15f, 0.12f, 0.1f));
        Material oro = Mat("Oro", new Color(1f, 0.82f, 0.25f), 0.8f);

        GameObject g = new GameObject(nombre);
        g.transform.SetParent(padre);
        g.transform.position = pos;

        CapsuleCollider col = g.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0f, 1f, 0f);
        col.height = 2f;
        col.radius = 0.45f;

        Rigidbody rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        AudioSource fuente = g.AddComponent<AudioSource>();
        fuente.clip = sonido;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0.5f;
        fuente.minDistance = 8f;

        Transform arma = null;
        Animator animador = null;
        if (prefab != null)
        {
            GameObject modelo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            PrefabUtility.UnpackPrefabInstance(modelo, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            modelo.name = "Modelo";
            modelo.transform.SetParent(g.transform, false);
            modelo.transform.localPosition = Vector3.zero;
            modelo.transform.localRotation = Quaternion.identity;
            modelo.transform.localScale = Vector3.one * EscalaModelo;
            foreach (Collider c in modelo.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            animador = modelo.GetComponentInChildren<Animator>();
            // Aro de color bajo los pies para distinguir a cada guerrero
            Decorado(PrimitiveType.Cylinder, "Aro", g.transform, new Vector3(0f, 0.02f, 0f), new Vector3(1.3f, 0.01f, 1.3f), matCuerpo);
        }
        else
        {
            arma = CrearModeloPrimitivas(g.transform, matCuerpo, piel, acero, oscuro, oro, samurai, jugador);
        }

        Guerrero guerrero = g.AddComponent<Guerrero>();
        guerrero.controladoPorJugador = jugador;
        guerrero.velocidad = velocidad;
        guerrero.objetivos = objetivos;
        guerrero.sonidoAlcanzar = sonido;
        guerrero.arma = arma;
        guerrero.animador = animador;
    }

    static Transform CrearModeloPrimitivas(Transform g, Material matCuerpo, Material piel, Material acero, Material oscuro, Material oro,
                                           bool samurai, bool jugador)
    {
        // Cuerpo
        Decorado(PrimitiveType.Capsule, "Cuerpo", g, new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.65f, 0.7f), matCuerpo);
        Decorado(PrimitiveType.Sphere, "Cabeza", g, new Vector3(0f, 1.85f, 0f), Vector3.one * 0.5f, piel);
        Decorado(PrimitiveType.Cube, "Ojos", g, new Vector3(0f, 1.9f, 0.23f), new Vector3(0.28f, 0.06f, 0.04f), oscuro);
        if (jugador)
            Decorado(PrimitiveType.Cylinder, "Corona", g, new Vector3(0f, 2.15f, 0f), new Vector3(0.42f, 0.08f, 0.42f), oro);
        else if (samurai)
            Decorado(PrimitiveType.Cylinder, "Kabuto", g, new Vector3(0f, 2.05f, 0f), new Vector3(0.6f, 0.04f, 0.6f), matCuerpo);
        else
            Decorado(PrimitiveType.Sphere, "Casco", g, new Vector3(0f, 1.95f, 0f), new Vector3(0.55f, 0.4f, 0.55f), acero);

        if (!samurai)
            Decorado(PrimitiveType.Cube, "Escudo", g, new Vector3(-0.48f, 1.05f, 0.15f), new Vector3(0.08f, 0.65f, 0.5f), matCuerpo);

        // Arma: un pivote en la mano que se rota para blandirla
        GameObject brazo = new GameObject("Arma");
        brazo.transform.SetParent(g, false);
        brazo.transform.localPosition = new Vector3(0.5f, 1.15f, 0.15f);
        brazo.transform.localRotation = Quaternion.Euler(-60f, 0f, 0f);
        float largo = samurai ? 1.3f : 1.05f;
        Decorado(PrimitiveType.Cube, "Hoja", brazo.transform, new Vector3(0f, 0f, 0.25f + largo / 2f),
                 new Vector3(samurai ? 0.05f : 0.09f, samurai ? 0.03f : 0.05f, largo), acero);
        Decorado(PrimitiveType.Cube, "Guarda", brazo.transform, new Vector3(0f, 0f, 0.22f),
                 samurai ? new Vector3(0.16f, 0.16f, 0.04f) : new Vector3(0.38f, 0.07f, 0.07f), samurai ? oro : oscuro);
        Decorado(PrimitiveType.Cube, "Empunadura", brazo.transform, new Vector3(0f, 0f, 0.05f), new Vector3(0.06f, 0.06f, 0.3f), oscuro);

        return brazo.transform;
    }

    // =====================================================================
    // Ejercicios 2-5: espacio abierto con pantalla central y altavoces
    // =====================================================================
    static void ConstruirPantalla()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 3.2f, -15f);
        cam.transform.rotation = Quaternion.Euler(4f, 0f, 0f);
        cam.farClipPlane = 400f;
        cam.gameObject.AddComponent<CamaraLibre>();

        Material cesped = Mat("Cesped", new Color(0.32f, 0.52f, 0.25f));
        Material piedra = Mat("Piedra", new Color(0.5f, 0.5f, 0.52f));
        Material madera = Mat("Madera", new Color(0.4f, 0.26f, 0.13f));
        Material hojas = Mat("Hojas", new Color(0.18f, 0.42f, 0.17f));
        Material carcasa = Mat("Carcasa", new Color(0.09f, 0.09f, 0.1f), 0.4f);
        Material metal = Mat("Metal", new Color(0.35f, 0.36f, 0.38f), 0.7f);
        Material membrana = Mat("Membrana", new Color(0.2f, 0.2f, 0.22f));
        Material grada = Mat("Grada", new Color(0.55f, 0.55f, 0.55f));

        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Suelo";
        suelo.transform.localScale = new Vector3(25f, 1f, 25f);
        Pintar(suelo, cesped);

        // Árboles y rocas alrededor (espacio abierto)
        System.Random rnd = new System.Random(42);
        GameObject entorno = new GameObject("Entorno");
        for (int i = 0; i < 70; i++)
        {
            float ang = (float)(rnd.NextDouble() * Mathf.PI * 2);
            float r = 22f + (float)rnd.NextDouble() * 80f;
            Vector3 p = new Vector3(Mathf.Cos(ang) * r, 0f, Mathf.Sin(ang) * r);
            if (p.z < 0f && Mathf.Abs(p.x) < 10f) continue;   // dejar libre la vista hacia la pantalla
            float h = 2.5f + (float)rnd.NextDouble() * 3f;
            GameObject arbol = new GameObject("Arbol");
            arbol.transform.SetParent(entorno.transform);
            arbol.transform.position = p;
            Decorado(PrimitiveType.Cylinder, "Tronco", arbol.transform, new Vector3(0f, h / 2f, 0f), new Vector3(0.4f, h / 2f, 0.4f), madera);
            float copa = 2f + (float)rnd.NextDouble() * 2f;
            Decorado(PrimitiveType.Sphere, "Copa", arbol.transform, new Vector3(0f, h + copa * 0.35f, 0f), Vector3.one * copa, hojas);
        }
        for (int i = 0; i < 20; i++)
        {
            float ang = (float)(rnd.NextDouble() * Mathf.PI * 2);
            float r = 15f + (float)rnd.NextDouble() * 60f;
            float s = 0.6f + (float)rnd.NextDouble() * 1.8f;
            Decorado(PrimitiveType.Sphere, "Roca", entorno.transform, new Vector3(Mathf.Cos(ang) * r, s * 0.2f, Mathf.Sin(ang) * r),
                     new Vector3(s, s * 0.55f, s * 0.85f), piedra);
        }
        // Unas gradas detrás del espectador (fuera del encuadre inicial)
        for (int i = 0; i < 3; i++)
            Decorado(PrimitiveType.Cube, "Grada", entorno.transform, new Vector3(0f, 0.2f + i * 0.4f, -19f - i * 1.2f),
                     new Vector3(12f, 0.4f + i * 0.8f, 1.2f), grada);

        // --- Pantalla central ---
        GameObject pantalla = new GameObject("Pantalla");
        Decorado(PrimitiveType.Cube, "Pata Izq", pantalla.transform, new Vector3(-3f, 1.1f, 0.3f), new Vector3(0.35f, 2.2f, 0.35f), metal);
        Decorado(PrimitiveType.Cube, "Pata Der", pantalla.transform, new Vector3(3f, 1.1f, 0.3f), new Vector3(0.35f, 2.2f, 0.35f), metal);
        Decorado(PrimitiveType.Cube, "Marco", pantalla.transform, new Vector3(0f, 5.1f, 0.2f), new Vector3(10.3f, 5.9f, 0.3f), carcasa);

        Texture2D apagada = TexturaApagada();
        Material matTV = Mat("PantallaTV", Color.white, 0f, "Unlit/Texture");
        matTV.mainTexture = apagada;
        GameObject tvGO = Decorado(PrimitiveType.Quad, "PantallaTV", pantalla.transform, new Vector3(0f, 5.1f, 0.03f), new Vector3(9.6f, 5.4f, 1f), matTV);

        // Pantalla pequeña con la última foto
        Decorado(PrimitiveType.Cube, "Marco Foto", pantalla.transform, new Vector3(0f, 9.1f, 0.2f), new Vector3(3.6f, 2.2f, 0.25f), carcasa);
        Decorado(PrimitiveType.Cube, "Soporte Foto", pantalla.transform, new Vector3(0f, 8.2f, 0.25f), new Vector3(0.25f, 0.6f, 0.2f), metal);
        Material matFoto = Mat("UltimaFoto", Color.white, 0f, "Unlit/Texture");
        matFoto.mainTexture = apagada;
        GameObject fotoGO = Decorado(PrimitiveType.Quad, "UltimaFoto", pantalla.transform, new Vector3(0f, 9.1f, 0.05f), new Vector3(3.2f, 1.8f, 1f), matFoto);

        TV tv = tvGO.AddComponent<TV>();
        tv.pantallaUltimaFoto = fotoGO.GetComponent<Renderer>();

        // --- Altavoces ---
        GameObject sistema = new GameObject("Sistema de audio");
        AudioSource izq = CrearAltavoz("Altavoz Izquierdo", new Vector3(-7f, 0f, 0f), sistema.transform, carcasa, membrana, metal);
        AudioSource der = CrearAltavoz("Altavoz Derecho", new Vector3(7f, 0f, 0f), sistema.transform, carcasa, membrana, metal);
        Recorder recorder = sistema.AddComponent<Recorder>();
        recorder.altavoces = new[] { izq, der };

        // --- HUD ---
        PanelPantalla panel = new GameObject("HUD").AddComponent<PanelPantalla>();
        panel.recorder = recorder;
        panel.tv = tv;

        EditorSceneManager.SaveScene(escena, RutaPantalla);
    }

    static AudioSource CrearAltavoz(string nombre, Vector3 pos, Transform padre, Material carcasa, Material membrana, Material metal)
    {
        GameObject a = new GameObject(nombre);
        a.transform.SetParent(padre);
        a.transform.position = pos;
        Decorado(PrimitiveType.Cube, "Caja", a.transform, new Vector3(0f, 1.9f, 0f), new Vector3(1.9f, 3.8f, 1.4f), carcasa);
        GameObject cono = Decorado(PrimitiveType.Cylinder, "Woofer", a.transform, new Vector3(0f, 1.35f, -0.72f), new Vector3(1.35f, 0.06f, 1.35f), membrana);
        cono.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Decorado(PrimitiveType.Sphere, "Centro", cono.transform, new Vector3(0f, -0.5f, 0f), new Vector3(0.3f, 3f, 0.3f), metal);
        GameObject tweeter = Decorado(PrimitiveType.Cylinder, "Tweeter", a.transform, new Vector3(0f, 3f, -0.72f), new Vector3(0.6f, 0.06f, 0.6f), membrana);
        tweeter.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        AudioSource fuente = a.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0.8f;
        fuente.minDistance = 10f;
        fuente.maxDistance = 120f;
        fuente.volume = 1f;

        Altavoz altavoz = a.AddComponent<Altavoz>();
        altavoz.cono = cono.transform;
        return fuente;
    }

    // =====================================================================
    // Utilidades
    // =====================================================================
    static GameObject Decorado(PrimitiveType tipo, string nombre, Transform padre, Vector3 posLocal, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        if (padre != null) go.transform.SetParent(padre, false);
        go.transform.localPosition = posLocal;
        go.transform.localScale = escala;
        Pintar(go, mat);
        return go;
    }

    static void Pintar(GameObject go, Material mat)
    {
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static Material Mat(string nombre, Color color, float brillo = 0.15f, string shader = null)
    {
        string ruta = CarpetaMateriales + "/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        Shader sh = BuscarShader(shader);
        if (m == null)
        {
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, ruta);
        }
        else if (m.shader != sh) m.shader = sh;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", brillo);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", brillo);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Shader BuscarShader(string preferido)
    {
        bool urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null;
        string[] candidatos;
        if (preferido != null)
            candidatos = urp ? new[] { "Universal Render Pipeline/Unlit", preferido } : new[] { preferido, "Universal Render Pipeline/Unlit" };
        else
            candidatos = urp ? new[] { "Universal Render Pipeline/Lit", "Standard" } : new[] { "Standard", "Universal Render Pipeline/Lit", "Diffuse" };
        foreach (string n in candidatos)
        {
            Shader s = Shader.Find(n);
            if (s != null) return s;
        }
        return Shader.Find("Hidden/InternalErrorShader");
    }

    static Texture2D TexturaApagada()
    {
        string ruta = CarpetaMateriales + "/PantallaApagada.asset";
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (t != null) return t;
        t = new Texture2D(16, 9, TextureFormat.RGBA32, false);
        Color fondo = new Color(0.04f, 0.05f, 0.08f);
        Color[] px = new Color[16 * 9];
        for (int i = 0; i < px.Length; i++) px[i] = fondo;
        t.SetPixels(px);
        t.Apply();
        AssetDatabase.CreateAsset(t, ruta);
        return t;
    }

    static AudioClip Clip(string ruta)
    {
        AudioClip c = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        if (c == null)
        {
            AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceSynchronousImport);
            c = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        }
        if (c == null) Debug.LogWarning("[Práctica] No se pudo cargar el audio " + ruta);
        return c;
    }

    static void CrearCarpeta(string ruta)
    {
        if (AssetDatabase.IsValidFolder(ruta)) return;
        string padre = Path.GetDirectoryName(ruta).Replace('\\', '/');
        AssetDatabase.CreateFolder(padre, Path.GetFileName(ruta));
    }
}
