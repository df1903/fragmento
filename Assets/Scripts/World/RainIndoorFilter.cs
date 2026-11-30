using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Elimina al instante cualquier gota del ParticleSystem de lluvia que nazca o entre dentro de los
///   volúmenes interiores configurados (por ejemplo, la nave de la iglesia en Nivel 7), manteniendo la lluvia
///   visible con normalidad en el exterior y sobre las azoteas.
///
/// POR QUÉ EXISTE
///   La lluvia sigue a Kael en espacio mundo; sin este filtro, las gotas atravesaban el techo de la iglesia
///   y llovía sobre el velorio. Usar Bounds en LateUpdate evita añadir colliders o triggers físicos que
///   puedan interferir con el CharacterController o la cámara.
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class RainIndoorFilter : MonoBehaviour
{
    [SerializeField] private Bounds[] blockedVolumes = new Bounds[0];

    private ParticleSystem rainParticles;
    private ParticleSystem.Particle[] buffer;

    /// <summary>Volúmenes en espacio mundo donde no debe haber gotas de lluvia.</summary>
    public Bounds[] BlockedVolumes => blockedVolumes;

    public void Setup(params Bounds[] volumes)
    {
        blockedVolumes = volumes ?? new Bounds[0];
    }

    /// <summary>True si un punto en espacio mundo cae dentro de algún volumen interior bloqueado.</summary>
    public bool IsBlocked(Vector3 worldPoint)
    {
        if (blockedVolumes == null)
        {
            return false;
        }

        for (int i = 0; i < blockedVolumes.Length; i++)
        {
            if (blockedVolumes[i].Contains(worldPoint))
            {
                return true;
            }
        }

        return false;
    }

    private void Awake()
    {
        rainParticles = GetComponent<ParticleSystem>();
    }

    private void LateUpdate()
    {
        if (rainParticles == null || blockedVolumes == null || blockedVolumes.Length == 0)
        {
            return;
        }

        int max = rainParticles.main.maxParticles;
        if (buffer == null || buffer.Length < max)
        {
            buffer = new ParticleSystem.Particle[Mathf.Max(64, max)];
        }

        int count = rainParticles.GetParticles(buffer);
        if (count <= 0)
        {
            return;
        }

        bool worldSpace = rainParticles.main.simulationSpace == ParticleSystemSimulationSpace.World;
        bool modified = false;
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = worldSpace ? buffer[i].position : transform.TransformPoint(buffer[i].position);
            if (IsBlocked(pos))
            {
                buffer[i].remainingLifetime = 0f;
                modified = true;
            }
        }

        if (modified)
        {
            rainParticles.SetParticles(buffer, count);
        }
    }
}
