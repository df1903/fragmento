using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Cómo se presenta un recuerdo durante la caída.</summary>
public enum MemoryStaging
{
    /// <summary>Solo la caída (frases de la voz, sin escena).</summary>
    Caida,
    /// <summary>La escena sube junto a Adán mientras cae.</summary>
    DePaso,
    /// <summary>Corte breve: destello blanco y la cámara salta a la escena del recuerdo.</summary>
    Corte,
}

/// <summary>Quién dice una frase: la voz de la conciencia (mensaje del HUD) o alguien del recuerdo (subtítulo).</summary>
public enum MemoryVoice
{
    Conciencia,
    Recuerdo,
}

/// <summary>Una frase de un recuerdo: en qué segundo del recuerdo aparece y quién la dice.</summary>
[Serializable]
public class MemoryLine
{
    public float at;
    [TextArea] public string text;
    public MemoryVoice voice = MemoryVoice.Conciencia;
    public float seconds = 3.5f;

    public MemoryLine() { }

    public MemoryLine(float at, string text, MemoryVoice voice, float seconds = 3.5f)
    {
        this.at = at;
        this.text = text;
        this.voice = voice;
        this.seconds = seconds;
    }
}

/// <summary>Un recuerdo de la caída final (un "beat" de la cinemática).</summary>
[Serializable]
public class MemoryBeat
{
    public string name;
    public MemoryStaging staging = MemoryStaging.Caida;
    [Tooltip("Raíz de la escena del recuerdo (vacío en los tramos de solo caída).")]
    public Transform scene;
    [Tooltip("Cámara del corte (solo en recuerdos de tipo Corte).")]
    public CinemachineCamera cutCamera;
    public float seconds = 8f;

    [Header("Tomar la mano")]
    public bool waitForHand;
    [Range(0f, 1f)] public float handAt = 0.5f;
    public string handPrompt = "Pulsa {mano} para tomar su mano";

    [Header("De paso")]
    [Tooltip("Posición respecto a Adán: X a los lados, Y extra, Z por delante (hacia donde mira la cámara de caída).")]
    public Vector3 passByOffset = new Vector3(-5f, 0f, 14f);
    public float riseFrom = -30f;
    public float riseTo = 18f;

    public MemoryLine[] lines = new MemoryLine[0];

    /// <summary>True si el corte tiene cámara (las pruebas no referencian Cinemachine).</summary>
    public bool HasCutCamera => cutCamera != null;
}

/// <summary>
/// QUÉ HACE
///   La cinemática de recuerdos de la caída final del Nivel 9. Recorre en orden una lista de recuerdos ("beats"):
///   unos suben junto a Adán mientras cae (De paso), otros son un corte breve con destello blanco a una escena
///   aparte (Corte). En algunos el recuerdo se detiene hasta que el jugador pulsa el botón para tomar una mano.
///   Muestra las frases de la voz (HUD) y las de los recuerdos (subtítulos).
///
/// POR QUÉ EXISTE
///   La caída final es el clímax: Adán revive su vida al revés, de la ciudad a las estrellas de su infancia.
///   La duración no es fija: crece con lo que tarde el jugador en tomar cada mano. Por eso <see cref="FallFinaleSequence"/>
///   no usa un temporizador cuando hay cinemática: espera a <see cref="IsFinished"/>.
///
/// CÓMO SE USA
///   Lo construye Fragmento > Construir Nivel 9 y lo arranca FallFinaleSequence con <see cref="Play"/>.
///   Los recuerdos, sus textos y tiempos se editan en el constructor (FragmentoSceneBuilder.Nivel09Recuerdos.cs)
///   o en el Inspector. Las animaciones de cada escena son componentes <see cref="MemoryVignette"/>.
///   Mientras dura bloquea el control (CinematicStarted) y la cámara de caída tiene prioridad sobre la de Kael.
/// </summary>
public class FallMemoryCinematic : MonoBehaviour
{
    [SerializeField] private MemoryBeat[] beats = new MemoryBeat[0];

    [Header("Cámaras")]
    [Tooltip("Cámara que encuadra a Adán durante la caída (sigue a Kael, mira hacia delante).")]
    [SerializeField] private CinemachineCamera fallCamera;
    [SerializeField] private int fallCameraPriority = 15;
    [SerializeField] private int cutCameraPriority = 30;

