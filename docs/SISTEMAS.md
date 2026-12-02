# Sistemas de Fragmento

Guía para **entender y defender** cada sistema en clase. Cada uno sigue el esquema *Qué hace / Por qué existe / Cómo se usa* y dice qué concepto del curso demuestra. Los scripts repiten este bloque en su cabecera. Se amplía en cada hito.

Estado: **H2 (vertical slice)**. Pendientes de documentar: menús, audio, eventos restantes (fragmentos 4–7), Núcleo y portal.

## Mapa general

```
Fragment ──FragmentCollected──► FragmentManager ──WorldEventRequested(eventId)──► WorldEventBase
                                       │                                            ├ BridgeAppear (F1)
                                       │                                            ├ StairsMaterialize (F2)
                                       │                                            └ MovingPlatformActivate (F3)
                                       ├──FragmentCountChanged──► HUDController
                                       └──MessageRequested──────► HUDController
KillZone ──PlayerFell──► RespawnManager ──PlayerRespawned(pos)──► PlayerController
CheckpointZone ──CheckpointReached(pos)──► RespawnManager
WorldEventBase ──CinematicStarted/Ended──► PlayerController, ThirdPersonCamera
```

### Mapa del nivel (vista desde arriba, Z+ = norte, X+ = este)

```
   G Cima (y=12.5)  x -10..14, z 167..187   ★ pedestal del Núcleo (F7) y Portal de Salida
        ▲  4 plataformas giratorias (F6), de y=6.5 a 11
   F (y=5)  x -11..15, z 114..136  ◄── puente de luz (F5), 15 m ──  E (y=5)  x 30..56, z 114..136
                                                                         ▲  pasillo + compuerta (F4)
   D Mirador (y=5)  x 30..56, z 76..100        ← plataforma móvil (F3) cruza 20 m desde C
        ▲
   C Terraza (y=5)  x 30..56, z 34..56   ◄── escalera (F2), 20 escalones desde B
   B Plaza (y=0)    x -15..15, z 30..60
        ▲  puente de luz (F1), 15 m
   A Isla inicial (y=0)  x -15..15, z -15..15   ★ Kael empieza en (0, 0, -10)
```

Fragmentos: F1 en A (-5, 1.3, 9) · F2 en B tras las ruinas (-10, 1.3, 55) · F3 en C (48, 6.3, 50) · F4 en D (43, 6.3, 93) · F5 en E (48, 6.3, 126) · F6 en F (2, 6.3, 122) · F7 en la cima (2, 13.8, 172). Zona de caída en y = -40.

Los sistemas **no se llaman entre sí**: se avisan por `GameEvents`. Si quitas el puente de la escena, el fragmento sigue funcionando.

Código en `Assets/Scripts/` con su propio ensamblado (`Fragmento.asmdef`): compila más rápido y permite que las pruebas lo usen. Los scripts de `Assets/Editor/` no entran en el juego final.

---

## GameEvents (`Core/GameEvents.cs`)
- **Qué hace:** lista de eventos C# estáticos (`FragmentCollected`, `FragmentCountChanged`, `WorldEventRequested`, `WorldEventFinished`, `CinematicStarted`, `CinematicEnded`, `MessageRequested`, `PlayerFell`, `CheckpointReached`, `PlayerRespawned`).
- **Por qué existe:** desacopla los sistemas (patrón Observer). Cada script se explica y se prueba por separado.
- **Cómo se usa:** avisar con `GameEvents.RaiseXxx(...)`; escuchar con `+=` en `OnEnable` y **siempre** `-=` en `OnDisable`. Se vacían al arrancar para que no queden suscriptores de una partida anterior.
- **Demuestra:** eventos / patrón Observer.

## PlayerController (`Player/PlayerController.cs`)
- **Qué hace:** mueve a Kael relativo a la cámara, salto con *coyote time* (0.12 s) y *jump buffer* (0.12 s), gravedad y detección de suelo. También se teletransporta al recibir `PlayerRespawned`.
- **Por qué existe:** es el control del juego. `CharacterController` (sin Rigidbody) es predecible y fácil de explicar. El suelo se detecta con `CharacterController.isGrounded` **más** una esfera bajo los pies (`Physics.OverlapSphereNonAlloc`) porque `isGrounded` parpadea con framerates altos. `minMoveDistance = 0` evita que el `CharacterController` descarte movimientos de menos de 1 mm (con muchos FPS Kael perdía el arrastre de las plataformas).
- **Cómo se usa:** vive en `Prefabs/Kael.prefab`. Las acciones de input se crean en código (teclado y mando). Se bloquea con `CinematicStarted`.
- **Demuestra:** física, input (Input System).
- **Fórmula del salto:** velocidad inicial `v = √(2·g·h)` con g = 25 y h = 1.8 m.

## ThirdPersonCamera + Cinemachine (`Player/ThirdPersonCamera.cs`)
- **Qué hace:** lee ratón / stick derecho y gira el pivote `CameraTarget` (hijo de Kael); si el pivote salta más de 6 m en un fotograma (respawn) avisa a Cinemachine (`OnTargetObjectWarped`) para que la cámara salte con él. Una `CinemachineCamera` con *Third Person Follow* sigue ese pivote y copia su rotación (*Rotate With Follow Target*); evita atravesar el suelo con *Avoid Obstacles*.
- **Por qué existe:** separa lo que quiere mirar el jugador (este script) de cómo se coloca la cámara (Cinemachine). Las cámaras de evento (H4) solo subirán su prioridad.
- **Cómo se usa:** la escena la monta el builder. La cámara acompaña sola al avanzar y girar (`W` + `A`/`D`); a mano se gira con `Q` / `E`, el stick derecho o moviendo el ratón: mientras se juega el cursor queda capturado e invisible (la pausa y los créditos lo liberan).
- **Demuestra:** cámara, input.

