using UnityEngine;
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
    [SerializeField] private string firstLevel = "Nivel01_Santuario";

    public string FirstLevel => firstLevel;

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
