using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Da vida al televisor retro del Nivel 8 ("Mi Hogar"): parpadeo sutil de luz sobre la alfombra
///   (como pantalla CRT encendida) y una fuente 3D muy suave de estática/murmullo procedural que
///   solo se percibe al acercarse al televisor.
/// </summary>
public class RetroTvEffect : MonoBehaviour
{
    [SerializeField] private Light screenLight;
    [SerializeField] private float baseIntensity = 3.2f;
    [SerializeField] private float flickerAmount = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float tvAudioVolume = 0.085f;
    [SerializeField] private float minDistance = 2.5f;
    [SerializeField] private float maxDistance = 18f;

    private AudioSource tvSource;
    private float targetVolume;
    private bool voiceSpeaking;
    private static AudioClip sharedTvClip;

    public void Setup(Light lightComponent)
    {
        screenLight = lightComponent;
        if (screenLight != null)
        {
            baseIntensity = screenLight.intensity;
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

    private void Start()
    {
        if (screenLight != null && baseIntensity <= 0f)
        {
            baseIntensity = screenLight.intensity;
        }

        tvSource = gameObject.AddComponent<AudioSource>();
        tvSource.clip = GetOrCreateTvClip();
        tvSource.loop = true;
        tvSource.playOnAwake = false;
        tvSource.spatialBlend = 1f;
        tvSource.rolloffMode = AudioRolloffMode.Linear;
        tvSource.minDistance = minDistance;
        tvSource.maxDistance = maxDistance;
        tvSource.volume = tvAudioVolume;
        targetVolume = tvAudioVolume;
        tvSource.Play();
    }

    private void Update()
    {
        if (screenLight != null)
        {
            float t = Time.time;
            float wave = Mathf.Sin(t * 7.3f) * 0.45f + Mathf.Sin(t * 17.9f) * 0.35f + Mathf.Sin(t * 3.1f) * 0.2f;
            screenLight.intensity = Mathf.Max(0.4f, baseIntensity + wave * flickerAmount);
        }

        if (tvSource != null)
        {
            float desired = voiceSpeaking ? targetVolume * 0.35f : targetVolume;
            tvSource.volume = Mathf.MoveTowards(tvSource.volume, desired, Time.deltaTime * 0.4f);
        }
    }

    private void OnVoiceSpeakingChanged(bool speaking)
    {
        voiceSpeaking = speaking;
    }

    private static AudioClip GetOrCreateTvClip()
    {
        if (sharedTvClip != null)
        {
            return sharedTvClip;
        }

        const int sampleRate = 22050;
        const float duration = 4f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rng = new System.Random(1988);

        float lp = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            // Estática suave filtrada + zumbido tenue de tubo CRT (60 Hz) + murmullo lejano.
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += (white - lp) * 0.14f;
            float hum = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.12f;
            float murmur = Mathf.Sin(2f * Mathf.PI * (190f + 45f * Mathf.Sin(t * 3.7f)) * t)
                * (0.5f + 0.5f * Mathf.Sin(t * 5.2f)) * 0.08f;

            // Fundido corto en los extremos para bucle sin clic.
            float edge = Mathf.Clamp01(Mathf.Min(i, samples - 1 - i) / (sampleRate * 0.05f));
            data[i] = Mathf.Clamp((lp * 0.45f + hum + murmur) * edge, -0.8f, 0.8f);
        }

        sharedTvClip = AudioClip.Create("TvRetroEstatica", samples, 1, sampleRate, false);
        sharedTvClip.SetData(data, 0);
        return sharedTvClip;
    }
}