    [Tooltip("Luz de toda la caída (más clara y cálida que el atardecer del edificio). Los cortes ponen la suya encima.")]
    [SerializeField] private CutAtmosphere fallAtmosphere;

    [Tooltip("Música de la caída: sustituye con un fundido cruzado a la de la subida (MusicPlayer).")]
    [SerializeField] private AudioClip fallMusic;
    [SerializeField] private float musicCrossfadeSeconds = 4f;

    [Header("Paso a blanco del fondo")]
    [Tooltip("Durante la caída, el cielo, la niebla y el fondo pasan poco a poco a blanco (fuera de los cortes).")]
    [SerializeField] private bool fadeToWhite = true;
    [SerializeField] private Color whiteColor = new Color(1f, 0.99f, 0.96f);
    [Tooltip("Densidad de la niebla al final: la ciudad de abajo se disuelve en el blanco.")]
    [SerializeField] private float whiteFogDensity = 0.012f;
    [Tooltip("Exposición final del cielo (skybox procedural): con valores altos se ve blanco.")]
    [SerializeField] private float whiteSkyExposure = 8f;

    [Header("Interfaz")]
    [SerializeField] private CanvasGroup flashGroup;
    [SerializeField] private CanvasGroup subtitleGroup;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private CanvasGroup promptGroup;
    [SerializeField] private TMP_Text promptText;
    [Tooltip("Partes del HUD que se ocultan durante la cinemática (contador, intentos, vidas).")]
    [SerializeField] private GameObject[] hideDuringCinematic = new GameObject[0];

    [Header("Destello de los cortes (segundos)")]
    [SerializeField] private float flashIn = 0.35f;
    [Tooltip("Blanco total mientras la cámara cambia (debe cubrir la mezcla de 1 s del CinemachineBrain).")]
    [SerializeField] private float flashHold = 1.1f;
    [SerializeField] private float flashOut = 0.6f;

    private PlayerController player;
    private MemoryBeat activeBeat;
    private InputAction handAction;
    private Coroutine subtitleRoutine;
    private float timeScale = 1f;
    private bool autoHand;

    // Valores al empezar la caída, para el paso a blanco.
    private bool whiteReady;
    private Color startFogColor, startBackground;
    private float startFogDensity, startSkyExposure;
    private Color startSkyTint, startGroundColor;
    private Material skyInstance;
    private Camera mainCamera;

    /// <summary>Cuánto ha pasado el fondo a blanco (0 al saltar, 1 al terminar la caída). Para pruebas.</summary>
    public float WhiteProgress { get; private set; }

    public int BeatCount => beats.Length;
    public bool IsPlaying { get; private set; }
    public bool IsFinished { get; private set; }
    public int CurrentBeatIndex { get; private set; } = -1;
    public string CurrentBeatName => CurrentBeatIndex >= 0 && CurrentBeatIndex < beats.Length ? beats[CurrentBeatIndex].name : "";
    /// <summary>Progreso del recuerdo actual (0 a 1). Se detiene mientras se espera la mano.</summary>
    public float CurrentBeatProgress { get; private set; }
    public bool IsWaitingForHand { get; private set; }
    public int HandsTaken { get; private set; }

    /// <summary>Progreso del último recuerdo (0 hasta que empieza). FallFinaleSequence lo usa para la niebla final.</summary>
    public float LastBeatProgress => beats.Length > 0 && CurrentBeatIndex == beats.Length - 1 ? CurrentBeatProgress : (IsFinished ? 1f : 0f);

    /// <summary>Duración sin contar las esperas de las manos: recuerdos + destellos de los cortes (segundos).</summary>
    public float BaseDurationSeconds
    {
        get
        {
            float total = 0f;
            foreach (MemoryBeat beat in beats)
            {
                total += beat.seconds;
                if (beat.staging == MemoryStaging.Corte)
                {
                    total += 2f * (flashIn + flashHold + flashOut);
                }
            }
            return total;
        }
    }

    public MemoryBeat GetBeat(int index) => beats[index];

    public void Setup(MemoryBeat[] memoryBeats, CinemachineCamera camera)
    {
        beats = memoryBeats;
        fallCamera = camera;
    }

    public void SetAtmosphere(CutAtmosphere atmosphere) => fallAtmosphere = atmosphere;

    public void SetFallMusic(AudioClip music) => fallMusic = music;

