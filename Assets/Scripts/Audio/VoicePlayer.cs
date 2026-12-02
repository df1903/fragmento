using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Pone voz a los textos del juego: cuando sale un mensaje en el HUD (pistas, fragmentos, "Aún no quieres
///   irte"), un subtítulo de los recuerdos o el mensaje de reinicio, busca su voz en la <see cref="VoiceLibrary"/>
///   y la reproduce.
///   - Si habla OTRO personaje, la frase nueva espera su turno (cola): ya no se corta al narrador del último
///     fragmento cuando empieza a hablar Adán.
///   - Si es el MISMO personaje (p. ej. saltar las pistas con Espacio), la nueva reemplaza a la anterior.
///   - El mensaje de reinicio (se agotaron las vidas) corta todo.
///   Mientras alguien habla avisa con GameEvents.VoiceSpeakingChanged para que los efectos bajen (SfxSource).
///
/// POR QUÉ EXISTE
///   Para que las voces no toquen a ningún otro sistema: solo escucha GameEvents (MessageRequested, SubtitleShown,
///   LevelRestarting). Un texto sin voz en la librería simplemente se queda en pantalla, como antes.
///
/// CÓMO SE USA
///   Uno por escena (objeto "Voces", lo crea el constructor), con la librería asignada. El sonido es 2D y se
///   detiene con la pausa (AudioListener.pause) como el resto del mundo.
/// </summary>
public class VoicePlayer : MonoBehaviour
{
    [SerializeField] private VoiceLibrary library;

    [Tooltip("Volumen general de las voces.")]
    [Range(0f, 1f)] [SerializeField] private float volume = 1f;

    [Tooltip("Frases que pueden esperar turno a la vez; si llegan más, se descartan las más viejas.")]
    [SerializeField] private int maxQueued = 3;

    private readonly List<AudioSource> sources = new List<AudioSource>();
    private readonly Queue<VoiceEntry> queue = new Queue<VoiceEntry>();
    private VoiceEntry current;
    private bool wasSpeaking;

    public VoiceLibrary Library => library;

    /// <summary>Texto de la última frase que empezó a sonar (para pruebas).</summary>
    public string LastSpoken { get; private set; }

    /// <summary>Frases esperando turno (para pruebas).</summary>
    public int QueuedCount => queue.Count;

    /// <summary>True si alguna capa sigue sonando o esperando su retraso.</summary>
    public bool IsSpeaking
    {
        get
        {
            foreach (AudioSource source in sources)
            {
                if (source.isPlaying)
                {
                    return true;
                }
            }
            return false;
        }
    }

    /// <summary>Configura la librería desde código (lo usa el constructor de escena).</summary>
    public void Setup(VoiceLibrary voiceLibrary)
    {
        library = voiceLibrary;
    }

    private void OnEnable()
    {
        GameEvents.MessageRequested += OnText;
        GameEvents.SubtitleShown += OnText;
        GameEvents.LevelRestarting += OnLevelRestarting;
    }

    private void OnDisable()
    {
        GameEvents.MessageRequested -= OnText;
        GameEvents.SubtitleShown -= OnText;
        GameEvents.LevelRestarting -= OnLevelRestarting;
        if (wasSpeaking)
        {
            wasSpeaking = false;
            GameEvents.RaiseVoiceSpeakingChanged(false);
        }
    }

    private void OnText(string text)
    {
        Speak(text);
    }

    private void OnLevelRestarting(string message, float fadeSeconds)
    {
        Speak(message, true);
    }

    /// <summary>
    /// Dice un texto si tiene voz en la librería (false si no la tiene). Con "interrupt" corta lo que suene;
    /// si no, espera a que termine otro personaje.
    /// </summary>
    public bool Speak(string text, bool interrupt = false)
    {
        if (library == null || !library.TryGet(text, out VoiceEntry entry) || entry.layers == null || entry.layers.Length == 0)
        {
            return false;
        }

        bool busy = current != null && IsSpeaking;
        if (interrupt || !busy || current.speaker == entry.speaker)
        {
            if (interrupt)
            {
                queue.Clear();
            }
            Play(entry);
        }
        else
        {
            queue.Enqueue(entry);
            while (queue.Count > Mathf.Max(1, maxQueued))
            {
                queue.Dequeue();
            }
        }
        return true;
    }

    private void Update()
    {
        bool speaking = IsSpeaking;
        if (!speaking && queue.Count > 0)
        {
            Play(queue.Dequeue());
            speaking = IsSpeaking;
        }

        if (speaking != wasSpeaking)
        {
            wasSpeaking = speaking;
            GameEvents.RaiseVoiceSpeakingChanged(speaking);
        }
    }

    private void Play(VoiceEntry entry)
    {
        StopSources();
        for (int i = 0; i < entry.layers.Length; i++)
        {
            VoiceLayer layer = entry.layers[i];
            if (layer == null || layer.clip == null)
            {
                continue;
            }

            AudioSource source = SourceAt(i);
            source.clip = layer.clip;
            source.pitch = layer.pitch;
            source.volume = volume * layer.volume;
            source.panStereo = layer.pan;
            source.PlayDelayed(Mathf.Max(0f, layer.delay));
        }

        current = entry;
        LastSpoken = entry.text;

        // Avisa cuánto dura (la capa más larga, con su retraso y su tono): el HUD deja el texto ese tiempo y las
        // cámaras de evento y la pantalla de reinicio esperan a que termine en vez de cortarla.
        float seconds = 0f;
        foreach (VoiceLayer layer in entry.layers)
        {
            if (layer != null && layer.clip != null)
            {
                seconds = Mathf.Max(seconds, Mathf.Max(0f, layer.delay) + layer.clip.length / Mathf.Max(0.1f, Mathf.Abs(layer.pitch)));
            }
        }
        LastDuration = seconds;
        GameEvents.RaiseVoiceStarted(seconds);
    }

    /// <summary>Duración en segundos de la última frase que empezó a sonar.</summary>
    public float LastDuration { get; private set; }

    /// <summary>Corta lo que esté sonando y vacía la cola.</summary>
    public void Stop()
    {
        queue.Clear();
        StopSources();
        current = null;
    }

    private void StopSources()
    {
        foreach (AudioSource source in sources)
        {
            source.Stop();
        }
    }

    // Una fuente por capa; se crean la primera vez que hacen falta.
    private AudioSource SourceAt(int index)
    {
        while (sources.Count <= index)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // 2D: la voz se oye igual esté donde esté la cámara
            source.loop = false;
            sources.Add(source);
        }
        return sources[index];
    }
}
