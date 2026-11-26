using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// QUÉ HACE
///   Cambia la luz del mundo mientras dura un recuerdo de corte (luz ambiente, niebla y sol) y la devuelve tal
///   cual al terminar.
///
/// POR QUÉ EXISTE
///   Los cortes ocurren en el mismo nivel que la caída, con su atardecer. La habitación de la madre necesita
///   penumbra de vela y el río de la infancia necesita noche: sin esto, el sol del edificio los iluminaría.
///
/// CÓMO SE USA
///   En la escena de un recuerdo de corte. FallMemoryCinematic llama a BeginMemory y EndMemory bajo el blanco del
///   destello, así que el cambio no se ve. "Sun Factor" multiplica la intensidad de las luces direccionales (sol y luna; 0 = apagadas).
/// </summary>
public class CutAtmosphere : MemoryVignette
{
    [SerializeField] private Color ambientSky = new Color(0.05f, 0.06f, 0.12f);
    [SerializeField] private Color ambientEquator = new Color(0.04f, 0.04f, 0.08f);
    [SerializeField] private Color ambientGround = new Color(0.02f, 0.02f, 0.03f);
    [SerializeField] private Color fogColor = new Color(0.03f, 0.04f, 0.08f);
    [SerializeField] private float fogDensity = 0.004f;
    [Range(0f, 2f)] [SerializeField] private float sunFactor = 0f;

    private bool applied;
    private AmbientMode savedMode;
    private Color savedSky, savedEquator, savedGround, savedFog;
    private float savedFogDensity;
    private Light[] directionals = new Light[0];
    private float[] savedIntensities = new float[0];

    public void Setup(Color sky, Color equator, Color ground, Color fog, float density, float sunMultiplier)
    {
        ambientSky = sky;
        ambientEquator = equator;
        ambientGround = ground;
        fogColor = fog;
        fogDensity = density;
        sunFactor = sunMultiplier;
    }

    public override void BeginMemory()
    {
        if (applied)
        {
            return;
        }

        applied = true;
        savedMode = RenderSettings.ambientMode;
        savedSky = RenderSettings.ambientSkyColor;
        savedEquator = RenderSettings.ambientEquatorColor;
        savedGround = RenderSettings.ambientGroundColor;
        savedFog = RenderSettings.fogColor;
        savedFogDensity = RenderSettings.fogDensity;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = ambientSky;
        RenderSettings.ambientEquatorColor = ambientEquator;
        RenderSettings.ambientGroundColor = ambientGround;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        // Todas las luces direccionales (el sol y la luz de luna de visibilidad): si no, iluminarían el corte.
        directionals = System.Array.FindAll(FindObjectsByType<Light>(FindObjectsSortMode.None), l => l.type == LightType.Directional);
        savedIntensities = new float[directionals.Length];
        for (int i = 0; i < directionals.Length; i++)
        {
            savedIntensities[i] = directionals[i].intensity;
            directionals[i].intensity = savedIntensities[i] * sunFactor;
        }
    }

    public override void EndMemory() => Restore();

    private void OnDisable() => Restore();

    private void Restore()
    {
        if (!applied)
        {
            return;
        }

        applied = false;
        RenderSettings.ambientMode = savedMode;
        RenderSettings.ambientSkyColor = savedSky;
        RenderSettings.ambientEquatorColor = savedEquator;
        RenderSettings.ambientGroundColor = savedGround;
        RenderSettings.fogColor = savedFog;
        RenderSettings.fogDensity = savedFogDensity;
        for (int i = 0; i < directionals.Length; i++)
        {
            if (directionals[i] != null)
            {
                directionals[i].intensity = savedIntensities[i];
            }
        }
    }
}
