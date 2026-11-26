using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Secuencia de cierre del Nivel 9 ("El Salto de Fe"): al atrapar el 7.º fragmento en el aire, desactiva la
///   zona de muerte y mantiene a Adán cayendo de forma continua y controlada hacia el vacío blanco. Si tiene una
///   cinemática de recuerdos (<see cref="FallMemoryCinematic"/>), la caída dura lo que ella dure (alrededor de un
///   minuto más lo que tarde el jugador en tomar cada mano); si no, dura "fallDurationSeconds" (60 s). Al terminar,
///   dispara el fundido a blanco y los créditos finales (FinalCredits).
///
/// POR QUÉ EXISTE
///   En el último nivel no hay suelo ni portal tras el salto: el clímax es sostener la caída libre hacia la luz
///   sin aceleración infinita ni sacudidas de cámara, antes del cierre abierto de la historia.
///
/// CÓMO SE USA
///   Va en un objeto siempre activo de Nivel09_SaltoDeFe con Event Id = "nucleo_7".
///   Para pruebas automáticas rápidas, llamar a <see cref="SetFallDurationForTest"/> antes de recoger el fragmento 7.
/// </summary>
[DefaultExecutionOrder(-5)]
public class FallFinaleSequence : WorldEventBase
{
    [Tooltip("Duración total de la caída libre hacia el vacío antes de iniciar el fundido a blanco (segundos).")]
    [SerializeField] private float fallDurationSeconds = 60f;

    [Tooltip("Velocidad vertical constante durante la caída libre (m/s, negativa). Evita aceleración infinita o temblor.")]
    [SerializeField] private float fallSpeed = -13f;

    [Tooltip("Partículas suaves que acompañan a Adán durante toda la caída para dar sensación de descenso en el vacío.")]
    [SerializeField] private Transform fallingMotes;

    [TextArea]
    [Tooltip("Frases espaciadas durante la caída (inicio y tramo final, dejando margen central para cinemáticas).")]
    [SerializeField] private string[] fallMessages =
    {
        "El vacío ya no da vértigo cuando dejas de huir de lo que fuiste.",
        "Cada recuerdo aceptado sostiene tu caída en silencio.",
        "Una voz tranquila permanece contigo: todavía quieres volver a abrir los ojos.",
    };

    [Tooltip("Opcional: cinemática de recuerdos. Si está asignada, la caída dura lo que dure la cinemática " +
             "(con las esperas de las manos) y las frases de arriba no se usan.")]
    [SerializeField] private FallMemoryCinematic memoryCinematic;

    private PlayerController player;

    /// <summary>Duración configurada para la caída libre sin cinemática (60 s por defecto).</summary>
    public float FallDurationSeconds => fallDurationSeconds;

    /// <summary>Cinemática de recuerdos de la caída (puede ser null).</summary>
    public FallMemoryCinematic MemoryCinematic => memoryCinematic;

    /// <summary>Velocidad vertical constante configurada para la caída (m/s).</summary>
    public float FallSpeed => fallSpeed;

    /// <summary>True mientras Adán está en la secuencia de caída libre activa.</summary>
    public bool IsFalling { get; private set; }

    /// <summary>True cuando terminó el tiempo de caída y se disparó el cierre (FinalCredits).</summary>
    public bool IsCompleted { get; private set; }

    /// <summary>Configura el evento desde el constructor de escena.</summary>
    public void Setup(float durationSeconds, float verticalSpeed, Transform motes)
    {
        fallDurationSeconds = durationSeconds;
        fallSpeed = verticalSpeed;
        fallingMotes = motes;
    }

    /// <summary>Asigna la cinemática de recuerdos (desde el constructor de escena).</summary>
    public void SetMemoryCinematic(FallMemoryCinematic cinematic)
    {
        memoryCinematic = cinematic;
    }

    /// <summary>
    /// Permite acortar la caída en pruebas PlayMode sin esperar 60 segundos. Si hay cinemática, la comprime a esa
    /// duración y hace que las manos se tomen solas.
    /// </summary>
    public void SetFallDurationForTest(float seconds)
    {
        fallDurationSeconds = Mathf.Max(0.05f, seconds);
        if (memoryCinematic != null)
        {
            memoryCinematic.CompressForTest(fallDurationSeconds);
        }
    }

