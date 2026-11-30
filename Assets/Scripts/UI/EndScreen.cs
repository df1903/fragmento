using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   Final de un nivel: al cruzar el portal (GameEvents.LevelCompleted) la pantalla se llena de luz blanca y, en
///   cuanto está toda blanca, se carga el siguiente nivel. El siguiente nivel empieza saliendo de ese mismo blanco
///   con su tarjeta de presentación (<see cref="LevelIntroCard"/>): la transición queda limpia, sin cortes.
///
/// POR QUÉ EXISTE
///   Antes, al final salía una pantalla con el nombre del nivel y había que pulsar para seguir. Ese mensaje ahora
///   presenta el nivel al empezar; el final solo es un destello que lleva al siguiente recuerdo.
///
/// CÓMO SE USA
///   Va en el Canvas del HUD; "Panel" es una imagen blanca a pantalla completa con CanvasGroup (lo crea el
///   constructor de escena). "Next Scene Name" es la escena siguiente (vacío = no carga nada).
/// </summary>
public class EndScreen : MonoBehaviour
{
    [Tooltip("Imagen blanca a pantalla completa (con CanvasGroup) del destello final.")]
    [SerializeField] private CanvasGroup panel;

    [Tooltip("Segundos que tarda la pantalla en quedar toda blanca.")]
    [SerializeField] private float fadeSeconds = 1.2f;

    [Tooltip("Escena que se carga al quedar todo blanco (vacío = ninguna).")]
    [SerializeField] private string nextSceneName = "";

    [Tooltip("Título opcional sobre el destello blanco (si está vacío, transiciona de inmediato).")]
    [SerializeField] private TMP_Text titleText;

    [Tooltip("Subtítulo o frase de cierre opcional sobre el destello blanco.")]
    [SerializeField] private TMP_Text subtitleText;

    [Tooltip("Segundos que se muestra la frase de cierre antes de cargar el siguiente nivel.")]
    [SerializeField] private float holdSeconds = 2.4f;

    /// <summary>True cuando empezó el destello final (para pruebas).</summary>
    public bool IsShown { get; private set; }

    /// <summary>Nombre de la escena siguiente (para pruebas).</summary>
    public string NextSceneName => nextSceneName;

    /// <summary>Título de cierre configurado (para pruebas).</summary>
    public string Title => titleText != null ? titleText.text : "";

    /// <summary>Subtítulo de cierre configurado (para pruebas).</summary>
    public string Subtitle => subtitleText != null ? subtitleText.text : "";

    public void Setup(CanvasGroup whitePanel, string nextScene, TMP_Text title = null, TMP_Text subtitle = null)
    {
        panel = whitePanel;
        nextSceneName = nextScene;
        titleText = title;
        subtitleText = subtitle;
    }

    private void Awake()
    {
        if (panel != null)
        {
            panel.alpha = 0f;
            panel.blocksRaycasts = false;
            panel.gameObject.SetActive(false);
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
        StartCoroutine(FlashAndLoad());
    }

    private IEnumerator FlashAndLoad()
    {
        panel.gameObject.SetActive(true);
        panel.transform.SetAsLastSibling(); // por encima de todo el HUD
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            panel.alpha = Mathf.SmoothStep(0f, 1f, t / fadeSeconds);
            yield return null;
        }

        panel.alpha = 1f;
        bool hasClosingText = (titleText != null && !string.IsNullOrEmpty(titleText.text)) ||
                              (subtitleText != null && !string.IsNullOrEmpty(subtitleText.text));
        if (hasClosingText && holdSeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(holdSeconds);
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
