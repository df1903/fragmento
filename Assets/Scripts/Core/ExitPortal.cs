using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   El Portal de Salida: está sellado (disco apagado, sin trigger) hasta que el Núcleo se restaura.
///   Entonces el disco de luz crece y, si Kael lo cruza, avisa con GameEvents.LevelCompleted.
///   Mientras se abre, Kael se queda quieto (una cinemática) hasta que acaben LAS DOS cosas: la animación (núcleo,
///   onda de luz y disco) y la narración del último fragmento. Solo entonces se puede cruzar y suena la frase de
///   cierre propia del nivel ("Closing Message"). Antes el portal se podía cruzar en cuanto empezaba a abrirse y
///   quien corría se saltaba la historia (o caía por detrás del arco).
///
/// POR QUÉ EXISTE
///   Regla del juego: "el Portal está sellado hasta restaurar el Núcleo". Solo escucha CoreRestored; no conoce
///   al Núcleo ni a los fragmentos.
///
/// CÓMO SE USA
///   Va en el objeto Portal, con un Collider marcado como Trigger. "Sealed Visual" es lo que se ve sellado,
///   "Open Visual" el disco de luz (empieza desactivado). Fragmento > Construir Escena lo arma.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitPortal : MonoBehaviour
{
    [Tooltip("Aspecto del portal sellado (se oculta al abrirse).")]
    [SerializeField] private GameObject sealedVisual;

    [Tooltip("Disco de luz del portal abierto (empieza desactivado).")]
    [SerializeField] private Transform openVisual;

    [Tooltip("Luz del portal (opcional): se enciende al abrirse.")]
    [SerializeField] private Light portalLight;

    [Tooltip("Segundos que tarda el disco en abrirse.")]
    [SerializeField] private float openSeconds = 1.5f;

    [Tooltip("Frase de la narradora cuando ya se puede cruzar (distinta en cada nivel). Vacía = no dice nada.")]
    [TextArea] [SerializeField] private string closingMessage = "";

    private Collider trigger;
    private bool isOpen;
    private bool passable;
    private bool completed;
    private bool narrating;
    private bool coreEventFinished;
    private Vector3 openScale;

    /// <summary>True desde que el núcleo se restaura (el portal empieza a abrirse).</summary>
    public bool IsOpen => isOpen;

    /// <summary>True cuando ya terminó de abrirse y de narrarse el final: se puede cruzar.</summary>
    public bool IsPassable => passable;

    public string ClosingMessage => closingMessage;

    /// <summary>Configura la frase de cierre desde código (lo usa el constructor de escena).</summary>
    public void SetClosingMessage(string message)
    {
        closingMessage = message;
    }

    private void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        trigger.enabled = false;

        if (openVisual != null)
        {
            openScale = openVisual.localScale;
            openVisual.gameObject.SetActive(false);
        }

        if (portalLight != null)
        {
            portalLight.enabled = false;
        }
    }

    private void OnEnable()
    {
        GameEvents.CoreRestored += Open;
        GameEvents.DialogueSequenceChanged += OnNarrationChanged;
        GameEvents.WorldEventFinished += OnWorldEventFinished;
    }

    private void OnDisable()
    {
        GameEvents.CoreRestored -= Open;
        GameEvents.DialogueSequenceChanged -= OnNarrationChanged;
        GameEvents.WorldEventFinished -= OnWorldEventFinished;
    }

    private void OnNarrationChanged(bool playing)
    {
        narrating = playing;
    }

    // El evento del núcleo (su onda de luz) termina después de CoreRestored.
    private void OnWorldEventFinished(string eventId)
    {
        if (isOpen)
        {
            coreEventFinished = true;
        }
    }

    private void Open()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        StartCoroutine(OpenAnimation());
    }

    private IEnumerator OpenAnimation()
    {
        GameEvents.RaiseCinematicStarted(); // Kael quieto hasta que acabe todo el cierre
        if (sealedVisual != null)
        {
            sealedVisual.SetActive(false);
        }

        if (portalLight != null)
        {
            portalLight.enabled = true;
        }

        if (openVisual != null)
        {
            openVisual.localScale = openScale * 0.01f;
            openVisual.gameObject.SetActive(true);

            float elapsed = 0f;
            while (elapsed < openSeconds)
            {
                elapsed += Time.deltaTime;
                openVisual.localScale = Vector3.Lerp(openScale * 0.01f, openScale, Mathf.SmoothStep(0f, 1f, elapsed / openSeconds));
                yield return null;
            }
            openVisual.localScale = openScale;
        }

        // Espera a que termine la onda de luz del núcleo...
        for (float waited = 0f; !coreEventFinished && waited < 8f; waited += Time.deltaTime)
        {
            yield return null;
        }

        // ...y a que la narradora acabe la historia del último fragmento (lo que dure más de las dos cosas).
        float narrationWait = 0f;
        while (narrating && narrationWait < 45f)
        {
            narrationWait += Time.deltaTime;
            yield return null;
        }

        if (narrationWait > 0f)
        {
            yield return new WaitForSeconds(0.4f);
        }

        passable = true;
        trigger.enabled = true;
        if (!string.IsNullOrEmpty(closingMessage))
        {
            GameEvents.RaiseSpeakerChanged(DialogueSpeaker.Default);
            GameEvents.RaiseMessageRequested(closingMessage);
        }

        GameEvents.RaiseCinematicEnded();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryComplete(other);
    }

    // Por si Kael ya estaba dentro del portal cuando se activó el trigger (no hay "Enter" en ese caso).
    private void OnTriggerStay(Collider other)
    {
        TryComplete(other);
    }

    private void TryComplete(Collider other)
    {
        if (!passable || completed || other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        completed = true;
        GameEvents.RaiseLevelCompleted();
    }
}
