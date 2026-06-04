using UnityEngine;

public class Enemy1Attack : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;

    [Header("Movimiento")]
    public float moveSpeed = 3f;
    public float detectionRange = 12f;
    public float stopDistance = 0.9f;
    public float verticalDetectionRange = 3f;

    [Header("Zonas peligrosas")]
    public float dangerPauseTime = 0.35f;

    [Header("Ataque")]
    public Transform enemyAttackPoint;
    public float attackHitRadius = 0.9f;
    public LayerMask playerLayer;

    public float attackRange = 1.6f;
    public float attackDamage = 75f;
    public float attackCooldown = 1.2f;
    public float damageDelay = 0.25f;
    public float attackLockTime = 0.45f;

    [Header("Daño por contacto")]
    public float contactDamage = 75f;
    public float contactDamageCooldown = 1.0f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Collider2D enemyCollider;

    private PlayerHealth playerHealth;
    private Collider2D playerCollider;
    private EnemyHealth enemyHealth;

    private float cooldownTimer;
    private float contactCooldownTimer;
    private bool isAttacking;
    private bool isAvoidingDanger;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerCollider = player.GetComponent<Collider2D>();
        }
    }

    void Update()
    {
        if (player == null) return;
        if (enemyHealth != null && enemyHealth.isDead) return;

        if (playerHealth != null && playerHealth.isDead)
        {
            StopEnemy();
            SetAttackAnimation(false);
            return;
        }

        cooldownTimer -= Time.deltaTime;
        contactCooldownTimer -= Time.deltaTime;

        FlipTowardsPlayer();
        UpdateAttackPointPosition();
        CheckContactDamage();

        if (isAvoidingDanger) return;

        float horizontalDistance = Mathf.Abs(player.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(player.position.y - transform.position.y);

        if (horizontalDistance <= attackRange &&
            verticalDistance <= verticalDetectionRange &&
            cooldownTimer <= 0f &&
            !isAttacking)
        {
            StartAttack();
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;
        if (enemyHealth != null && enemyHealth.isDead) return;

        if (playerHealth != null && playerHealth.isDead)
        {
            StopEnemy();
            SetAttackAnimation(false);
            return;
        }

        if (isAvoidingDanger)
        {
            StopEnemy();
            SetAttackAnimation(false);
            return;
        }

        if (isAttacking)
        {
            StopEnemy();
            return;
        }

        float horizontalDistance = Mathf.Abs(player.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(player.position.y - transform.position.y);

        bool playerDetected =
            horizontalDistance <= detectionRange &&
            verticalDistance <= verticalDetectionRange;

        if (playerDetected)
        {
            SetAttackAnimation(true);

            if (horizontalDistance > stopDistance)
            {
                MoveTowardsPlayer();
            }
            else
            {
                StopEnemy();
            }
        }
        else
        {
            StopEnemy();
            SetAttackAnimation(false);
        }
    }

    void MoveTowardsPlayer()
    {
        if (rb == null) return;

        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void StartAttack()
    {
        isAttacking = true;
        cooldownTimer = attackCooldown;

        StopEnemy();
        SetAttackAnimation(true);

        CancelInvoke(nameof(ApplyDamage));
        CancelInvoke(nameof(EndAttack));

        Invoke(nameof(ApplyDamage), damageDelay);
        Invoke(nameof(EndAttack), attackLockTime);
    }

    void ApplyDamage()
    {
        if (enemyAttackPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(
            enemyAttackPoint.position,
            attackHitRadius,
            playerLayer
        );

        if (hitPlayer != null)
        {
            PlayerHealth health = hitPlayer.GetComponentInParent<PlayerHealth>();

            if (health != null && !health.isDead)
            {
                health.TakeDamage(attackDamage);
            }
        }
    }

    void CheckContactDamage()
    {
        if (enemyCollider == null) return;
        if (playerCollider == null) return;
        if (playerHealth == null) return;
        if (playerHealth.isDead) return;
        if (contactCooldownTimer > 0f) return;

        ColliderDistance2D distance = Physics2D.Distance(enemyCollider, playerCollider);

        if (distance.isOverlapped || distance.distance <= 0.03f)
        {
            playerHealth.TakeDamage(contactDamage);
            contactCooldownTimer = contactDamageCooldown;
        }
    }

    void UpdateAttackPointPosition()
    {
        if (enemyAttackPoint == null || spriteRenderer == null) return;

        float direction = spriteRenderer.flipX ? 1f : -1f;

        enemyAttackPoint.localPosition = new Vector3(
            Mathf.Abs(enemyAttackPoint.localPosition.x) * direction,
            enemyAttackPoint.localPosition.y,
            0f
        );
    }

    void EndAttack()
    {
        isAttacking = false;
    }

    public void StopAtDangerZone(float zoneX, float pushBackForce)
    {
        isAvoidingDanger = true;

        StopEnemy();
        SetAttackAnimation(false);

        float pushDirection = transform.position.x < zoneX ? -1f : 1f;

        transform.position += new Vector3(
            pushDirection * pushBackForce,
            0f,
            0f
        );

        CancelInvoke(nameof(EnableMovementAfterDanger));
        Invoke(nameof(EnableMovementAfterDanger), dangerPauseTime);
    }

    void EnableMovementAfterDanger()
    {
        isAvoidingDanger = false;
    }

    void StopEnemy()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    void SetAttackAnimation(bool value)
    {
        if (animator != null)
        {
            animator.SetBool("isAttacking", value);
        }
    }

    void FlipTowardsPlayer()
    {
        if (spriteRenderer == null || player == null) return;

        if (player.position.x > transform.position.x)
        {
            spriteRenderer.flipX = true;
        }
        else if (player.position.x < transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (enemyAttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(enemyAttackPoint.position, attackHitRadius);
        }
    }
}