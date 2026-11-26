using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de los hermanos (nivel 4): Adán niño carga un haz de leña junto al río. Cuando el jugador toma la mano
///   del hermano, el niño suelta la leña y los cuatro hermanos saltan de alegría a su alrededor.
///
/// POR QUÉ EXISTE
///   Adán creció antes de tiempo, trabajando. Este recuerdo le devuelve, por un instante, la niñez que no tuvo.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Firewood" cae hasta "Firewood Drop" (posición local) y gira "Firewood Drop Euler"
///   al tomar la mano. "Children" son las figuras que saltan (incluido el niño Adán), cada una con su desfase.
/// </summary>
public class SiblingsPlay : MemoryVignette
{
    [SerializeField] private Transform firewood;
    [SerializeField] private Vector3 firewoodDrop = new Vector3(0f, 0.1f, -0.4f);
    [SerializeField] private Vector3 firewoodDropEuler = new Vector3(0f, 30f, 90f);
    [SerializeField] private float dropSeconds = 0.6f;
    [SerializeField] private Transform[] children = new Transform[0];
    [SerializeField] private float hopHeight = 0.35f;
    [SerializeField] private float hopSpeed = 7f;

    private Vector3 firewoodStart;
    private Quaternion firewoodStartRotation;
    private Vector3[] childStarts = new Vector3[0];
    private float playTime = -1f;

    public bool IsPlaying => playTime >= 0f;

    public void Setup(Transform woodBundle, Vector3 dropPosition, Transform[] figures)
    {
        firewood = woodBundle;
        firewoodDrop = dropPosition;
        children = figures;
    }

    private void Awake()
    {
        if (firewood != null)
        {
            firewoodStart = firewood.localPosition;
            firewoodStartRotation = firewood.localRotation;
        }

        childStarts = new Vector3[children.Length];
        for (int i = 0; i < children.Length; i++)
        {
            childStarts[i] = children[i].localPosition;
        }
    }

    public override void BeginMemory()
    {
        playTime = -1f;
        if (firewood != null)
        {
            firewood.localPosition = firewoodStart;
            firewood.localRotation = firewoodStartRotation;
        }

        for (int i = 0; i < children.Length; i++)
        {
            children[i].localPosition = childStarts[i];
        }
    }

    public override void OnHandTaken() => playTime = 0f;

    private void Update()
    {
        if (playTime < 0f)
        {
            return;
        }

        playTime += Time.deltaTime;
        if (firewood != null)
        {
            // Cae con aceleración (t²) y gira al tocar el suelo.
            float t = Mathf.Clamp01(playTime / dropSeconds);
            firewood.localPosition = Vector3.Lerp(firewoodStart, firewoodDrop, t * t);
            firewood.localRotation = Quaternion.Slerp(firewoodStartRotation, Quaternion.Euler(firewoodDropEuler), t);
        }

        for (int i = 0; i < children.Length; i++)
        {
            float hop = Mathf.Abs(Mathf.Sin(playTime * hopSpeed + i * 1.3f)) * hopHeight;
            children[i].localPosition = childStarts[i] + Vector3.up * hop;
        }
    }
}
