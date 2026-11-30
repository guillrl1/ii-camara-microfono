# Universidad de La Laguna (ULL)
## Grado en Ingeniería Informática - Interfaces Inteligentes
### Interfaces Multimodales: Uso de componentes en Unity3D (Parte 1) – Cámara y Micrófono

En esta práctica hemos trabajado con dos **componentes de entrada** del dispositivo desde Unity: el **micrófono**, mediante la clase `Microphone`, y la **cámara** (webcam del ordenador o cámara del móvil), mediante la clase `WebCamTexture`. Además, hemos usado `AudioSource` y `AudioClip` para reproducir sonidos cuando los guerreros alcanzan un objetivo.

## Vídeo de la ejecución

🎬 **[Ver el vídeo completo de la ejecución (Video/ejecucion.mp4)](Video/ejecucion.mp4)** (2:39). Primero se ejecuta la escena de los guerreros y después la escena de la pantalla con el micrófono y la cámara.

La práctica se ha ejecutado en Unity 6.5 (6000.5.11f1, URP) partiendo del proyecto de la práctica de delegados y eventos (P04), del que se reutilizan los guerreros *Mini Legion Footman* y *Mini Legion Lich*. Dispositivos del equipo en el que se grabó:
- **Micrófono**: el script detecta tres (*NVIDIA Broadcast*, *CORSAIR VOID WIRELESS Gaming Headset* y *K66*) y elige automáticamente el primero físico, el del headset Corsair.
- **Cámara**: el equipo solo tiene cámaras virtuales (*NVIDIA Broadcast* y *OBS Virtual Camera*), así que en la pantalla se ve la imagen que emite NVIDIA Broadcast cuando no tiene una webcam física conectada. Con una webcam física se vería su imagen sin cambiar nada del código.

---

## Ejercicio 1: Sonido cuando un guerrero alcanza un objetivo

### Explicación del ejercicio
Partiendo de la escena de los guerreros, añadimos sonido: cada vez que un guerrero llega a uno de los cuatro estandartes de la escena, se reproduce uno de los sonidos adjuntos. Los soldados reproducen `espada.mp3` y los Lich `katana.mp3`. Además, la música `musica_cuerno_vikingo.mp3` suena de fondo en bucle. Los guerreros son los de la escena de la P04: dos soldados *Mini Legion Footman* y dos *Mini Legion Lich* recorren los estandartes de forma automática, y un quinto soldado (el del aro dorado) lo controla el jugador con WASD o las flechas.

### Cómo lo hemos resuelto y funciones clave
- **`AudioSource` + `AudioClip` (`Guerrero.cs`)**: cada guerrero tiene un componente `AudioSource`, y en el campo `sonidoAlcanzar` se arrastra desde el editor el asset de audio importado. Al detectar el objetivo en `OnTriggerEnter` se llama a `fuenteAudio.PlayOneShot(sonidoAlcanzar, volumen)` con una pequeña variación aleatoria de `pitch` para que no suene siempre igual.
- **Detección del objetivo (`Objetivo.cs`)**: cada estandarte tiene un `SphereCollider` con `isTrigger` activado. El guerrero lleva un `Rigidbody` cinemático que movemos con `MovePosition`/`MoveRotation` en `FixedUpdate`, así se disparan los eventos de trigger. El estandarte cuenta los impactos y su bandera parpadea con una corrutina.
- **Animaciones (`Guerrero.cs`)**: el `Animator` de los modelos Mini Legion no tiene parámetros, así que cambiamos de estado por nombre con `CrossFadeInFixedTime`: *Walk* mientras se mueve, *Idle* parado y *Attack01* al alcanzar el estandarte. Con `HasState` buscamos el nombre sin distinguir mayúsculas, porque el Footman usa `Walk` y el Lich `walk`.
- **Evento estático (`Guerrero.ObjetivoAlcanzado`)**: igual que en la práctica de delegados y eventos, el guerrero lanza `public static event Action<Guerrero, Objetivo>`, al que se suscribe el HUD (`PanelGuerreros.cs`) con `+=` en `OnEnable` y se desuscribe con `-=` en `OnDisable`.
- **Componente reutilizable (`SonidoAlAlcanzarObjetivo.cs`)**: versión genérica que se puede añadir a cualquier guerrero (por ejemplo, los Mini Legion de la P04). Reproduce el clip en `OnTriggerEnter`, `OnCollisionEnter` u `OnControllerColliderHit` si el otro objeto tiene la etiqueta `Objetivo` o el componente `Objetivo`.

