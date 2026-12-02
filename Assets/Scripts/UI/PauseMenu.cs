using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Menú de pausa del nivel: con Esc (o Start en el mando) congela el juego y muestra "Continuar" y "Volver al
///   menú". Su aspecto (colores, frase y animación de fondo, ver <see cref="PauseAmbience"/>) es el del nivel:
///   neón en el Santuario, lluvia gris en el pueblo de la madre, luz de sodio en la ciudad...
///
/// POR QUÉ EXISTE
///   Para salir o tomarse un respiro sin romper la atmósfera: la pausa también cuenta la historia del nivel.
///
/// CÓMO SE USA
///   Lo crea el constructor de escena dentro del HUD (FragmentoSceneBuilder.Menus.cs) con el tema de cada nivel.
///   Mientras dura: Time.timeScale = 0, el sonido del mundo se pausa y la música baja (MusicPlayer.SetDucked).
///   Los scripts que leen teclas consultan <see cref="IsPaused"/> para no reaccionar a las pulsaciones del menú.
///   No se puede pausar tras completar el nivel (pantalla final o créditos).
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private PauseAmbience ambience;
    [SerializeField] private string menuSceneName = "MenuInicio";
    [Tooltip("Nombre del tema (para pruebas y para el Inspector).")]
    [SerializeField] private string themeName = "";

    [Header("Confirmación al volver al menú")]
    [SerializeField] private CanvasGroup confirmGroup;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private InputAction pauseAction;
    private bool blocked;
    private CursorLockMode savedLock;
    private bool savedVisible;

    /// <summary>True mientras el juego está en pausa (lo consultan los scripts que leen teclas).</summary>
    public static bool IsPaused { get; private set; }

    public string ThemeName => themeName;

    /// <summary>True mientras se pregunta si de verdad se quiere salir al menú.</summary>
    public bool IsConfirming { get; private set; }

    /// <summary>Centro en pantalla (píxeles) del botón "Salir" del aviso. Para pruebas con ratón.</summary>
    public Vector2 ConfirmScreenPoint()
    {
        RectTransform rect = (RectTransform)confirmButton.transform;
        return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
    }

    /// <summary>Configura el aviso de "perderás el progreso" (lo usa el constructor de escena).</summary>
    public void SetupConfirm(CanvasGroup confirm, Button yes, Button no)
    {
        confirmGroup = confirm;
        confirmButton = yes;
        cancelButton = no;
    }

    /// <summary>True si la escena tiene EventSystem (sin él los botones no responden). Para pruebas.</summary>
    public bool HasEventSystem => FindFirstObjectByType<EventSystem>() != null;

    /// <summary>Centro en pantalla (píxeles) del botón Continuar o Volver al menú. Para pruebas con ratón.</summary>
    public Vector2 ButtonScreenPoint(bool continueTarget)
    {
        RectTransform rect = (RectTransform)(continueTarget ? continueButton : menuButton).transform;
        return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
    }

    public void Setup(CanvasGroup panel, Button continueTarget, Button menuTarget, PauseAmbience animation, string theme)
    {
        group = panel;
        continueButton = continueTarget;
        menuButton = menuTarget;
        ambience = animation;
        themeName = theme;
    }

    private void Awake()
    {
        IsPaused = false;
        Show(false);
        continueButton.onClick.AddListener(Resume);
        menuButton.onClick.AddListener(GoToMenu);
        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(ConfirmGoToMenu);
            cancelButton.onClick.AddListener(CancelGoToMenu);
        }
        ShowConfirm(false);

        // El módulo de UI necesita sus acciones (navegar, aceptar, clic) para el teclado, el ratón y el mando.
        InputSystemUIInputModule module = FindFirstObjectByType<InputSystemUIInputModule>();
        if (module != null && module.actionsAsset == null)
        {
            module.AssignDefaultActions();
        }
    }

    private void OnEnable()
    {
        pauseAction = new InputAction("Pausa", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");
        pauseAction.Enable();
        GameEvents.LevelCompleted += Block;
    }

    private void OnDisable()
    {
        pauseAction?.Disable();
        pauseAction?.Dispose();
        pauseAction = null;
        GameEvents.LevelCompleted -= Block;
    }

    private void OnDestroy()
    {
        // Nunca dejar el juego congelado al cambiar de escena.
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    private void Update()
    {
        if (pauseAction == null || !pauseAction.WasPressedThisFrame())
        {
            return;
        }

        if (IsConfirming)
        {
            CancelGoToMenu(); // Esc / Start con el aviso abierto: vuelve a la pausa, no al juego
        }
        else if (IsPaused)
        {
            Resume();
        }
        else if (!blocked)
        {
            Pause();
        }
    }

    private void Block()
    {
        blocked = true;
        if (IsPaused)
        {
            Resume();
        }
    }

    public void Pause()
    {
        if (IsPaused || blocked)
        {
            return;
        }

        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true; // la música ignora la pausa (MusicPlayer) y solo baja de volumen
        MusicPlayer.Current?.SetDucked(true);
        savedLock = Cursor.lockState;
        savedVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Show(true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }
    }

    public void Resume()
    {
        if (!IsPaused)
        {
            return;
        }

        ShowConfirm(false);
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        MusicPlayer.Current?.SetDucked(false);
        Cursor.lockState = savedLock;
        Cursor.visible = savedVisible;
        Show(false);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    /// <summary>"Volver al menú": primero avisa de que se pierde el progreso del nivel (si hay aviso).</summary>
    public void GoToMenu()
    {
        if (confirmGroup == null)
        {
            ConfirmGoToMenu();
            return;
        }

        ShowConfirm(true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(cancelButton.gameObject); // lo seguro, seleccionado por defecto
        }
    }

    public void CancelGoToMenu()
    {
        ShowConfirm(false);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(menuButton.gameObject);
        }
    }

    private void ShowConfirm(bool visible)
    {
        IsConfirming = visible && confirmGroup != null;
        if (confirmGroup != null)
        {
            confirmGroup.alpha = visible ? 1f : 0f;
            confirmGroup.interactable = visible;
            confirmGroup.blocksRaycasts = visible;
        }

        // Mientras se pregunta, los botones de la pausa no responden.
        continueButton.interactable = !IsConfirming;
        menuButton.interactable = !IsConfirming;
    }

    /// <summary>Sale al menú de inicio de verdad (el progreso del nivel se pierde).</summary>
    public void ConfirmGoToMenu()
    {
        IsConfirming = false;
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(menuSceneName);
    }

    private void Show(bool visible)
    {
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
        if (ambience != null)
        {
            ambience.enabled = visible;
        }
    }
}
