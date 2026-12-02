using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   Lleva las vidas de Kael (3 por defecto). Cada muerte resta una; al llegar a 0 avisa en el HUD y
///   recarga el nivel con las vidas llenas.
///
/// POR QUÉ EXISTE
///   Da peso a cada error sin quitar la mejora por muerte: la dificultad baja con cada muerte
///   (<see cref="PlayerPowerUp"/>) pero perder todas las vidas obliga a repetir el nivel.
///   Solo escucha PlayerDied y avisa con LivesChanged; no conoce al HUD ni a Kael.
///
/// CÓMO SE USA
///   Un único LivesManager en la escena (lo crea el constructor de escenas). Las muertes se siguen
///   contando en <see cref="PlayerProgress"/>, que sobrevive a la recarga.
/// </summary>
[DefaultExecutionOrder(-10)] // procesa PlayerDied antes de RespawnManager para marcar el reinicio sin colisión de mensajes
public class LivesManager : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;

    [Tooltip("Segundos que tarda la pantalla en fundirse a negro al agotar las vidas.")]
    [SerializeField] private float fadeOutSeconds = 0.5f;

    [Tooltip("Segundos que permanece el mensaje sobre negro antes de recargar.")]
    [SerializeField] private float restartDelay = 1.3f;

    private int lives;
    private bool restarting;

    public int Lives => lives;
    public int MaxLives => maxLives;
    public bool IsRestarting => restarting;

    private void Awake()
    {
        lives = maxLives;
    }

    private void OnEnable()
    {
        GameEvents.PlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        GameEvents.PlayerDied -= OnPlayerDied;
        GameEvents.VoiceStarted -= OnVoiceStarted;
    }

    // Start corre después de todos los OnEnable: el HUD ya está suscrito y muestra los corazones llenos.
    private void Start()
    {
        GameEvents.RaiseLivesChanged(lives, maxLives);
    }

    private void OnPlayerDied()
    {
        if (restarting)
        {
            return;
        }

        lives = Mathf.Max(lives - 1, 0);
        GameEvents.RaiseLivesChanged(lives, maxLives);

        if (lives == 0)
        {
            restarting = true;
            StartCoroutine(RestartLevel());
        }
    }

    // La pantalla negra dura lo que dure su voz (+ un respiro): antes se recargaba a los 1.8 s y la frase
    // (2.9 s) se cortaba a la mitad. Sin voz (nivel 1) se usa restartDelay.
    private float restartVoiceSeconds;

    private void OnVoiceStarted(float seconds)
    {
        if (restarting)
        {
            restartVoiceSeconds = Mathf.Max(restartVoiceSeconds, seconds);
        }
    }

    private IEnumerator RestartLevel()
    {
        GameEvents.VoiceStarted += OnVoiceStarted;
        GameEvents.RaiseCinematicStarted();
        GameEvents.RaiseLevelRestarting("Aún no quieres irte… vuelve a intentarlo", fadeOutSeconds);
        float wait = Mathf.Max(fadeOutSeconds + restartDelay, restartVoiceSeconds + 0.8f);
        yield return new WaitForSeconds(wait);
        GameEvents.VoiceStarted -= OnVoiceStarted;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
