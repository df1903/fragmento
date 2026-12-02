using System.Collections;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Nivel 9: al recoger el fragmento de la azotea, las ocho maquetas del fondo (los niveles ya jugados) se
///   "despiertan" en orden: la base de cada isla se ilumina y la isla empieza a flotar despacio, como las del
///   menú. Siguen así hasta que en la caída se apaga la primera luz del recuerdo de la ciudad; entonces se
///   detienen (sin animación ni luces extra) para no gastar recursos en algo que ya no se ve.
///
/// POR QUÉ EXISTE
///   Mientras la narradora repasa el viaje, la panorámica muestra cada etapa recobrando su luz: el jugador ve que
///   todo lo vivido le trajo hasta la azotea.
///
/// CÓMO SE USA
///   Va en "Panorama de recuerdos". "Islands" en orden de viaje, "Bases" el renderer de su base (con un material
///   propio con _EMISSION activo) y "Glows" su luz extra (apagada al inicio). "Trigger Event Id" es el evento de
///   mundo que lo arranca ("salto_6"). Lo arma Fragmento > Construir Nivel 9.
/// </summary>
public class PanoramaAwakening : MonoBehaviour
{
    [SerializeField] private string triggerEventId = "salto_6";
    [SerializeField] private Transform[] islands = new Transform[0];
    [SerializeField] private Renderer[] bases = new Renderer[0];
    [SerializeField] private Light[] glows = new Light[0];
    [SerializeField] private Color[] colors = new Color[0];

    [Tooltip("Segundos entre una isla y la siguiente.")]
    [SerializeField] private float interval = 1.4f;

    [Tooltip("Segundos que tarda en encenderse la base de una isla.")]
    [SerializeField] private float lightUpSeconds = 0.9f;

    [SerializeField] private float emission = 2.6f;
    [SerializeField] private float glowIntensity = 6f;

    private FloatBob[] bobs = new FloatBob[0];
    private bool started;
    private bool stopped;

    /// <summary>Cuántas islas ya despertaron (para pruebas).</summary>
    public int AwakeCount { get; private set; }

    /// <summary>True si las islas flotan ahora mismo.</summary>
    public bool IsFloating => AwakeCount > 0 && !stopped;

    public void Setup(Transform[] islandRoots, Renderer[] baseRenderers, Light[] glowLights, Color[] glowColors)
    {
        islands = islandRoots;
        bases = baseRenderers;
        glows = glowLights;
        colors = glowColors;
    }

    private void OnEnable()
    {
        GameEvents.WorldEventRequested += OnWorldEvent;
        GameEvents.MemoryLightsOff += Stop;
    }

    private void OnDisable()
    {
        GameEvents.WorldEventRequested -= OnWorldEvent;
        GameEvents.MemoryLightsOff -= Stop;
    }

    private void OnWorldEvent(string eventId)
    {
        if (started || eventId != triggerEventId)
        {
            return;
        }

        started = true;
        bobs = new FloatBob[islands.Length];
        StartCoroutine(Awaken());
    }

    private IEnumerator Awaken()
    {
        for (int i = 0; i < islands.Length && !stopped; i++)
        {
            StartCoroutine(LightUp(i));
            FloatBob bob = islands[i].gameObject.AddComponent<FloatBob>();
            bob.Setup(1.2f, 7f + i * 0.6f, 0f, 0f); // empieza en fase 0: no salta al aparecer
            bobs[i] = bob;
            AwakeCount = i + 1;
            yield return new WaitForSeconds(interval);
        }
    }

    private IEnumerator LightUp(int index)
    {
        Color color = index < colors.Length ? colors[index] : Color.white;
        Renderer baseRenderer = index < bases.Length ? bases[index] : null;
        Light glow = index < glows.Length ? glows[index] : null;
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        if (glow != null)
        {
            glow.enabled = true;
        }

        for (float t = 0f; t <= lightUpSeconds && !stopped; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / lightUpSeconds);
            if (baseRenderer != null)
            {
                baseRenderer.GetPropertyBlock(block);
                block.SetColor("_EmissionColor", color * (emission * k));
                baseRenderer.SetPropertyBlock(block);
            }

            if (glow != null)
            {
                glow.intensity = glowIntensity * k;
            }

            yield return null;
        }
    }

    // Se queda quieto e iluminado (solo emisión) desde que empieza a apagarse la ciudad en la caída.
    private void Stop()
    {
        if (stopped)
        {
            return;
        }

        stopped = true;
        foreach (FloatBob bob in bobs)
        {
            if (bob != null)
            {
                bob.enabled = false;
            }
        }

        foreach (Light glow in glows)
        {
            if (glow != null)
            {
                glow.enabled = false;
            }
        }
    }
}
