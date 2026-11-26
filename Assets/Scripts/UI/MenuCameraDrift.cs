using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Mueve la cámara del menú de inicio muy despacio (un vaivén suave de posición y de mirada) y la inclina un poco
///   hacia donde está el ratón, para que el fondo parezca vivo y con profundidad.
///
/// POR QUÉ EXISTE
///   Un menú con la cámara quieta parece una foto. Un movimiento lento y continuo da sensación de estar flotando en
///   el mismo vacío que el juego.
///
/// CÓMO SE USA
///   En la cámara del menú. "Amplitude" es cuánto se desplaza (metros); "Look At" es el punto al que mira siempre.
/// </summary>
public class MenuCameraDrift : MonoBehaviour
{
    [SerializeField] private Vector3 amplitude = new Vector3(0.8f, 0.35f, 0.4f);
    [SerializeField] private float speed = 0.12f;
    [SerializeField] private Vector3 lookAt = new Vector3(1.5f, 0.6f, 6f);
    [SerializeField] private float mouseInfluence = 0.6f;

    private Vector3 basePosition;
    private Vector2 smoothedMouse;

    public void Setup(Vector3 target, Vector3 drift)
    {
        lookAt = target;
        amplitude = drift;
    }

    private void Awake()
    {
        basePosition = transform.position;
    }

    private void LateUpdate()
    {
        float t = Time.unscaledTime * speed;
        Vector3 drift = new Vector3(
            Mathf.Sin(t * 1.3f) * amplitude.x,
            Mathf.Sin(t * 0.9f + 1.2f) * amplitude.y,
            Mathf.Sin(t * 0.7f + 2.1f) * amplitude.z);

        // Paralaje con el ratón (posición normalizada de -1 a 1), suavizado.
        Vector2 mouse = Vector2.zero;
        if (UnityEngine.InputSystem.Mouse.current != null && Screen.width > 0)
        {
            Vector2 p = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            mouse = new Vector2(p.x / Screen.width * 2f - 1f, p.y / Screen.height * 2f - 1f);
            mouse = Vector2.ClampMagnitude(mouse, 1.5f);
        }

        smoothedMouse = Vector2.Lerp(smoothedMouse, mouse, 1f - Mathf.Exp(-2f * Time.unscaledDeltaTime));
        transform.position = basePosition + drift + new Vector3(smoothedMouse.x, smoothedMouse.y * 0.5f, 0f) * mouseInfluence;
        transform.rotation = Quaternion.LookRotation(lookAt - transform.position, Vector3.up);
    }
}
