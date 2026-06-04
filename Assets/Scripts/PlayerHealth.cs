using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 525f;
    public float currentHealth;

    [Header("Estado")]
    public bool isDead;

    [Header("Animación")]
    public Animator playerAnimator;

    private PlayerMovement movement;
    private PlayerCombat combat;
    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private GameOverManager gameOverManager;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        if (playerAnimator == null)
        {
            playerAnimator = GetComponentInChildren<Animator>();
        }

        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        gameOverManager = Object.FindFirstObjectByType<GameOverManager>();

        Debug.Log("Vida inicial: " + currentHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        Debug.Log("Vida actual: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        PlayHurtAnimation();
    }

    public void Heal(float healAmount)
    {
        if (isDead) return;

        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        Debug.Log("Vida actual: " + currentHealth);
    }

    public void KillPlayer()
    {
        if (isDead) return;

        currentHealth = 0f;
        Die();
    }

    void PlayHurtAnimation()
    {
        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("Attack1");
            playerAnimator.ResetTrigger("Die");
            playerAnimator.SetTrigger("Hurt");
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0f;

        Debug.Log("Player muerto");

        if (combat != null)
        {
            combat.CancelInvoke();
            combat.enabled = false;
        }

        if (movement != null)
        {
            movement.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
        }

        if (playerCollider != null)
        {
            playerCollider.enabled = false;
        }

        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("Hurt");
            playerAnimator.ResetTrigger("Attack1");

            playerAnimator.SetBool("isWalking", false);
            playerAnimator.SetBool("isRunning", false);
            playerAnimator.SetBool("isJumping", false);
            playerAnimator.SetBool("isFalling", false);
            playerAnimator.SetBool("isDashing", false);
            playerAnimator.SetBool("isAttacking", false);

            playerAnimator.SetTrigger("Die");
        }

        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
    }
}