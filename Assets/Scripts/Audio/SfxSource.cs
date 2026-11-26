using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Fuente de efectos de sonido (pasos, truenos, láser, lobos, lluvia...). Reproduce sonidos sueltos con una
///   pequeña variación de tono (para que no suenen repetidos) o un bucle de ambiente, y BAJA su volumen mientras
///   suena una voz (GameEvents.VoiceSpeakingChanged): los efectos nunca tapan a los personajes.
///
/// POR QUÉ EXISTE
///   Cada script que hace ruido solo dice "suena esto"; cuánto suena, si es 3D y cuándo se aparta para dejar hablar
///   a las voces se decide en un único sitio.
///
/// CÓMO SE USA
///   Va junto a un AudioSource (lo añade el constructor con Setup). Los scripts llaman a Play / PlayRandom.
///   "Spatial" = el sonido sale del objeto y se oye menos de lejos; si no, se oye igual en todas partes.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SfxSource : MonoBehaviour
{
    [Range(0f, 1f)] [SerializeField] private float volume = 1f;

    [Tooltip("Volumen relativo mientras habla una voz (0.2 = baja al 20 %).")]
    [Range(0f, 1f)] [SerializeField] private float duckedFactor = 0.2f;

    [Tooltip("Segundos que tarda en bajar o recuperar el volumen.")]
    [SerializeField] private float duckSeconds = 0.25f;

    [Tooltip("Opcional: sonido en bucle (lluvia, viento) que empieza solo.")]
    [SerializeField] private AudioClip loopClip;

    // Si en este momento suena alguna voz: lo comparten todas las fuentes (una que nace a mitad de frase también baja).
    private static bool voiceSpeaking;

    private AudioSource source;
    private float duck = 1f;

    public float CurrentDuck => duck;

    /// <summary>Configura la fuente desde código (lo usa el constructor de escena).</summary>
    public void Setup(float sfxVolume, bool spatial, float maxDistance, AudioClip loop = null)
    {
        volume = sfxVolume;
        loopClip = loop;
        AudioSource audio = GetComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = spatial ? 1f : 0f;
        audio.rolloffMode = AudioRolloffMode.Linear;
        audio.minDistance = Mathf.Min(4f, maxDistance * 0.2f);
        audio.maxDistance = maxDistance;
        audio.dopplerLevel = 0f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        voiceSpeaking = false;
    }

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        duck = voiceSpeaking ? duckedFactor : 1f;
        source.volume = volume * duck;
        if (loopClip != null)
        {
            source.clip = loopClip;
            source.loop = true;
            source.Play();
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

    private static void OnVoiceSpeakingChanged(bool speaking)
    {
        voiceSpeaking = speaking;
    }

    private void Update()
    {
        float target = voiceSpeaking ? duckedFactor : 1f;
        duck = Mathf.MoveTowards(duck, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, duckSeconds));
        source.volume = volume * duck;
    }

    /// <summary>Reproduce un sonido suelto con una variación de tono de ±pitchJitter.</summary>
    public void Play(AudioClip clip, float volumeScale = 1f, float pitchJitter = 0.06f)
    {
        if (clip == null || source == null)
        {
            return;
        }

        source.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        source.PlayOneShot(clip, volumeScale);
    }

    /// <summary>Reproduce uno de los sonidos al azar.</summary>
    public void PlayRandom(AudioClip[] clips, float volumeScale = 1f, float pitchJitter = 0.06f)
    {
        if (clips != null && clips.Length > 0)
        {
            Play(clips[Random.Range(0, clips.Length)], volumeScale, pitchJitter);
        }
    }
}
