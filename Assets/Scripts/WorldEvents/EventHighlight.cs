using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Ilumina lo que cambia con un evento de mundo (el árbol que cae, la regla que baja, la escalera que brota):
///   cuando llega su evento enciende una luz pegada al objeto con un destello y la deja en un brillo suave y
///   fijo, para que el objeto se siga distinguiendo después.
///
/// POR QUÉ EXISTE
///   En los niveles de noche o en penumbra lo que aparecía o se movía apenas se veía (el tronco-puente era una
///   mancha oscura). La regla del juego es que cada evento tenga feedback visible y que lo nuevo se reconozca.
///   Solo escucha GameEvents.WorldEventRequested: no conoce al evento que anima el objeto.
///
/// CÓMO SE USA
///   Va en el objeto del evento (siempre activo). "Glow" es una luz hija del objeto que se mueve o aparece, así
///   lo acompaña al caer o crecer; empieza apagada. Fragmento > Construir Escena lo crea en ConfigureEvent.
/// </summary>
public class EventHighlight : MonoBehaviour
{
    [Tooltip("Id del evento que enciende la luz (el mismo que el del evento de mundo).")]
    [SerializeField] private string eventId = "";

    [Tooltip("Luz que acompaña al objeto. Empieza apagada.")]
    [SerializeField] private Light glow;

    [Tooltip("Intensidad del destello al empezar el evento.")]
    [SerializeField] private float flashIntensity = 7f;

    [Tooltip("Intensidad que se queda después, para seguir viendo el objeto.")]
    [SerializeField] private float steadyIntensity = 2.6f;

    [Tooltip("Segundos que tarda en pasar del destello al brillo fijo.")]
    [SerializeField] private float settleSeconds = 3f;

    private bool lit;

    public bool IsLit => lit;

    /// <summary>Configura la luz desde código (lo usa el constructor de escena).</summary>
    public void Setup(string id, Light light, float steady)
    {
        eventId = id;
        glow = light;
        steadyIntensity = steady;
        flashIntensity = steady * 2.6f;
    }

    private void Awake()
    {
        if (glow != null)
        {
            glow.enabled = false;
        }
    }

    private void OnEnable()
    {
        GameEvents.WorldEventRequested += OnWorldEventRequested;
    }

    private void OnDisable()
    {
        GameEvents.WorldEventRequested -= OnWorldEventRequested;
    }

    private void OnWorldEventRequested(string requestedId)
    {
        if (lit || glow == null || requestedId != eventId)
        {
            return;
        }

        lit = true;
        StartCoroutine(Shine());
    }

    private IEnumerator Shine()
    {
        glow.enabled = true;

        // Sube rápido al destello y baja despacio hasta el brillo fijo.
        float elapsed = 0f;
        const float riseSeconds = 0.35f;
        while (elapsed < riseSeconds)
        {
            elapsed += Time.deltaTime;
            glow.intensity = Mathf.Lerp(0f, flashIntensity, elapsed / riseSeconds);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < settleSeconds)
        {
            elapsed += Time.deltaTime;
            glow.intensity = Mathf.Lerp(flashIntensity, steadyIntensity, Mathf.SmoothStep(0f, 1f, elapsed / settleSeconds));
            yield return null;
        }

        glow.intensity = steadyIntensity;
    }
}