## FragmentData / Fragment / FragmentManager (`Fragments/`)
- **Qué hace:** `FragmentData` es un archivo (ScriptableObject) con id, nombre, mensaje, `eventId` y color. `Fragment` es el coleccionable (gira, flota, se encoge hacia Kael al tocarlo) y avisa `FragmentCollected`. `FragmentManager` cuenta y, por cada id nuevo, lanza `FragmentCountChanged` y `WorldEventRequested(eventId)`.
- **Por qué existe:** datos separados del código (se editan en el Inspector) y una sola autoridad que decide qué cuenta: un fragmento nunca dispara su evento dos veces (idempotencia con `HashSet`).
- **Cómo se usa:** datos en `Assets/Data/`; el prefab `Fragmento` se coloca en la escena y se le asigna su `FragmentData`.
- **Demuestra:** ScriptableObjects, triggers (física), eventos.

## WorldEventBase y BridgeAppear (`WorldEvents/`)
- **Qué hace:** `WorldEventBase` escucha `WorldEventRequested`, comprueba su `eventId`, ejecuta `Run()` **una sola vez** y avisa `WorldEventFinished`. `BridgeAppear` hace crecer el puente escalando un pivote en Z con una `AnimationCurve` (2 s).
- **Por qué existe:** toda variante (escalera, plataforma, compuerta…) reutiliza la suscripción y la idempotencia; solo escribe su animación. Versión barata del efecto: escala + material emisivo.
- **Cómo se usa:** hijas de `WorldEventBase` sobrescriben `Prepare()` (estado inicial) y `Run()` (corrutina). El componente va en un objeto **activo**; lo que se oculta son sus hijos.
- **Demuestra:** animación (curvas, corrutinas), herencia, eventos.

## StairsMaterialize (`WorldEvents/StairsMaterialize.cs`)
- **Qué hace:** evento del Fragmento 2. Los 20 escalones (rocas) están ocultos; uno tras otro (cada 0.12 s) salen desde abajo, girando y encogidos, hasta su sitio (0.5 s, `AnimationCurve`) y se vuelven sólidos al llegar.
- **Por qué existe:** versión barata de "las rocas flotantes se reordenan": solo posición, giro y escala. Cada escalón sube 0.25 m (menos que el *Step Offset* de Kael, 0.3) para subir caminando sin saltar.
- **Cómo se usa:** el objeto raíz queda activo; los escalones son hijos y se asignan en `Steps` de abajo hacia arriba.
- **Demuestra:** animación (curvas, corrutinas en paralelo), herencia.

## MovingPlatformActivate + MovingPlatformCarrier (`WorldEvents/`, `Player/`)
- **Qué hace:** `MovingPlatformActivate` (Fragmento 3) enciende una plataforma apagada y la mueve de ida y vuelta 16 m (3.5 m/s, 2 s de pausa en cada extremo) con `Rigidbody.MovePosition` en `FixedUpdate` y suavizado `SmoothStep`. `MovingPlatformCarrier` (en Kael) lo desplaza lo mismo que la plataforma que pisa.
- **Por qué existe:** el `CharacterController` no viaja con el suelo. Truco explicable: se guarda la posición de Kael **en coordenadas locales de la plataforma** al final del fotograma; al siguiente se convierte de vuelta a coordenadas del mundo y la diferencia es lo que se movió la plataforma (vale también si gira).
- **Cómo se usa:** la plataforma necesita Rigidbody cinemático + collider; el carrier detecta cualquier collider con Rigidbody cinemático bajo los pies (`PlayerController.GroundCollider`).
- **Demuestra:** física (cuerpos cinemáticos, interpolación), animación.

## DoorOpen, RotatingPlatformsAlign y CoreRestoration (`WorldEvents/`)
- **Qué hacen:** eventos de los fragmentos 4, 6 y 7, todos hijos de `WorldEventBase`. `DoorOpen`: la losa tiembla y se hunde (F4). `RotatingPlatformsAlign`: cuatro plataformas giran 180° en cadena hasta formar la escalera de saltos a la cima (F6). `CoreRestoration`: siete esquirlas se ensamblan en el Núcleo, una onda de luz aclara el ambiente y se avisa con `GameEvents.CoreRestored` (F7). El fragmento 5 reutiliza `BridgeAppear`.
- **Por qué existen:** cada fragmento = un evento, una sola vez (regla del juego). La base ya hace la suscripción y la idempotencia.
- **Cómo se usan:** los arma el builder. Toda subida entre plataformas ≤ 1.5 m y brecha ≤ 3 m (Kael salta 1.8 m): las pruebas lo comprueban.

