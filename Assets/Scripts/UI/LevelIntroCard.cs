using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// QUÉ HACE
///   Tarjeta de presentación al empezar cada nivel: a pantalla completa, "Nivel N", su nombre y lo que representa en
///   la historia de Adán, y "Pulsa Espacio para continuar". Empieza saliendo de un blanco (el destello del portal
///   del nivel anterior) y, mientras se ve, el personaje no se mueve.
///
/// POR QUÉ EXISTE
///   El mensaje que explica cada nivel tiene más sentido antes de jugarlo: el jugador sabe qué recuerdo va a
///   recorrer. Con el destello del portal (<see cref="EndScreen"/>) el paso entre niveles queda limpio.
///
/// CÓMO SE USA
///   La crea el constructor de escena (FragmentoSceneBuilder.Menus.cs) en el HUD de cada nivel. Bloquea con
///   CinematicStarted y libera con CinematicEnded. Los textos de inicio del nivel (<see cref="LevelHint"/>) esperan a
///   que se cierre (<see cref="IsShowing"/>). Espacio, Enter o el botón sur la cierran.
/// </summary>
public class LevelIntroCard : MonoBehaviour
{
    [SerializeField] private CanvasGroup card;
    [SerializeField] private CanvasGroup white;
    [SerializeField] private CanvasGroup hint;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private float whiteFadeSeconds = 1.2f;
    [Tooltip("Segundos mínimos antes de poder cerrarla (para que dé tiempo a leer el nombre).")]
    [SerializeField] private float minSeconds = 1.6f;
    [SerializeField] private float fadeOutSeconds = 0.8f;

    private InputAction continueAction;
    private Coroutine routine;
    private bool locked;
    private static LevelIntroCard current;

    /// <summary>True mientras la tarjeta está en pantalla (o desvaneciéndose).</summary>
    public static bool IsShowing { get; private set; }

    /// <summary>Nombre del nivel (para pruebas).</summary>
    public string Title => titleText != null ? titleText.text : "";

    public void Setup(CanvasGroup cardGroup, CanvasGroup whiteGroup, CanvasGroup hintGroup, TMP_Text title)
    {
        card = cardGroup;
        white = whiteGroup;
        hint = hintGroup;
        titleText = title;
    }

    private void Awake()
    {
        current = this;
        IsShowing = true;
        card.alpha = 1f;
        white.alpha = 1f;
        hint.alpha = 0f;
    }

    private void OnEnable()
    {
        continueAction = new InputAction("Continuar", InputActionType.Button);
        continueAction.AddBinding("<Keyboard>/space");
        continueAction.AddBinding("<Keyboard>/enter");
        continueAction.AddBinding("<Keyboard>/numpadEnter");
        continueAction.AddBinding("<Gamepad>/buttonSouth");
        continueAction.Enable();
    }

    private void OnDisable()
    {
        continueAction?.Disable();
        continueAction?.Dispose();
        continueAction = null;
    }

    private void OnDestroy()
    {
        // Al cambiar de nivel, la tarjeta vieja puede destruirse después de que aparezca la nueva: solo la actual
        // apaga el estado.
        if (current == this)
        {
            current = null;
            IsShowing = false;
        }
    }

    private void Start()
    {
        if (IsShowing)
        {
            routine = StartCoroutine(Show());
        }
    }

    /// <summary>Pruebas: cierra la tarjeta ya y devuelve el control.</summary>
    public void DismissForTest()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        Finish();
    }

    private IEnumerator Show()
    {
        locked = true;
        GameEvents.RaiseCinematicStarted();

        // Sale del blanco del portal anterior.
        for (float t = 0f; t < whiteFadeSeconds; t += Time.unscaledDeltaTime)
        {
            white.alpha = 1f - Mathf.SmoothStep(0f, 1f, t / whiteFadeSeconds);
            yield return null;
        }

        white.alpha = 0f;
        for (float t = whiteFadeSeconds; t < minSeconds; t += Time.unscaledDeltaTime)
        {
            yield return null;
        }

        // "Pulsa Espacio para continuar" aparece y late suavemente.
        float pulse = 0f;
        while (continueAction == null || PauseMenu.IsPaused || !continueAction.WasPressedThisFrame())
        {
            pulse += Time.unscaledDeltaTime;
            hint.alpha = Mathf.Min(1f, pulse * 2f) * (0.65f + 0.35f * Mathf.Sin(pulse * 3f));
            yield return null;
        }

        for (float t = 0f; t < fadeOutSeconds; t += Time.unscaledDeltaTime)
        {
            card.alpha = 1f - t / fadeOutSeconds;
            yield return null;
        }

        routine = null;
        Finish();
    }

    private void Finish()
    {
        card.alpha = 0f;
        white.alpha = 0f;
        card.blocksRaycasts = false;
        white.blocksRaycasts = false;
        IsShowing = false;
        if (locked)
        {
            locked = false;
            GameEvents.RaiseCinematicEnded();
        }
    }
}
