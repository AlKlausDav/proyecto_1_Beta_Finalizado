using UnityEngine;

public class Boss1Health : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 1200f;
    public float currentHealth;

    [Header("Estado")]
    public bool isDead;

    [Header("Animación")]
    public float hurtDuration = 0.25f;

    [Header("Muerte")]
    public bool destroyOnDeath = false;
    public float destroyDelay = 2f;

    private Animator animator;
    private Collider2D bossCollider;
    private Rigidbody2D rb;
    private Boss1Movement movement;
    private Boss1Sound bossSound;

    private bool isHurt;

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        animator = GetComponentInChildren<Animator>();
        bossCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<Boss1Movement>();
        bossSound = GetComponent<Boss1Sound>();

        Debug.Log("Vida Boss: " + currentHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        Debug.Log("Vida Boss actual: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        PlayHurtAnimation();
    }

    void PlayHurtAnimation()
    {
        if (isHurt) return;

        isHurt = true;

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.SetTrigger("Hurt");
        }

        if (movement != null)
        {
            movement.enabled = false;
        }

        CancelInvoke(nameof(EndHurt));
        Invoke(nameof(EndHurt), hurtDuration);
    }

    void EndHurt()
    {
        isHurt = false;

        if (!isDead && movement != null)
        {
            movement.enabled = true;
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0f;

        Debug.Log("Boss derrotado");

        CancelInvoke();

        if (movement != null)
        {
            movement.enabled = false;
        }

        if (bossSound != null)
        {
            bossSound.enabled = false;
        }

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (bossCollider != null)
        {
            bossCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.ResetTrigger("Hurt");
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            animator.SetTrigger("Die");
        }

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}