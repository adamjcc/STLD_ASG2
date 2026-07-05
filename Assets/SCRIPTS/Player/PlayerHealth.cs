/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Stores player health and shows a game over screen when health reaches zero.
 */

using UnityEngine;

/// <summary>
/// Stores player health, updates health UI, and ends the game when health reaches zero.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    /// <summary>
    /// Highest health value the player can normally have.
    /// </summary>
    [SerializeField] private float maxHealth = 100f;

    /// <summary>
    /// Player's current health value during gameplay.
    /// </summary>
    [SerializeField] private float currentHealth = 100f;

    /// <summary>
    /// Prevents repeated lose-screen calls after health has reached zero.
    /// </summary>
    private bool isDefeated = false;

    /// <summary>
    /// Saves the spawn position and initialises health UI.
    /// </summary>
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    /// <summary>
    /// Reduces player health and shows the lose panel when health reaches zero.
    /// </summary>
    /// <param name="amount">Amount of health to subtract.</param>
    public void HealthLoss(float amount)
    {
        if (amount <= 0f || isDefeated)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthUI();

        if (currentHealth <= 0f)
        {
            TriggerGameLose();
        }
    }

    /// <summary>
    /// Increases player health without allowing it to exceed maximum health.
    /// </summary>
    /// <param name="amount">Amount of health to restore.</param>
    public void HealthGain(float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        UpdateHealthUI();
    }

    /// <summary>
    /// Sets the player's current health directly and updates the health UI.
    /// </summary>
    /// <param name="amount">New health value to assign.</param>
    public void SetHealth(float amount)
    {
        currentHealth = Mathf.Clamp(amount, 0f, maxHealth);
        isDefeated = currentHealth <= 0f;
        UpdateHealthUI();
    }

    /// <summary>
    /// Shows the game over panel and freezes gameplay.
    /// </summary>
    private void TriggerGameLose()
    {
        isDefeated = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.SetGameLose();
        }
    }

    /// <summary>
    /// Sends the current health values to the UI manager.
    /// </summary>
    private void UpdateHealthUI()
    {
        UIManager.instance.SetHealthText((int)currentHealth, (int)maxHealth);
    }
}
