using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de las estrellas: el cielo nocturno sobre el río de la infancia se va llenando de estrellas, una a
///   una, y la luna sube despacio con su reflejo en el agua.
///
/// POR QUÉ EXISTE
///   En el nivel 3 las estrellas y la luna se insinuaban sin mostrarse. Aquí, al final del viaje, por fin se ven:
///   el refugio de Adán siempre estuvo ahí.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Stars" es un sistema de partículas que emite estrellas inmóviles de vida muy
///   larga: se activa en "Stars From". "Moon" sube desde su posición hasta "Moon Rise" (local) y "Reflection"
///   sigue su X sobre el agua; ambos crecen desde cero al empezar.
/// </summary>
public class StarsReveal : MemoryVignette
{
    [SerializeField] private ParticleSystem stars;
    [Range(0f, 1f)] [SerializeField] private float starsFrom = 0.08f;
    [SerializeField] private Transform moon;
    [SerializeField] private Vector3 moonRise = new Vector3(6f, 14f, 32f);
    [SerializeField] private Transform reflection;

    private Vector3 moonStart;
    private Vector3 moonScale;
    private Vector3 reflectionStart;
    private Vector3 reflectionScale;

    /// <summary>True cuando las estrellas ya empezaron a encenderse. Para pruebas.</summary>
    public bool StarsShowing => stars != null && stars.isPlaying;

    public void Setup(ParticleSystem starParticles, Transform moonTransform, Vector3 moonTarget, Transform moonReflection)
    {
        stars = starParticles;
        moon = moonTransform;
        moonRise = moonTarget;
        reflection = moonReflection;
    }

    private void Awake()
    {
        moonStart = moon.localPosition;
        moonScale = moon.localScale;
        if (reflection != null)
        {
            reflectionStart = reflection.localPosition;
            reflectionScale = reflection.localScale;
        }
    }

    public override void BeginMemory()
    {
        stars.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        UpdateMemory(0f);
    }

    public override void UpdateMemory(float progress)
    {
        if (progress >= starsFrom && !stars.isPlaying)
        {
            stars.Play();
        }

        float rise = Mathf.SmoothStep(0f, 1f, progress);
        float appear = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.02f, 0.3f, progress));
        moon.localPosition = Vector3.Lerp(moonStart, moonRise, rise);
        moon.localScale = moonScale * Mathf.Max(0.001f, appear);
        if (reflection != null)
        {
            reflection.localPosition = new Vector3(moon.localPosition.x, reflectionStart.y, reflectionStart.z);
            reflection.localScale = reflectionScale * Mathf.Max(0.001f, appear);
        }
    }
}
