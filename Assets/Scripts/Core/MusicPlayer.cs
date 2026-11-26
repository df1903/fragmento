using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Reproduce la música de la escena en bucle: entra con un fundido suave, puede cambiar de pista con un fundido
///   cruzado (la caída final del Nivel 9 pasa de la subida a la música del final) y baja el volumen en la pausa
///   y mientras habla una voz (GameEvents.VoiceSpeakingChanged), para que se entienda lo que dicen.
///
/// POR QUÉ EXISTE
///   Cada nivel tiene su ambiente (NARRATIVA_NIVELES.md, "Evolución sonora"). Un solo componente por escena, sin
///   objetos que sobrevivan entre escenas: al cargar otro nivel suena su propia pista desde el principio.
///
/// CÓMO SE USA
///   Lo crea el constructor de escena en el objeto "Musica" con su pista ("Clip"). Desde código:
///   MusicPlayer.Current.CrossfadeTo(otraPista, segundos). La pausa usa SetDucked(true/false).
///   Todas las pistas son CC0 (ver CREDITS.md).
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [Range(0f, 1f)] [SerializeField] private float volume = 0.55f;
    [SerializeField] private float fadeInSeconds = 3f;
    [Tooltip("Volumen relativo mientras el juego está en pausa.")]
    [Range(0f, 1f)] [SerializeField] private float duckedFactor = 0.35f;

    private AudioSource[] sources;
    private int activeSource;
    private float duck = 1f;
    private float[] fade = { 0f, 0f };

    [Tooltip("Volumen relativo mientras habla una voz.")]
    [Range(0f, 1f)] [SerializeField] private float voiceDuckFactor = 0.5f;
    private float voiceDuck = 1f;
    private bool voiceSpeaking;

    /// <summary>El reproductor de la escena actual (null si la escena no tiene música).</summary>
    public static MusicPlayer Current { get; private set; }

    /// <summary>Pista que suena ahora.</summary>
    public AudioClip CurrentClip => sources != null ? sources[activeSource].clip : clip;

    public void Setup(AudioClip music, float musicVolume)
    {
        clip = music;
        volume = musicVolume;
    }

    private void Awake()
    {
        Current = this;
        sources = new AudioSource[2];
        for (int i = 0; i < 2; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.volume = 0f;
            source.ignoreListenerPause = true;
            sources[i] = source;
        }
    }

    private void OnDestroy()
    {
        if (Current == this)
        {
            Current = null;
        }
    }

    private void Start()
    {
        if (clip != null)
        {
            sources[0].clip = clip;
            sources[0].Play();
            StartCoroutine(Fade(0, 0f, 1f, fadeInSeconds));
        }
    }

    private void OnEnable()
    {
        GameEvents.VoiceSpeakingChanged += OnVoiceSpeakingChanged;
    }

    private void OnDisable()
    {
        GameEvents.VoiceSpeakingChanged -= OnVoiceSpeakingChanged;
    }

    private void OnVoiceSpeakingChanged(bool speaking)
    {
        voiceSpeaking = speaking;
    }

    private void Update()
    {
        voiceDuck = Mathf.MoveTowards(voiceDuck, voiceSpeaking ? voiceDuckFactor : 1f, Time.unscaledDeltaTime * 2.5f);
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i].volume = volume * duck * voiceDuck * fade[i];
        }
    }

    /// <summary>Cambia a otra pista con un fundido cruzado.</summary>
    public void CrossfadeTo(AudioClip next, float seconds)
    {
        if (next == null || sources[activeSource].clip == next)
        {
            return;
        }

        int previous = activeSource;
        activeSource = 1 - activeSource;
        sources[activeSource].clip = next;
        sources[activeSource].Play();
        StopAllCoroutines();
        StartCoroutine(Fade(previous, fade[previous], 0f, seconds));
        StartCoroutine(Fade(activeSource, 0f, 1f, seconds));
    }

    /// <summary>Baja (o recupera) el volumen, para la pausa.</summary>
    public void SetDucked(bool ducked) => duck = ducked ? duckedFactor : 1f;

    // Con tiempo real: la pausa (timeScale 0) no detiene los fundidos.
    private IEnumerator Fade(int index, float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            fade[index] = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }

        fade[index] = to;
        if (to <= 0f)
        {
            sources[index].Stop();
        }
    }
}
