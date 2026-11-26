using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo del padre (nivel 5): su silueta se aleja por el camino y se desvanece; los lobos de sombra se sientan,
///   dejan de perseguir y se deshacen en luciérnagas.
///
/// POR QUÉ EXISTE
///   El padre se fue, y con él el miedo. Los lobos (el miedo encarnado) ya no atacan: se apagan en luz pequeña.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Father" camina de su posición inicial a "Walk To" (local) entre "Walk From" y
///   "Walk Until". Cada lobo se sienta entre "Sit From" y "Sit Until" y se encoge hasta desaparecer entre
///   "Vanish From" y "Vanish Until"; "Fireflies" (partículas) empiezan a brillar al desaparecer.
/// </summary>
public class FatherLeaves : MemoryVignette
{
    [SerializeField] private Transform father;
    [SerializeField] private Vector3 walkTo = new Vector3(0f, 0f, 14f);
    [Range(0f, 1f)] [SerializeField] private float walkFrom = 0.05f;
    [Range(0f, 1f)] [SerializeField] private float walkUntil = 0.75f;

    [SerializeField] private Transform[] wolves = new Transform[0];
    [Range(0f, 1f)] [SerializeField] private float sitFrom = 0.15f;
    [Range(0f, 1f)] [SerializeField] private float sitUntil = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float vanishFrom = 0.45f;
    [Range(0f, 1f)] [SerializeField] private float vanishUntil = 0.7f;
    [SerializeField] private ParticleSystem fireflies;

    private Vector3 fatherStart;
    private Vector3 fatherScale;
    private Quaternion[] wolfRotations = new Quaternion[0];
    private Vector3[] wolfPositions = new Vector3[0];
    private Vector3[] wolfScales = new Vector3[0];

    public void Setup(Transform fatherFigure, Vector3 walkTarget, Transform[] wolfBodies, ParticleSystem lights)
    {
        father = fatherFigure;
        walkTo = walkTarget;
        wolves = wolfBodies;
        fireflies = lights;
    }

    private void Awake()
    {
        if (father != null)
        {
            fatherStart = father.localPosition;
            fatherScale = father.localScale;
        }

        wolfRotations = new Quaternion[wolves.Length];
        wolfPositions = new Vector3[wolves.Length];
        wolfScales = new Vector3[wolves.Length];
        for (int i = 0; i < wolves.Length; i++)
        {
            wolfRotations[i] = wolves[i].localRotation;
            wolfPositions[i] = wolves[i].localPosition;
            wolfScales[i] = wolves[i].localScale;
        }
    }

    public override void BeginMemory()
    {
        if (fireflies != null)
        {
            fireflies.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        UpdateMemory(0f);
    }

    public override void UpdateMemory(float progress)
    {
        if (father != null)
        {
            float walk = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(walkFrom, walkUntil, progress));
            father.localPosition = Vector3.Lerp(fatherStart, walkTo, walk);
            // Paso: un leve vaivén vertical mientras camina; al final se desvanece encogiéndose.
            father.localPosition += Vector3.up * Mathf.Abs(Mathf.Sin(walk * 40f)) * 0.06f * (1f - walk);
            float fade = 1f - Mathf.InverseLerp(walkUntil - 0.15f, walkUntil, progress);
            father.localScale = fatherScale * Mathf.Max(0.001f, fade);
        }

        float sit = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(sitFrom, sitUntil, progress));
        float vanish = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(vanishFrom, vanishUntil, progress));
        for (int i = 0; i < wolves.Length; i++)
        {
            // Sentarse: el lomo se inclina hacia atrás y baja un poco.
            wolves[i].localRotation = wolfRotations[i] * Quaternion.Euler(-28f * sit, 0f, 0f);
            wolves[i].localPosition = wolfPositions[i] + Vector3.down * 0.2f * sit;
            wolves[i].localScale = wolfScales[i] * Mathf.Max(0.001f, 1f - vanish);
        }

        if (fireflies != null && vanish > 0f && !fireflies.isPlaying)
        {
            fireflies.Play();
        }
    }
}
