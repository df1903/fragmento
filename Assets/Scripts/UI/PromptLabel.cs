using TMPro;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Texto fijo de la interfaz con fichas de botón ("Pulsa {continuar} para continuar"). Lo escribe con el icono
///   del teclado o del mando y lo reescribe en cuanto el jugador cambia de dispositivo.
///
/// POR QUÉ EXISTE
///   Las indicaciones de la tarjeta de inicio, la pausa, el menú o los créditos decían siempre "Espacio" o "Esc";
///   con el mando en la mano no servían.
///
/// CÓMO SE USA
///   Va junto a un TMP_Text. "Template" es el texto con fichas (ver InputPrompts). Desde código: SetTemplate.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class PromptLabel : MonoBehaviour
{
    [TextArea] [SerializeField] private string template = "";

    [Tooltip("Tiñe las teclas del color del texto (fondos claros).")]
    [SerializeField] private bool tintKeys;

    private TMP_Text label;

    public string Template => template;

    public void SetTemplate(string text, bool tint = false)
    {
        template = text;
        tintKeys = tint;
        Refresh();
    }

    private void OnEnable()
    {
        GameEvents.InputDeviceChanged += OnDeviceChanged;
        Refresh();
    }

    private void OnDisable()
    {
        GameEvents.InputDeviceChanged -= OnDeviceChanged;
    }

    private void OnDeviceChanged(bool gamepad)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (label == null)
        {
            label = GetComponent<TMP_Text>();
        }

        if (label != null && !string.IsNullOrEmpty(template))
        {
            label.text = InputPrompts.Display(template, InputDeviceTracker.UsingGamepad, tintKeys);
        }
    }
}
