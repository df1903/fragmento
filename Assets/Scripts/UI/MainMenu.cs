using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Menú de inicio, lo primero que se ve al abrir el juego: "Jugar" empieza una partida nueva en el Nivel 1 y
///   "Salir" cierra el juego. Se maneja con el ratón, con el teclado (flechas y Enter/Espacio) o con el mando.
///
/// POR QUÉ EXISTE
///   El juego necesita una puerta de entrada y un sitio al que volver: el menú de pausa ("Volver al menú") y los
///   créditos finales traen aquí.
///
/// CÓMO SE USA
///   Escena MenuInicio (Fragmento > Construir Menu de Inicio). Es la primera de Build Settings.
///   "First Level" es la escena que carga "Jugar". Al jugar se reinicia el progreso (intentos).
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string firstLevel = "Intro_Nivel01";

    [Header("Selector de niveles")]
    [SerializeField] private Button levelsButton;
    [SerializeField] private CanvasGroup levelSelect;
    [SerializeField] private CanvasGroup mainButtons;
    [SerializeField] private Button[] levelCards = new Button[0];
    [SerializeField] private string[] levelScenes = new string[0];
    [SerializeField] private Button backButton;

    private InputAction backAction;

    public string FirstLevel => firstLevel;

    /// <summary>True mientras se ve la cuadrícula de niveles.</summary>
    public bool IsLevelSelectOpen { get; private set; }

    /// <summary>Escenas que carga cada tarjeta, en orden (para pruebas).</summary>
    public string[] LevelScenes => levelScenes;

    /// <summary>Configura el selector de niveles desde código (lo usa el constructor de escena).</summary>
    public void SetupLevelSelect(Button levels, CanvasGroup panel, CanvasGroup buttons, Button[] cards, string[] scenes, Button back)
    {
        levelsButton = levels;
        levelSelect = panel;
        mainButtons = buttons;
        levelCards = cards;
        levelScenes = scenes;
        backButton = back;
    }

    public void Setup(Button play, Button quit, string levelName)
    {
        playButton = play;
        quitButton = quit;
        firstLevel = levelName;
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playButton.onClick.AddListener(Play);
        quitButton.onClick.AddListener(Quit);
        if (levelsButton != null)
        {
            levelsButton.onClick.AddListener(OpenLevelSelect);
            backButton.onClick.AddListener(CloseLevelSelect);
            for (int i = 0; i < levelCards.Length; i++)
            {
                string scene = levelScenes[i];
                levelCards[i].onClick.AddListener(() => PlayLevel(scene));
            }
        }

        // Esc o el botón B del mando cierran el selector.
        backAction = new InputAction("Atras", InputActionType.Button);
        backAction.AddBinding("<Keyboard>/escape");
        backAction.AddBinding("<Gamepad>/buttonEast");

        InputSystemUIInputModule module = FindFirstObjectByType<InputSystemUIInputModule>();
        if (module != null && module.actionsAsset == null)
        {
            module.AssignDefaultActions();
        }
    }

    private void Start()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }
    }

    private void OnEnable()
    {
        backAction?.Enable();
    }

    private void OnDisable()
    {
        backAction?.Disable();
    }

    private void OnDestroy()
    {
        backAction?.Dispose();
    }

    private void Update()
    {
        if (IsLevelSelectOpen && backAction != null && backAction.WasPressedThisFrame())
        {
            CloseLevelSelect();
        }
    }

    public void OpenLevelSelect()
    {
        if (levelSelect == null)
        {
            return;
        }

        IsLevelSelectOpen = true;
        SetGroup(levelSelect, true);
        SetGroup(mainButtons, false, keepVisible: true);
        Select(levelCards.Length > 0 ? levelCards[0].gameObject : backButton.gameObject);
    }

    public void CloseLevelSelect()
    {
        IsLevelSelectOpen = false;
        SetGroup(levelSelect, false);
        SetGroup(mainButtons, true, keepVisible: true);
        Select(levelsButton.gameObject);
    }

    /// <summary>Empieza una partida nueva desde ese nivel (todos están desbloqueados).</summary>
    public void PlayLevel(string sceneName)
    {
        PlayerProgress.Reset();
        SceneManager.LoadScene(sceneName);
    }

    private static void SetGroup(CanvasGroup group, bool active, bool keepVisible = false)
    {
        if (group == null)
        {
            return;
        }

        if (!keepVisible)
        {
            group.alpha = active ? 1f : 0f; // los botones principales no se ocultan (los anima MenuIntro)
        }
        group.interactable = active;
        group.blocksRaycasts = active;
    }

    private void Select(GameObject target)
    {
        UISelectionKeeper keeper = GetComponent<UISelectionKeeper>();
        if (keeper != null)
        {
            keeper.SetPreferred(target);
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(target);
        }
    }

    public void Play()
    {
        PlayerProgress.Reset(); // partida nueva: sin intentos acumulados
        SceneManager.LoadScene(firstLevel);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
