using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Hace temblar suavemente una luz, como la llama de una vela.
///
/// POR QUÉ EXISTE
///   La habitación de la madre está en penumbra: una vela quieta parecería una bombilla.
///
/// CÓMO SE USA
///   En el objeto de la luz (o en uno que la tenga asignada). "Amount" es la variación relativa (0.25 = ±25 %).
/// </summary>
public class CandleFlicker : MonoBehaviour
{
    [SerializeField] private Light target;
    [SerializeField] private float amount = 0.25f;
    [SerializeField] private float speed = 6f;

    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        if (target == null)
        {
            target = GetComponent<Light>();
        }

        baseIntensity = target != null ? target.intensity : 0f;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        target.intensity = baseIntensity * (1f + noise * amount);
    }
}
