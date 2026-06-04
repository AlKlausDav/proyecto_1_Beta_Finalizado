using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Controles")]
    public KeyCode attackKey = KeyCode.F;

    [Header("Ataque 1")]
    public float attackDuration = 0.5f;
    public float attackDamage = 45f;

    [Header("Hitbox de ataque")]
    public Transform attackPoint;
    public float attackRange = 0.65f;
    public LayerMask enemyLayer;

    [Header("Dirección del ataque")]
    public float attackPointDistance = 0.45f;
    public float attackPointHeight = 0.05f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float lastFacingDirection = 1f;

    public bool IsAttacking { get; private set; }

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        UpdateFacingDirection();
        UpdateAttackPointPosition();
    }

    void Update()
    {
        UpdateFacingDirection();
        UpdateAttackPointPosition();

        if (Input.GetKeyDown(attackKey) && !IsAttacking)
        {
            Attack1();
        }
    }

    void UpdateFacingDirection()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput > 0.01f)
        {
            lastFacingDirection = 1f;
        }
        else if (horizontalInput < -0.01f)
        {
            lastFacingDirection = -1f;
        }
        else if (spriteRenderer != null)
        {
            lastFacingDirection = spriteRenderer.flipX ? -1f : 1f;
        }
    }

    void Attack1()
    {
        IsAttacking = true;

        UpdateAttackPointPosition();

        if (animator != null)
        {
            animator.SetBool("isAttacking", true);
            animator.SetTrigger("Attack1");
        }

        DealDamage();

        CancelInvoke(nameof(EndAttack));
        Invoke(nameof(EndAttack), attackDuration);
    }

    void DealDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] hitTargets = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayer
        );

        foreach (Collider2D target in hitTargets)
        {
            EnemyHealth enemyHealth = target.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                continue;
            }

            Boss1Health bossHealth = target.GetComponentInParent<Boss1Health>();

            if (bossHealth != null)
            {
                bossHealth.TakeDamage(attackDamage);
            }
        }
    }

    void UpdateAttackPointPosition()
    {
        if (attackPoint == null) return;

        attackPoint.localPosition = new Vector3(
            attackPointDistance * lastFacingDirection,
            attackPointHeight,
            0f
        );
    }

    void EndAttack()
    {
        IsAttacking = false;

        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
        }
    }

    private void OnDisable()
    {
        CancelInvoke();

        IsAttacking = false;

        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}