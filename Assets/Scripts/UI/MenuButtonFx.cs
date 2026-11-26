using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// QUÉ HACE
///   Da vida a un botón de menú: al pasar el ratón o seleccionarlo con el teclado/mando crece un poco, se desplaza a
///   la derecha y enciende su indicador (un rombo de luz a la izquierda).
///
/// POR QUÉ EXISTE
///   El cambio de color del botón no basta para saber cuál está elegido; con movimiento y el rombo se lee al instante.
///
/// CÓMO SE USA
///   En el botón. "Indicator" es el objeto que se enciende (opcional). Funciona con tiempo real.
/// </summary>
public class MenuButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private RectTransform indicator;
    [SerializeField] private float scale = 1.06f;
    [SerializeField] private float shift = 14f;

    private RectTransform rect;
    private Vector2 basePosition;
    private bool hovered, selected;
    private float amount;

    public void Setup(RectTransform glowIndicator) => indicator = glowIndicator;

    private void Awake()
    {
        rect = (RectTransform)transform;
        basePosition = rect.anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) => hovered = false;
    public void OnSelect(BaseEventData eventData) => selected = true;
    public void OnDeselect(BaseEventData eventData) => selected = false;

    private void Update()
    {
        float target = hovered || selected ? 1f : 0f;
        amount = Mathf.MoveTowards(amount, target, Time.unscaledDeltaTime * 6f);
        float eased = Mathf.SmoothStep(0f, 1f, amount);
        rect.localScale = Vector3.one * Mathf.Lerp(1f, scale, eased);
        rect.anchoredPosition = basePosition + Vector2.right * shift * eased;
        if (indicator != null)
        {
            indicator.localScale = Vector3.one * eased;
            indicator.localRotation = Quaternion.Euler(0f, 0f, 45f + Time.unscaledTime * 40f);
        }
    }
}
