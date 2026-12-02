using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Cámara breve de evento: cuando un evento de mundo lo pide (GameEvents.EventShotRequested), una segunda
///   cámara virtual se coloca por encima y delante del objeto del evento, lo mira unos segundos y luego
///   devuelve la vista a Kael. Mientras tanto el jugador no puede moverse.
///   - Si el foco tiene un <see cref="CameraFocusFrame"/> (tamaño final del objeto), se aleja lo necesario para
///     que quepa entero y mira hacia su parte alta: una columna o una flor alta ya no se sale del cuadro.
///   - Antes de colocarse prueba varios ángulos alrededor del objeto y elige el primero en el que nada (un árbol,
///     una pared) se interpone entre la cámara y lo que hay que ver.
///
/// POR QUÉ EXISTE
///   Regla del juego: cada evento tiene feedback visible. Si el puente aparece fuera de pantalla o detrás de un
///   árbol, el jugador no entiende qué cambió. Esta cámara se lo enseña sin cinemáticas largas.
///
/// CÓMO SE USA
///   Va en el objeto "Camara Evento" (una CinemachineCamera de prioridad 0) que crea Fragmento > Construir Escena.
///   Un evento la activa asignando "Camera Focus" en su WorldEventBase. El bloqueo de movimiento lo hace este
///   script (CinematicStarted/Ended), por eso esos eventos no necesitan "Lock Player During Event".
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
public class CameraEventShot : MonoBehaviour
{
    [Tooltip("Distancia horizontal mínima entre la cámara y el objeto del evento (metros).")]
    [SerializeField] private float distance = 16f;

    [Tooltip("Altura de la cámara sobre el punto que mira, a la distancia mínima (metros). Escala con la distancia.")]
    [SerializeField] private float height = 7f;

    [Tooltip("Distancia máxima, para objetos muy grandes (metros).")]
    [SerializeField] private float maxDistance = 60f;

    [Tooltip("Prioridad mientras está activa (la cámara de Kael tiene 0).")]
    [SerializeField] private int activePriority = 20;

    [Tooltip("Segundos extra para que la cámara vuelva a Kael antes de devolverle el control.")]
    [SerializeField] private float returnSeconds = 1f;

    [Tooltip("Los objetos más grandes que esto (suelo, hierba, agua) no cuentan como obstáculo (metros).")]
    [SerializeField] private float maxObstacleSize = 30f;

    // Giros (grados) que se prueban alrededor del objeto, empezando por el lado del jugador.
    private static readonly float[] YawOffsets = { 0f, 35f, -35f, 70f, -70f, 110f, -110f, 150f, -150f, 180f };
    // Multiplicadores de altura: primero la normal y, si no hay ángulo libre, más desde arriba.
    private static readonly float[] HeightFactors = { 1f, 1.9f };
    // Lo que está a menos de esto del punto que se mira no cuenta como obstáculo (metros).
    private const float NearIgnore = 0.6f;

    private CinemachineCamera shotCamera;
    private Coroutine routine;
    private readonly RaycastHit[] hits = new RaycastHit[32];
    private readonly Collider[] overlaps = new Collider[16];

    /// <summary>Punto al que miró el último tiro (para pruebas).</summary>
    public Vector3 LastLookPoint { get; private set; }

    /// <summary>Posición de la cámara en el último tiro (para pruebas).</summary>
    public Vector3 LastCameraPosition { get; private set; }

    /// <summary>True si el último tiro encontró un ángulo sin obstáculos (para pruebas).</summary>
    public bool LastShotClear { get; private set; }

    private void Awake()
    {
        shotCamera = GetComponent<CinemachineCamera>();
        shotCamera.Priority = 0;
    }

    private void OnEnable()
    {
        GameEvents.EventShotRequested += OnShotRequested;
        GameEvents.DialogueSequenceChanged += OnNarrationChanged;
    }

    private void OnDisable()
    {
        GameEvents.EventShotRequested -= OnShotRequested;
        GameEvents.DialogueSequenceChanged -= OnNarrationChanged;
    }

    // True mientras se narra un fragmento: la toma se mantiene hasta que acaba la voz (frases largas como la del
    // último fragmento del nivel 9 dejan ver la panorámica entera en vez de volver a Kael a mitad del audio).
    private bool narrating;

    private void OnNarrationChanged(bool playing)
    {
        narrating = playing;
    }

    private void OnShotRequested(Transform focus, float seconds)
    {
        if (focus == null)
        {
            return;
        }

        // Un tiro nuevo reemplaza al anterior (sin dejar el input bloqueado dos veces).
        if (routine != null)
        {
            StopCoroutine(routine);
            GameEvents.RaiseCinematicEnded();
        }
        routine = StartCoroutine(Shoot(focus, seconds));
    }

