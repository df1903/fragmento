using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Controla el audio ambiental en dos zonas del Nivel 8 ("Mi Hogar") mediante síntesis procedural:
///   - Interior de la habitación (z < 33): gritos/voces discutiendo apagados e inaudibles tras la pared
///     (con filtro pasa-bajos muy cerrado ~280 Hz y volumen bajo para crear tensión sin tapar diálogos).
///   - Exterior / Patio (z >= 33): los gritos se desvanecen a 0 y entra un viento suave y continuo que
///     crece al subir hacia la casita del árbol (y >= 10), preparando el clima sonoro del Nivel 9.
/// </summary>
public class HomeAmbienceController : MonoBehaviour
{
    [SerializeField] private float doorThresholdZ = 33f;
    [SerializeField] private float treehouseHeightY = 10f;
    [SerializeField] private float fadeSpeed = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float indoorMaxVolume = 0.14f;
    [Range(0f, 1f)] [SerializeField] private float outdoorBaseVolume = 0.13f;
    [Range(0f, 1f)] [SerializeField] private float treehouseMaxVolume = 0.23f;

    private AudioSource indoorSource;
    private AudioSource windSource;
    private Transform playerTransform;
    private bool voiceSpeaking;

    private static AudioClip sharedMuffledVoicesClip;
    private static AudioClip sharedWindClip;

    public float DoorThresholdZ => doorThresholdZ;
    public bool IsIndoors { get; private set; } = true;
    public float IndoorVolume => indoorSource != null ? indoorSource.volume : 0f;
    public float WindVolume => windSource != null ? windSource.volume : 0f;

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
        // Capa 1: voces/gritos apagados detrás de la pared (con LowPassFilter muy cerrado).
        GameObject indoorObj = new GameObject("Gritos apagados");
        indoorObj.transform.SetParent(transform, false);
        indoorSource = indoorObj.AddComponent<AudioSource>();
        indoorSource.clip = GetOrCreateMuffledVoicesClip();
        indoorSource.loop = true;
        indoorSource.playOnAwake = false;
        indoorSource.spatialBlend = 0f;
        indoorSource.volume = indoorMaxVolume;
        AudioLowPassFilter indoorFilter = indoorObj.AddComponent<AudioLowPassFilter>();
        indoorFilter.cutoffFrequency = 280f;
        indoorFilter.lowpassResonanceQ = 1.2f;
        indoorSource.Play();

        // Capa 2: viento suave del patio (crece al subir hacia la casita del roble).
        GameObject windObj = new GameObject("Viento del patio");
        windObj.transform.SetParent(transform, false);
        windSource = windObj.AddComponent<AudioSource>();
        windSource.clip = GetOrCreateWindClip();
        windSource.loop = true;
        windSource.playOnAwake = false;
        windSource.spatialBlend = 0f;
        windSource.volume = 0f;
        AudioLowPassFilter windFilter = windObj.AddComponent<AudioLowPassFilter>();
        windFilter.cutoffFrequency = 750f;
        windSource.Play();

