
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EcoBotController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private VirtualJoystick joystick;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Speed Boost Settings")]
    private float speedBoostTimer;
    private float speedBoostMultiplier = 1f;

    public bool IsSpeedBoostActive => speedBoostTimer > 0f;
    public float SpeedBoostRemainingDuration => speedBoostTimer;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 8f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashClipLength = 0.8f;
    [SerializeField] private float dashCooldown = 3f;

    private float dashCooldownTimer;

    public bool CanDash =>
        !isDashing &&
        !isStunned &&
        knockbackTimer <= 0f &&
        dashCooldownTimer <= 0f;

    public float DashCooldownRemaining => dashCooldownTimer;

    [Header("Hazard Effects")]
    private float slowTimer;
    private float currentSlowMultiplier = 1f;

    [Header("Drone Stun Settings")]
    [SerializeField] private float stunnedOpacity = 0.4f;

    private float stunTimer;
    private bool isStunned;
    private Color originalColor;

    [Header("Steam Vent Knockback")]
    private float knockbackTimer;
    private Vector2 knockbackDirection;
    private float knockbackSpeed;

    [Header("Debug")]
    [SerializeField] private bool logSpriteChanges = true;

    private Vector2 movementDirection;
    private Vector2 lastFacingDirection = Vector2.down;

    private bool isDashing;
    private float dashTimer;

    private string lastSpriteName;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int IsDashing = Animator.StringToHash("IsDashing");

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    private void Update()
    {
        ReadMovementInput();
        UpdateAnimator();
        UpdateDashTimer();
        UpdateDashCooldown();
        UpdateSlowTimer();
        UpdateStunTimer();
        UpdateKnockbackTimer();
        UpdateSpeedBoostTimer();
    }

    private void FixedUpdate()
    {
        MoveCharacter();
    }

    private void ReadMovementInput()
    {
        if (joystick == null || isDashing || isStunned ||
            knockbackTimer > 0f)
        {
            movementDirection = Vector2.zero;
            return;
        }

        Vector2 input = joystick.Direction;

        if (input.sqrMagnitude > 0.01f)
        {
            movementDirection = input;
            lastFacingDirection = GetFacingDirection(input);
        }
        else
        {
            movementDirection = Vector2.zero;
        }
    }

    private Vector2 GetFacingDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return direction.x > 0 ? Vector2.right : Vector2.left;

        return direction.y > 0 ? Vector2.up : Vector2.down;
    }

    private void MoveCharacter()
    {
        // Drone Stun memiliki prioritas tertinggi.
        if (isStunned)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Efek dorongan Steam Vent.
        if (knockbackTimer > 0f)
        {
            rb.linearVelocity = knockbackDirection * knockbackSpeed;
            return;
        }

        float currentSpeedMultiplier =
            currentSlowMultiplier * speedBoostMultiplier;

        if (isDashing)
        {
            rb.linearVelocity =
                lastFacingDirection *
                dashSpeed *
                currentSpeedMultiplier;
        }
        else
        {
            rb.linearVelocity =
                movementDirection *
                moveSpeed *
                currentSpeedMultiplier;
        }
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        animator.SetFloat(MoveX, lastFacingDirection.x);
        animator.SetFloat(MoveY, lastFacingDirection.y);

        bool canMove = movementDirection.sqrMagnitude > 0.01f
                       && !isStunned
                       && knockbackTimer <= 0f;

        animator.SetBool(IsMoving, canMove);
        animator.SetBool(IsDashing, isDashing);
    }

    public void OnDashButtonPressed()
    {
        if (!CanDash)
            return;

        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        movementDirection = Vector2.zero;

        if (animator != null && dashDuration > 0f)
            animator.speed = dashClipLength / dashDuration;

        Debug.Log("Dash digunakan! Cooldown dimulai.");
    }

    private void UpdateDashTimer()
    {
        if (!isDashing)
            return;

        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0f)
        {
            isDashing = false;

            if (animator != null)
                animator.speed = 1f;
        }
    }

    private void UpdateDashCooldown()
    {
        if (dashCooldownTimer <= 0f)
            return;

        dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownTimer < 0f)
            dashCooldownTimer = 0f;
    }

    public void ApplyOilSlow(float duration, float multiplier)
    {
        if (slowTimer > 0f)
            return;

        slowTimer = duration;
        currentSlowMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);

        Debug.Log(
            $"Oil Spill aktif selama {slowTimer:F1} detik. " +
            $"Kecepatan: {currentSlowMultiplier * 100f}%"
        );
    }

    public void ApplyDroneStun(float duration)
    {
        if (isStunned)
            return;

        isStunned = true;
        stunTimer = duration;

        movementDirection = Vector2.zero;

        isDashing = false;
        dashTimer = 0f;

        // Hentikan knockback ketika terkena Drone Stun.
        knockbackTimer = 0f;

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetBool(IsDashing, false);
            animator.SetBool(IsMoving, false);
        }

        if (spriteRenderer != null)
        {
            Color color = originalColor;
            color.a = stunnedOpacity;
            spriteRenderer.color = color;
        }

        Debug.Log("Eco-Bot terkena stun!");
    }

    public void ApplySteamKnockback(
        Vector2 direction,
        float force,
        float duration)
    {
        if (isStunned || duration <= 0f || force <= 0f)
            return;

        if (direction.sqrMagnitude < 0.001f)
            return;

        knockbackDirection = direction.normalized;
        knockbackSpeed = force;
        knockbackTimer = duration;

        movementDirection = Vector2.zero;

        isDashing = false;
        dashTimer = 0f;

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetBool(IsDashing, false);
            animator.SetBool(IsMoving, false);
        }

        Debug.Log("Eco-Bot terdorong oleh Steam Vent!");
    }

    private void UpdateKnockbackTimer()
    {
        if (knockbackTimer <= 0f)
            return;

        knockbackTimer -= Time.deltaTime;

        if (knockbackTimer <= 0f)
        {
            knockbackTimer = 0f;
            knockbackSpeed = 0f;

            Debug.Log("Efek dorongan Steam Vent selesai.");
        }
    }

    private void UpdateStunTimer()
    {
        if (!isStunned)
            return;

        stunTimer -= Time.deltaTime;

        if (stunTimer <= 0f)
        {
            stunTimer = 0f;
            isStunned = false;

            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;

            Debug.Log("Stun selesai. Eco-Bot kembali normal.");
        }
    }

    private void UpdateSlowTimer()
    {
        if (slowTimer <= 0f)
            return;

        slowTimer -= Time.deltaTime;

        if (slowTimer <= 0f)
        {
            slowTimer = 0f;
            currentSlowMultiplier = 1f;

            Debug.Log("Efek Oil Spill selesai.");
        }
    }


    public void ApplySpeedBoost(float duration, float multiplier)
    {
        if (duration <= 0f || multiplier <= 1f)
            return;

        speedBoostTimer = duration;
        speedBoostMultiplier = multiplier;

        Debug.Log(
            "Speed Boost aktif selama " + duration +
            " detik. Multiplier: " + multiplier
        );
    }

    private void UpdateSpeedBoostTimer()
    {
        if (speedBoostTimer <= 0f)
            return;

        speedBoostTimer -= Time.deltaTime;

        if (speedBoostTimer <= 0f)
        {
            speedBoostTimer = 0f;
            speedBoostMultiplier = 1f;

            Debug.Log("Speed Boost selesai. Kecepatan kembali normal.");
        }
    }


    private void LogSpriteChange()
    {
        if (!logSpriteChanges || spriteRenderer == null ||
            spriteRenderer.sprite == null)
            return;

        string spriteName = spriteRenderer.sprite.name;

        if (spriteName == lastSpriteName)
            return;

        lastSpriteName = spriteName;

        string clipName = "-";
        float best = 0f;

        foreach (var info in animator.GetCurrentAnimatorClipInfo(0))
        {
            if (info.weight > best)
            {
                best = info.weight;
                clipName = info.clip.name;
            }
        }

        Debug.Log($"Sprite: {spriteName} | Clip: {clipName}");
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        knockbackTimer = 0f;

        if (animator != null)
            animator.speed = 1f;

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }
}
