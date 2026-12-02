using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Panel de controles del nivel (izquierda del HUD): qué botones se usan aquí y un consejo. Se ve al empezar,
///   se atenúa mientras el jugador juega y se esconde en las cinemáticas para no estorbar.
///
/// POR QUÉ EXISTE
///   Cada nivel añade acciones (el Pulso, correr, girar la cámara) y antes solo se explicaban una vez con voz.
///   El texto lo escribe PromptLabel con el icono de teclado o de mando según lo que se use.
///
/// CÓMO SE USA
///   Lo crea el constructor (CreateControlsPanel) con las líneas de ControlHintsFor(nivel). "Dim Alpha" es lo
///   visible que queda tras "Full Seconds" de juego.
/// </summary>
public class ControlsPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float fullSeconds = 12f;
    [SerializeField] private float dimAlpha = 0.55f;

    private float visibleTime;
    private bool hidden;

    public void Setup(CanvasGroup canvasGroup)
    {
        group = canvasGroup;
    }

    private void OnEnable()
    {
        GameEvents.HudHidden += OnHudHidden;
        GameEvents.CinematicStarted += Hide;
        GameEvents.CinematicEnded += Show;
    }

    private void OnDisable()
    {
        GameEvents.HudHidden -= OnHudHidden;
        GameEvents.CinematicStarted -= Hide;
        GameEvents.CinematicEnded -= Show;
    }

    private void Hide() => hidden = true;
    private void Show() => hidden = false;

    private void Update()
    {
        if (group == null)
        {
            return;
        }

        if (!hidden)
        {
            visibleTime += Time.deltaTime;
        }

        float target = hidden ? 0f : (visibleTime < fullSeconds ? 1f : dimAlpha);
        group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime * 2.5f);
    }

    // La caída final esconde el HUD entero: esto también se va (y no vuelve: tras ella llegan los créditos).
    private void OnHudHidden()
    {
        gameObject.SetActive(false);
    }
}