        FindPlayer();
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            FindPlayer();
        }

        Vector3 pos = playerTransform != null ? playerTransform.position : Vector3.zero;
        IsIndoors = pos.z < doorThresholdZ;

        float duck = voiceSpeaking ? 0.35f : 1f;
        float targetIndoor = IsIndoors ? indoorMaxVolume * duck : 0f;

        float heightFactor = Mathf.Clamp01((pos.y - 2f) / Mathf.Max(1f, treehouseHeightY - 2f));
        float outdoorVolume = Mathf.Lerp(outdoorBaseVolume, treehouseMaxVolume, heightFactor);
        float targetWind = IsIndoors ? 0f : outdoorVolume * duck;

        float step = Time.deltaTime * fadeSpeed;
        if (indoorSource != null)
        {
            indoorSource.volume = Mathf.MoveTowards(indoorSource.volume, targetIndoor, step);
        }

        if (windSource != null)
        {
            windSource.volume = Mathf.MoveTowards(windSource.volume, targetWind, step);
        }
    }

    private void FindPlayer()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnVoiceSpeakingChanged(bool speaking)
    {
        voiceSpeaking = speaking;
    }

    // Síntesis procedural de discusión/gritos apagados tras una pared (ininteligible y de baja frecuencia).
    private static AudioClip GetOrCreateMuffledVoicesClip()
    {
        if (sharedMuffledVoicesClip != null)
        {
            return sharedMuffledVoicesClip;
        }

        const int sampleRate = 22050;
        const float duration = 10f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rng = new System.Random(4048);

        float lp1 = 0f;
        float lp2 = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;

            // Ráfagas irregulares con pausas breves, simulando una discusión tensa detrás de un muro.
            float burstA = Mathf.Max(0f, Mathf.Sin(t * 0.95f) * Mathf.Sin(t * 2.7f + 0.4f));
            float burstB = Mathf.Max(0f, Mathf.Sin(t * 0.72f + 2.1f) * Mathf.Sin(t * 3.4f));
            float syllableA = 0.5f + 0.5f * Mathf.Sin(t * 13.5f + Mathf.Sin(t * 4.1f));
            float syllableB = 0.5f + 0.5f * Mathf.Sin(t * 17.2f + 1.3f);

            // Formantes graves (voz masculina tensa) y medios-bajos (respuesta).
            float fA = 128f + 34f * Mathf.Sin(t * 2.3f);
            float voiceA = (Mathf.Sin(2f * Mathf.PI * fA * t) * 0.65f + Mathf.Sin(2f * Mathf.PI * fA * 2.02f * t) * 0.35f)
                * burstA * syllableA;

            float fB = 205f + 28f * Mathf.Sin(t * 1.8f + 0.9f);
            float voiceB = (Mathf.Sin(2f * Mathf.PI * fB * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * fB * 1.5f * t) * 0.4f)
                * burstB * syllableB * 0.7f;

            // Un poco de aire/ruido vocal filtrado para quitar el timbre puramente sinusoidal.
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * (burstA * 0.25f + burstB * 0.15f);
            float raw = (voiceA + voiceB) * 0.6f + noise * 0.3f;

            // Doble filtro pasa-bajos suave en la propia onda (pared gruesa).
            lp1 += (raw - lp1) * 0.08f;
            lp2 += (lp1 - lp2) * 0.08f;

            float edge = Mathf.Clamp01(Mathf.Min(i, samples - 1 - i) / (sampleRate * 0.15f));
            data[i] = Mathf.Clamp(lp2 * 1.9f * edge, -0.85f, 0.85f);
        }

        sharedMuffledVoicesClip = AudioClip.Create("CasaGritosApagados", samples, 1, sampleRate, false);
        sharedMuffledVoicesClip.SetData(data, 0);
        return sharedMuffledVoicesClip;
    }

    // Viento suave y continuo del patio (olas lentas de aire filtrado).
    private static AudioClip GetOrCreateWindClip()
    {
        if (sharedWindClip != null)
        {
            return sharedWindClip;
        }

        const int sampleRate = 22050;
        const float duration = 8f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];
        System.Random rng = new System.Random(8088);

        float lp1 = 0f;
        float lp2 = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            float gust = 0.55f + 0.3f * Mathf.Sin(2f * Mathf.PI * t / duration) + 0.15f * Mathf.Sin(2f * Mathf.PI * 3f * t / duration + 1.1f);
            float cutoff = Mathf.Lerp(0.03f, 0.09f, gust);
            lp1 += (white - lp1) * cutoff;
            lp2 += (lp1 - lp2) * cutoff;

            float edge = Mathf.Clamp01(Mathf.Min(i, samples - 1 - i) / (sampleRate * 0.15f));
            data[i] = Mathf.Clamp(lp2 * 2.4f * gust * edge, -0.85f, 0.85f);
        }

        sharedWindClip = AudioClip.Create("PatioVientoSuave", samples, 1, sampleRate, false);
        sharedWindClip.SetData(data, 0);
        return sharedWindClip;
    }
}
