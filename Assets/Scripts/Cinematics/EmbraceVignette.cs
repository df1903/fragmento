using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Recuerdo de la madre: ella abre los brazos poco a poco. Cuando el jugador pulsa el botón, Adán (una silueta
///   de luz fría) entra en la escena, camina hasta ella y se abrazan; los dos cierran los brazos alrededor del otro.
///   Después, <see cref="DissolveIntoLight"/> la deshace en luz.
///
/// POR QUÉ EXISTE
///   La despedida que Adán no tuvo tiene que verse: no basta con tocar una mano, el jugador ve el abrazo antes de
///   que ella se vaya.
///
/// CÓMO SE USA
///   En la escena del recuerdo. "Adan" camina de su posición inicial a "Walk To" (local). Los hombros ("Adan Left",
///   "Adan Right", "Mother Left", "Mother Right") son pivotes de los que cuelgan los brazos; se giran para abrir y
///   cerrar el abrazo. Los tiempos son fracciones del recuerdo contadas desde que se pulsa el botón.
/// </summary>
public class EmbraceVignette : MemoryVignette
{
    [SerializeField] private Transform adan;
    [SerializeField] private Vector3 walkTo;
    [SerializeField] private Transform adanLeft, adanRight, motherLeft, motherRight;
    [Range(0f, 1f)] [SerializeField] private float openFrom = 0.08f;
    [Range(0f, 1f)] [SerializeField] private float openUntil = 0.32f;
    [SerializeField] private float walkLength = 0.16f;
    [SerializeField] private float closeLength = 0.07f;

    // Brazos abiertos (invitando al abrazo) y cerrados (abrazando): el brazo cuelga hacia -Y; +X lo lleva al frente
    // y el giro en Y lo abre hacia fuera o lo cierra hacia dentro.
    private static readonly Vector3 OpenRight = new Vector3(62f, -38f, 0f);
    private static readonly Vector3 HugRight = new Vector3(82f, 42f, 0f);

    private Vector3 adanStart;
    private Quaternion restAL, restAR, restML, restMR;
    private float lastProgress;
    private float handProgress = -1f;

    /// <summary>True cuando el jugador pidió el abrazo (para pruebas).</summary>
    public bool HandTaken => handProgress >= 0f;

    /// <summary>True cuando los dos ya están abrazados (para pruebas).</summary>
    public bool IsHugging { get; private set; }

    public void Setup(Transform adanFigure, Vector3 target, Transform aLeft, Transform aRight, Transform mLeft, Transform mRight)
    {
        adan = adanFigure;
        walkTo = target;
        adanLeft = aLeft;
        adanRight = aRight;
        motherLeft = mLeft;
        motherRight = mRight;
    }

    private void Awake()
    {
        adanStart = adan.localPosition;
        restAL = adanLeft.localRotation;
        restAR = adanRight.localRotation;
        restML = motherLeft.localRotation;
        restMR = motherRight.localRotation;
    }

    public override void BeginMemory()
    {
        handProgress = -1f;
        IsHugging = false;
        adan.localPosition = adanStart;
        UpdateMemory(0f);
    }

    public override void OnHandTaken() => handProgress = lastProgress;

    public override void UpdateMemory(float progress)
    {
        lastProgress = progress;

        // Antes del botón: la madre abre los brazos despacio.
        float open = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(openFrom, openUntil, progress));
        Quaternion motherOpenR = Quaternion.Euler(OpenRight);
        Quaternion motherOpenL = Quaternion.Euler(OpenRight.x, -OpenRight.y, 0f);
        motherRight.localRotation = Quaternion.Slerp(restMR, motherOpenR, open);
        motherLeft.localRotation = Quaternion.Slerp(restML, motherOpenL, open);
        if (handProgress < 0f)
        {
            return;
        }

        // Después: Adán camina hasta ella (con un leve paso) y los dos cierran el abrazo.
        float walk = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(handProgress, handProgress + walkLength, progress));
        adan.localPosition = Vector3.Lerp(adanStart, walkTo, walk) + Vector3.up * Mathf.Abs(Mathf.Sin(walk * 18f)) * 0.04f * (1f - walk);

        float close = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(handProgress + walkLength * 0.75f, handProgress + walkLength * 0.75f + closeLength, progress));
        Quaternion hugR = Quaternion.Euler(HugRight);
        Quaternion hugL = Quaternion.Euler(HugRight.x, -HugRight.y, 0f);
        motherRight.localRotation = Quaternion.Slerp(motherOpenR, hugR, close);
        motherLeft.localRotation = Quaternion.Slerp(motherOpenL, hugL, close);
        adanRight.localRotation = Quaternion.Slerp(restAR, hugR, close);
        adanLeft.localRotation = Quaternion.Slerp(restAL, hugL, close);
        IsHugging = close >= 0.99f;
    }
}
