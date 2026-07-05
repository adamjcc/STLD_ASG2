/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Unlocks and removes the cave boulder or house door using inventory keys.
 */

using UnityEngine;

/// <summary>
/// Controls locked solid-object doors that disappear after the correct key is used.
/// </summary>
public class DoorScript : MonoBehaviour, IInteractible
{
    /// <summary>
    /// Visual object shown when the door is locked.
    /// </summary>
    [SerializeField] private GameObject lockVisual;

    /// <summary>
    /// Whether this object starts locked.
    /// </summary>
    [SerializeField] private bool isLocked = true;

    /// <summary>
    /// Exact inventory item required to unlock this object.
    /// </summary>
    [SerializeField] private string keyRequiredName = "";

    /// <summary>
    /// Player-facing object name used in prompts.
    /// </summary>
    [SerializeField] private string interactDisplayName = "";

    /// <summary>
    /// Audio source used when the solid door is unlocked.
    /// </summary>
    private AudioSource audioSource;

    /// <summary>
    /// Applies name defaults and configures lock visuals.
    /// </summary>
    private void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>(true);
        ApplyDefaultsFromObjectName();

        if (lockVisual != null)
        {
            lockVisual.SetActive(isLocked);
        }
    }

    /// <summary>
    /// Gets the correct interaction prompt based on lock state.
    /// </summary>
    /// <returns>Door interaction text.</returns>
    public string GetInteractText()
    {
        if (isLocked)
        {
            return $"E to unlock {interactDisplayName}";
        }

        return $"E to remove {interactDisplayName}";
    }

    /// <summary>
    /// Attempts to unlock the object if needed, then removes it.
    /// </summary>
    public void Interact()
    {
        if (isLocked && InventoryManager.instance.HasItem(keyRequiredName) == false)
        {
            UIManager.instance.SetPromptText(true, $"{interactDisplayName} locked. {GetKeyDisplayName(keyRequiredName)} required.");
            return;
        }

        UnlockAndRemove();
    }

    /// <summary>
    /// Kept for older player code paths; solid doors do not auto-close.
    /// </summary>
    public void CloseDoor()
    {
    }

    /// <summary>
    /// Consumes the key and removes the solid blocking object immediately.
    /// </summary>
    private void UnlockAndRemove()
    {
        if (isLocked)
        {
            InventoryManager.instance.RemoveItem(keyRequiredName);
            isLocked = false;
        }

        if (lockVisual != null)
        {
            lockVisual.SetActive(false);
        }

        PlayUnlockAudio();
        UIManager.instance.SetPromptText(true, $"{interactDisplayName} unlocked.");
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Plays the unlock audio without cutting it off when the door object disappears.
    /// </summary>
    private void PlayUnlockAudio()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(audioSource.clip, transform.position, audioSource.volume);
    }

    /// <summary>
    /// Uses known scene object names to fill missing inspector values.
    /// </summary>
    private void ApplyDefaultsFromObjectName()
    {
        if (gameObject.name == "Door_Locked1")
        {
            if (string.IsNullOrWhiteSpace(interactDisplayName))
            {
                interactDisplayName = "Boulder";
            }

            if (string.IsNullOrWhiteSpace(keyRequiredName))
            {
                keyRequiredName = "Key_Cave";
            }
        }
        else if (gameObject.name == "Door_Locked2")
        {
            if (string.IsNullOrWhiteSpace(interactDisplayName))
            {
                interactDisplayName = "Door";
            }

            if (string.IsNullOrWhiteSpace(keyRequiredName))
            {
                keyRequiredName = "Key_House";
            }
        }
        else if (string.IsNullOrWhiteSpace(interactDisplayName))
        {
            interactDisplayName = "Door";
        }
    }

    /// <summary>
    /// Converts key object names into clean player-facing names.
    /// </summary>
    /// <param name="itemName">Raw key item name.</param>
    /// <returns>Readable key name.</returns>
    private string GetKeyDisplayName(string itemName)
    {
        switch (itemName)
        {
            case "Key_Cave":
                return "Cave Key";
            case "Key_House":
                return "House Key";
            default:
                return itemName;
        }
    }
}