    /// <summary>Música de la caída (para pruebas).</summary>
    public AudioClip FallMusic => fallMusic;

    public void SetupInterface(CanvasGroup flash, CanvasGroup subtitles, TMP_Text subtitle, CanvasGroup prompt, TMP_Text promptLabel, GameObject[] hudToHide)
    {
        flashGroup = flash;
        subtitleGroup = subtitles;
        subtitleText = subtitle;
        promptGroup = prompt;
        promptText = promptLabel;
        hideDuringCinematic = hudToHide ?? new GameObject[0];
    }

    /// <summary>Pruebas: acelera la cinemática (2 = el doble de rápido).</summary>
    public void SetTimeScaleForTest(float scale) => timeScale = Mathf.Max(0.01f, scale);

    /// <summary>Pruebas: las manos se toman solas, sin esperar el botón.</summary>
    public void SetAutoHandForTest(bool value) => autoHand = value;

    /// <summary>Pruebas: hace que la cinemática completa (sin esperas) dure unos "seconds" y toma las manos sola.</summary>
    public void CompressForTest(float seconds)
    {
        SetTimeScaleForTest(BaseDurationSeconds / Mathf.Max(0.05f, seconds));
        SetAutoHandForTest(true);
    }

    private void Awake()
    {
        foreach (MemoryBeat beat in beats)
        {
            if (beat.scene != null)
            {
                beat.scene.gameObject.SetActive(false);
            }

            if (beat.cutCamera != null)
            {
                beat.cutCamera.Priority = 0;
            }
        }

        if (fallCamera != null)
        {
            fallCamera.Priority = 0;
        }

        SetAlpha(flashGroup, 0f);
        SetAlpha(subtitleGroup, 0f);
        SetAlpha(promptGroup, 0f);
    }

    private void OnEnable()
    {
        // Mismo patrón que LightPulse y PlayerController: la acción se crea en código (teclado y mando).
        handAction = new InputAction("TomarLaMano", InputActionType.Button);
        handAction.AddBinding("<Keyboard>/space");
        handAction.AddBinding("<Keyboard>/f");
        handAction.AddBinding("<Gamepad>/buttonSouth");
        handAction.AddBinding("<Gamepad>/buttonWest");
        handAction.Enable();
    }

    private void OnDisable()
    {
        handAction?.Disable();
        handAction?.Dispose();
        handAction = null;
    }

    /// <summary>Arranca la cinemática en este mismo componente. Lo llama FallFinaleSequence al empezar la caída.</summary>
    public void Begin(PlayerController fallingPlayer) => StartCoroutine(Play(fallingPlayer));

    /// <summary>Reproduce todos los recuerdos en orden.</summary>
    public IEnumerator Play(PlayerController fallingPlayer)
    {
        if (IsPlaying || IsFinished)
        {
            yield break;
        }

        player = fallingPlayer;
        IsPlaying = true;
        GameEvents.RaiseCinematicStarted();
        if (fallAtmosphere != null)
        {
            fallAtmosphere.BeginMemory(); // se queda hasta los créditos: la caída va hacia la luz
        }

        PrepareWhiteFade();
        if (fallMusic != null && MusicPlayer.Current != null)
        {
            MusicPlayer.Current.CrossfadeTo(fallMusic, musicCrossfadeSeconds);
        }

        if (fallCamera != null)
        {
            fallCamera.Priority = fallCameraPriority;
        }

        // En juego normal, deja que termine la secuencia de diálogo del Fragmento 7 antes de ocultar el HUD
        // y arrancar el primer subtítulo de la caída ("El salto"), evitando que se pisen texto o voz.
        if (timeScale <= 1.01f)
        {
            FragmentManager fragmentManager = FindFirstObjectByType<FragmentManager>();
            float waitElapsed = 0f;
            while (fragmentManager != null && fragmentManager.IsPlayingDialogueSequence && waitElapsed < 15f)
            {
                waitElapsed += Time.deltaTime;
                yield return null;
            }
        }

        foreach (GameObject hudPart in hideDuringCinematic)
        {
            if (hudPart != null)
            {
                hudPart.SetActive(false);
            }
        }
        GameEvents.RaiseHudHidden(); // la barra del Pulso y el panel de controles también se van

        for (int i = 0; i < beats.Length; i++)
        {
            CurrentBeatIndex = i;
            yield return PlayBeat(beats[i]);
        }

        IsPlaying = false;
        IsFinished = true;
    }

