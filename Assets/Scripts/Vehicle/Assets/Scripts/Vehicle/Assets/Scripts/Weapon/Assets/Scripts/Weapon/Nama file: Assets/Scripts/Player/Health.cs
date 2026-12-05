// Unity 2022+, C#, Health system
// Attach ke Player dan NPC

using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthBar;
    public bool isPlayer = false;

    [Header("Wanted")]
    public WantedSystem wantedSystem;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
            healthBar.maxValue = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.value = currentHealth;

        if (isPlayer && wantedSystem != null)
            wantedSystem.AddWanted(1);

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (healthBar != null)
            healthBar.value = currentHealth;
    }

    void Die()
    {
        if (isPlayer)
        {
            // respawn player
            GameManager.Instance?.RespawnPlayer();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
