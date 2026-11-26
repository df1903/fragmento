using UnityEngine;

/// <summary>
/// Relámpagos: cada cierto tiempo la luz sube de golpe y se apaga en un instante; un poco después (la luz llega
/// antes que el sonido) suena un trueno al azar, si tiene asignados. Ver el resumen de Sway.
/// </summary>
[RequireComponent(typeof(Light))]
public class LightningFlash : MonoBehaviour
{
    [Tooltip("Segundos mínimos y máximos entre relámpagos.")]
    [SerializeField] private Vector2 interval = new Vector2(6f, 14f);

    [Tooltip("Intensidad de la luz en el pico del relámpago.")]
    [SerializeField] private float peak = 4f;

    [Tooltip("Truenos (opcional): suena uno al azar tras cada relámpago.")]
    [SerializeField] private AudioClip[] thunder = new AudioClip[0];
    [SerializeField] private SfxSource sfx;

    [Tooltip("Segundos entre el relámpago y su trueno (mínimo, máximo).")]
    [SerializeField] private Vector2 thunderDelay = new Vector2(0.4f, 1.8f);

    private Light flash;
    private float nextAt;
    private float thunderAt = -1f;

    /// <summary>Configura los truenos desde código (lo usa el constructor de escena).</summary>
    public void SetThunder(SfxSource source, AudioClip[] clips)
    {
        sfx = source;
        thunder = clips;
    }
    private float glow; // 1 = pico, 0 = apagado

    private void Awake()
    {
        flash = GetComponent<Light>();
        flash.intensity = 0f;
        nextAt = Time.time + Random.Range(interval.x, interval.y);
    }

    private void Update()
    {
        if (Time.time >= nextAt)
        {
            glow = 1f;
            nextAt = Time.time + Random.Range(interval.x, interval.y);
            thunderAt = Time.time + Random.Range(thunderDelay.x, thunderDelay.y);
        }

        if (thunderAt >= 0f && Time.time >= thunderAt)
        {
            thunderAt = -1f;
            if (sfx != null)
            {
                sfx.PlayRandom(thunder, Random.Range(0.7f, 1f), 0.08f);
            }
        }

        // Cae rápido y parpadea un poco mientras cae, como un relámpago real.
        glow = Mathf.MoveTowards(glow, 0f, Time.deltaTime * 2.5f);
        flash.intensity = peak * glow * (0.6f + 0.4f * Mathf.Sin(Time.time * 60f));
    }
}