    protected override void Prepare()
    {
        if (fallingMotes != null)
        {
            fallingMotes.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        if (IsFalling)
        {
            // Se ejecuta antes de PlayerController.Update: mantiene velocidad vertical constante y sin deriva lateral.
            player.IsCarried = true;
            player.ExternalVelocity = new Vector3(0f, fallSpeed, 0f);

            if (fallingMotes != null)
            {
                fallingMotes.position = player.transform.position + Vector3.down * 12f;
            }
        }
        else if (IsCompleted)
        {
            player.IsCarried = true;
            player.ExternalVelocity = Vector3.zero;
        }
    }

    protected override IEnumerator Run()
    {
        player = FindFirstObjectByType<PlayerController>();

        // Desactivar cualquier KillZone, peligro o gestor de vidas para que nada interrumpa la caída de cierre.
        foreach (KillZone killZone in FindObjectsByType<KillZone>(FindObjectsSortMode.None))
        {
            killZone.gameObject.SetActive(false);
        }

        foreach (Hazard hazard in FindObjectsByType<Hazard>(FindObjectsSortMode.None))
        {
            hazard.enabled = false;
        }

        foreach (LivesManager lives in FindObjectsByType<LivesManager>(FindObjectsSortMode.None))
        {
            lives.enabled = false;
        }

        if (fallingMotes != null && player != null)
        {
            fallingMotes.position = player.transform.position + Vector3.down * 12f;
            fallingMotes.gameObject.SetActive(true);
        }

        IsFalling = true;

        if (memoryCinematic != null)
        {
            yield return FallWithMemories();
        }
        else
        {
            yield return FallWithTimer();
        }

        IsFalling = false;
        IsCompleted = true;

        GameEvents.RaiseCoreRestored();
        GameEvents.RaiseLevelCompleted();
    }

    // Con cinemática: la caída sigue hasta que termina el último recuerdo. El paso del fondo a blanco lo hace la
    // propia cinemática (FallMemoryCinematic.fadeToWhite), poco a poco durante toda la caída.
    private IEnumerator FallWithMemories()
    {
        memoryCinematic.Begin(player);
        while (!memoryCinematic.IsFinished)
        {
            yield return null;
        }
    }

    // Sin cinemática: temporizador fijo con las frases espaciadas (comportamiento original).
    private IEnumerator FallWithTimer()
    {
        float initialFog = RenderSettings.fogDensity;
        bool useSpacedMessages = fallDurationSeconds >= 18f && fallMessages != null && fallMessages.Length > 0;
        bool[] shown = new bool[useSpacedMessages ? fallMessages.Length : 0];
        float[] triggerTimes = useSpacedMessages
            ? BuildTriggerTimes(fallMessages.Length, fallDurationSeconds)
            : System.Array.Empty<float>();

        float elapsed = 0f;
        while (elapsed < fallDurationSeconds)
        {
            elapsed += Time.deltaTime;

            for (int i = 0; i < shown.Length; i++)
            {
                if (!shown[i] && elapsed >= triggerTimes[i] && !string.IsNullOrEmpty(fallMessages[i]))
                {
                    shown[i] = true;
                    GameEvents.RaiseMessageRequested(fallMessages[i]);
                }
            }

            // En los últimos segundos la niebla blanca se espesa suavemente para enlazar con el fundido a blanco.
            float fadeWindow = Mathf.Min(5f, fallDurationSeconds * 0.5f);
            if (fadeWindow > 0.01f && elapsed > fallDurationSeconds - fadeWindow)
            {
                float t = Mathf.Clamp01((elapsed - (fallDurationSeconds - fadeWindow)) / fadeWindow);
                RenderSettings.fogDensity = Mathf.Lerp(initialFog, Mathf.Max(initialFog, 0.014f), t * t);
            }

            yield return null;
        }
    }

    private static float[] BuildTriggerTimes(int count, float duration)
    {
        float[] times = new float[count];
        if (count == 1)
        {
            times[0] = Mathf.Min(3.5f, duration * 0.2f);
            return times;
        }

        // Primera frase al inicio, segunda tras unos segundos y última cerca del cierre, dejando libre el tramo central.
        times[0] = 3.5f;
        if (count == 2)
        {
            times[1] = Mathf.Max(times[0] + 6f, duration - 7f);
            return times;
        }

        times[1] = 12f;
        for (int i = 2; i < count; i++)
        {
            float t = (i - 1) / (float)(count - 1);
            times[i] = Mathf.Lerp(18f, Mathf.Max(20f, duration - 7f), t);
        }
        return times;
    }
}