## ExitPortal y EndScreen (`Core/`, `UI/`)
- **Qué hacen:** `ExitPortal` está sellado (disco con collider, trigger apagado) hasta `CoreRestored`; entonces se enciende y, al cruzarlo, lanza `LevelCompleted`. El paso cuenta desde que empieza a abrirse (no al terminar la animación del disco) y también si Kael ya estaba dentro (`OnTriggerStay`): antes, quien corría justo tras la cinemática lo atravesaba mientras el disco crecía y tenía que volver. `EndScreen` llena la pantalla de blanco (1.2 s) y carga el siguiente nivel, sin pulsar nada.
- **Tarjeta de inicio (`UI/LevelIntroCard.cs`):** cada nivel empieza saliendo de ese blanco con una tarjeta a pantalla completa ("Nivel N", nombre y lo que representa, con los colores y la animación de fondo del tema). El personaje no se mueve hasta pulsar Espacio; después empiezan los textos de inicio (`LevelHint`). Los textos están en la tabla `LevelPresentationFor` (`LevelNumber`, `LevelTitle`, `Represents`). Las pruebas la cierran con `LoadLevel(keepIntroCard: false)`.

## Trepar y escaleras visibles (`Mechanics/ClimbZone.cs`, `PlayerController.ClimbWall`)
- **Trepar sin caerse:** dentro de una escalera o liana, en el aire, `PlayerController` solo deja empujar hacia la pared (para pasar arriba), anula el movimiento lateral y el de alejarse (alejarse = bajar), se centra en la escalera y gira el cuerpo recto hacia la pared.
- **Visibles de noche:** las escaleras llevan filos de neón cálido en largueros y peldaños, las lianas brillan en verde y cada una tiene un farolillo de luz abajo y arriba (`CreateClimb`). Los escalones que aparecen con los fragmentos llevan filos de neón (`CreateStepChain`) y el tronco-puente del bosque, hongos de luz y lucecitas.

## CameraEventShot y GroundMarker (`Player/`)
- **Qué hacen:** `CameraEventShot` sube una segunda cámara virtual (prioridad 20; la de Kael tiene 10) para enseñar el objeto del evento unos segundos y bloquea el control. `GroundMarker` dibuja un disco bajo Kael para juzgar dónde aterriza.
- **Encuadre:** el constructor (`ConfigureEvent`) mide cada objeto del evento **en su estado final** y deja un hijo "Foco de camara" con su tamaño (`CameraFocusFrame`). La cámara se aleja lo necesario para que quepa entero y mira hacia su parte alta: una columna o una flor alta ya no se sale del cuadro. Si el estado final no es el construido (el árbol del nivel 5 está de pie y cae), se le pasa la caja a mano.
- **Sin obstáculos:** antes de colocarse prueba 10 ángulos alrededor del objeto (y luego más alto) y elige el primero sin nada en medio: colliders (paredes, troncos) y también la caja de las mallas sin collider (árboles lejos del camino). Lo grande (suelo, hierba, agua, más de 30 m) no cuenta.
- **Luz del evento (`WorldEvents/EventHighlight.cs`):** `ConfigureEvent` añade a cada evento (menos el Núcleo, que ya tiene su luz) una luz hija del objeto que cae o aparece (el árbol-puente, la regla, una escalera…). Al llegar el evento da un destello y se queda con un brillo suave: el objeto se reconoce aunque el nivel sea de noche. Como es hija del objeto, cae y crece con él.
- **Por qué existen:** regla "cada evento tiene feedback visible" y legibilidad de Kael frente al entorno (cian/blanco = solo Kael; luz del mundo = violeta; fragmentos = ámbar).

## KillZone, CheckpointZone y RespawnManager (`Core/`)
- **Qué hace:** `KillZone` (caja plana en y = -40) avisa `PlayerFell`; `CheckpointZone` (una caja sobre cada isla) avisa `CheckpointReached(posición)`; `RespawnManager` guarda el último checkpoint (en memoria) y, al caer, lanza `PlayerRespawned(posición)`, que `PlayerController` atiende.
- **Por qué existe:** Kael no tiene vida ni combate: el único fallo es caer. Tres piezas pequeñas que no se conocen entre sí, unidas por eventos.
- **Cómo se usa:** las coloca `Fragmento > Construir Escena`; cada checkpoint tiene un objeto `PuntoRespawn` hijo, lejos del borde.
- **Demuestra:** triggers (física), eventos.

## HUDController (`UI/HUDController.cs`)
- **Qué hace:** muestra "Fragmentos n / 7" arriba a la izquierda y mensajes cortos abajo (aparecen, esperan 4 s y se desvanecen con un `CanvasGroup`; uno nuevo reemplaza al anterior).
- **Por qué existe:** es el único script que dibuja información de juego y solo escucha `FragmentCountChanged` y `MessageRequested`.
- **Cómo se usa:** mostrar un texto desde cualquier script: `GameEvents.RaiseMessageRequested("...")`. El texto de cada fragmento sale de su `FragmentData`.
- **Demuestra:** UI (Canvas, TextMeshPro, escalado por resolución).
- **Nota:** TextMeshPro necesita sus recursos esenciales en `Assets/TextMesh Pro/` (fuente Liberation Sans, licencia SIL OFL; ya incluidos en el repositorio). Se quitaron los emojis de EmojiOne porque su licencia no está verificada.

