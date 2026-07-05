/*
 * Author: Adam Clark
 * Date: 5 July 2026
 * Description: Slowly damages the player while they stay inside a water trigger.
 */

using UnityEngine;

/// <summary>
/// Applies continuous damage while the player remains inside a water trigger collider.
/// </summary>
public class WaterDamageScript : MonoBehaviour
{
    /// <summary>
    /// Damage applied each second while the player stays in the water.
    /// </summary>
    [SerializeField] private float damagePerSecond = 10f;

    /// <summary>
    /// Warning shown while the player remains in the water.
    /// </summary>
    [SerializeField] private string waterPromptMessage = "Toxic water! Get out of there!";

    /// <summary>
    /// Applies slow water damage while the player is inside the trigger.
    /// </summary>
    /// <param name="other">Collider currently inside the water trigger.</param>
    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.HealthLoss(damagePerSecond * Time.deltaTime);
            UIManager.instance.SetPromptText(true, waterPromptMessage);
        }
    }

    /// <summary>
    /// Clears the water warning after the player leaves the trigger.
    /// </summary>
    /// <param name="other">Collider that exited the water trigger.</param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerHealth>(out _))
        {
            UIManager.instance.SetPromptText(false);
        }
    }
}
