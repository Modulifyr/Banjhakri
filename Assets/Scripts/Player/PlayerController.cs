using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(StealthComponent))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float fastMoveSpeed = 8f;
    [SerializeField] private float stopSnapDistance = 0.05f;

    [Header("Isometric")]
    [SerializeField] private bool useIsometricSnapping = true;

    private Rigidbody2D rb;
    private StealthComponent _stealth;
    private Vector2 moveInput;
    private Vector2 isoMoveDir;
    private bool moveFast;
    private bool canMove = true;
    private bool spiritSightActive;
    private float spiritSightTimer;
    private float spiritSightCooldown;

    private Vector2 lastFaceDirection = Vector2.down;
    private float currentSpeed;
    private bool isMoving;

    public Vector2 LastFaceDirection => lastFaceDirection;
    public bool IsMoving => isMoving;
    public bool SpiritSightActive => spiritSightActive;
    public bool CanMove => canMove;

    public event System.Action<Vector2> OnDirectionChanged;
    public event System.Action OnSpiritSightToggled;
    public event System.Action OnSpiritSightEnded;
    public event System.Action OnInteract;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _stealth = GetComponent<StealthComponent>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        HandleSpiritSight();
        UpdateSpiritSightUI();
        _stealth.SetMoving(moveInput.magnitude > 0.1f);
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        if (!canMove || moveInput == Vector2.zero)
        {
            if (isMoving)
            {
                rb.linearVelocity = Vector2.zero;
                isMoving = false;
            }
            return;
        }

        isoMoveDir = IsometricHelper.GetIsoMoveVector(moveInput);
        float speed = moveFast ? fastMoveSpeed : currentSpeed;

        if (useIsometricSnapping)
        {
            Vector3 target = transform.position + new Vector3(isoMoveDir.x, isoMoveDir.y, 0f) * speed * Time.fixedDeltaTime;
            float remaining = (target - transform.position).magnitude;
            if (remaining < stopSnapDistance)
            {
                rb.linearVelocity = Vector2.zero;
                isMoving = false;
                return;
            }
        }

        rb.linearVelocity = isoMoveDir * speed;
        isMoving = true;

        if (isoMoveDir.magnitude > 0.1f)
        {
            Vector2 newFace = IsometricHelper.DirectionToGrid(isoMoveDir);
            Vector2 faceVec = new Vector2(newFace.x, newFace.y);
            if (faceVec != lastFaceDirection)
            {
                lastFaceDirection = faceVec;
                OnDirectionChanged?.Invoke(lastFaceDirection);
            }
        }
    }

    void HandleSpiritSight()
    {
        if (spiritSightActive)
        {
            spiritSightTimer -= Time.deltaTime;
            if (spiritSightTimer <= 0f)
            {
                EndSpiritSight();
            }
        }
        else if (spiritSightCooldown > 0f)
        {
            spiritSightCooldown -= Time.deltaTime;
        }
    }

    void UpdateSpiritSightUI()
    {
        if (!GameManager.Instance.State.spiritSightUnlocked)
            return;
    }

    public void ToggleSpiritSight()
    {
        if (!GameManager.Instance.State.spiritSightUnlocked)
            return;

        if (spiritSightActive)
        {
            EndSpiritSight();
        }
        else if (spiritSightCooldown <= 0f)
        {
            StartSpiritSight();
        }
    }

    void StartSpiritSight()
    {
        spiritSightActive = true;
        spiritSightTimer = GameManager.Config.spiritSightDuration;
        EventBus.Publish(new SpiritSightToggled(true));
        OnSpiritSightToggled?.Invoke();
    }

    void EndSpiritSight()
    {
        spiritSightActive = false;
        spiritSightCooldown = GameManager.Config.spiritSightCooldown;
        EventBus.Publish(new SpiritSightToggled(false));
        OnSpiritSightEnded?.Invoke();
    }

    public void EnableMovement() => canMove = true;
    public void DisableMovement() => canMove = false;

    public void SetMoveSpeed(float speed) => currentSpeed = speed;

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    public void HandleInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        OnInteract?.Invoke();
    }

    public void OnSpiritSight(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            ToggleSpiritSight();
    }

    public void OnFastMove(InputAction.CallbackContext ctx)
    {
        moveFast = ctx.performed || ctx.started;
        if (moveFast)
            currentSpeed = fastMoveSpeed;
        else
            currentSpeed = moveSpeed;
    }
}

public struct SpiritSightToggled
{
    public bool active;
    public SpiritSightToggled(bool active) => this.active = active;
}