using UnityEngine;

public class Boss1Movement : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;

    [Header("Movimiento")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 5f;
    public float runDistance = 5f;

    public float detectionRange = 8f;
    public float loseRange = 13f;
    public float stopDistance = 1.8f;
    public float returnStopDistance = 0.2f;

    [Header("Altura")]
    public bool followPlayerY = true;
    public float verticalOffset = 0f;

    [Header("Límites de Escena")]
    public float minX = -10f;
    public float maxX = 80f;
    public float minY = -5f;
    public float maxY = 8f;

    private Vector3 startPosition;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Boss1Health bossHealth;

    private bool isChasing;
    private bool isReturning;
    private bool isRunning;

    void Start()
    {
        startPosition = transform.position;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        bossHealth = GetComponent<Boss1Health>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
    }

    void FixedUpdate()
    {
        if (bossHealth != null && bossHealth.isDead)
        {
            StopBoss();
            SetMoving(false);
            SetRunning(false);
            return;
        }

        if (player == null)
        {
            StopBoss();
            SetMoving(false);
            SetRunning(false);
            return;
        }

        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        if (!isChasing && !isReturning && distanceToPlayer <= detectionRange)
        {
            isChasing = true;
        }

        if (isChasing && distanceToPlayer > loseRange)
        {
            isChasing = false;
            isReturning = true;
            SetRunning(false);
        }

        if (isChasing)
        {
            ChasePlayer(distanceToPlayer);
        }
        else if (isReturning)
        {
            ReturnToStart();
        }
        else
        {
            StopBoss();
            SetMoving(false);
            SetRunning(false);
        }

        ClampPosition();
    }

    void ChasePlayer(float distanceToPlayer)
    {
        FlipTowards(player.position);

        if (distanceToPlayer <= stopDistance)
        {
            StopBoss();
            SetMoving(false);
            SetRunning(false);
            return;
        }

        isRunning = distanceToPlayer <= runDistance;

        Vector3 targetPosition = player.position;

        if (!followPlayerY)
        {
            targetPosition.y = transform.position.y;
        }
        else
        {
            targetPosition.y += verticalOffset;
        }

        MoveTowards(targetPosition, isRunning);
    }

    void ReturnToStart()
    {
        FlipTowards(startPosition);

        float distanceToStart = Vector2.Distance(
            transform.position,
            startPosition
        );

        if (distanceToStart <= returnStopDistance)
        {
            isReturning = false;

            StopBoss();
            SetMoving(false);
            SetRunning(false);

            return;
        }

        MoveTowards(startPosition, false);
    }

    void MoveTowards(Vector3 targetPosition, bool running)
    {
        if (rb == null) return;

        Vector2 direction = (targetPosition - transform.position).normalized;
        float currentSpeed = running ? runSpeed : walkSpeed;

        rb.linearVelocity = direction * currentSpeed;

        SetMoving(true);
        SetRunning(running);
    }

    void ClampPosition()
    {
        Vector3 clampedPosition = transform.position;
        bool touchedLimit = false;

        if (clampedPosition.x < minX)
        {
            clampedPosition.x = minX;
            touchedLimit = true;
        }
        else if (clampedPosition.x > maxX)
        {
            clampedPosition.x = maxX;
            touchedLimit = true;
        }

        if (clampedPosition.y < minY)
        {
            clampedPosition.y = minY;
            touchedLimit = true;
        }
        else if (clampedPosition.y > maxY)
        {
            clampedPosition.y = maxY;
            touchedLimit = true;
        }

        transform.position = clampedPosition;

        if (isChasing && touchedLimit)
        {
            isChasing = false;
            isReturning = true;

            StopBoss();
            SetRunning(false);
        }
    }

    void StopBoss()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void SetMoving(bool value)
    {
        if (animator != null)
        {
            animator.SetBool("isMoving", value);
        }
    }

    void SetRunning(bool value)
    {
        if (animator != null)
        {
            animator.SetBool("isRunning", value);
        }
    }

    void FlipTowards(Vector3 target)
    {
        if (spriteRenderer == null) return;

        if (target.x > transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else if (target.x < transform.position.x)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, runDistance);
    }
}