## Menú de inicio, pausa y música (`UI/MainMenu.cs`, `UI/PauseMenu.cs`, `UI/PauseAmbience.cs`, `Core/MusicPlayer.cs`)
- **Menú de inicio** (`MenuInicio.unity`, primera escena de Build Settings): "Jugar" reinicia el progreso y carga el Nivel 1; "Salir" cierra el juego. Los créditos finales (Espacio) y la pausa ("Volver al menú") traen aquí.
- **Pausa** (Esc / Start): `Time.timeScale = 0`, sonido del mundo en pausa y música más baja. `PauseMenu.IsPaused` lo consultan `PlayerController`, `ThirdPersonCamera`, `LightPulse`, `LevelHint` y la cinemática final para no reaccionar a las teclas del menú. No se puede pausar tras completar el nivel.
- **Tema de cada nivel:** tabla `LevelPresentationFor` en `Editor/FragmentoSceneBuilder.Menus.cs` (colores, frase, animación de fondo y música). `PauseAmbience` anima el fondo con tiempo real: Neón (Santuario), Motas (Cavernas, Casa, Salto), Estrellas (Observatorio y menú), Luciérnagas (Granja, Bosque), Barrido de reflector (Ciudad) y Lluvia (Pueblo de la madre).
- **Música:** `MusicPlayer` (uno por escena) con fundido de entrada, fundido cruzado (`CrossfadeTo`, la caída final del Nivel 9 pasa a "Ending Scene") y volumen bajo en pausa. Pistas CC0 en `Assets/Audio/Musica/`, importadas en *Streaming* (ver `CREDITS.md`).
- **Botones:** UGUI con `EventSystem` + `InputSystemUIInputModule` (ratón, flechas/Enter y mando). El Canvas del HUD necesita `GraphicRaycaster` para que el ratón pulse los botones de la pausa.
- **Menú de inicio animado:** cámara que flota y sigue un poco al ratón (`MenuCameraDrift`), nebulosa de partículas, fragmento con anillos de cuentas y remolino, islas que flotan (`FloatBob`), entrada escalonada del título y los botones (`MenuIntro`), botones de cristal que reaccionan al elegirlos (`MenuButtonFx`) y degradados de interfaz (`UIGradient`).
- **Visibilidad (sala iluminada):** cada nivel tiene en la tabla `AmbientFloor` (luz ambiente mínima) y `MoonIntensity` (una luz de luna suave, sin sombras). `ApplyVisibility` sube la luz sin oscurecer nada (en la casa del nivel 8 la luna es cálida: `MoonColor`, relleno de interior). En los niveles 5 a 8 también se subió la exposición del post-proceso (`TuneRealVolume`) y la luz propia de Kael humano alcanza 11 m; los cortes de la cinemática (`CutAtmosphere`) atenúan también esa luna.

## LevelHint: la introducción de cada nivel (`UI/LevelHint.cs`)
- **Qué hace:** al empezar el nivel muestra, uno tras otro, sus textos de inicio (la "pista inicial" de `NARRATIVA_NIVELES.md` y, en los niveles 5 a 9, los controles nuevos). Mientras dura, el personaje **no se puede mover** (`CinematicStarted` / `CinematicEnded`). Espacio, Enter o el botón sur pasan al siguiente texto.
- **Por qué existe:** antes los textos salían con el jugador ya corriendo y la cámara del primer fragmento lo frenaba en seco a mitad de frase. Ahora la intro es un momento propio, como una presentación del nivel.
- **Cómo se usa:** el constructor lo crea con `Setup("texto 1", "texto 2", ...)` (en los niveles temáticos, `LevelTheme.LevelHints`). `secondsPerHint` (5 s) es lo que dura cada texto. Las pruebas la saltan (`LoadLevel(keepIntro: false)`, por defecto).
- **Sonido (pendiente):** el módulo de audio ya está activado; falta dar a cada texto su clip de voz y que dure lo que dure el clip.

## Voces (`Audio/VoicePlayer.cs`, `Audio/VoiceLibrary.cs`, `Editor/FragmentoSceneBuilder.Voces.cs`, `Tools/Voces/`)
- **Qué hacen:** `VoicePlayer` (objeto "Voces" de cada nivel) escucha `MessageRequested` (pistas, mensajes de fragmentos, avisos, "Aún no quieres irte"), `SubtitleShown` (frases de los recuerdos del nivel 9) y `LevelRestarting`, busca la voz del texto en `VoiceLibrary` y la reproduce; una frase nueva corta la anterior. Cada frase tiene una o varias **capas** (clip, tono, retraso, volumen, estéreo).
- **Reparto:** Adán cuando habla en primera persona, `flux-eduardo-es` (calmado); la **conciencia** (la mujer que guía a Adán: pistas, mensajes de fragmentos, frases "Conciencia" de los recuerdos, avisos y "Aún no quieres irte…"), `flux-valentina-es` (calmada); la madre, `aura-2-gloria-es`; el padre, `flux-duvan-es` (expresivo, porque grita; tono 0.92 para sonar adulto); los hermanos, `flux-cecilia-es` (una sola voz alegre). Cada pista usa el hablante de `LevelHint.speakers` (Adán si está marcada como `Adan`; si no, la conciencia). El nivel 1 no tiene voces (solo blip) y el exportador lo salta. Las voces Flux llevan expresividad de Deepgram (-2 calmado … 2 animado).
- **Sin coros:** los hermanos y "Aún no quieres irte…" eran coros (una voz copiada con distinto tono); sonaban a miedo, así que ahora los hermanos son una sola voz alegre y "Aún no quieres irte…" lo dice la conciencia. `generar_voces.py` conserva la opción `coro` por si se quiere volver a usar.
- **Turnos:** si habla otro personaje, la frase nueva espera a que termine la anterior (cola de hasta 3); si es el mismo personaje (saltar pistas), la reemplaza; el mensaje de reinicio corta todo. Mientras suena una voz se lanza `VoiceSpeakingChanged`: la música baja a la mitad y los efectos al 20 %.
- **Por qué existe así:** la voz se busca por el texto exacto que sale en pantalla, así que ningún sistema sabe que existen las voces (Observer). Un texto sin voz simplemente no suena.
- **Cómo se regenera:** (1) Fragmento > Voces > 1. Exportar guion: lee las escenas construidas y escribe `Tools/Voces/guion_voces.json` (id, personaje, texto). (2) `python Tools/Voces/generar_voces.py` pide a Deepgram solo las frases nuevas (la clave está en el `.env`, fuera de git; `--simular` cuenta caracteres sin gastar). (3) Fragmento > Voces > 2. Construir librería (también lo hace `BuildAllLevelsFromCommandLine`). Si se cambia un texto, hay que repetir los tres pasos; `VocesTests` avisa de frases sin voz.