    private IEnumerator PlayBeat(MemoryBeat beat)
    {
        CurrentBeatProgress = 0f;
        bool cut = beat.staging == MemoryStaging.Corte && beat.cutCamera != null;
        MemoryVignette[] vignettes = beat.scene != null ? beat.scene.GetComponentsInChildren<MemoryVignette>(true) : new MemoryVignette[0];

        // En un corte, la escena aparece y su ambiente se aplica bajo el blanco total del destello.
        Action begin = () =>
        {
            if (beat.scene != null)
            {
                beat.scene.gameObject.SetActive(true);
            }

            activeBeat = beat;
            PlaceActiveScene();
            foreach (MemoryVignette vignette in vignettes)
            {
                vignette.BeginMemory();
            }

            if (cut)
            {
                beat.cutCamera.Priority = cutCameraPriority;
            }
        };

        if (cut)
        {
            yield return Flash(begin);
        }
        else
        {
            begin();
        }

        bool[] shown = new bool[beat.lines != null ? beat.lines.Length : 0];
        bool handDone = !beat.waitForHand;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, beat.seconds);
        while (elapsed < duration)
        {
            if (!handDone && elapsed >= duration * beat.handAt)
            {
                yield return WaitForHand(beat);
                handDone = true;
                foreach (MemoryVignette vignette in vignettes)
                {
                    vignette.OnHandTaken();
                }
            }

            elapsed += Time.deltaTime * timeScale;
            CurrentBeatProgress = Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < shown.Length; i++)
            {
                if (!shown[i] && elapsed >= beat.lines[i].at)
                {
                    shown[i] = true;
                    Say(beat.lines[i]);
                }
            }

            foreach (MemoryVignette vignette in vignettes)
            {
                vignette.UpdateMemory(CurrentBeatProgress);
            }

