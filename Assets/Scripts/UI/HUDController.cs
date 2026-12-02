using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Muestra en pantalla el contador de fragmentos ("Fragmentos 2 / 7") y mensajes cortos que aparecen
///   y se desvanecen solos (por ejemplo, el texto de cada fragmento al absorberlo).
///
/// POR QUÉ EXISTE
///   Es el único script que dibuja información de juego. Solo ESCUCHA eventos (FragmentCountChanged y
///   MessageRequested); no conoce ni a Kael ni a los fragmentos, así que se puede cambiar el diseño del HUD
///   sin tocar nada más.
///
/// CÓMO SE USA
///   Va en el objeto HUD (Canvas) que crea Fragmento > Construir Escena, con sus dos textos TextMeshPro
///   y un CanvasGroup para el mensaje. Para mostrar un mensaje desde cualquier script:
///   GameEvents.RaiseMessageRequested("Texto corto");
/// </summary>
public class HUDController : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text attemptsText;
    [SerializeField] private TMP_Text messageText;

    [Tooltip("Grupo que controla la transparencia del mensaje.")]
    [SerializeField] private CanvasGroup messageGroup;

    [Tooltip("Grupo del panel negro a pantalla completa al agotar las vidas (opcional).")]
    [SerializeField] private CanvasGroup restartGroup;

    [Tooltip("Texto centrado del panel de reinicio (opcional).")]
    [SerializeField] private TMP_Text restartText;

    [Tooltip("Segundos que el mensaje se queda visible.")]
    [SerializeField] private float messageDuration = 4f;

    [Tooltip("Segundos que tarda el mensaje en aparecer y en desaparecer.")]
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("Efecto máquina de escribir (Nivel 1)")]
    [Tooltip("Si está activo, los mensajes se escriben letra a letra con un blip corto estilo Undertale.")]
    [SerializeField] private bool useTypewriterBlip;

    [Tooltip("Velocidad de escritura en caracteres por segundo cuando el modo blip está activo.")]
    [SerializeField] private float charactersPerSecond = 38f;

    [Tooltip("Cada cuántos caracteres visibles (sin espacios) suena un blip.")]
    [SerializeField] private int blipCharacterInterval = 2;

    [Tooltip("Volumen del blip de diálogo.")]
    [Range(0f, 1f)] [SerializeField] private float blipVolume = 0.24f;

    [Tooltip("Tono base del blip.")]
    [SerializeField] private float blipBasePitch = 1f;

    [Tooltip("Variación aleatoria de tono por blip (±).")]
    [SerializeField] private float blipPitchVariation = 0.08f;

    private Coroutine messageRoutine;
    private AudioSource blipSource;
    private DialogueSpeaker pendingSpeaker = DialogueSpeaker.Default;

    /// <summary>Texto actual del contador (para pruebas y depuración).</summary>
    public string CounterLabel => counterText != null ? counterText.text : "";

    /// <summary>Texto actual del contador de intentos (para pruebas y depuración).</summary>
    public string AttemptsLabel => attemptsText != null ? attemptsText.text : "";

    /// <summary>Texto actual del mensaje (para pruebas y depuración).</summary>
    public string CurrentMessage => messageText != null ? messageText.text : "";

    /// <summary>True si el HUD usa efecto máquina de escribir con blip estilo Undertale.</summary>
    public bool UseTypewriterBlip => useTypewriterBlip;

    /// <summary>Cantidad de caracteres visibles actualmente en el mensaje (para pruebas).</summary>
    public int VisibleMessageCharacters => messageText != null ? messageText.maxVisibleCharacters : 0;

    /// <summary>Transparencia actual del mensaje, de 0 a 1 (para pruebas y depuración).</summary>
    public float MessageAlpha => messageGroup != null ? messageGroup.alpha : 0f;

    /// <summary>Transparencia actual del overlay de reinicio, de 0 a 1 (para pruebas y depuración).</summary>
    public float RestartAlpha => restartGroup != null ? restartGroup.alpha : 0f;

    /// <summary>Texto actual del overlay de reinicio (para pruebas y depuración).</summary>
    public string RestartMessage => restartText != null ? restartText.text : "";

    private void Awake()
    {
        if (messageGroup != null)
        {
            messageGroup.alpha = 0f;
        }

        if (restartGroup != null)
        {
            restartGroup.alpha = 0f;
            restartGroup.interactable = false;
            restartGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        GameEvents.FragmentCountChanged += OnFragmentCountChanged;
        GameEvents.AttemptsChanged += OnAttemptsChanged;
        GameEvents.MessageRequested += OnMessageRequested;
        GameEvents.SpeakerChanged += OnSpeakerChanged;
        GameEvents.LevelRestarting += OnLevelRestarting;
        GameEvents.VoiceStarted += OnVoiceStarted;
        GameEvents.InputDeviceChanged += OnInputDeviceChanged;
    }

    private void OnDisable()
    {
        GameEvents.FragmentCountChanged -= OnFragmentCountChanged;
        GameEvents.AttemptsChanged -= OnAttemptsChanged;
        GameEvents.MessageRequested -= OnMessageRequested;
        GameEvents.SpeakerChanged -= OnSpeakerChanged;
        GameEvents.LevelRestarting -= OnLevelRestarting;
        GameEvents.VoiceStarted -= OnVoiceStarted;
        GameEvents.InputDeviceChanged -= OnInputDeviceChanged;
    }

    // Hasta cuándo suena la voz de la frase actual: el texto no se va antes de que termine de decirse
    // (antes duraba 4 s fijos y las frases largas seguían sonando sin subtítulo).
    private float voiceEndsAt;

    private void OnVoiceStarted(float seconds)
    {
        voiceEndsAt = Time.time + seconds;
    }

    private IEnumerator HoldMessage()
    {
        float until = Time.time + messageDuration;
        while (Time.time < until || Time.time < voiceEndsAt + 0.3f)
        {
            yield return null;
        }
    }

    private void Start()
    {
        OnAttemptsChanged(PlayerProgress.Attempts);
    }

    private void OnFragmentCountChanged(int collected, int total)
    {
        if (counterText != null)
        {
            counterText.text = "Fragmentos  " + collected + " / " + total;
        }
    }

    private void OnAttemptsChanged(int attempts)
    {
        if (attemptsText != null)
        {
            attemptsText.text = "Intentos: " + attempts;
        }
    }

    private void OnSpeakerChanged(DialogueSpeaker speaker)
    {
        pendingSpeaker = speaker;
    }

    private void OnMessageRequested(string message)
    {
        if (string.IsNullOrEmpty(message) || messageText == null || messageGroup == null)
        {
            return;
        }

        DialogueSpeaker speaker = pendingSpeaker;
        pendingSpeaker = DialogueSpeaker.Default;

        // Un mensaje nuevo reemplaza al anterior.
        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
        }
        rawMessage = message;
        rawSpeaker = speaker;
        messageRoutine = StartCoroutine(ShowMessage(FormatMessageWithSpeaker(speaker, InputPrompts.Display(message))));
    }

    // Último mensaje tal cual llegó (con sus fichas de botón): si el jugador cambia de mando a teclado mientras
    // está en pantalla, se vuelve a escribir con los iconos nuevos.
    private string rawMessage;
    private DialogueSpeaker rawSpeaker;

    private void OnInputDeviceChanged(bool gamepad)
    {
        if (messageText != null && InputPrompts.HasTokens(rawMessage) && messageGroup != null && messageGroup.alpha > 0f)
        {
            messageText.text = FormatMessageWithSpeaker(rawSpeaker, InputPrompts.Display(rawMessage));
        }
    }

    private static string FormatMessageWithSpeaker(DialogueSpeaker speaker, string message)
    {
        switch (speaker)
        {
            case DialogueSpeaker.Conciencia:
                return "<size=68%><color=#9AE8FF><i>Conciencia</i></color></size>\n" + message;
            case DialogueSpeaker.Adan:
                return "<size=68%><color=#FFE9A8><i>Adán</i></color></size>\n" + message;
            case DialogueSpeaker.Mama:
                return "<size=68%><color=#FFC7B2><i>Mamá</i></color></size>\n" + message;
            case DialogueSpeaker.Padre:
                return "<size=68%><color=#FF8F8F><i>Padre</i></color></size>\n" + message;
            default:
                return message;
        }
    }

    private IEnumerator ShowMessage(string message)
    {
        // El texto completo se asigna desde el primer frame para mantener CurrentMessage intacto en pruebas.
        messageText.text = message;

        if (!useTypewriterBlip)
        {
            messageText.maxVisibleCharacters = int.MaxValue;
            yield return Fade(messageGroup.alpha, 1f);
            yield return HoldMessage();
            yield return Fade(1f, 0f);

            messageRoutine = null;
            yield break;
        }

        EnsureBlipSource();
        AudioClip blipClip = DialogueBlipAudio.GetOrCreateClip();
        messageText.ForceMeshUpdate();
        int totalCharacters = messageText.textInfo.characterCount;
        if (totalCharacters <= 0)
        {
            totalCharacters = message.Length;
        }

        messageText.maxVisibleCharacters = 0;

        float startAlpha = messageGroup.alpha;
        float fadeElapsed = 0f;
        float charAccumulator = 0f;
        int revealed = 0;
        int printableCount = 0;
        int interval = Mathf.Max(1, blipCharacterInterval);
        float cps = Mathf.Max(1f, charactersPerSecond);

        while (revealed < totalCharacters || fadeElapsed < fadeDuration)
        {
            float dt = Time.deltaTime;

            if (fadeElapsed < fadeDuration)
            {
                fadeElapsed += dt;
                messageGroup.alpha = Mathf.Lerp(startAlpha, 1f, Mathf.Clamp01(fadeElapsed / Mathf.Max(0.01f, fadeDuration)));
            }
            else
            {
                messageGroup.alpha = 1f;
            }

            if (revealed < totalCharacters)
            {
                charAccumulator += dt * cps;
                int targetRevealed = Mathf.Min(totalCharacters, Mathf.FloorToInt(charAccumulator));
                if (targetRevealed > revealed)
                {
                    bool playedThisFrame = false;
                    for (int i = revealed; i < targetRevealed; i++)
                    {
                        char c = i < message.Length ? message[i] : ' ';
                        if (!char.IsWhiteSpace(c) && !char.IsPunctuation(c))
                        {
                            printableCount++;
                            if (!playedThisFrame && printableCount % interval == 1)
                            {
                                PlayBlip(blipClip);
                                playedThisFrame = true;
                            }
                        }
                    }

                    revealed = targetRevealed;
                    messageText.maxVisibleCharacters = revealed;
                }
            }

            yield return null;
        }

        messageGroup.alpha = 1f;
        messageText.maxVisibleCharacters = int.MaxValue;

        yield return HoldMessage();
        yield return Fade(1f, 0f);

        messageRoutine = null;
    }

    private void EnsureBlipSource()
    {
        if (blipSource != null)
        {
            return;
        }

        blipSource = gameObject.AddComponent<AudioSource>();
        blipSource.playOnAwake = false;
        blipSource.loop = false;
        blipSource.spatialBlend = 0f;
    }

    private void PlayBlip(AudioClip clip)
    {
        if (clip == null || blipSource == null || !blipSource.isActiveAndEnabled)
        {
            return;
        }

        blipSource.pitch = Mathf.Clamp(blipBasePitch + Random.Range(-blipPitchVariation, blipPitchVariation), 0.5f, 2f);
        blipSource.PlayOneShot(clip, blipVolume);
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            messageGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        messageGroup.alpha = to;
    }

    private void OnLevelRestarting(string message, float fadeSeconds)
    {
        EnsureRestartOverlay();

        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
            messageRoutine = null;
        }

        if (messageGroup != null)
        {
            messageGroup.alpha = 0f;
        }

        if (restartText != null)
        {
            restartText.text = message;
        }

        StartCoroutine(FadeRestartOverlay(fadeSeconds));
    }

    // Respaldo para escenas aún no regeneradas: crea el overlay negro a pantalla completa al vuelo si falta.
    private void EnsureRestartOverlay()
    {
        if (restartGroup != null)
        {
            return;
        }

        GameObject overlay = new GameObject("Transicion reinicio", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        overlay.transform.SetParent(transform, false);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image bg = overlay.GetComponent<Image>();
        bg.color = Color.black;
        bg.raycastTarget = false;

        restartGroup = overlay.GetComponent<CanvasGroup>();
        restartGroup.alpha = 0f;
        restartGroup.interactable = false;
        restartGroup.blocksRaycasts = false;

        GameObject textObj = new GameObject("Texto reinicio", typeof(RectTransform));
        textObj.transform.SetParent(overlay.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = new Vector2(1500f, 180f);

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        if (messageText != null && messageText.font != null)
        {
            tmp.font = messageText.font;
        }
        tmp.fontSize = 46f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.88f, 0.96f, 1f, 1f);
        tmp.raycastTarget = false;
        restartText = tmp;
    }

    private IEnumerator FadeRestartOverlay(float duration)
    {
        float startAlpha = restartGroup.alpha;
        if (duration <= 0f)
        {
            restartGroup.alpha = 1f;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            restartGroup.alpha = Mathf.SmoothStep(startAlpha, 1f, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        restartGroup.alpha = 1f;
    }
}
