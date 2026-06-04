using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Controles")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode dashKey = KeyCode.Q;
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode alternateRunKey = KeyCode.RightShift;

    [Header("Movimiento")]
    public float speed = 6f;
    public float runSpeed = 9f;
    public float acceleration = 12f;
    public float deceleration = 16f;

    [Header("Salto")]
    public float jumpForce = 9f;
    public int maxJumps = 2;
    public float fallMultiplier = 2.2f;
    public float lowJumpMultiplier = 1.6f;

    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.14f;
    public float dashCooldown = 0.65f;

    [Header("Suelo")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.18f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Animator animator;

    private float moveInput;
    private bool isGrounded;
    private bool wasGrounded;
    private bool jumpPressed;
    private bool isRunning;

    private int jumpsRemaining;

    private bool isDashing;
    private bool canDash = true;
    private float dashTimer;
    private float dashCooldownTimer;
    private float dashDirection = 1f;
    private float originalGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();

        originalGravityScale = rb.gravityScale;
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(dashKey) && canDash && !isDashing && Mathf.Abs(moveInput) > 0.01f)
        {
            StartDash();
        }

        isRunning =
            (Input.GetKey(runKey) || Input.GetKey(alternateRunKey))
            && Mathf.Abs(moveInput) > 0.01f
            && isGrounded
            && !isDashing;

        if (Input.GetKeyDown(jumpKey) && jumpsRemaining > 0 && !isDashing)
        {
            jumpPressed = true;
        }

        UpdateDashCooldown();
        UpdateAnimations();
        FlipSprite();
    }

    void FixedUpdate()
    {
        CheckGround();

        if (isDashing)
        {
            Dash();
            return;
        }

        Move();
        Jump();
        BetterFall();
    }

    void CheckGround()
    {
        wasGrounded = isGrounded;

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }
        else
        {
            isGrounded = playerCollider.IsTouchingLayers(groundLayer);
        }

        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    void Move()
    {
        float currentSpeed = isRunning ? runSpeed : speed;

        float targetSpeed = moveInput * currentSpeed;
        float speedDifference = targetSpeed - rb.linearVelocity.x;

        float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        float movement = speedDifference * accelRate;

        rb.AddForce(Vector2.right * movement);
    }

    void Jump()
    {
        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            jumpPressed = false;
        }
    }

    void BetterFall()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up *
                                 Physics2D.gravity.y *
                                 (fallMultiplier - 1) *
                                 Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(jumpKey))
        {
            rb.linearVelocity += Vector2.up *
                                 Physics2D.gravity.y *
                                 (lowJumpMultiplier - 1) *
                                 Time.fixedDeltaTime;
        }
    }

    void StartDash()
    {
        isDashing = true;
        canDash = false;

        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        dashDirection = Mathf.Sign(moveInput);

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
    }

    void Dash()
    {
        dashTimer -= Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);

        if (dashTimer <= 0f)
        {
            EndDash();
        }
    }

    void EndDash()
    {
        isDashing = false;
        rb.gravityScale = originalGravityScale;

        rb.linearVelocity = new Vector2(dashDirection * speed, rb.linearVelocity.y);
    }

    void UpdateDashCooldown()
    {
        if (canDash) return;

        dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownTimer <= 0f)
        {
            canDash = true;
        }
    }

    void UpdateAnimations()
    {
        if (animator == null) return;

        bool jumping = rb.linearVelocity.y > 0.1f && !isGrounded && !isDashing;
        bool falling = rb.linearVelocity.y < -0.1f && !isGrounded && !isDashing;

        bool walking = Mathf.Abs(moveInput) > 0.01f
                       && isGrounded
                       && !isRunning
                       && !isDashing
                       && !jumping
                       && !falling;

        bool running = isRunning
                       && isGrounded
                       && !isDashing
                       && !jumping
                       && !falling;

        animator.SetBool("isWalking", walking);
        animator.SetBool("isRunning", running);
        animator.SetBool("isJumping", jumping);
        animator.SetBool("isFalling", falling);
        animator.SetBool("isDashing", isDashing);
    }

    void FlipSprite()
    {
        if (spriteRenderer == null) return;
        if (isDashing) return;

        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}