## Efectos de sonido (`Audio/SfxSource.cs`, `Audio/GameSounds.cs`, `Player/Footsteps.cs`, `Editor/FragmentoSceneBuilder.Sonidos.cs`)
- **Qué hacen:** `SfxSource` es la fuente de todo efecto: sonidos sueltos con algo de variación de tono, o un bucle (lluvia), y **baja al 20 % mientras habla una voz** para no taparla. `Footsteps` (Kael humano, niveles 4–9) da un paso cada 1.2 m (el ritmo de la animación) y un golpe al aterrizar; el sonido sale del material del suelo (hierba/tierra, madera, alfombra o duro). `GameSounds` escucha `FragmentCollected` (campana) y `LightPulsed` (zumbido). Además: trueno tras cada relámpago (`LightningFlash`), crujido y golpe del árbol-puente y de la regla (`FallingTreeBridge`), láser de las torretas (`CrystalTurret`), aullido del lobo al empezar a perseguir (`ShadowWolf`, como mucho uno cada 12 s) y la lluvia del Nivel 7 (`CreateRain`).
- **De dónde salen:** Kenney (CC0) y Wikimedia Commons (dominio público), ver `CREDITS.md`. `Tools/Efectos/preparar_efectos.py` recorta y normaliza cada uno; los recortes quedan escritos allí.
- **Por qué así:** cada script solo dice "suena esto"; el volumen, si es 3D y cuándo se aparta para las voces se decide en `SfxSource`.

## FragmentoSceneBuilder (`Editor/FragmentoSceneBuilder.cs`)
- **Qué hace:** menú `Fragmento > Construir Escena`: crea materiales URP emisivos, datos, prefabs, perfil de Bloom y la escena `Nivel01_Santuario` (islas A–G, jugador, cámara, los 7 fragmentos y sus eventos, núcleo, portal, checkpoints, zona de caída, respawn, HUD y pantalla final).
- **Por qué existe:** la escena es reproducible y no genera conflictos de Git entre las dos personas. Sin ver el Editor, también se puede ejecutar por consola (`-executeMethod FragmentoSceneBuilder.BuildFromCommandLine`).
- **Cómo se usa:** se vuelve a ejecutar cuando cambia el nivel. **Sobrescribe la escena**: los cambios van al builder o a los prefabs.
- **Demuestra:** iluminación (materiales emisivos, Bloom, niebla), herramientas de Editor.

## Pruebas (`Assets/Tests/PlayMode/`)
- **Qué hace:** 21 pruebas con la escena real y un teclado simulado (a 60 FPS). `PrototipoH1Tests` (8): caer al suelo, caminar, saltar (≈ 1.8 m), coyote time, cámara, F1 → puente una sola vez, caída sin puente, cruce con puente. `VerticalSliceH2Tests` (7): HUD (contador y mensaje), F2 → escalera y subida a C, F3 → plataforma y viaje sin resbalar hasta D, respawn en el último checkpoint (y en el inicio), ruta completa A → B → C → D y que ningún fragmento flote sin suelo. `CompleteLevelH3Tests` (6): compuerta, puente 5, plataformas giratorias (geometría y recorrido real saltando), portal sellado, y ruta de los 7 fragmentos hasta la pantalla final con los 7 eventos una sola vez. `LevelTestBase` carga la escena y ofrece ayudas comunes.
- **Cómo se usa:** *Window > General > Test Runner > PlayMode*, o por consola (`-runTests -testPlatform PlayMode`, **con el Editor cerrado**). Ejecutar antes `Fragmento > Construir Escena`.
- **Demuestra:** pruebas automáticas (Unity Test Framework + Input System Test Fixture).

## Dinámicas por nivel (`Mechanics/`, `Enemies/`, `WorldEvents/`)
Cada nivel se juega distinto. Todas las piezas son componentes pequeños con sus números en el Inspector.

| Nivel | Dinámica | Script | Qué ajustar |
|---|---|---|---|
| 2 Cavernas | Estalactita que avisa y cae | `FallingStalactite` | `warnSeconds`, `triggerRadius` |
| 3 Observatorio | Plataforma en órbita | `OrbitPlatformActivate` | `degreesPerSecond` |
| 3 Observatorio | Campo de baja gravedad | `LowGravityZone` | `gravityScale` (0.45) |
| 3 Observatorio | Haz que barre (se salta) | `SweepingBeam` | `degreesPerSecond`, `length` |
| 4 Jardín | Hongo de rebote | `BouncePad` | `bounceHeight` (6.5) |
| 4 Jardín | Hoja que se derrumba | `CrumblingPlatform` | `shakeSeconds`, `returnSeconds` |
| 4 Jardín | Zarzas por turnos | `ThornPatch` | `hiddenSeconds`, `warnSeconds`, `outSeconds` |
| 5 Lago | Corriente que empuja | `PushZone` | `push` (3.5 m/s) |
| 5 Lago | Marea que sube y baja | `TideWater` | `rise`, `lowSeconds`, `highSeconds` |
| 5 Lago | Balsa | `MovingPlatformActivate` | `speed`, `pauseSeconds` |

