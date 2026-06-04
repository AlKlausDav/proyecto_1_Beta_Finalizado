using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerHealth playerHealth;
    public Image healthFill;

    private RectTransform fillRect;
    private float originalWidth;

    void Start()
    {
        if (healthFill != null)
        {
            fillRect = healthFill.rectTransform;
            originalWidth = fillRect.sizeDelta.x;
        }

        UpdateHealthBar();
    }

    void Update()
    {
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (playerHealth == null || healthFill == null || fillRect == null)
        {
            return;
        }

        float healthPercent = playerHealth.currentHealth / playerHealth.maxHealth;
        healthPercent = Mathf.Clamp01(healthPercent);

        Vector2 newSize = fillRect.sizeDelta;
        newSize.x = originalWidth * healthPercent;
        fillRect.sizeDelta = newSize;
    }
}