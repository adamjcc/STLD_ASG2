/*
 * Author: Adam Clark
 * Date: 5 July 2026
 * Description: Shows a one-time story prompt when the player enters a named message trigger.
 */

using UnityEngine;

/// <summary>
/// Shows a temporary story message once when the player enters this trigger.
/// </summary>
public class MessageTriggerScript : MonoBehaviour
{
    /// <summary>
    /// Optional message override. If empty, a message is chosen from the GameObject name.
    /// </summary>
    [SerializeField] private string messageOverride = "";

    /// <summary>
    /// How long the story message stays on screen.
    /// </summary>
    [SerializeField] private float messageDuration = 5f;

    /// <summary>
    /// Tracks whether this message has already been shown.
    /// </summary>
    private bool hasShownMessage = false;

    /// <summary>
    /// Ensures the collider is ready to work as a message trigger.
    /// </summary>
    private void Awake()
    {
        Collider triggerCollider = GetComponent<Collider>();

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    /// <summary>
    /// Shows the message when the player enters this trigger for the first time.
    /// </summary>
    /// <param name="other">Collider that entered the trigger.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (hasShownMessage || IsPlayer(other) == false)
        {
            return;
        }

        hasShownMessage = true;

        if (UIManager.instance != null)
        {
            UIManager.instance.SetPromptText(true, GetMessage(), messageDuration);
        }

        Collider triggerCollider = GetComponent<Collider>();

        if (triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }
    }

    /// <summary>
    /// Checks whether the entered collider belongs to the player.
    /// </summary>
    /// <param name="other">Collider to check.</param>
    /// <returns>True when the collider is part of the player.</returns>
    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<PlayerHealth>() != null
            || other.GetComponentInParent<PlayerInteraction>() != null;
    }

    /// <summary>
    /// Gets the story message for this trigger.
    /// </summary>
    /// <returns>Message to show on screen.</returns>
    private string GetMessage()
    {
        if (string.IsNullOrWhiteSpace(messageOverride) == false)
        {
            return messageOverride;
        }

        string lowerName = gameObject.name.ToLowerInvariant();

        if (lowerName.Contains("discoveringhouse"))
        {
            return "Oh, that looks like an abandoned alien base.\nMaybe it has something I need to fix my ship.";
        }

        if (lowerName.Contains("discoveringcave"))
        {
            return "A cave entrance...\nThere might be a missing energy cell hidden somewhere inside.";
        }

        if (lowerName.Contains("goblinsincave"))
        {
            return "Looks like I have company.\nI should try avoiding these goblins.";
        }

        if (lowerName.Contains("seeinglastenergycellongreentree"))
        {
            return "There it is, the last energy orb on that tall green tree!\nI need to climb carefully and reach it.";
        }

        if (lowerName.Contains("bridge"))
        {
            return "A bridge is nearby.\nIt might become useful once the ship has enough power.";
        }

        if (lowerName.Contains("lava"))
        {
            return "This area looks dangerous.\nI should watch my steps and avoid the glowing ground.";
        }

        if (lowerName.Contains("river") || lowerName.Contains("water"))
        {
            return "The water looks unsafe.\nI should stay out unless I want to lose health.";
        }

        return "This place feels important.\nI should look around and see what I can find.";
    }
}