- `PlayerZone` es la base de las zonas (corriente, baja gravedad, rebote): cada fotograma pregunta si los pies de Kael están dentro de su caja. No depende de `OnTriggerEnter`, que falla al teletransportar.
- `ActivateOnEvent` enciende objetos con un fragmento (los hongos, el campo de ingravidez).
- Los peligros nuevos heredan de `Hazard`: quietos en cámaras de evento y con gracia al reaparecer.
- `PlayerController` expone `GravityScale`, `ExternalVelocity` y `Launch(altura)` para estas piezas.
- El constructor anota los saltos normales en `Nivel/Ruta`; la prueba `Los_saltos_de_la_ruta_son_posibles` los comprueba.

## Niveles realistas: 6 Bosque y 7 Aldea
A partir del nivel 6 el mundo deja de ser islas de cubos. Tres archivos del Editor lo generan todo por código:

- `FragmentoSceneBuilder.Realismo.cs`: pinta texturas píxel a píxel con ruido de Perlin (`MakeSurface`), saca de ellas el mapa de normales, y construye mallas (`BuildTerrainMesh`, `AddTrunk`, `AddBlob`, `BuildGableRoofMesh`, `BuildGrassMesh`). También el cielo (`ConfigureRealSky`) y el post-proceso (`TuneRealVolume`).
- `FragmentoSceneBuilder.MundoReal.cs`: piezas listas para colocar (`CreateBeacon`, `CreateShadowWolf`, `CreateEcho`, `CreateHouse`, `CreateClimb`, `CreateGrassPatch`, `CreateCrate`, `CreatePressurePlate`).
- `FragmentoSceneBuilder.KaelHumano.cs`: el cuerpo humano de Kael, hecho de pivotes (articulaciones) con piezas colgando.

La forma de cada nivel es una función: `ForestHeight(x, z)` y `VillageHeight(x, z)` devuelven la altura del suelo. Todo lo demás se coloca preguntando a esa función.

| Pieza | Script | Qué hace | Qué ajustar |
|---|---|---|---|
| Correr | `PlayerController` | Shift multiplica la velocidad | `sprintMultiplier` (1.5) |
| Pulso de luz | `LightPulse` | F: anillo que enciende faros y aturde | `radius` (9), `cooldown` (3) |
| Animación | `KaelAnimator` | Balancea piernas y brazos con senos (cuerpo de piezas; ya no lo usa ningún nivel) | `stride`, `swing` |
| Animación de modelos 3D | `PlayerVisualAnimator` | Pasa velocidad, suelo y escalada al Animator Humanoid de Adán (niveles 5 a 9). En el nivel 7 el modelo es el extranjero (`Adan_Extranjero.fbx`), en el 8 Adán niño (`Adan_Nino.fbx`) y en el 9 Adán con su rostro (`Adan_Salto.fbx`), montados en `FragmentoSceneBuilder.AdanPersonajes.cs` con las mismas animaciones. En los niveles 7 y 9 el modelo se ve un 20 % más grande (`TallAdanVisualHeight`); el colisionador no cambia | `baseWalkSpeed` |
| Faro / farol | `Beacon` | Luz, zona segura y punto de reaparición | `safeRadius` |
| Hierba alta | `TallGrass` + `PlayerStealth` | Esconde a Kael si no corre | tamaño de la zona |
| Trepar | `ClimbZone` | Sube al caminar contra la pared | `climbSpeed` (4) |
| Lobo de sombra | `ShadowWolf` | Ve a 14 m, oye correr a 22 m, teme la luz. Animal de suelo: no sube más de `maxStepUp` (0.35 m) por paso, así que no trepa escaleras, escalones ni lianas, ni se apoya en Kael; si algo le corta el paso, lo rodea | `sightRange`, `chaseSpeed` (8.2), `stunSeconds` |
| Eco | `Echo` | Solo avanza si no está en pantalla | `speed` (5), `wakeRange` |
| Caja y placa | `CratePusher`, `PressurePlate` | La caja sobre la placa lanza un evento de mundo. Ya no se usa en ningún nivel (el puzle de la iglesia del nivel 7 se sustituyó por el velorio), pero sigue disponible | `pushSpeed` |
| Revelar | `RevealOnEvent` | Deja un objeto invisible e intocable hasta su evento (el fragmento del tejado de la iglesia aparece al recoger el del ataúd) | `growSeconds` |
| Árbol-puente | `FallingTreeBridge` | Un árbol cae y su tronco es el puente | `fallSeconds` |
| Mover algo | `MoveOnEvent` | Puertas, puente levadizo, arroyo que se seca | `offset`, `rotation`, `seconds` |

Controles nuevos (solo niveles 6 y 7): **Shift** correr, **F** Pulso de luz (la E ya gira la cámara). Para trepar, caminar contra la liana o la escalera.

