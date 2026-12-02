using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de la ciudad: los reflectores que juzgaban a Adán (nivel 6) parpadean y se apagan uno a uno.
///
/// POR QUÉ EXISTE
///   Cierra el miedo a ser observado: en la caída, la mirada de la ciudad deja de existir.
///
/// CÓMO SE USA
///   En la escena del recuerdo. Cada reflector es un "Light" (el foco) con su "Beam" (el haz visible). Se apagan
///   repartidos entre "First Off" y "Last Off" (fracciones del recuerdo), con un breve parpadeo antes.
/// </summary>
public class LightsSwitchOff : MemoryVignette
{
    [SerializeField] private Light[] lights = new Light[0];
    [SerializeField] private Renderer[] beams = new Renderer[0];
    [Range(0f, 1f)] [SerializeField] private float firstOff = 0.25f;
    [Range(0f, 1f)] [SerializeField] private float lastOff = 0.7f;
    [SerializeField] private float flickerSpan = 0.06f;

    private float[] baseIntensities = new float[0];

    /// <summary>Cuántos reflectores siguen encendidos. Para pruebas.</summary>
    public int LitCount { get; private set; }

    public void Setup(Light[] spotLights, Renderer[] beamRenderers)
    {
        lights = spotLights;
        beams = beamRenderers;
    }

    private void Awake()
    {
        baseIntensities = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
        {
            baseIntensities[i] = lights[i].intensity;
        }
    }

    public override void BeginMemory() => UpdateMemory(0f);

    private bool announced;

    public override void UpdateMemory(float progress)
    {
        // Avisa una vez, al empezar el primer parpadeo: el panorama del nivel 9 deja de animarse (PanoramaAwakening).
        if (!announced && progress >= firstOff - flickerSpan)
        {
            announced = true;
            GameEvents.RaiseMemoryLightsOff();
        }

        LitCount = 0;
        for (int i = 0; i < lights.Length; i++)
        {
            float offAt = lights.Length > 1 ? Mathf.Lerp(firstOff, lastOff, i / (float)(lights.Length - 1)) : firstOff;
            float level = 1f;
            if (progress >= offAt)
            {
                level = 0f;
            }
            else if (progress > offAt - flickerSpan)
            {
                // Parpadeo: se enciende y apaga deprisa justo antes de morir.
                level = Mathf.Sin(progress * 900f + i) > 0f ? 1f : 0.15f;
            }

            lights[i].intensity = baseIntensities[i] * level;
            if (i < beams.Length && beams[i] != null)
            {
                beams[i].enabled = level > 0.5f;
            }

            if (level > 0f)
            {
                LitCount++;
            }
        }
    }
}
