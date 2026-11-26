using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Entrada del menú de inicio: los elementos aparecen uno tras otro (título, línea, subtítulo, botones) con un
///   fundido y un pequeño deslizamiento desde la izquierda. Después, el título "respira" muy despacio.
///
/// POR QUÉ EXISTE
///   Que todo aparezca de golpe se siente frío. Una entrada escalonada da ritmo y dirige la mirada: primero el
///   nombre del juego, luego lo que se puede hacer.
///
/// CÓMO SE USA
///   En el Canvas del menú. "Items" son grupos (CanvasGroup) en el orden de aparición; "Delays" el segundo en que
///   empieza cada uno. "Title" es el texto que respira al terminar. Usa tiempo real (no depende de la pausa).
/// </summary>
public class MenuIntro : MonoBehaviour
{
    [SerializeField] private CanvasGroup[] items = new CanvasGroup[0];
    [SerializeField] private float[] delays = new float[0];
    [SerializeField] private float fadeSeconds = 0.9f;
    [SerializeField] private float slide = 60f;
    [SerializeField] private RectTransform title;

    private Vector2[] basePositions = new Vector2[0];
    private float time;

    /// <summary>Líneas que ocupa el título (debe ser 1). Para pruebas.</summary>
    public int TitleLineCount
    {
        get
        {
            TMPro.TMP_Text text = title != null ? title.GetComponent<TMPro.TMP_Text>() : null;
            if (text == null)
            {
                return 0;
            }

            text.ForceMeshUpdate();
            return text.textInfo.lineCount;
        }
    }

    /// <summary>True cuando todos los elementos ya se ven (para pruebas).</summary>
    public bool IsComplete { get; private set; }

    public void Setup(CanvasGroup[] groups, float[] startTimes, RectTransform breathingTitle)
    {
        items = groups;
        delays = startTimes;
        title = breathingTitle;
    }

    private void Awake()
    {
        basePositions = new Vector2[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            RectTransform rect = (RectTransform)items[i].transform;
            basePositions[i] = rect.anchoredPosition;
            items[i].alpha = 0f;
        }
    }

    private void Update()
    {
        time += Time.unscaledDeltaTime;
        bool complete = true;
        for (int i = 0; i < items.Length; i++)
        {
            float t = Mathf.Clamp01((time - (i < delays.Length ? delays[i] : 0f)) / fadeSeconds);
            float eased = 1f - Mathf.Pow(1f - t, 3f); // sale rápido y frena suave
            items[i].alpha = eased;
            ((RectTransform)items[i].transform).anchoredPosition = basePositions[i] + Vector2.left * slide * (1f - eased);
            complete &= t >= 1f;
        }

        IsComplete = complete;
        if (title != null)
        {
            float breathe = 1f + Mathf.Sin(time * 0.9f) * 0.012f;
            title.localScale = Vector3.one * breathe;
        }
    }
}
