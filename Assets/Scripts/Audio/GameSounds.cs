using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Sonidos de los momentos del juego que ya viajan por GameEvents: una campana al recoger un fragmento
///   (FragmentCollected) y el zumbido del Pulso de luz (LightPulsed).
///
/// POR QUÉ EXISTE
///   Para que ni el fragmento ni el pulso tengan que saber de audio (Observer): este componente escucha y suena.
///   Usa una SfxSource, así que también baja cuando habla una voz.
///
/// CÓMO SE USA
///   Uno por nivel (objeto "Sonidos del juego", lo crea el constructor) con su SfxSource y los dos clips.
/// </summary>
[RequireComponent(typeof(SfxSource))]
public class GameSounds : MonoBehaviour
{
    [SerializeField] private AudioClip fragmentCollected;
    [SerializeField] private AudioClip lightPulse;

    private SfxSource sfx;

    /// <summary>Configura los sonidos desde código (lo usa el constructor de escena).</summary>
    public void Setup(AudioClip fragmentClip, AudioClip pulseClip)
    {
        fragmentCollected = fragmentClip;
        lightPulse = pulseClip;
    }

    private void Awake()
    {
        sfx = GetComponent<SfxSource>();
    }

    private void OnEnable()
    {
        GameEvents.FragmentCollected += OnFragmentCollected;
        GameEvents.LightPulsed += OnLightPulsed;
    }

    private void OnDisable()
    {
        GameEvents.FragmentCollected -= OnFragmentCollected;
        GameEvents.LightPulsed -= OnLightPulsed;
    }

    private void OnFragmentCollected(FragmentData data)
    {
        sfx.Play(fragmentCollected, 1f, 0.02f);
    }

    private void OnLightPulsed(Vector3 center, float radius)
    {
        sfx.Play(lightPulse, 0.8f, 0.05f);
    }
}
