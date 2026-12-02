using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// QUÉ HACE
///   El cierre del juego (nivel 10): al cruzar el último portal, la pantalla se funde a blanco y aparecen, una
///   tras otra, las frases finales y los créditos. Al terminar, Espacio vuelve al menú de inicio.
///
/// POR QUÉ EXISTE
///   Sustituye a la pantalla "Región restaurada" solo en el último nivel: el juego necesita un final, no un
///   "siguiente nivel". Escucha GameEvents.LevelCompleted, igual que EndScreen.
///
/// CÓMO SE USA
///   Va en el Canvas del HUD. "Panel" es un panel blanco a pantalla completa (con CanvasGroup) y "Line" el texto
///   donde se escriben las frases. "Lines" son las frases y los créditos: se pueden cambiar en el Inspector
///   (por ejemplo, para poner los nombres del equipo). En el Nivel 9, "Append Attempts Line" añade al final la frase
///   con los intentos de la partida ("Lo intentaste N veces. Y sigues aquí.").
/// </summary>
public class FinalCredits : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TMP_Text line;
    [SerializeField] private TMP_Text hint;

    [TextArea]
    [SerializeField] private string[] lines = new string[0];

    [SerializeField] private float fadeSeconds = 2.5f;
    [Tooltip("Segundos mínimos que se queda cada frase. Las largas se quedan más (ver SecondsFor): con 3.2 s no se alcanzaban a leer.")]
    [SerializeField] private float lineSeconds = 5.5f;
    [Tooltip("Escena a la que vuelve al terminar: el menú de inicio.")]
    [SerializeField] private string firstSceneName = "MenuInicio";
    [SerializeField] private string closingTitle = "Fragmento";
    [Tooltip("Si está marcado, la última frase antes del título es \"Lo intentaste N veces. Y sigues aquí.\" con los intentos de la partida.")]
    [SerializeField] private bool appendAttemptsLine;
    [SerializeField] private float attemptsLineSeconds = 7f;

    private bool canRestart;

    /// <summary>True cuando empezó el final (para pruebas).</summary>
    public bool IsShown { get; private set; }

    /// <summary>True si el final termina con la frase de los intentos (Nivel 9).</summary>
    public bool AppendsAttemptsLine => appendAttemptsLine;

    /// <summary>Escena a la que vuelve al terminar (el menú de inicio).</summary>
    public string ReturnSceneName => firstSceneName;

    /// <summary>Texto que se muestra en pantalla ahora mismo (para pruebas).</summary>
    public string CurrentLine => line != null ? line.text : "";

    /// <summary>
    /// La frase final del juego con los intentos acumulados (<see cref="PlayerProgress.Attempts"/>): cada intento
    /// fue un "aún no quieres irte".
    /// </summary>
    public static string AttemptsLine(int attempts)
    {
        if (attempts <= 0)
        {
            return "No tuviste que intentarlo otra vez.\nY sigues aquí.";
        }

        return attempts == 1
            ? "Lo intentaste 1 vez.\nY sigues aquí."
            : "Lo intentaste " + attempts + " veces.\nY sigues aquí.";
    }

    public void SetAppendAttemptsLine(bool value) => appendAttemptsLine = value;

    public void Setup(CanvasGroup whitePanel, TMP_Text lineText, TMP_Text hintText, string[] creditLines)
    {
        panel = whitePanel;
        line = lineText;
        hint = hintText;
        lines = creditLines;
    }

    private void Awake()
    {
        panel.alpha = 0f;
        panel.gameObject.SetActive(false);
        hint.gameObject.SetActive(false);
    }

    private void OnEnable() => GameEvents.LevelCompleted += Show;
    private void OnDisable() => GameEvents.LevelCompleted -= Show;

    private void Update()
    {
        // Espacio (o el botón sur del mando) vuelve al menú de inicio.
        if (canRestart && Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)))
        {
            canRestart = false;
            PlayerProgress.Reset(); // una partida nueva empieza sin las mejoras acumuladas
            SceneManager.LoadScene(firstSceneName);
        }
    }

    private void Show()
    {
        if (IsShown)
        {
            return;
        }

        IsShown = true;
        GameEvents.RaiseCinematicStarted();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(PlayCredits());
    }

    private IEnumerator PlayCredits()
    {
        panel.gameObject.SetActive(true);
        line.text = "";
        for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
        {
            panel.alpha = t / fadeSeconds;
            yield return null;
        }
        panel.alpha = 1f;

        foreach (string text in lines)
        {
            line.text = text;
            yield return FadeLine(0f, 1f, 1f);
            yield return new WaitForSeconds(SecondsFor(text));
            yield return FadeLine(1f, 0f, 0.9f);
        }

        if (appendAttemptsLine)
        {
            line.text = AttemptsLine(PlayerProgress.Attempts);
            yield return FadeLine(0f, 1f, 1f);
            yield return new WaitForSeconds(attemptsLineSeconds);
            yield return FadeLine(1f, 0f, 0.8f);
        }

        line.text = closingTitle;
        yield return FadeLine(0f, 1f, 1f);
        hint.gameObject.SetActive(true);
        canRestart = true;
    }

    // Tiempo de lectura: el mínimo de lineSeconds y unos 14 caracteres por segundo para las frases largas.
    private float SecondsFor(string text)
    {
        return Mathf.Max(lineSeconds, 1.5f + (text != null ? text.Length : 0) / 14f);
    }

    private IEnumerator FadeLine(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            line.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }

        line.alpha = to;
    }
}
