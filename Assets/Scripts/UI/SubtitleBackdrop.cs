using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Pone detrás de un texto una caja negra semitransparente del tamaño justo de lo escrito (con un margen), como
///   los subtítulos de YouTube. Si el texto está vacío, la caja desaparece.
///
/// POR QUÉ EXISTE
///   Los mensajes y subtítulos a veces caían sobre una luz (un faro, el blanco del final) y no se leían. Con la
///   caja se leen sobre cualquier fondo, sin tapar más pantalla de la necesaria.
///
/// CÓMO SE USA
///   En el objeto del texto (TextMeshProUGUI). Crea la caja al empezar, como hermana anterior del texto (para que
///   quede detrás) y la ajusta cada fotograma a lo que el texto ocupa de verdad. El fundido del texto (CanvasGroup
///   del padre) se aplica también a la caja.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class SubtitleBackdrop : MonoBehaviour
{
    [SerializeField] private Color color = new Color(0f, 0f, 0f, 0.72f);
    [SerializeField] private Vector2 padding = new Vector2(24f, 10f);

    private TMP_Text text;
    private RectTransform box;
    private Image image;

    /// <summary>Caja de fondo (para pruebas).</summary>
    public RectTransform Box => box;

    /// <summary>True si la caja se está dibujando (hay texto). Para pruebas.</summary>
    public bool IsShowing => image != null && image.enabled;

    public void Setup(Color boxColor, Vector2 boxPadding)
    {
        color = boxColor;
        padding = boxPadding;
    }

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        GameObject boxObject = new GameObject("Fondo del subtitulo", typeof(RectTransform), typeof(Image));
        box = (RectTransform)boxObject.transform;
        box.SetParent(transform.parent, false);
        box.SetSiblingIndex(transform.GetSiblingIndex()); // justo antes del texto: se dibuja detrás
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0.5f, 0.5f);
        image = boxObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.enabled = false;
    }

    private void LateUpdate()
    {
        bool hasText = !string.IsNullOrEmpty(text.text) && text.enabled && text.gameObject.activeInHierarchy;
        if (!hasText)
        {
            image.enabled = false;
            return;
        }

        int savedVisible = text.maxVisibleCharacters;
        if (savedVisible != int.MaxValue)
        {
            text.maxVisibleCharacters = int.MaxValue;
        }
        text.ForceMeshUpdate();
        Bounds bounds = text.textBounds; // lo que ocupan las letras, en coordenadas locales del texto
        if (savedVisible != int.MaxValue)
        {
            text.maxVisibleCharacters = savedVisible;
            text.ForceMeshUpdate();
        }
        if (bounds.size.x <= 0.01f)
        {
            image.enabled = false;
            return;
        }

        RectTransform parent = (RectTransform)box.parent;
        Vector3 center = parent.InverseTransformPoint(text.rectTransform.TransformPoint(bounds.center));
        box.anchoredPosition = new Vector2(center.x, center.y) - parent.rect.center;
        box.sizeDelta = new Vector2(bounds.size.x, bounds.size.y) + padding * 2f;
        image.enabled = true;
    }
}