## Niveles 8 (Ciudad Dormida) y 9 (El Hogar)
| Pieza | Script | Qué hace | Qué ajustar |
|---|---|---|---|
| Tirolina | `ZipLine` | Al acercarse al poste, Kael se cuelga y baja por el cable | `speed` (11), `hang`, `grabRadius` |
| Ser llevado | `PlayerController.IsCarried` | Ignora input y gravedad; solo cuenta el empuje externo | — |
| Reflector | `Searchlight` | Cono de luz; si ve a Kael 1 s sin nada en medio, lo mata. Torre que barre o dron con ruta | `range`, `halfAngle`, `lockSeconds`, `sweepSpeed` |
| Plato giratorio | `SpinningPlatform` | Gira un Rigidbody cinemático; Kael viaja encima | `degreesPerSecond` |
| Juguete en ruta | `PathHazard` | Sigue puntos (vuelta o ida y vuelta) y atropella | `speed`, `killRadius` |
| Péndulo | `SwingingPendulum` | Oscila y barre el camino | `amplitude`, `period` |

El nivel 9 no escala a Kael: los muebles miden 8 veces lo normal (mesa a 6 m, estantería a 17 m). Las texturas se repiten 8 veces menos para que la madera y las telas se vean a esa escala.

## Nivel 10 (El Jardín del Amanecer) y el final del juego
| Pieza | Script | Qué hace | Qué ajustar |
|---|---|---|---|
| Sombra del Olvido | `RisingShadow` | Sube desde el suelo tras el fragmento 6, apaga las luces bajas, mata si cubre a Kael y vuelve abajo al reaparecer | `riseSpeed` (1), `maxHeight` (22), `startDelay` |
| Columpio | `SwingPlatform` | El asiento oscila en arco y lleva a Kael de la valla al roble | `length`, `amplitude` (45), `period` (7) |
| Aspersor | `SweepingBeam` | Chorro de agua a ras de suelo que gira: se salta | `degreesPerSecond`, `length` |
| Plataformas desfasadas | `MovingPlatformActivate.startDelay` | Retrasa el primer movimiento para desfasar plataformas vecinas | `startDelay` |
| Amanecer | `DawnFinale` | Al restaurar el núcleo, el sol y el ambiente pasan a dorado | `seconds`, colores finales |
| Créditos | `FinalCredits` | Fundido a blanco, frases finales y créditos; Enter vuelve al nivel 1 | `lines` (poner los nombres del equipo) |

## Nivel 9 (El Salto de Fe): la caída final y la cinemática de recuerdos
Tras atrapar el 7.º fragmento, Adán cae al vacío y revive su vida **al revés**: de la ciudad a las estrellas de su infancia. La caída no dura un tiempo fijo: dura lo que duran los recuerdos (~97 s) más lo que tarde el jugador en tomar cada mano. Toda la caída tiene una luz clara y cálida propia (`CutAtmosphere` en la raíz de la cinemática) y el fondo (cielo, niebla y color de cámara) **pasa poco a poco a blanco** hasta el final.

| Pieza | Script | Qué hace | Qué ajustar |
|---|---|---|---|
| Caída final | `FallFinaleSequence` | Desactiva peligros y KillZone, mantiene la caída a velocidad constante y, si tiene cinemática, espera a que termine; luego lanza `LevelCompleted` | `fallSpeed` (-13), `memoryCinematic` |
| Cinemática | `FallMemoryCinematic` | Recorre los recuerdos (*beats*) en orden; muestra frases de la voz (HUD) y de los recuerdos (subtítulo cálido); oculta contadores y vidas | `beats`, `flashIn/Hold/Out`, prioridades de cámara |
| Recuerdo de paso | `MemoryBeat.staging = DePaso` | La escena sube junto a Adán (se coloca respecto a él cada fotograma, más despacio al pasar a su lado) | `passByOffset`, `riseFrom`, `riseTo` |
| Recuerdo de corte | `MemoryBeat.staging = Corte` | Destello blanco y salto a una escena lejana (x = ±3000) con su propia `CinemachineCamera` | `cutCamera`, `seconds` |
| Tomar la mano | `MemoryBeat.waitForHand` | En `handAt` el recuerdo se congela y espera **sin límite** a Espacio / F / botón sur / botón oeste | `handAt`, `handPrompt` |
| Animaciones | `MemoryVignette` y derivadas | Reciben el progreso del recuerdo (0–1): si se espera la mano, todo queda congelado | ver abajo |
| Luz del corte | `CutAtmosphere` | Cambia ambiente, niebla y sol durante un corte (penumbra, noche) y los devuelve al terminar | colores, `fogDensity`, `sunFactor` |
| Paso a blanco | `FallMemoryCinematic.fadeToWhite` | Sube la exposición del cielo y lleva niebla y fondo a blanco según avanza la cinemática (en los cortes se pausa) | `whiteColor`, `whiteFogDensity`, `whiteSkyExposure` |
| Frase final | `FinalCredits.appendAttemptsLine` | Antes del título: "Lo intentaste N veces. Y sigues aquí." con `PlayerProgress.Attempts` | `attemptsLineSeconds` |

Guion (en `Editor/FragmentoSceneBuilder.Nivel09Recuerdos.cs`):