    private IEnumerator Shoot(Transform focus, float seconds)
    {
        GameEvents.RaiseCinematicStarted();

        PlayerController player = FindFirstObjectByType<PlayerController>();
        Frame(focus, player, out Vector3 lookPoint, out Vector3 position);
        LastLookPoint = lookPoint;
        LastCameraPosition = position;
        transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookPoint - position, Vector3.up));

        shotCamera.Priority = activePriority;
        yield return new WaitForSeconds(seconds);
        for (float waited = 0f; narrating && waited < 40f; waited += Time.deltaTime)
        {
            yield return null;
        }

        shotCamera.Priority = 0;
        yield return new WaitForSeconds(returnSeconds);

        GameEvents.RaiseCinematicEnded();
        routine = null;
    }

    /// <summary>Calcula a qué punto mirar y desde dónde, sin obstáculos si es posible. Público para pruebas.</summary>
    public void Frame(Transform focus, PlayerController player, out Vector3 lookPoint, out Vector3 position)
    {
        CameraFocusFrame frame = focus.GetComponent<CameraFocusFrame>();
        Transform subject = frame != null && frame.Subject != null ? frame.Subject : focus;
        Transform eventRoot = frame != null ? focus.parent : null;

        lookPoint = focus.position;
        float shotDistance = distance;
        if (frame != null)
        {
            // Mira hacia la parte alta y se aleja lo bastante para que quepa entero (alto y ancho).
            Vector3 size = frame.Size;
            lookPoint += Vector3.up * size.y * 0.25f;
            float halfTan = Mathf.Tan(shotCamera.Lens.FieldOfView * 0.5f * Mathf.Deg2Rad);
            float forHeight = size.y * 0.65f / halfTan;
            float forWidth = Mathf.Max(size.x, size.z) * 0.6f / (halfTan * 1.7f);
            shotDistance = Mathf.Clamp(Mathf.Max(distance, forHeight, forWidth), distance, maxDistance);
        }

        float shotHeight = height * shotDistance / distance;

        // La cámara empieza del lado del jugador, para que el objeto del evento quede entre ambos y a la vista.
        Vector3 away = player != null ? player.transform.position - lookPoint : Vector3.back;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f)
        {
            away = Vector3.back;
        }

        away.Normalize();
        MeshRenderer[] renderers = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        Transform playerTransform = player != null ? player.transform : null;
        foreach (float heightFactor in HeightFactors)
        {
            foreach (float yaw in YawOffsets)
            {
                Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * away;
                Vector3 candidate = lookPoint + direction * shotDistance + Vector3.up * shotHeight * heightFactor;
                if (!IsBlocked(lookPoint, candidate, subject, eventRoot, playerTransform, renderers))
                {
                    position = candidate;
                    LastShotClear = true;
                    return;
                }
            }
        }

        // Ningún ángulo libre: el de siempre (del lado del jugador).
        position = lookPoint + away * shotDistance + Vector3.up * shotHeight;
        LastShotClear = false;
    }

    private bool IsBlocked(Vector3 lookPoint, Vector3 cameraPosition, Transform subject, Transform eventRoot, Transform player, MeshRenderer[] renderers)
    {
        Vector3 toCamera = cameraPosition - lookPoint;
        float length = toCamera.magnitude;
        Vector3 direction = toCamera / length;

        // 1. Colliders (paredes, troncos, rocas) entre el objeto y la cámara, o la cámara metida dentro de algo.
        // Lo que ya toca el punto que se mira (la pared donde crecen las lianas, el suelo bajo un puente) no tapa:
        // SphereCast lo devuelve con distancia 0, y se ignora.
        int count = Physics.SphereCastNonAlloc(lookPoint, 0.35f, direction, hits, length, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].distance > NearIgnore && !IsIgnored(hits[i].collider.transform, subject, eventRoot, player))
            {
                return true;
            }
        }

        int inside = Physics.OverlapSphereNonAlloc(cameraPosition, 0.5f, overlaps, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < inside; i++)
        {
            if (!IsIgnored(overlaps[i].transform, subject, eventRoot, player))
            {
                return true;
            }
        }

        // 2. Decorado sin collider (árboles lejos del camino, copas): se usa la caja de cada malla.
        Ray ray = new Ray(lookPoint, direction);
        foreach (MeshRenderer meshRenderer in renderers)
        {
            if (meshRenderer == null || !meshRenderer.enabled || !meshRenderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            Bounds bounds = meshRenderer.bounds;
            bounds.Expand(0.3f);
            if (bounds.size.x > maxObstacleSize || bounds.size.z > maxObstacleSize || bounds.Contains(lookPoint))
            {
                continue;
            }

            if (bounds.IntersectRay(ray, out float hitDistance) && hitDistance > NearIgnore && hitDistance < length - 0.5f &&
                !IsIgnored(meshRenderer.transform, subject, eventRoot, player))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsIgnored(Transform candidate, Transform subject, Transform eventRoot, Transform player)
    {
        return (subject != null && candidate.IsChildOf(subject)) ||
               (eventRoot != null && candidate.IsChildOf(eventRoot)) ||
               (player != null && candidate.IsChildOf(player));
    }
}
