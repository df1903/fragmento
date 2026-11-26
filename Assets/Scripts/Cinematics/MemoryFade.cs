using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Hace que un recuerdo aparezca y desaparezca con suavidad: crece desde cero al principio, se encoge al final
///   y sus luces suben y bajan a la vez.
///
/// POR QUÉ EXISTE
///   Un recuerdo que surge de golpe rompe la calma de la caída. Este fundido es común a todos los recuerdos.
///
/// CÓMO SE USA
///   En la raíz de la escena del recuerdo. "Fade In" y "Fade Out" son fracciones del recuerdo (0.15 = el primer
///   15 %). Si "Target" está vacío se escala este mismo objeto. En los cortes no hace falta: el destello lo tapa.
/// </summary>
public class MemoryFade : MemoryVignette
{
    [SerializeField] private Transform target;
    [Range(0f, 0.5f)] [SerializeField] private float fadeIn = 0.15f;
    [Range(0f, 0.5f)] [SerializeField] private float fadeOut = 0.15f;
    [Tooltip("Si está marcado, las luces de la escena también suben y bajan (no usar si otra animación las controla).")]
    [SerializeField] private bool fadeLights;

    private Vector3 baseScale = Vector3.one;
    private Light[] lights = new Light[0];
    private float[] baseIntensities = new float[0];

    /// <summary>Visibilidad actual (0 = oculto, 1 = completo). Para pruebas.</summary>
    public float Visibility { get; private set; }

    public void Setup(float fadeInFraction, float fadeOutFraction, bool alsoLights)
    {
        fadeIn = fadeInFraction;
        fadeOut = fadeOutFraction;
        fadeLights = alsoLights;
    }

    private void Awake()
    {
        if (target == null)
        {
            target = transform;
        }

        baseScale = target.localScale;
        lights = GetComponentsInChildren<Light>(true);
        baseIntensities = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
        {
            baseIntensities[i] = lights[i].intensity;
        }
    }

    public override void BeginMemory() => Apply(0f);

    public override void UpdateMemory(float progress)
    {
        float appear = fadeIn > 0f ? Mathf.Clamp01(progress / fadeIn) : 1f;
        float vanish = fadeOut > 0f ? Mathf.Clamp01((1f - progress) / fadeOut) : 1f;
        Apply(Mathf.SmoothStep(0f, 1f, Mathf.Min(appear, vanish)));
    }

    public override void EndMemory() => Apply(0f);

    private void Apply(float visibility)
    {
        Visibility = visibility;
        target.localScale = baseScale * Mathf.Max(0.001f, visibility);
        if (!fadeLights)
        {
            return;
        }

        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].intensity = baseIntensities[i] * visibility;
        }
    }
}
