using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   Controla la secuencia introductoria sobre fondo negro entre el Menú Principal y el Nivel 1:
///   hace flotar suavemente la esfera de luz en el centro de la pantalla, muestra los cinco diálogos
///   uno por uno con efecto máquina de escribir y blip estilo Undertale, permite avanzar con clic,
///   Espacio o Enter (o de forma automática tras una pausa) y funde suavemente hacia Nivel01_Santuario.
///
/// POR QUÉ EXISTE
///   Vive en su propia escena (Intro_Nivel01.unity) para que la entrada narrativa al Nivel 1 no altere
///   la carga directa de Nivel01_Santuario en las pruebas PlayMode.
///
/// CÓMO SE USA
///   La crea Fragmento > Construir Intro Nivel 1 (FragmentoSceneBuilder.IntroNivel01.cs).
/// </summary>
public class IntroNivel01Sequence : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform orb;
    [SerializeField] private Light orbLight;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private CanvasGroup dialogueGroup;
    [SerializeField] private CanvasGroup hintGroup;
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Diálogos")]
    [TextArea]
    [SerializeField] private string[] lines =
    {
        "¿Estás ahí...?",
        "Sé que me escuchas...",
        "...",
        "Tengo una idea.",
        "Vamos a repararte.",
    };

    [SerializeField] private string nextSceneName = "Nivel01_Santuario";

    [Header("Modo de sonido y hablante")]
    [SerializeField] private bool useVoiceInsteadOfBlip;
    [SerializeField] private DialogueSpeaker speaker = DialogueSpeaker.Default;
    [SerializeField] private float voiceFadeSeconds = 0.45f;

    [Header("Ritmo y sonido")]
    [SerializeField] private float fadeInSeconds = 0.65f;
    [SerializeField] private float fadeOutSeconds = 0.9f;
    [SerializeField] private float charactersPerSecond = 28f;
    [SerializeField] private float autoAdvanceSeconds = 2.6f;
    [SerializeField] private int blipCharacterInterval = 2;
    [Range(0f, 1f)] [SerializeField] private float blipVolume = 0.24f;
    [SerializeField] private float blipBasePitch = 0.96f;
    [SerializeField] private float blipPitchVariation = 0.08f;

    [Header("Flotación de la esfera")]
    [SerializeField] private float floatAmplitude = 0.16f;
    [SerializeField] private float floatSpeed = 1.6f;
    [SerializeField] private float breathScaleAmplitude = 0.035f;

    private AudioSource blipSource;
    private Vector3 orbBasePosition;
    private Vector3 orbBaseScale;
    private float baseLightIntensity;

    /// <summary>Escena destino al finalizar la secuencia.</summary>
    public string NextSceneName => nextSceneName;

    /// <summary>Líneas configuradas en la secuencia.</summary>
    public string[] Lines => lines;

    /// <summary>True cuando la secuencia usa voz (VoicePlayer) en lugar de blips.</summary>
    public bool UseVoiceInsteadOfBlip => useVoiceInsteadOfBlip;

    /// <summary>Hablante configurado para la secuencia.</summary>
    public DialogueSpeaker Speaker => speaker;

    /// <summary>Índice de la línea actual (para pruebas).</summary>
    public int CurrentLineIndex { get; private set; }

    /// <summary>True cuando la secuencia terminó y empezó a cargar el Nivel 1.</summary>
    public bool IsFinished { get; private set; }

    public void Setup(Transform orbTransform, Light lightComponent, TMP_Text text, CanvasGroup textGroup,
        CanvasGroup continueHintGroup, CanvasGroup blackFade, string[] introLines, string targetScene,
        bool useVoice = false, DialogueSpeaker dialogueSpeaker = DialogueSpeaker.Default)
    {
        orb = orbTransform;
        orbLight = lightComponent;
        dialogueText = text;
        dialogueGroup = textGroup;
        hintGroup = continueHintGroup;
        fadeOverlay = blackFade;
        lines = introLines;
        nextSceneName = targetScene;
        useVoiceInsteadOfBlip = useVoice;
        speaker = dialogueSpeaker;
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (orb != null)
        {
            orbBasePosition = orb.localPosition;
            orbBaseScale = orb.localScale;
        }

        if (orbLight != null)
        {
            baseLightIntensity = orbLight.intensity;
        }

        if (dialogueText != null)
        {
            dialogueText.text = "";
            dialogueText.maxVisibleCharacters = 0;
        }

        if (dialogueGroup != null)
        {
            dialogueGroup.alpha = 0f;
        }

        if (hintGroup != null)
        {
            hintGroup.alpha = 0f;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
        }

        if (!useVoiceInsteadOfBlip)
        {
            blipSource = gameObject.AddComponent<AudioSource>();
            blipSource.playOnAwake = false;
            blipSource.loop = false;
            blipSource.spatialBlend = 0f;
        }
    }

    private void Start()
    {
        StartCoroutine(RunSequence());
    }

    private void Update()
    {
        if (orb == null)
        {
            return;
        }

        float t = Time.time;
        float bob = Mathf.Sin(t * floatSpeed) * floatAmplitude;
        float breath = 1f + Mathf.Sin(t * floatSpeed * 0.85f + 0.6f) * breathScaleAmplitude;
        orb.localPosition = orbBasePosition + Vector3.up * bob;
        orb.localScale = orbBaseScale * breath;

        if (orbLight != null)
        {
            orbLight.intensity = baseLightIntensity * (0.92f + 0.14f * (0.5f + 0.5f * Mathf.Sin(t * floatSpeed * 1.1f)));
        }
    }

    private IEnumerator RunSequence()
    {
        yield return FadeCanvasGroup(fadeOverlay, 1f, 0f, fadeInSeconds);

        if (useVoiceInsteadOfBlip)
        {
            yield return RunVoiceSequence();
            yield break;
        }

        if (dialogueGroup != null)
        {
            dialogueGroup.alpha = 1f;
        }

        AudioClip blipClip = DialogueBlipAudio.GetOrCreateClip();
        int interval = Mathf.Max(1, blipCharacterInterval);
        float cps = Mathf.Max(1f, charactersPerSecond);

        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            CurrentLineIndex = lineIndex;
            string line = lines[lineIndex];
            if (dialogueText != null)
            {
                dialogueText.text = line;
                dialogueText.ForceMeshUpdate();
                dialogueText.maxVisibleCharacters = 0;
            }

            if (hintGroup != null)
            {
                hintGroup.alpha = 0f;
            }

            int totalChars = dialogueText != null && dialogueText.textInfo.characterCount > 0
                ? dialogueText.textInfo.characterCount
                : line.Length;

            // Fase de escritura letra a letra (clic/Espacio/Enter completa la frase al instante).
            float accumulator = 0f;
            int revealed = 0;
            int audibleCount = 0;
            bool onlyDots = IsOnlyPunctuationOrSpace(line);

            while (revealed < totalChars)
            {
                if (AdvancePressedThisFrame() && revealed > 0)
                {
                    revealed = totalChars;
                    if (dialogueText != null)
                    {
                        dialogueText.maxVisibleCharacters = int.MaxValue;
                    }
                    yield return null;
                    break;
                }

                accumulator += Time.deltaTime * cps;
                int target = Mathf.Min(totalChars, Mathf.FloorToInt(accumulator));
                if (target > revealed)
                {
                    bool playedThisFrame = false;
                    for (int i = revealed; i < target; i++)
                    {
                        char c = i < line.Length ? line[i] : ' ';
                        bool shouldSound = onlyDots
                            ? !char.IsWhiteSpace(c)
                            : !char.IsWhiteSpace(c) && !char.IsPunctuation(c);

                        if (shouldSound)
                        {
                            audibleCount++;
                            int step = onlyDots ? 1 : interval;
                            if (!playedThisFrame && audibleCount % step == (step == 1 ? 0 : 1))
                            {
                                PlayBlip(blipClip, onlyDots ? 0.85f : 1f);
                                playedThisFrame = true;
                            }
                        }
                    }

                    revealed = target;
                    if (dialogueText != null)
                    {
                        dialogueText.maxVisibleCharacters = revealed;
                    }
                }

                yield return null;
            }

            if (dialogueText != null)
            {
                dialogueText.maxVisibleCharacters = int.MaxValue;
            }

            if (hintGroup != null)
            {
                hintGroup.alpha = 0.48f;
            }

            // Pausa cómoda o avance inmediato con clic / Espacio / Enter.
            float waitElapsed = 0f;
            while (waitElapsed < autoAdvanceSeconds)
            {
                if (AdvancePressedThisFrame())
                {
                    break;
                }

                waitElapsed += Time.deltaTime;
                yield return null;
            }

            yield return null;
        }

        if (hintGroup != null)
        {
            hintGroup.alpha = 0f;
        }

        yield return FadeCanvasGroup(fadeOverlay, 0f, 1f, fadeOutSeconds);
        IsFinished = true;
        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator RunVoiceSequence()
    {
        VoicePlayer voicePlayer = FindFirstObjectByType<VoicePlayer>();

        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            CurrentLineIndex = lineIndex;
            string line = lines[lineIndex];
            if (dialogueText != null)
            {
                dialogueText.text = FormatLineWithSpeaker(speaker, line);
                dialogueText.maxVisibleCharacters = int.MaxValue;
            }

            if (hintGroup != null)
            {
                hintGroup.alpha = 0f;
            }

            bool spoke = voicePlayer != null && voicePlayer.Speak(line, true);
            yield return FadeCanvasGroup(dialogueGroup, 0f, 1f, voiceFadeSeconds);

            if (hintGroup != null)
            {
                hintGroup.alpha = 0.48f;
            }

            bool skipped = false;
            if (spoke)
            {
                // Espera mientras suena la voz (permitiendo saltar con clic / Espacio / Enter).
                while (voicePlayer != null && voicePlayer.IsSpeaking)
                {
                    if (AdvancePressedThisFrame())
                    {
                        skipped = true;
                        break;
                    }
                    yield return null;
                }
            }

            if (!skipped)
            {
                float pauseDuration = spoke ? 1.15f : Mathf.Max(autoAdvanceSeconds, 3.0f);
                float waitElapsed = 0f;
                while (waitElapsed < pauseDuration)
                {
                    if (AdvancePressedThisFrame())
                    {
                        break;
                    }

                    waitElapsed += Time.deltaTime;
                    yield return null;
                }
            }

            if (lineIndex < lines.Length - 1)
            {
                yield return FadeCanvasGroup(dialogueGroup, 1f, 0f, voiceFadeSeconds * 0.7f);
            }

            yield return null;
        }

        if (hintGroup != null)
        {
            hintGroup.alpha = 0f;
        }

        yield return FadeCanvasGroup(fadeOverlay, 0f, 1f, fadeOutSeconds);
        IsFinished = true;
        SceneManager.LoadScene(nextSceneName);
    }

    private static string FormatLineWithSpeaker(DialogueSpeaker dialogueSpeaker, string line)
    {
        switch (dialogueSpeaker)
        {
            case DialogueSpeaker.Conciencia:
                return "<size=62%><color=#9AE8FF><i>Conciencia</i></color></size>\n" + line;
            case DialogueSpeaker.Adan:
                return "<size=62%><color=#FFE9A8><i>Adán</i></color></size>\n" + line;
            case DialogueSpeaker.Mama:
                return "<size=62%><color=#FFC7B2><i>Mamá</i></color></size>\n" + line;
            case DialogueSpeaker.Padre:
                return "<size=62%><color=#FF8F8F><i>Padre</i></color></size>\n" + line;
            default:
                return line;
        }
    }

    private void PlayBlip(AudioClip clip, float pitchScale)
    {
        if (clip == null || blipSource == null || !blipSource.isActiveAndEnabled)
        {
            return;
        }

        float pitch = (blipBasePitch * pitchScale) + Random.Range(-blipPitchVariation, blipPitchVariation);
        blipSource.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
        blipSource.PlayOneShot(clip, blipVolume);
    }

    private static bool IsOnlyPunctuationOrSpace(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (!char.IsWhiteSpace(text[i]) && !char.IsPunctuation(text[i]))
            {
                return false;
            }
        }
        return true;
    }

    private static bool AdvancePressedThisFrame()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
        {
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null && pad.buttonSouth.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private static IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration)
    {
        if (group == null)
        {
            yield break;
        }

        if (duration <= 0f)
        {
            group.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        group.alpha = to;
    }
}
