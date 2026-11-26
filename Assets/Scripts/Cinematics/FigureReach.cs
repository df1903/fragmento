using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Una figura del recuerdo (la madre, un hermano) extiende poco a poco el brazo hacia Adán. Cuando el jugador
///   toma su mano, la luz de la mano se enciende con un destello cálido.
///
/// POR QUÉ EXISTE
///   Es la parte visible de la interacción "tomar la mano": el brazo ya está extendido cuando el recuerdo se
///   detiene a esperar, y el destello confirma que el gesto se hizo.
///
/// CÓMO SE USA
///   En la figura. "Arm" es el pivote del hombro; "Reach Euler" la rotación local con el brazo extendido.
///   El brazo se extiende entre "Reach From" y "Reach To" (fracciones del recuerdo). "Hand Light" es opcional.
/// </summary>
public class FigureReach : MemoryVignette
{
    [SerializeField] private Transform arm;
    [SerializeField] private Vector3 reachEuler = new Vector3(-80f, 0f, 0f);
    [Range(0f, 1f)] [SerializeField] private float reachFrom = 0.1f;
    [Range(0f, 1f)] [SerializeField] private float reachTo = 0.4f;
    [SerializeField] private Light handLight;
    [SerializeField] private float flareIntensity = 8f;
    [SerializeField] private float flareSeconds = 1.2f;

    private Quaternion restRotation;
    private float baseHandIntensity;

    /// <summary>True cuando el jugador ya tomó la mano. Para pruebas.</summary>
    public bool HandTaken { get; private set; }

    public void Setup(Transform armPivot, Vector3 extendedEuler, Light light)
    {
        arm = armPivot;
        reachEuler = extendedEuler;
        handLight = light;
    }

    private void Awake()
    {
        if (arm != null)
        {
            restRotation = arm.localRotation;
        }

        if (handLight != null)
        {
            baseHandIntensity = handLight.intensity;
        }
    }

    public override void BeginMemory()
    {
        HandTaken = false;
        if (arm != null)
        {
            arm.localRotation = restRotation;
        }
    }

    public override void UpdateMemory(float progress)
    {
        if (arm == null)
        {
            return;
        }

        float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(reachFrom, reachTo, progress));
        arm.localRotation = Quaternion.Slerp(restRotation, Quaternion.Euler(reachEuler), t);
    }

    public override void OnHandTaken()
    {
        HandTaken = true;
        if (handLight != null)
        {
            StartCoroutine(Flare());
        }
    }

    private IEnumerator Flare()
    {
        for (float t = 0f; t < flareSeconds; t += Time.deltaTime)
        {
            float k = Mathf.Sin(Mathf.Clamp01(t / flareSeconds) * Mathf.PI);
            handLight.intensity = Mathf.Lerp(baseHandIntensity, flareIntensity, k);
            yield return null;
        }

        handLight.intensity = baseHandIntensity;
    }
}
