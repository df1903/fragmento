using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Conecta el movimiento real de PlayerController / CharacterController con el Animator Humanoid
///   del modelo 3D de Adán (Y Bot en Niveles 5 y 6): actualiza Speed, IsGrounded, VerticalSpeed y
///   RunMultiplier en cada fotograma manteniendo siempre applyRootMotion = false.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerVisualAnimator : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
    private static readonly int IsClimbingHash = Animator.StringToHash("IsClimbing");
    private static readonly int RunMultiplierHash = Animator.StringToHash("RunMultiplier");

    [SerializeField] private Animator targetAnimator;
    [SerializeField] private float accelerateRate = 18f;
    [SerializeField] private float decelerateRate = 26f;
    [SerializeField] private float baseWalkSpeed = 7f;

    private PlayerController player;
    private CharacterController characterController;
    private Vector3 lastPosition;
    private float smoothedSpeed;
    private Vector3 modelBaseLocalPos;
    private bool hasModelBasePos;

    public Animator TargetAnimator => targetAnimator;

    public void Setup(Animator animatorComponent)
    {
        targetAnimator = animatorComponent;
        if (targetAnimator != null)
        {
            targetAnimator.applyRootMotion = false;
        }
    }

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        characterController = GetComponent<CharacterController>();
        if (targetAnimator == null)
        {
            targetAnimator = GetComponentInChildren<Animator>(true);
        }

        if (targetAnimator != null)
        {
            targetAnimator.applyRootMotion = false;
            modelBaseLocalPos = new Vector3(0f, targetAnimator.transform.localPosition.y, 0f);
            hasModelBasePos = true;
        }

        lastPosition = transform.position;
    }

    private void OnEnable()
    {
        lastPosition = transform.position;
        if (targetAnimator != null)
        {
            targetAnimator.applyRootMotion = false;
        }
    }

    private void Update()
    {
        if (targetAnimator == null || PauseMenu.IsPaused)
        {
            lastPosition = transform.position;
            return;
        }

        targetAnimator.applyRootMotion = false;
        if (hasModelBasePos)
        {
            targetAnimator.transform.localPosition = modelBaseLocalPos;
        }

        float dt = Time.deltaTime;
        Vector3 prevPosition = lastPosition;
        Vector3 delta = transform.position - prevPosition;
        lastPosition = transform.position;
        delta.y = 0f;
        float deltaPlanarSpeed = dt > 0.0001f ? delta.magnitude / dt : 0f;

        bool isClimbing = player != null && player.IsClimbing;
        bool grounded = player != null
            ? (player.IsGrounded || isClimbing)
            : (characterController != null && characterController.isGrounded);

        float rawSpeed = player != null ? player.HorizontalSpeed : deltaPlanarSpeed;
        float climbVertical = dt > 0.0001f ? Mathf.Abs(transform.position.y - prevPosition.y) / dt : 0f;
        if (isClimbing)
        {
            rawSpeed = Mathf.Max(rawSpeed, Mathf.Abs(player.VerticalVelocity), climbVertical);
        }

        // Si el input está bloqueado en el suelo (diálogos, pistas o cámaras de evento), vuelve suavemente a Idle.
        if (player != null && player.IsInputLocked && grounded && !player.IsCarried)
        {
            rawSpeed = 0f;
        }

        // Evita picos por teletransporte instantáneo (> 25 m/s en un solo frame).
        if (deltaPlanarSpeed > 25f && (player == null || player.HorizontalSpeed < 0.2f))
        {
            rawSpeed = 0f;
        }

        float smoothRate = rawSpeed < smoothedSpeed ? decelerateRate : accelerateRate;
        smoothedSpeed = Mathf.MoveTowards(smoothedSpeed, rawSpeed, smoothRate * Mathf.Max(0.001f, dt));
        float verticalSpeed = player != null ? player.VerticalVelocity : (characterController != null ? characterController.velocity.y : 0f);
        if (isClimbing)
        {
            verticalSpeed = 0f;
        }

        float walkRefSpeed = Mathf.Max(0.1f, baseWalkSpeed);
        float animSpeed;
        if (isClimbing)
        {
            float climbActivity = Mathf.Max(Mathf.Abs(player.VerticalVelocity), climbVertical);
            animSpeed = climbActivity > 0.15f ? Mathf.Clamp(climbActivity / 4f, 0.75f, 1.35f) : 0f;
        }
        else if (grounded && smoothedSpeed > 0.1f)
        {
            animSpeed = Mathf.Clamp(smoothedSpeed / walkRefSpeed, 0.85f, 1.35f);
        }
        else
        {
            animSpeed = 1f;
        }

        targetAnimator.speed = animSpeed;
        targetAnimator.SetFloat(SpeedHash, smoothedSpeed);
        targetAnimator.SetBool(IsGroundedHash, grounded);
        targetAnimator.SetBool(IsClimbingHash, isClimbing);
        targetAnimator.SetFloat(VerticalSpeedHash, verticalSpeed);
        targetAnimator.SetFloat(RunMultiplierHash, animSpeed);
    }
}