| # | Recuerdo | Forma | Animación |
|---|---|---|---|
| 0 | El salto | caída | — |
| 1 | La ciudad deja de mirar (nivel 6) | de paso | `LightsSwitchOff`: los 4 reflectores parpadean y se apagan |
| 2 | La madre (nivel 7) | corte + **abrazo** | `EmbraceVignette` (ella abre los brazos; al pulsar, Adán entra y se abrazan), `DissolveIntoLight` (después se hace luz), `CandleFlicker`, etiqueta "Mamá" (`MemoryLabel`) |
| 3 | El padre se va (nivel 5) | de paso | `FatherLeaves`: el padre se aleja; los lobos se sientan y se vuelven luciérnagas; etiqueta "Padre" |
| 4 | Los hermanos (nivel 4) | corte + **soltar la leña** | `SiblingsPlay`: los hermanos llegan corriendo y lo rodean; al pulsar, lanza la leña y juegan |
| 5 | Las estrellas (nivel 3) | corte | `StarsReveal`: el cielo se llena de estrellas y sale la luna sobre el río |
| 6 | La voz | de paso | La madre y los hermanos susurran "Aún no quieres irte…"; niebla blanca y créditos |

- **Demuestra:** máquina de estados secuencial con corrutinas, cámaras virtuales con prioridades (Cinemachine), animación procedural por progreso e input que bloquea el flujo.
- **Pruebas:** `Nivel09Tests` comprueba los 7 recuerdos, las 2 manos, los 2 cortes, que la cinemática espera sin pulsar y continúa al pulsar Espacio, y la frase de los intentos.

## Arreglos de diciembre 2026: tiempos de voz, mando y NavMesh

- **Cinemáticas anidadas (`GameEvents.CinematicDepth`).** `CinematicEnded` solo se lanza cuando se cierra la última cinemática abierta, y el contador vuelve a 0 al descargar una escena. Así una cámara de evento que termina ya no devuelve el control mientras sigue otra cosa (por ejemplo, el cierre del nivel).
- **La narración manda (`FragmentManager`).** Cada fragmento abre una cinemática mientras se narra (una frase o una secuencia) y la cierra cuando termina la voz. Avisa con `DialogueSequenceChanged`.
  - `CameraEventShot` mantiene la toma hasta que acaba la narración.
  - `HUDController` deja el texto en pantalla lo que dura la voz (`VoiceStarted`, que lanza `VoicePlayer` con la duración del clip).
  - Resultado: ya no se recoge otro fragmento a mitad de un audio.
- **Cierre del nivel (`ExitPortal`).** Al restaurarse el núcleo, Kael queda quieto hasta que acaban la onda de luz, la apertura del disco y la narración del último fragmento, lo que dure más.
  - Solo entonces se activa el trigger y la narradora dice la frase de cierre del nivel (`LevelPresentation.PortalLine`; ya no dice "El portal está abierto").
  - `LivesManager` espera a que termine la voz de "Aún no quieres irte… vuelve a intentarlo" antes de recargar.
- **Mando y teclado (`Input/InputDeviceTracker.cs`, `Input/InputPrompts.cs`, `UI/PromptLabel.cs`).**
  - El tracker detecta el último dispositivo usado; ignora el ruido de un stick suelto o de un ratón que se mueve un píxel.
  - Los textos llevan fichas como `{luz}`, `{correr}` o `{saltar}`, que se dibujan como iconos (sprites TMP del atlas CC0 de Kenney, creado por `FragmentoSceneBuilder.Iconos.cs`).
  - `"pantalla||voz"` separa lo que se lee de lo que se dice: las voces no nombran teclas. `VoiceLibrary` busca la voz por la parte hablada.
- **Panel de controles y barra del Pulso.**
  - `ControlsPanel` muestra a la izquierda los controles y un consejo propios del nivel (`ControlHintsFor`).
  - `LightPulseMeter` es la barra segmentada abajo a la izquierda: se vacía al usar el Pulso (`LightPulseCharging`), se rellena apagada y brilla como un neón cuando está lista.
- **Menús.**
  - `UISelectionKeeper` nunca deja la UI sin selección: el ratón selecciona al pasar por encima y el mando o las flechas recuperan el último botón. Antes, tras mover el ratón, el mando dejaba de responder.
  - La pausa pide confirmación antes de volver al menú.
  - El menú de inicio tiene un selector de niveles con miniaturas: `FragmentoSceneBuilder.Selector.cs` las fotografía y todos los niveles están desbloqueados.
- **Enemigos de suelo (`Enemies/NavPathFollower.cs`).**
  - Lobos y Ecos siguen rutas sobre una NavMesh que el constructor hornea en los niveles 5 y 7 (`LevelTheme.BakeNavMesh`).
  - Así rodean casas, rocas y troncos y entran por las puertas. Sin malla, vuelven a su movimiento antiguo.
  - Las sombras rojas (`RedSentinel`) resbalan por los sólidos en vez de atravesarlos.
- **Reflectores (`Searchlight`).**
  - Para ver a Kael necesitan alcanzar dos de tres puntos de su cuerpo (tobillos, pecho y cabeza), así que agacharse tras un coche funciona.
  - El cono visible se recorta con cinco rayos contra el entorno.
- **Nivel 9 (`PanoramaAwakening`).** Al recoger el fragmento de la azotea, las ocho maquetas encienden su base y flotan una tras otra. Se detienen cuando en la caída se apaga la primera luz de la ciudad (`MemoryLightsOff`).
- **Pueblo.** En el nivel 7 no se puede correr y se camina al 60 % (`PlayerController.levelSpeedMultiplier`).

