using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de los hermanos (nivel 4): Adán niño carga un haz de leña junto al río y la casa. Sus cuatro hermanos
///   llegan corriendo desde los lados y lo rodean ("¡Ven a jugar!", "Deja la leña… hoy no"). Cuando el jugador pulsa
///   el botón, el niño lanza la leña por el aire y todos saltan de alegría a su alrededor.
///
/// POR QUÉ EXISTE
///   Adán creció antes de tiempo, trabajando. Soltar la leña es el gesto que nunca pudo hacer: por un momento, es
///   un niño que juega con sus hermanos.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Siblings" caminan de su posición inicial a su "Targets" (locales) entre "Arrive
///   From" y "Arrive Until" y al llegar miran al niño ("Child"). "Firewood" vuela hasta "Firewood Drop" al pulsar.
/// </summary>
public class SiblingsPlay : MemoryVignette
{
    [SerializeField] private Transform child;
    [SerializeField] private Transform firewood;
    [SerializeField] private Vector3 firewoodDrop = new Vector3(1.8f, 0.1f, 0.6f);
    [SerializeField] private float throwSeconds = 0.9f;
    [SerializeField] private float throwHeight = 1.4f;
    [SerializeField] private Transform[] siblings = new Transform[0];
    [SerializeField] private Vector3[] targets = new Vector3[0];
    [Range(0f, 1f)] [SerializeField] private float arriveFrom = 0.04f;
    [Range(0f, 1f)] [SerializeField] private float arriveUntil = 0.38f;
    [SerializeField] private float hopHeight = 0.35f;
    [SerializeField] private float hopSpeed = 7f;

    private Vector3 firewoodStart;
    private Quaternion firewoodStartRotation;
    private Vector3[] starts = new Vector3[0];
    private Vector3 childStart;
    private float playTime = -1f;

    /// <summary>True cuando ya se lanzó la leña y juegan (para pruebas).</summary>
    public bool IsPlaying => playTime >= 0f;

    /// <summary>True cuando los hermanos ya rodean al niño (para pruebas).</summary>
    public bool SiblingsArrived { get; private set; }

    public void Setup(Transform childFigure, Transform woodBundle, Vector3 dropPosition, Transform[] brothers, Vector3[] arrivePoints)
    {
        child = childFigure;
        firewood = woodBundle;
        firewoodDrop = dropPosition;
        siblings = brothers;
        targets = arrivePoints;
    }

    private void Awake()
    {
        firewoodStart = firewood.localPosition;
        firewoodStartRotation = firewood.localRotation;
        childStart = child.localPosition;
        starts = new Vector3[siblings.Length];
        for (int i = 0; i < siblings.Length; i++)
        {
            starts[i] = siblings[i].localPosition;
        }
    }

    public override void BeginMemory()
    {
        playTime = -1f;
        SiblingsArrived = false;
        firewood.localPosition = firewoodStart;
        firewood.localRotation = firewoodStartRotation;
        child.localPosition = childStart;
        UpdateMemory(0f);
    }

    public override void UpdateMemory(float progress)
    {
        if (playTime >= 0f)
        {
            return; // jugando: lo anima Update
        }

        float arrive = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(arriveFrom, arriveUntil, progress));
        for (int i = 0; i < siblings.Length; i++)
        {
            Vector3 position = Vector3.Lerp(starts[i], targets[i], arrive);
            // Carrerita: botan un poco mientras corren.
            position += Vector3.up * Mathf.Abs(Mathf.Sin(arrive * 22f + i)) * 0.12f * (1f - arrive);
            siblings[i].localPosition = position;

            // Las figuras miran hacia -Z: mientras corren miran hacia donde van, al llegar miran al niño.
            Vector3 look = arrive < 0.98f ? targets[i] - starts[i] : child.localPosition - targets[i];
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
            {
                siblings[i].localRotation = Quaternion.LookRotation(-look.normalized, Vector3.up);
            }
        }

        SiblingsArrived = arrive >= 0.99f;
    }

    public override void OnHandTaken() => playTime = 0f;

    private void Update()
    {
        if (playTime < 0f)
        {
            return;
        }

        playTime += Time.deltaTime;

        // La leña sale volando en arco, dando vueltas, y cae en la hierba.
        float t = Mathf.Clamp01(playTime / throwSeconds);
        Vector3 arc = Vector3.Lerp(firewoodStart, firewoodDrop, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * throwHeight;
        firewood.localPosition = arc;
        firewood.localRotation = firewoodStartRotation * Quaternion.Euler(t * 540f, t * 120f, 0f);

        // Todos saltan de alegría, cada uno a su ritmo.
        child.localPosition = childStart + Vector3.up * Mathf.Abs(Mathf.Sin(playTime * hopSpeed)) * hopHeight;
        for (int i = 0; i < siblings.Length; i++)
        {
            float hop = Mathf.Abs(Mathf.Sin(playTime * hopSpeed + (i + 1) * 1.3f)) * hopHeight;
            siblings[i].localPosition = targets[i] + Vector3.up * hop;
        }
    }
}