### Scripts del ejercicio
- [Guerrero.cs](Scripts/01_Guerreros/Guerrero.cs)
- [Objetivo.cs](Scripts/01_Guerreros/Objetivo.cs)
- [SonidoAlAlcanzarObjetivo.cs](Scripts/01_Guerreros/SonidoAlAlcanzarObjetivo.cs)
- [PanelGuerreros.cs](Scripts/01_Guerreros/PanelGuerreros.cs)

### Demostración
![Demostración Ejercicio 1](Gifs/01_guerreros.gif)

---

## Ejercicio 2: Reproducir por los altavoces el audio del micrófono

### Explicación del ejercicio
Creamos una escena en un espacio abierto (suelo, árboles, rocas y unas gradas) con una pantalla central y dos altavoces. Al iniciar la escena se empieza a captar audio por el micrófono. Al pulsar **R**, los altavoces reproducen lo que se ha captado. Con **T** se detiene el micrófono, con **G** se vuelve a iniciar y con **N** se cambia de micrófono.

### Cómo lo hemos resuelto y funciones clave
- **Dispositivos disponibles (`Recorder.cs`)**: como recomienda el guion, antes de grabar recorremos `Microphone.devices` y los mostramos por consola. Si no hay ninguno se avisa y no se graba. Si hay varios, se elige el primero **físico** (`Dispositivos.cs` descarta los virtuales como NVIDIA Broadcast u OBS, que no dan señal si su aplicación está cerrada). Con `Microphone.GetDeviceCaps` ajustamos la frecuencia (44100 Hz) a la que soporta el dispositivo.
- **`Microphone.Start(dispositivo, true, 10, 44100)`**: devuelve el `AudioClip` donde se va escribiendo el audio. Al grabar en bucle, el clip funciona como un buffer circular. Por eso, al pulsar R copiamos sus muestras (`GetData`) en orden cronológico a partir de `Microphone.GetPosition`, creamos un clip nuevo con `AudioClip.Create` + `SetData`, lo asignamos al `clip` de cada `AudioSource` de los altavoces y llamamos a `Play()`. Así se oyen los últimos 10 segundos en orden.
- **`Microphone.End(dispositivo)`**: se llama al pulsar T y también en `OnDisable` para liberar el micrófono.
- **Vúmetro y altavoces (`Altavoz.cs`, `PanelPantalla.cs`)**: el HUD muestra el nivel de entrada (RMS de las últimas muestras del clip) y el cono de cada altavoz vibra según `AudioSource.GetOutputData`.
- **Permisos en móvil**: en Android se pide `Permission.Microphone` y en iOS `Application.RequestUserAuthorization(UserAuthorization.Microphone)`.

### Scripts del ejercicio
- [Recorder.cs](Scripts/02_Microfono/Recorder.cs)
- [Altavoz.cs](Scripts/02_Microfono/Altavoz.cs)

### Demostración
Al pulsar R, el HUD muestra "Reproduciendo X s por 2 altavoces" y los conos de los altavoces vibran con el audio. En el [vídeo](Video/ejecucion.mp4), en torno al minuto 1:36, se oye a bajo volumen por los altavoces lo que había captado el micrófono del headset.

![Demostración Ejercicio 2](Gifs/02_microfono.gif)

---

## Ejercicios 3 y 4: Mostrar la cámara en la pantalla y su nombre en consola

### Explicación del ejercicio
En la misma escena, la pantalla central muestra lo que capta la cámara del dispositivo. Con **S** se inicia la captura, con **Espacio** se pausa o se reanuda y con **P** se para. Al arrancar, el nombre de cada cámara disponible y el de la seleccionada se muestran en la consola. Con **C** se cambia de cámara si hay varias.

