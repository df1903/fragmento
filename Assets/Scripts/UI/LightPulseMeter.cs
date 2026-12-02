using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Barra de carga del Pulso de luz en el HUD: una fila de segmentos que se vacía al usar el Pulso y se rellena
///   durante la recarga, apagada. Cuando está llena se enciende como un neón (color vivo y un halo que late
///   despacio) para decir "ya puedes usarlo".
///
/// POR QUÉ EXISTE
///   El Pulso tiene una recarga de unos segundos y antes no había forma de saber cuándo volvía a estar listo:
///   se pulsaba la tecla y no pasaba nada.
///
/// CÓMO SE USA
///   La crea el HUD de los niveles con Pulso (5 a 9). "Segments" son las imágenes de la barra, de izquierda a
///   derecha; "Glow" el halo que se enciende al estar llena. Escucha GameEvents.LightPulseCharging.
/// </summary>
public class LightPulseMeter : MonoBehaviour
{
    [SerializeField] private Image[] segments = new Image[0];
    [SerializeField] private Image glow;
    [SerializeField] private Color neonColor = new Color(0.45f, 1f, 1f, 1f);
    [SerializeField] private Color chargingColor = new Color(0.35f, 0.55f, 0.6f, 0.75f);
    [SerializeField] private Color emptyColor = new Color(0.12f, 0.16f, 0.2f, 0.55f);

    private float chargeStart = -1f;
    private float chargeSeconds = 1f;

    /// <summary>0 = vacía, 1 = llena (para pruebas).</summary>
    public float Fill { get; private set; } = 1f;

    /// <summary>True cuando está llena y encendida.</summary>
    public bool IsReady => Fill >= 1f;

    public void Setup(Image[] segmentImages, Image glowImage)
    {
        segments = segmentImages;
        glow = glowImage;
    }

    private void OnEnable()
    {
        GameEvents.HudHidden += OnHudHidden;
        GameEvents.LightPulseCharging += OnCharging;
    }

    private void OnDisable()
    {
        GameEvents.HudHidden -= OnHudHidden;
        GameEvents.LightPulseCharging -= OnCharging;
    }

    private void OnCharging(float seconds)
    {
        chargeStart = Time.time;
        chargeSeconds = Mathf.Max(0.05f, seconds);
        Fill = 0f;
    }

    private void Update()
    {
        if (chargeStart >= 0f)
        {
            Fill = Mathf.Clamp01((Time.time - chargeStart) / chargeSeconds);
            if (Fill >= 1f)
            {
                chargeStart = -1f;
            }
        }

        bool ready = Fill >= 1f;
        int lit = Mathf.FloorToInt(Fill * segments.Length + 0.0001f);
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].color = ready ? neonColor : (i < lit ? chargingColor : emptyColor);
        }

        if (glow != null)
        {
            float pulse = 0.55f + 0.25f * Mathf.Sin(Time.unscaledTime * 3f);
            Color c = neonColor;
            c.a = ready ? pulse : 0f;
            glow.color = c;
        }
    }

    // La caída final esconde el HUD entero: esto también se va (y no vuelve: tras ella llegan los créditos).
    private void OnHudHidden()
    {
        gameObject.SetActive(false);
    }
}
