using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de la madre (nivel 7): después de que Adán toma su mano, la silueta de la madre se eleva un poco y
///   se deshace en luz cálida (partículas y un resplandor que crece y se apaga).
///
/// POR QUÉ EXISTE
///   Es la despedida que no pudo tener: ella no desaparece en la oscuridad, se convierte en luz.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Figure" es la silueta, "Motes" las partículas y "Glow" la luz del resplandor.
///   La disolución empieza "Delay" (fracción del recuerdo) después de tomar la mano y acaba en "Dissolve Until".
/// </summary>
public class DissolveIntoLight : MemoryVignette
{
    [SerializeField] private Transform figure;
    [SerializeField] private ParticleSystem motes;
    [SerializeField] private Light glow;
    [SerializeField] private float glowPeak = 6f;
    [Range(0f, 1f)] [SerializeField] private float delay = 0.12f;
    [Range(0f, 1f)] [SerializeField] private float dissolveUntil = 0.92f;

    private Vector3 baseScale;
    private Vector3 basePosition;
    private float lastProgress;
    private float handProgress = -1f;

    public void Setup(Transform silhouette, ParticleSystem particles, Light light)
    {
        figure = silhouette;
        motes = particles;
        glow = light;
    }

    private void Awake()
    {
        baseScale = figure.localScale;
        basePosition = figure.localPosition;
    }

    public override void BeginMemory()
    {
        handProgress = -1f;
        figure.localScale = baseScale;
        figure.localPosition = basePosition;
        if (glow != null)
        {
            glow.intensity = 0f;
        }

        if (motes != null)
        {
            motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public override void OnHandTaken() => handProgress = lastProgress;

    public override void UpdateMemory(float progress)
    {
        lastProgress = progress;
        if (handProgress < 0f)
        {
            return;
        }

        float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(handProgress + delay, dissolveUntil, progress));
        figure.localScale = baseScale * Mathf.Max(0.001f, 1f - t);
        figure.localPosition = basePosition + Vector3.up * 0.6f * t;
        if (glow != null)
        {
            glow.intensity = glowPeak * Mathf.Sin(t * Mathf.PI);
        }

        if (motes != null && t > 0f && !motes.isPlaying)
        {
            motes.Play();
        }
    }
}
