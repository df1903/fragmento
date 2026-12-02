using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   Es el "tablón de anuncios" del juego: una lista de eventos C# a la que cualquier script
///   puede avisar ("recogí un fragmento") o suscribirse ("avísame cuando se recoja un fragmento").
///
/// POR QUÉ EXISTE
///   Para que los sistemas no se conozcan entre sí. El fragmento no sabe que existe un puente;
///   solo avisa de que fue recogido. Así cada script se puede explicar, probar y cambiar por separado
///   (patrón Observer).
///
/// CÓMO SE USA
///   Para avisar:      GameEvents.RaiseFragmentCollected(datos);
///   Para escuchar:    en OnEnable  -> GameEvents.FragmentCollected += MiMetodo;
///                     en OnDisable -> GameEvents.FragmentCollected -= MiMetodo;   (¡siempre darse de baja!)
///   Solo esta clase puede lanzar los eventos; por eso existen los métodos Raise...
/// </summary>
public static class GameEvents
{
    /// <summary>Kael absorbió un fragmento (lo lanza <see cref="Fragment"/>).</summary>
    public static event Action<FragmentData> FragmentCollected;

    /// <summary>Cambió el contador: (recogidos, total). Lo lanza <see cref="FragmentManager"/>.</summary>
    public static event Action<int, int> FragmentCountChanged;

    /// <summary>Hay que ejecutar el evento de mundo con ese id (lo lanza <see cref="FragmentManager"/>).</summary>
    public static event Action<string> WorldEventRequested;

    /// <summary>Terminó la animación del evento de mundo con ese id.</summary>
    public static event Action<string> WorldEventFinished;

    /// <summary>Empieza un momento en que el jugador no debe moverse (p. ej. cámara de evento).</summary>
    public static event Action CinematicStarted;

    /// <summary>Termina ese momento y el jugador recupera el control.</summary>
    public static event Action CinematicEnded;

    /// <summary>Empezó a sonar una voz; lleva la duración del clip en segundos (lo lanza VoicePlayer).</summary>
    public static event Action<float> VoiceStarted;

    /// <summary>Empieza (true) o termina (false) una secuencia de diálogo de un fragmento (FragmentManager).</summary>
    public static event Action<bool> DialogueSequenceChanged;

    /// <summary>El Pulso de luz se usó y empieza a recargarse durante esos segundos (lo lanza LightPulse).</summary>
    public static event Action<float> LightPulseCharging;

    /// <summary>El jugador cambió de dispositivo: true = mando, false = teclado y ratón (InputDeviceTracker).</summary>
    public static event Action<bool> InputDeviceChanged;

    /// <summary>En la caída del nivel 9 se apaga la primera luz del recuerdo de la ciudad (LightsSwitchOff).</summary>
    public static event Action MemoryLightsOff;

    public static void RaiseVoiceStarted(float seconds) => VoiceStarted?.Invoke(seconds);
    public static void RaiseDialogueSequenceChanged(bool playing) => DialogueSequenceChanged?.Invoke(playing);
    public static void RaiseLightPulseCharging(float seconds) => LightPulseCharging?.Invoke(seconds);
    public static void RaiseInputDeviceChanged(bool gamepad) => InputDeviceChanged?.Invoke(gamepad);
    public static void RaiseMemoryLightsOff() => MemoryLightsOff?.Invoke();

    /// <summary>Una cinemática esconde todo el HUD (la caída final): las piezas añadidas al HUD se ocultan solas.</summary>
    public static event Action HudHidden;

    public static void RaiseHudHidden() => HudHidden?.Invoke();

    /// <summary>Hay un texto corto para mostrar al jugador en el HUD.</summary>
    public static event Action<string> MessageRequested;

    /// <summary>Indica qué hablante dice el siguiente mensaje del HUD (Default = sin etiqueta).</summary>
    public static event Action<DialogueSpeaker> SpeakerChanged;

    /// <summary>Un personaje dice esta frase como subtítulo de cinemática (lo lanza <see cref="FallMemoryCinematic"/>).
    /// <see cref="VoicePlayer"/> la escucha, igual que MessageRequested, para ponerle voz.</summary>
    public static event Action<string> SubtitleShown;

    /// <summary>Empieza (true) o termina (false) de sonar una voz. Los efectos de sonido bajan mientras tanto (SfxSource).</summary>
    public static event Action<bool> VoiceSpeakingChanged;

    /// <summary>Kael cayó al vacío (lo lanza <see cref="KillZone"/>).</summary>
    public static event Action PlayerFell;

    /// <summary>Cambiaron las vidas: (actuales, máximas). Lo lanza <see cref="LivesManager"/>.</summary>
    public static event Action<int, int> LivesChanged;

    /// <summary>Cambió el número de intentos acumulados en la partida (lo lanza <see cref="PlayerPowerUp"/>).</summary>
    public static event Action<int> AttemptsChanged;

    /// <summary>Se agotaron las vidas y empieza el fundido a negro antes de reiniciar: (mensaje, segundos de fundido).</summary>
    public static event Action<string, float> LevelRestarting;

    /// <summary>Kael murió por cualquier causa (caída o enemigo). <see cref="RespawnManager"/> lo devuelve al checkpoint.</summary>
    public static event Action PlayerDied;

