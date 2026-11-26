using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Hace flotar un objeto: sube y baja despacio y, si se quiere, gira sobre sí mismo.
///
/// POR QUÉ EXISTE
///   Las islas y el fragmento del menú de inicio deben parecer suspendidos en el vacío, como en el juego.
///
/// CÓMO SE USA
///   En el objeto. "Height" es cuánto sube y baja (metros), "Period" lo que tarda un ciclo (segundos) y "Spin" los
///   grados por segundo de giro en Y. "Phase" desfasa objetos vecinos para que no se muevan a la vez.
/// </summary>
public class FloatBob : MonoBehaviour
{
    [SerializeField] private float height = 0.4f;
    [SerializeField] private float period = 6f;
    [SerializeField] private float spin;
    [SerializeField] private float phase;

    private Vector3 basePosition;

    public void Setup(float bobHeight, float bobPeriod, float spinDegrees, float startPhase)
    {
        height = bobHeight;
        period = bobPeriod;
        spin = spinDegrees;
        phase = startPhase;
    }

    private void Awake()
    {
        basePosition = transform.localPosition;
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        transform.localPosition = basePosition + Vector3.up * Mathf.Sin(t * Mathf.PI * 2f / Mathf.Max(0.1f, period) + phase) * height;
        if (spin != 0f)
        {
            transform.Rotate(0f, spin * Time.unscaledDeltaTime, 0f, Space.World);
        }
    }
}
