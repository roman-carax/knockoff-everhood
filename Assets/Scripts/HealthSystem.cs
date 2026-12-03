using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Values")]
    [Tooltip("Max health (full bar).")]
    public float maxHealth = 100f;
    [Tooltip("How much health each obstacle hit removes.")]
    public float damagePerHit = 25f;
    [Tooltip("Health regenerated per second when not recently hit.")]
    public float regenPerSecond = 12f;
    [Tooltip("Delay (seconds) after a hit before regen starts.")]
    public float regenDelay = 1.2f;

    [Header("References")]
    [Tooltip("The Image (Filled type) that shows current health.")]
    public Image healthFill;
    [Tooltip("The GameOverScreen to trigger at zero health.")]
    public GameOverScreen gameOverScreen;

    private float currentHealth;
    private float timeSinceHit = 999f;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();
    }

    void Update()
    {
        if (isDead) return;

        timeSinceHit += Time.deltaTime;

        // Regenerate only after the delay since the last hit.
        if (timeSinceHit >= regenDelay && currentHealth < maxHealth)
        {
            currentHealth += regenPerSecond * Time.deltaTime;
            if (currentHealth > maxHealth) currentHealth = maxHealth;
            UpdateBar();
        }
    }

    public void TakeDamage()

    {
        Debug.Log("TakeDamage called! Health before: " + currentHealth);
        if (isDead) return;

        currentHealth -= damagePerHit;
        timeSinceHit = 0f;            // reset regen delay
        UpdateBar();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }

    void UpdateBar()
    {
        if (healthFill != null)
            healthFill.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        isDead = true;
        UpdateBar();
        Debug.Log("Game Over!");
        if (gameOverScreen != null)
            gameOverScreen.Show();
    }
}