    /// <summary>Kael pisó una isla nueva: este es su punto de reaparición (lo lanza <see cref="CheckpointZone"/>).</summary>
    public static event Action<Vector3> CheckpointReached;

    /// <summary>Hay que devolver a Kael a esta posición (lo lanza <see cref="RespawnManager"/>).</summary>
    public static event Action<Vector3> PlayerRespawned;

    /// <summary>El Núcleo quedó restaurado en el pedestal (lo lanza <see cref="CoreRestoration"/>).</summary>
    public static event Action CoreRestored;

    /// <summary>Kael cruzó el Portal de Salida (lo lanza <see cref="ExitPortal"/>).</summary>
    public static event Action LevelCompleted;

    /// <summary>Un evento de mundo pide una cámara breve que mire a este objeto durante N segundos.</summary>
    public static event Action<Transform, float> EventShotRequested;

    /// <summary>Kael lanzó un Pulso de luz: (centro, radio). Enciende faros y aturde enemigos (lo lanza <see cref="LightPulse"/>).</summary>
    public static event Action<Vector3, float> LightPulsed;

    public static void RaiseLightPulsed(Vector3 center, float radius) => LightPulsed?.Invoke(center, radius);
    public static void RaiseCoreRestored() => CoreRestored?.Invoke();
    public static void RaiseLevelCompleted() => LevelCompleted?.Invoke();
    public static void RaiseEventShotRequested(Transform focus, float seconds) => EventShotRequested?.Invoke(focus, seconds);
    public static void RaiseFragmentCollected(FragmentData data) => FragmentCollected?.Invoke(data);
    public static void RaiseFragmentCountChanged(int collected, int total) => FragmentCountChanged?.Invoke(collected, total);
    public static void RaiseWorldEventRequested(string eventId) => WorldEventRequested?.Invoke(eventId);
    public static void RaiseWorldEventFinished(string eventId) => WorldEventFinished?.Invoke(eventId);
    /// <summary>
    /// Cuántas cinemáticas siguen abiertas (Started sin su Ended). CinematicEnded solo se lanza al cerrarse la
    /// última: así una cámara de evento que acaba no devuelve el control mientras sigue el cierre del nivel.
    /// Se pone a 0 al descargar una escena (el portal y el reinicio abren una cinemática que nunca cierran).
    /// </summary>
    public static int CinematicDepth { get; private set; }

    public static void RaiseCinematicStarted()
    {
        CinematicDepth++;
        CinematicStarted?.Invoke();
    }

    public static void RaiseCinematicEnded()
    {
        CinematicDepth = Mathf.Max(0, CinematicDepth - 1);
        if (CinematicDepth == 0)
        {
            CinematicEnded?.Invoke();
        }
    }
    public static void RaiseMessageRequested(string message) => MessageRequested?.Invoke(message);
    public static void RaiseSpeakerChanged(DialogueSpeaker speaker) => SpeakerChanged?.Invoke(speaker);
    public static void RaiseSubtitleShown(string text) => SubtitleShown?.Invoke(text);
    public static void RaiseVoiceSpeakingChanged(bool speaking) => VoiceSpeakingChanged?.Invoke(speaking);
    public static void RaisePlayerDied() => PlayerDied?.Invoke();
    public static void RaiseLivesChanged(int current, int max) => LivesChanged?.Invoke(current, max);
    public static void RaiseAttemptsChanged(int attempts) => AttemptsChanged?.Invoke(attempts);
    public static void RaiseLevelRestarting(string message, float fadeSeconds) => LevelRestarting?.Invoke(message, fadeSeconds);

    // Caer al vacío también es una muerte: se avisa de las dos cosas.
    public static void RaisePlayerFell()
    {
        PlayerFell?.Invoke();
        PlayerDied?.Invoke();
    }
    public static void RaiseCheckpointReached(Vector3 position) => CheckpointReached?.Invoke(position);
    public static void RaisePlayerRespawned(Vector3 position) => PlayerRespawned?.Invoke(position);

    /// <summary>
    /// Los eventos estáticos sobreviven entre sesiones de Play si el Editor no recarga el dominio
    /// (Enter Play Mode Options). Este método los vacía cada vez que arranca el juego.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents()
    {
        FragmentCollected = null;
        FragmentCountChanged = null;
        WorldEventRequested = null;
        WorldEventFinished = null;
        CinematicStarted = null;
        CinematicEnded = null;
        MessageRequested = null;
        SpeakerChanged = null;
        SubtitleShown = null;
        VoiceSpeakingChanged = null;
        PlayerFell = null;
        PlayerDied = null;
        LivesChanged = null;
        AttemptsChanged = null;
        LevelRestarting = null;
        CheckpointReached = null;
        PlayerRespawned = null;
        CoreRestored = null;
        LevelCompleted = null;
        EventShotRequested = null;
        LightPulsed = null;
        VoiceStarted = null;
        DialogueSequenceChanged = null;
        LightPulseCharging = null;
        InputDeviceChanged = null;
        MemoryLightsOff = null;
        HudHidden = null;
        CinematicDepth = 0;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        CinematicDepth = 0;
    }
}