### Cómo lo hemos resuelto y funciones clave
- **Material de la pantalla (`TV.cs`)**: en `Start()` obtenemos el `Renderer` del objeto que hace de pantalla y accedemos a su `material` (con un shader `Unlit/Texture` para que la imagen se vea con su brillo real).
- **`WebCamTexture`**: recorremos `WebCamTexture.devices`, mostramos con `Debug.Log` el `name` de cada cámara (indicando si es frontal), elegimos la primera física si la hay y creamos la textura con `new WebCamTexture(nombre, 1280, 720, 30)`. Al pulsar S asignamos `tvMaterial.mainTexture = webcamTexture` y llamamos a `Play()`. Para pausar se usa `Pause()` y para parar `Stop()`.
- **Orientación en móviles**: corregimos `videoRotationAngle` y `videoVerticallyMirrored` para que la imagen no salga girada ni invertida.

### Scripts del ejercicio
- [TV.cs](Scripts/03_Camara/TV.cs)

### Demostración
![Demostración Ejercicio 3](Gifs/03_camara.gif)

Nombres de los micrófonos y cámaras en la consola (ejercicio 4):

![Consola con los nombres de las cámaras](Gifs/04_consola.png)

---

## Ejercicio 5: Capturar fotogramas como imágenes fijas

### Explicación del ejercicio
Al pulsar **X** se captura el fotograma actual de la cámara. Se conserva en memoria como imagen fija y se guarda en un fichero PNG numerado. La última foto tomada aparece en una pantalla pequeña situada sobre la principal.

### Cómo lo hemos resuelto y funciones clave
- **`Texture2D` (`TV.TomarFotograma`)**: siguiendo el guion, creamos `new Texture2D(webcamTexture.width, webcamTexture.height)`, le pasamos el fotograma como bloque de píxeles con `SetPixels(webcamTexture.GetPixels())` y aplicamos con `Apply()`.
- **Imágenes en memoria**: cada `Texture2D` se añade a la lista `capturas`, que el HUD muestra como contador.
- **Fichero**: `File.WriteAllBytes(savePath + captureCounter + ".png", snapshot.EncodeToPNG())`. En el editor se guardan en la carpeta `Capturas/` del proyecto y en una build en `Application.persistentDataPath/Capturas`.

### Scripts del ejercicio
- [TV.cs](Scripts/03_Camara/TV.cs)

### Demostración
Cada pulsación de X actualiza la pantalla pequeña superior con la última foto e incrementa el contador de fotogramas en memoria. Los PNG se guardan en `Capturas/captura_1.png`, `captura_2.png`...

![Demostración Ejercicio 5](Gifs/05_fotogramas.gif)

---

## Scripts comunes y construcción de las escenas

- [Teclado.cs](Scripts/Comun/Teclado.cs): lee el teclado con `Input.GetKey`/`GetKeyDown` como en el guion. Si el proyecto solo tiene activado el nuevo Input System, pasa a leer el teclado de ese sistema por reflexión, así funciona con cualquier configuración.
- [CamaraLibre.cs](Scripts/Comun/CamaraLibre.cs): movimiento por el espacio abierto con las flechas (y Re Pág / Av Pág para subir y bajar).
- [PanelPantalla.cs](Scripts/Comun/PanelPantalla.cs): HUD con los controles, el estado del micrófono y la cámara y el vúmetro.
- [Dispositivos.cs](Scripts/Comun/Dispositivos.cs): elige el primer micrófono o cámara físico cuando hay varios dispositivos.
- [ColorMaterial.cs](Scripts/Comun/ColorMaterial.cs): cambia el color de un material tanto en Built-in (`_Color`) como en URP (`_BaseColor`).
- [ConstructorEscenas.cs](Scripts/Editor/ConstructorEscenas.cs): script de editor que genera las dos escenas (guerreros con los modelos Mini Legion y pantalla), sus materiales (URP o Built-in según el proyecto) y las Build Settings. Se ejecuta al abrir el proyecto por primera vez y desde el menú **Práctica → Reconstruir escenas**.

## Controles

| Escena | Tecla | Acción |
|---|---|---|
| Guerreros | WASD / flechas | Mover al guerrero dorado |
| Guerreros | M | Silenciar / activar la música |
| Pantalla | R | Reproducir el micrófono por los altavoces |
| Pantalla | T / G | Parar / reanudar el micrófono |
| Pantalla | N | Cambiar de micrófono |
| Pantalla | S / Espacio / P | Encender / pausar / parar la cámara |
| Pantalla | X | Tomar un fotograma |
| Pantalla | C | Cambiar de cámara |
| Pantalla | Flechas, Re Pág, Av Pág | Moverse por la escena |
