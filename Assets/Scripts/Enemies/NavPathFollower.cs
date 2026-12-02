using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// QUÉ HACE
///   Ayudante de los enemigos de suelo (lobos y Ecos) para caminar hacia un destino rodeando lo sólido: calcula
///   una ruta sobre la NavMesh horneada del nivel y da cada paso hacia la siguiente esquina, pegado a la malla.
///   Así rodean casas, cubos y troncos, y entran a un edificio solo por su puerta.
///
/// POR QUÉ EXISTE
///   Antes los enemigos avanzaban en línea recta con un rayo hacia abajo y atravesaban todo lo alto. No usa un
///   NavMeshAgent a propósito: el enemigo sigue decidiendo cada paso (no entra en la luz de un faro, se congela si
///   lo miran), y este ayudante solo le dice hacia dónde ir y lo mantiene sobre la malla.
///
/// CÓMO SE USA
///   Cada enemigo crea uno (new NavPathFollower(transform)) y en su Tick llama a Step(destino, velocidad, ...).
///   Si devuelve false porque no hay NavMesh cerca (pruebas sin hornear, enemigo fuera de la malla), el enemigo
///   usa su movimiento de siempre. El constructor de escena hornea la malla (NavMeshSurface) en los niveles 5 y 7.
/// </summary>
public sealed class NavPathFollower
{
    private const float RepathSeconds = 0.3f;
    private const float SampleRadius = 2.5f;

    private readonly Transform owner;
    private readonly NavMeshPath path = new NavMeshPath();
    private Vector3 lastDestination = new Vector3(float.MaxValue, 0f, 0f);
    private float repathAt;
    private int corner;
    private bool noMesh;
    private float retryMeshAt;

    public NavPathFollower(Transform owner)
    {
        this.owner = owner;
    }

    /// <summary>Dirección horizontal del último paso (para girar el cuerpo).</summary>
    public Vector3 LastDirection { get; private set; }

    /// <summary>
    /// Avanza hacia "destination" a "speed" m/s por la NavMesh. "blocked" decide si un punto está prohibido (la luz de
    /// un faro). Devuelve false si no hay NavMesh utilizable: entonces el llamador mueve al enemigo a su manera.
    /// "moved" dice si llegó a dar el paso (false si ya está en el destino o el siguiente paso está prohibido).
    /// </summary>
    public bool Step(Vector3 destination, float speed, System.Func<Vector3, bool> blocked, out bool moved)
    {
        moved = false;
        if (noMesh && Time.time < retryMeshAt)
        {
            return false;
        }

        if (!NavMesh.SamplePosition(owner.position, out NavMeshHit here, SampleRadius, NavMesh.AllAreas))
        {
            noMesh = true;
            retryMeshAt = Time.time + 1f; // fuera de la malla: lo vuelve a intentar dentro de un segundo
            return false;
        }

        noMesh = false;
        if (Time.time >= repathAt || (destination - lastDestination).sqrMagnitude > 1f || corner >= path.corners.Length)
        {
            Vector3 goal = destination;
            if (NavMesh.SamplePosition(destination, out NavMeshHit target, SampleRadius * 2f, NavMesh.AllAreas))
            {
                goal = target.position;
            }

            // Una ruta parcial (Kael subido a algo inaccesible) también sirve: lleva hasta el punto más cercano.
            NavMesh.CalculatePath(here.position, goal, NavMesh.AllAreas, path);
            lastDestination = destination;
            repathAt = Time.time + RepathSeconds;
            corner = 1;
        }

        Vector3[] corners = path.corners;
        while (corner < corners.Length && Flat(corners[corner] - here.position).sqrMagnitude < 0.09f)
        {
            corner++;
        }

        if (corner >= corners.Length)
        {
            return true; // ya está donde puede llegar
        }

        Vector3 toCorner = Flat(corners[corner] - here.position);
        float stepLength = Mathf.Min(speed * Time.deltaTime, toCorner.magnitude);
        Vector3 direction = toCorner.normalized;
        Vector3 next = here.position + direction * stepLength;
        LastDirection = direction;
        if (blocked != null && blocked(next))
        {
            return true; // la luz lo frena en el borde
        }

        // Pegado a la malla: si el paso se saliera (una esquina mal cortada), se queda en el borde.
        if (NavMesh.Raycast(here.position, next, out NavMeshHit edge, NavMesh.AllAreas))
        {
            next = edge.position;
        }

        owner.position = next;
        moved = true;
        return true;
    }

    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }
}
