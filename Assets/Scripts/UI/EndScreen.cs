using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   Pantalla final "Región restaurada": un panel que aparece con un fundido al cruzar el portal, con un
///   texto placeholder de la siguiente región. Libera el cursor y quita el control a Kael.
///
/// POR QUÉ EXISTE
///   Cierra el bucle del nivel (regla: cruzar el portal muestra "Región restaurada"). Solo escucha
///   GameEvents.LevelCompleted; no conoce al portal.
///
/// CÓMO SE USA
///   Va en el Canvas del HUD, con un panel hijo (con CanvasGroup) que empieza oculto. Fragmento > Construir
///   Escena lo crea. Si "Next Scene Name" no está vacío, al terminar el fundido aparece "Pulsa Espacio para
///   continuar" y esa tecla carga el siguiente nivel (debe estar en Build Settings).
/// </summary>
public class EndScreen : MonoBehaviour
{
    [Tooltip("Grupo del panel final (controla su transparencia).")]
    [SerializeField] private CanvasGroup panel;

    [Tooltip("Texto principal de la pantalla de cierre de nivel (opcional).")]
    [SerializeField] private TMP_Text titleText;

    [Tooltip("Texto narrativo o reflexivo de cierre de nivel (opcional).")]
    [SerializeField] private TMP_Text subtitleText;

    [Tooltip("Segundos que tarda el panel en aparecer.")]
    [SerializeField] private float fadeSeconds = 1.5f;

    [Tooltip("Escena del siguiente nivel. Vacío = no hay siguiente (se queda en la pantalla final).")]
    [SerializeField] private string nextSceneName = "";

    [Tooltip("Texto 'Pulsa Espacio para continuar' (opcional).")]
    [SerializeField] private TMP_Text continueHint;

    private bool canContinue;

    /// <summary>True cuando el panel ya se mostró (para pruebas y depuración).</summary>
    public bool IsShown { get; private set; }

    /// <summary>Título configurado en la pantalla final (para pruebas y depuración).</summary>
    public string Title => titleText != null ? titleText.text : "";

    /// <summary>Subtítulo configurado en la pantalla final (para pruebas y depuración).</summary>
    public string Subtitle => subtitleText != null ? subtitleText.text : "";

    /// <summary>Nombre de la escena siguiente configurada en el portal (para pruebas y depuración).</summary>
    public string NextSceneName => nextSceneName;

    /// <summary>Actualiza dinámicamente los textos de cierre del nivel.</summary>
    public void SetTexts(string title, string subtitle)
    {
        if (titleText != null && !string.IsNullOrEmpty(title))
        {
            titleText.text = title;
        }

        if (subtitleText != null && !string.IsNullOrEmpty(subtitle))
        {
            subtitleText.text = subtitle;
        }
    }

    private void Awake()
    {
        if (panel != null)
        {
            panel.alpha = 0f;
            panel.gameObject.SetActive(false);
        }

        if (continueHint != null)
        {
            continueHint.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // Espacio (o el botón sur del mando) pasa al siguiente nivel.
        if (canContinue && !PauseMenu.IsPaused && Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)))
        {
            canContinue = false;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnEnable()
    {
        GameEvents.LevelCompleted += Show;
    }

    private void OnDisable()
    {
        GameEvents.LevelCompleted -= Show;
    }

    private void Show()
    {
        if (IsShown || panel == null)
        {
            return;
        }

        IsShown = true;
        GameEvents.RaiseCinematicStarted(); // Kael y la cámara dejan de responder
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        panel.gameObject.SetActive(true);
        float elapsed = 0f;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.deltaTime;
            panel.alpha = Mathf.Clamp01(elapsed / fadeSeconds);
            yield return null;
        }
        panel.alpha = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            if (continueHint != null)
            {
                continueHint.gameObject.SetActive(true);
            }
            canContinue = true;
        }
    }
}