            yield return null;
        }

        // Un recuerdo muy corto (pruebas) aún debe pedir la mano antes de terminar.
        if (!handDone)
        {
            yield return WaitForHand(beat);
            foreach (MemoryVignette vignette in vignettes)
            {
                vignette.OnHandTaken();
            }
        }

        Action end = () =>
        {
            foreach (MemoryVignette vignette in vignettes)
            {
                vignette.EndMemory();
            }

            if (cut)
            {
                beat.cutCamera.Priority = 0;
            }

            if (beat.scene != null)
            {
                beat.scene.gameObject.SetActive(false);
            }

            activeBeat = null;
        };

        if (cut)
        {
            yield return Flash(end);
        }
        else
        {
            end();
        }
    }

    private IEnumerator WaitForHand(MemoryBeat beat)
    {
        IsWaitingForHand = true;
        if (!autoHand)
        {
            if (promptText != null)
            {
                promptText.text = InputPrompts.Display(beat.handPrompt);
            }

            SetAlpha(promptGroup, 1f);
            // Un fotograma de margen: la pulsación que pudiera venir de antes no cuenta.
            yield return null;
            while (handAction == null || PauseMenu.IsPaused || !handAction.WasPressedThisFrame())
            {
                yield return null;
            }

            SetAlpha(promptGroup, 0f);
        }

        HandsTaken++;
        IsWaitingForHand = false;
    }

    private void Say(MemoryLine line)
    {
        if (line == null || string.IsNullOrEmpty(line.text))
        {
            return;
        }

        if (line.voice == MemoryVoice.Conciencia || subtitleText == null)
        {
            GameEvents.RaiseMessageRequested(line.text);
            return;
        }

        if (subtitleRoutine != null)
        {
            StopCoroutine(subtitleRoutine);
        }

        subtitleRoutine = StartCoroutine(ShowSubtitle(line.text, line.seconds));
        GameEvents.RaiseSubtitleShown(line.text); // para su voz (VoicePlayer)
    }

    private IEnumerator ShowSubtitle(string text, float seconds)
    {
        subtitleText.text = text;
        yield return Fade(subtitleGroup, 0f, 1f, 0.5f);
        for (float t = 0f; t < seconds; t += Time.deltaTime * timeScale)
        {
            yield return null;
        }

        yield return Fade(subtitleGroup, 1f, 0f, 0.8f);
        subtitleRoutine = null;
    }

    private IEnumerator Flash(Action atPeak)
    {
        yield return Fade(flashGroup, 0f, 1f, flashIn);
        atPeak();
        for (float t = 0f; t < flashHold; t += Time.deltaTime * timeScale)
        {
            yield return null;
        }

        yield return Fade(flashGroup, 1f, 0f, flashOut);
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime * timeScale)
        {
            SetAlpha(group, Mathf.Lerp(from, to, t / seconds));
            yield return null;
        }

        SetAlpha(group, to);
    }

    private static void SetAlpha(CanvasGroup group, float alpha)
    {
        if (group != null)
        {
            group.alpha = alpha;
        }
    }

    private void LateUpdate()
    {
        PlaceActiveScene();
        UpdateWhiteFade();
    }

    private void PrepareWhiteFade()
    {
        if (!fadeToWhite)
        {
            return;
        }

        startFogColor = RenderSettings.fogColor;
        startFogDensity = RenderSettings.fogDensity;
        mainCamera = Camera.main;
        startBackground = mainCamera != null ? mainCamera.backgroundColor : whiteColor;

        // Copia del cielo: así no se modifica el material guardado en el proyecto.
        if (RenderSettings.skybox != null)
        {
            skyInstance = new Material(RenderSettings.skybox);
            RenderSettings.skybox = skyInstance;
            startSkyExposure = skyInstance.HasProperty("_Exposure") ? skyInstance.GetFloat("_Exposure") : 1f;
            startSkyTint = skyInstance.HasProperty("_SkyTint") ? skyInstance.GetColor("_SkyTint") : Color.white;
            startGroundColor = skyInstance.HasProperty("_GroundColor") ? skyInstance.GetColor("_GroundColor") : Color.white;
        }

        whiteReady = true;
    }

    // El blanco avanza con la cinemática (recuerdo actual + su progreso). En los cortes no se toca la niebla: cada
    // corte tiene su propia luz, y al volver la caída sigue blanqueándose desde donde iba.
    private void UpdateWhiteFade()
    {
        if (!whiteReady || beats.Length == 0)
        {
            return;
        }

        float raw = IsFinished ? 1f : Mathf.Clamp01((CurrentBeatIndex + CurrentBeatProgress) / beats.Length);
        WhiteProgress = Mathf.SmoothStep(0f, 1f, raw);
        float t = WhiteProgress;

        if (skyInstance != null)
        {
            if (skyInstance.HasProperty("_Exposure"))
            {
                skyInstance.SetFloat("_Exposure", Mathf.Lerp(startSkyExposure, whiteSkyExposure, t * t));
            }

            if (skyInstance.HasProperty("_SkyTint"))
            {
                skyInstance.SetColor("_SkyTint", Color.Lerp(startSkyTint, whiteColor, t));
            }

            if (skyInstance.HasProperty("_GroundColor"))
            {
                skyInstance.SetColor("_GroundColor", Color.Lerp(startGroundColor, whiteColor, t));
            }
        }

        if (mainCamera != null)
        {
            mainCamera.backgroundColor = Color.Lerp(startBackground, whiteColor, t);
        }

        bool inCut = activeBeat != null && activeBeat.staging == MemoryStaging.Corte;
        if (!inCut)
        {
            RenderSettings.fogColor = Color.Lerp(startFogColor, whiteColor, t);
            RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, whiteFogDensity, t * t);
        }
    }

    // Los recuerdos de paso viajan con Adán: suben desde abajo, van más despacio al pasar a su lado y siguen hacia
    // arriba. Como se colocan respecto a él, da igual cuánto dure la caída, y si el recuerdo espera la mano se queda
    // quieto a su lado.
    private void PlaceActiveScene()
    {
        if (activeBeat == null || activeBeat.staging != MemoryStaging.DePaso || activeBeat.scene == null || player == null)
        {
            return;
        }

        float p = CurrentBeatProgress;
        float slowMiddle = 0.6f * (0.5f + 4f * Mathf.Pow(p - 0.5f, 3f)) + 0.4f * p;
        float height = Mathf.Lerp(activeBeat.riseFrom, activeBeat.riseTo, slowMiddle);
        Vector3 offset = activeBeat.passByOffset;
        activeBeat.scene.position = player.transform.position + new Vector3(offset.x, offset.y + height, offset.z);
    }
}
