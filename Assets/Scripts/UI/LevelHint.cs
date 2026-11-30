using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// QUÉ HACE
///   La introducción del nivel: al empezar, muestra uno tras otro los textos de inicio (la voz de la conciencia y
///   los controles nuevos) y, mientras tanto, el personaje NO se puede mover. Al terminar el último texto devuelve
///   el control. Con Espacio / Enter / botón sur se pasa al siguiente texto sin esperar.
///
/// POR QUÉ EXISTE
///   Antes los textos salían mientras el jugador ya corría, y al recoger el primer fragmento la cámara de evento lo
///   frenaba en seco a mitad de frase. Ahora la intro es un momento propio del nivel, como una presentación.
///   Cuando se ponga voz a los textos, cada texto deberá durar lo que dure su clip (ver "Seconds Per Hint").
///
/// CÓMO SE USA
///   Objeto vacío con este script (lo crea el constructor de escena). "Hints" son los textos y "Seconds Per Hint"
///   lo que dura cada uno.
///   Bloquea con GameEvents.CinematicStarted y libera con CinematicEnded, como las cámaras de evento.
/// </summary>
public class LevelHint : MonoBehaviour
{
    [SerializeField] private string[] hints = new string[0];
    [SerializeField] private DialogueSpeaker[] speakers = new DialogueSpeaker[0];

    [Tooltip("Segundos de espera antes del primer texto (con el personaje ya quieto).")]
    [SerializeField] private float initialDelay = 1f;

    [Tooltip("Segundos que dura cada texto.")]
    [SerializeField] private float secondsPerHint = 5f;

    [Tooltip("Si está marcado, el personaje no se mueve mientras dura la introducción.")]
    [SerializeField] private bool lockPlayer = true;

    private Coroutine hintRoutine;
    private InputAction skipAction;
    private bool skipped;

    /// <summary>True mientras dura la introducción (para pruebas).</summary>
    public bool IsPlaying { get; private set; }

    /// <summary>Cuántos textos tiene la introducción.</summary>
    public int HintCount => hints != null ? hints.Length : 0;

    /// <summary>Configura los mensajes desde código (lo usa el constructor de escena).</summary>
    public void Setup(params string[] texts)
    {
        hints = texts;
    }

    /// <summary>Configura el retardo inicial y los mensajes desde código.</summary>
    public void Setup(float delaySeconds, params string[] texts)
    {
        initialDelay = delaySeconds;
        hints = texts;
    }

    /// <summary>Configura hablantes opcionales por índice de pista (Default = sin etiqueta).</summary>
    public void SetupSpeakers(params DialogueSpeaker[] hintSpeakers)
    {
        speakers = hintSpeakers ?? new DialogueSpeaker[0];
    }

    private void OnEnable()
    {
        skipAction = new InputAction("SaltarTexto", InputActionType.Button);
        skipAction.AddBinding("<Keyboard>/space");
        skipAction.AddBinding("<Keyboard>/enter");
        skipAction.AddBinding("<Keyboard>/numpadEnter");
        skipAction.AddBinding("<Gamepad>/buttonSouth");
        skipAction.Enable();
    }

    private void OnDisable()
    {
        skipAction?.Disable();
        skipAction?.Dispose();
        skipAction = null;
        if (IsPlaying)
        {
            Finish();
        }
    }

    private void Start()
    {
        if (!skipped && hints != null && hints.Length > 0)
        {
            hintRoutine = StartCoroutine(ShowHints());
        }
    }

    /// <summary>Pruebas: termina la introducción ya y devuelve el control.</summary>
    public void EndIntroForTest()
    {
        skipped = true; // aunque Start aún no haya corrido, la intro ya no empieza
        if (hintRoutine != null)
        {
            StopCoroutine(hintRoutine);
            hintRoutine = null;
        }

        if (IsPlaying)
        {
            Finish();
        }
    }

    private IEnumerator ShowHints()
    {
        // Primero la tarjeta de presentación del nivel; los textos de inicio vienen después.
        while (LevelIntroCard.IsShowing)
        {
            yield return null;
        }

        IsPlaying = true;
        if (lockPlayer)
        {
            GameEvents.RaiseCinematicStarted();
        }

        VoicePlayer voices = FindFirstObjectByType<VoicePlayer>();
        yield return new WaitForSeconds(initialDelay);
        for (int i = 0; i < hints.Length; i++)
        {
            if (string.IsNullOrEmpty(hints[i]))
            {
                continue;
            }

            if (speakers != null && i < speakers.Length && speakers[i] != DialogueSpeaker.Default)
            {
                GameEvents.RaiseSpeakerChanged(speakers[i]);
            }

            GameEvents.RaiseMessageRequested(hints[i]);
            float minSeconds = Mathf.Clamp(1.6f + hints[i].Length * 0.055f, 2.2f, secondsPerHint);
            float voiceGrace = 0.45f;

            // Un fotograma de margen para que la pulsación que mostró el texto no lo salte también.
            yield return null;
            float elapsed = 0f;
            float silenceAfterVoice = 0f;
            while (true)
            {
                if (skipAction != null && !PauseMenu.IsPaused && skipAction.WasPressedThisFrame())
                {
                    break;
                }

                elapsed += Time.deltaTime;
                bool speaking = voices != null && voices.isActiveAndEnabled && voices.IsSpeaking;
                if (speaking)
                {
                    silenceAfterVoice = 0f;
                }
                else if (elapsed >= minSeconds)
                {
                    silenceAfterVoice += Time.deltaTime;
                    if (silenceAfterVoice >= voiceGrace || elapsed >= secondsPerHint)
                    {
                        break;
                    }
                }

                yield return null;
            }
        }

        hintRoutine = null;
        Finish();
    }

    private void Finish()
    {
        IsPlaying = false;

        if (lockPlayer)
        {
            GameEvents.RaiseCinematicEnded();
        }
    }
}
