using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Muestra uno o varios mensajes cortos al empezar el nivel (los controles nuevos), uno detrás de otro.
///
/// POR QUÉ EXISTE
///   Los niveles 6 y 7 añaden correr, el Pulso de luz y trepar. Sin un aviso, el jugador no sabría que existen.
///   Reutiliza el texto del HUD: solo lanza GameEvents.MessageRequested.
///
/// CÓMO SE USA
///   Objeto vacío con este script. "Hints" son los textos; "Seconds Between" la pausa entre uno y otro.
/// </summary>
public class LevelHint : MonoBehaviour
{
    [SerializeField] private string[] hints = new string[0];

    [Tooltip("Segundos de espera antes de mostrar la primera pista del nivel.")]
    [SerializeField] private float initialDelay = 2f;

    [SerializeField] private float secondsBetween = 5f;

    private Coroutine hintRoutine;
    private bool cancelled;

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

    private void OnEnable()
    {
        GameEvents.FragmentCollected += OnFragmentCollected;
    }

    private void OnDisable()
    {
        GameEvents.FragmentCollected -= OnFragmentCollected;
    }

    private void Start()
    {
        if (!cancelled && hints != null && hints.Length > 0)
        {
            hintRoutine = StartCoroutine(ShowHints());
        }
    }

    private void OnFragmentCollected(FragmentData data)
    {
        cancelled = true;
        if (hintRoutine != null)
        {
            StopCoroutine(hintRoutine);
            hintRoutine = null;
        }
    }

    private IEnumerator ShowHints()
    {
        yield return new WaitForSeconds(initialDelay);
        foreach (string hint in hints)
        {
            if (cancelled)
            {
                yield break;
            }

            GameEvents.RaiseMessageRequested(hint);
            yield return new WaitForSeconds(secondsBetween);
        }

        hintRoutine = null;
    }
}
