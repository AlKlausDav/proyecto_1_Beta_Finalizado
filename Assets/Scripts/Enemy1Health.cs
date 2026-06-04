using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 350f;
    public float currentHealth;

    [Header("Estado")]
    public bool isDead;

    [Header("Animación")]
    public float hurtDuration = 0.45f;
    public float destroyDelay = 1.2f;

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D enemyCollider;
    private Enemy1Attack enemyAttack;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        enemyAttack = GetComponent<Enemy1Attack>();

        Debug.Log("Vida inicial enemigo: " + currentHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        Debug.Log("Vida enemigo: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        PlayHurtAnimation();
    }

    void PlayHurtAnimation()
    {
        if (enemyAttack != null)
        {
            enemyAttack.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
            animator.ResetTrigger("Die");
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Hurt");
        }

        CancelInvoke(nameof(EnableEnemyAttack));
        Invoke(nameof(EnableEnemyAttack), hurtDuration);
    }

    void EnableEnemyAttack()
    {
        if (isDead) return;

        if (enemyAttack != null)
        {
            enemyAttack.enabled = true;
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0f;

        Debug.Log("Enemy muerto");

        CancelInvoke();

        if (enemyAttack != null)
        {
            enemyAttack.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
        }

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Die");
        }

        Destroy(gameObject, destroyDelay);
    }
}