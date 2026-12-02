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

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 8f;
    [SerializeField] private float dashDuration = 0.2f;
    [Tooltip("Durasi asli clip Dash di Animator (detik). Dari log: 0.8")]
    [SerializeField] private float dashClipLength = 0.8f;

    [Header("Debug")]
    [SerializeField] private bool logSpriteChanges = true;

    private Vector2 movementDirection;
    private Vector2 lastFacingDirection = Vector2.down;

    private bool isDashing;
    private float dashTimer;

    [Header("Hazard Effects")]
    private float slowTimer;
    private float currentSlowMultiplier = 1f;

    [Header("Drone Stun Settings")]
    [SerializeField] private float stunnedOpacity = 0.4f;

    private float stunTimer;
    private bool isStunned;
    private Color originalColor;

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
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Update()
    {
        ReadMovementInput();
        UpdateAnimator();
        UpdateDashTimer();
        UpdateSlowTimer();
        UpdateStunTimer();
    }

    private void FixedUpdate()
    {
        MoveCharacter();
    }

    private void ReadMovementInput()
    {
        if (joystick == null || isDashing || isStunned)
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
        if (isStunned)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float currentSpeedMultiplier = currentSlowMultiplier;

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

        // Arah terakhir tetap disimpan, jadi Idle menghadap arah terakhir
        animator.SetFloat(MoveX, lastFacingDirection.x);
        animator.SetFloat(MoveY, lastFacingDirection.y);

        animator.SetBool(IsMoving, movementDirection.sqrMagnitude > 0.01f);
        animator.SetBool(IsDashing, isDashing);
    }

    public void OnDashButtonPressed()
    {
        if (isDashing || isStunned)
            return;

        isDashing = true;
        dashTimer = dashDuration;
        movementDirection = Vector2.zero;

        if (animator != null && dashDuration > 0f)
            animator.speed = dashClipLength / dashDuration;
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

    public void ApplyOilSlow(float duration, float multiplier)
    {
        // Jangan memperpanjang efek jika Eco-Bot masih dalam kondisi lambat.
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

        // Hentikan Dash jika sedang berlangsung.
        isDashing = false;
        dashTimer = 0f;

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetBool(IsDashing, false);
            animator.SetBool(IsMoving, false);
        }

        // Turunkan opacity Eco-Bot.
        if (spriteRenderer != null)
        {
            Color color = originalColor;
            color.a = stunnedOpacity;
            spriteRenderer.color = color;
        }

        Debug.Log("Eco-Bot terkena stun!");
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

            // Kembalikan opacity Eco-Bot.
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }

            Debug.Log(
                "Stun selesai. Eco-Bot kembali normal."
            );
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

    private void LogSpriteChange()
    {
        if (!logSpriteChanges || spriteRenderer == null || spriteRenderer.sprite == null)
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

        if (animator != null)
            animator.speed = 1f;
    }
}