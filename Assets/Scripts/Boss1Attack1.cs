using UnityEngine;

public class Boss1Attack1 : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public Transform attackPoint;

    [Header("Ataque 1")]
    public float attack1Damage = 35f;
    public float attack1Range = 1.2f;
    public float attack1Cooldown = 1f;
    public float attack1DamageDelay = 0.15f;
    public float attack1LockTime = 0.55f;

    [Header("Detección")]
    public float attackActivationRange = 2.0f;
    public LayerMask playerLayer;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Boss1Health bossHealth;
    private Boss1Movement bossMovement;

    private float attack1CooldownTimer;
    private bool isAttacking;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        bossHealth = GetComponent<Boss1Health>();
        bossMovement = GetComponent<Boss1Movement>();
    }

    void Update()
    {
        if (player == null) return;
        if (bossHealth != null && bossHealth.isDead) return;

        attack1CooldownTimer -= Time.deltaTime;

        UpdateAttackPointDirection();

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackActivationRange &&
            attack1CooldownTimer <= 0f &&
            !isAttacking)
        {
            StartAttack1();
        }
    }

    void StartAttack1()
    {
        isAttacking = true;
        attack1CooldownTimer = attack1Cooldown;

        if (bossMovement != null)
        {
            bossMovement.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (animator != null)
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Attack1");
        }

        CancelInvoke(nameof(ApplyAttack1Damage));
        CancelInvoke(nameof(EndAttack1));

        Invoke(nameof(ApplyAttack1Damage), attack1DamageDelay);
        Invoke(nameof(EndAttack1), attack1LockTime);
    }

    void ApplyAttack1Damage()
    {
        if (attackPoint == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attack1Range,
            playerLayer
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth health = hit.GetComponentInParent<PlayerHealth>();

            if (health != null && !health.isDead)
            {
                health.TakeDamage(attack1Damage);
                Debug.Log("Boss Attack1 hizo daño: " + attack1Damage);
                return;
            }
        }
    }

    void EndAttack1()
    {
        isAttacking = false;

        if (bossMovement != null && bossHealth != null && !bossHealth.isDead)
        {
            bossMovement.enabled = true;
        }
    }

    void UpdateAttackPointDirection()
    {
        if (attackPoint == null || spriteRenderer == null) return;

        float direction = spriteRenderer.flipX ? -1f : 1f;

        attackPoint.localPosition = new Vector3(
            Mathf.Abs(attackPoint.localPosition.x) * direction,
            attackPoint.localPosition.y,
            0f
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(attackPoint.position, attack1Range);
    }
}