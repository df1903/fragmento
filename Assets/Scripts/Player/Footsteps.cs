using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Pasos de Kael humano: un paso cada "Step Distance" metros recorridos en el suelo (al ritmo de la animación de
///   las piernas) y un golpe más fuerte al aterrizar de un salto. El sonido depende de lo que pisa: hierba o tierra,
///   madera, alfombra o algo duro (piedra, asfalto), según el nombre del material del suelo.
///
/// POR QUÉ EXISTE
///   Los pasos dan peso al personaje y dicen sobre qué camina sin mirar el suelo. Solo lee el estado público de
///   PlayerController; no cambia el movimiento.
///
/// CÓMO SE USA
///   Va en el prefab de Kael humano junto a PlayerController y una SfxSource (lo arma el constructor).
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class Footsteps : MonoBehaviour
{
    private enum Surface { Hierba, Duro, Madera, Alfombra }

    [SerializeField] private SfxSource sfx;
    [SerializeField] private AudioClip[] grass;
    [SerializeField] private AudioClip[] hard;
    [SerializeField] private AudioClip[] wood;
    [SerializeField] private AudioClip[] carpet;

    [Tooltip("Metros entre paso y paso (la animación da un paso cada ~1.2 m).")]
    [SerializeField] private float stepDistance = 1.2f;

    [Tooltip("Velocidad de caída (m/s) a partir de la cual el aterrizaje suena.")]
    [SerializeField] private float landingSpeed = 4f;

    private PlayerController player;
    private float travelled;
    private bool wasGrounded = true;
    private float fallSpeed;
    private readonly Dictionary<Collider, Surface> surfaces = new Dictionary<Collider, Surface>();

    /// <summary>Pasos dados (para pruebas).</summary>
    public int StepCount { get; private set; }

    /// <summary>Configura los sonidos desde código (lo usa el constructor de escena).</summary>
    public void Setup(SfxSource source, AudioClip[] grassClips, AudioClip[] hardClips, AudioClip[] woodClips, AudioClip[] carpetClips)
    {
        sfx = source;
        grass = grassClips;
        hard = hardClips;
        wood = woodClips;
        carpet = carpetClips;
    }

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        bool grounded = player.IsGrounded && !player.IsClimbing;
        if (!grounded)
        {
            fallSpeed = Mathf.Max(fallSpeed, -player.VerticalVelocity);
        }
        else if (!wasGrounded)
        {
            if (fallSpeed >= landingSpeed)
            {
                Step(1.3f);
            }
            fallSpeed = 0f;
            travelled = 0f;
        }
        wasGrounded = grounded;

        if (!grounded || player.IsInputLocked || PauseMenu.IsPaused)
        {
            return;
        }

        travelled += player.HorizontalSpeed * Time.deltaTime;
        if (travelled >= stepDistance)
        {
            travelled -= stepDistance;
            Step(player.IsSprinting ? 1f : 0.8f);
        }
    }

    private void Step(float volumeScale)
    {
        if (sfx == null)
        {
            return;
        }

        StepCount++;
        switch (SurfaceBelow())
        {
            case Surface.Madera: sfx.PlayRandom(wood, volumeScale); break;
            case Surface.Alfombra: sfx.PlayRandom(carpet, volumeScale); break;
            case Surface.Duro: sfx.PlayRandom(hard, volumeScale); break;
            default: sfx.PlayRandom(grass, volumeScale); break;
        }
    }

    private Surface SurfaceBelow()
    {
        if (!Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 1.5f, ~0, QueryTriggerInteraction.Ignore)
            || hit.collider.transform.IsChildOf(transform))
        {
            return Surface.Hierba;
        }

        if (!surfaces.TryGetValue(hit.collider, out Surface surface))
        {
            surface = Classify(hit.collider);
            surfaces[hit.collider] = surface;
        }
        return surface;
    }

    // Por el nombre del material del suelo (los crea el constructor con nombres en español).
    private static Surface Classify(Collider ground)
    {
        Renderer renderer = ground.GetComponent<Renderer>();
        if (renderer == null)
        {
            renderer = ground.GetComponentInParent<Renderer>();
        }

        string name = renderer != null && renderer.sharedMaterial != null ? renderer.sharedMaterial.name.ToLowerInvariant() : "";
        if (ContainsAny(name, "alfombra", "rug", "colcha", "quilt", "cojin", "cushion", "colchon", "manta", "tela"))
        {
            return Surface.Alfombra;
        }
        if (ContainsAny(name, "madera", "wood", "tabla", "tablon", "viga", "parquet", "plank", "corteza", "bark", "tronco", "mueble"))
        {
            return Surface.Madera;
        }
        if (ContainsAny(name, "hierba", "grass", "tierra", "dirt", "musgo", "cesped", "terreno", "campo", "jardin", "barro"))
        {
            return Surface.Hierba;
        }
        return Surface.Duro;
    }

    private static bool ContainsAny(string text, params string[] words)
    {
        foreach (string word in words)
        {
            if (text.Contains(word))
            {
                return true;
            }
        }
        return false;
    }
}
