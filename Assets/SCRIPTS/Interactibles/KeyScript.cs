/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Adds Key_Cave or Key_House to the player inventory.
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Handles collecting a key, adding it to inventory, and showing pickup feedback.
/// </summary>
public class KeyScript : MonoBehaviour, IInteractible
{
    /// <summary>
    /// Delay before fully disabling the key so its pickup audio can finish playing.
    /// </summary>
    [SerializeField] private float delayTime = 2f;

    /// <summary>
    /// Optional override if the GameObject name is not the exact inventory item name.
    /// </summary>
    [SerializeField] private string itemNameOverride = "";

    /// <summary>
    /// Audio source used to play the key pickup sound.
    /// </summary>
    private AudioSource audioSource;

    /// <summary>
    /// Name used to identify this key in the inventory.
    /// </summary>
    private string keyName;

    /// <summary>
    /// Whether this key has already been collected.
    /// </summary>
    private bool isCollected = false;

    /// <summary>
    /// Stores the inventory name and caches the audio source when gameplay starts.
    /// </summary>
    private void Start()
    {
        keyName = string.IsNullOrWhiteSpace(itemNameOverride) ? gameObject.name : itemNameOverride;
        audioSource = GetComponentInChildren<AudioSource>(true);
    }

    /// <summary>
    /// Gets the interaction prompt shown when the player looks at the key.
    /// </summary>
    /// <returns>Key pickup interaction text.</returns>
    public string GetInteractText()
    {
        return $"E to pick up {GetDisplayName(keyName)}";
    }

    /// <summary>
    /// Plays pickup feedback, hides the key, adds it to inventory, and starts delayed deactivation.
    /// </summary>
    public void Interact()
    {
        if (isCollected)
        {
            return;
        }

        isCollected = true;

        if (audioSource != null)
        {
            audioSource.Play();
        }

        SetVisualsAndCollidersEnabled(false);
        InventoryManager.instance.AddItem(keyName);
        UIManager.instance.SetPromptText(true, $"Picked up {GetDisplayName(keyName)}.");

        StartCoroutine(DelaySequence());
    }

    /// <summary>
    /// Hides or shows all visible/collidable child parts of the key.
    /// </summary>
    /// <param name="isEnabled">Whether visuals and colliders should be enabled.</param>
    private void SetVisualsAndCollidersEnabled(bool isEnabled)
    {
        foreach (Renderer keyRenderer in GetComponentsInChildren<Renderer>())
        {
            keyRenderer.enabled = isEnabled;
        }

        foreach (Collider keyCollider in GetComponentsInChildren<Collider>())
        {
            keyCollider.enabled = isEnabled;
        }
    }

    /// <summary>
    /// Waits before disabling the key so its audio source is not cut off immediately.
    /// </summary>
    /// <returns>Coroutine delay instruction.</returns>
    private IEnumerator DelaySequence()
    {
        yield return new WaitForSeconds(delayTime);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Converts key object names into clean player-facing names.
    /// </summary>
    /// <param name="itemName">Raw inventory item name.</param>
    /// <returns>Readable key name.</returns>
    private string GetDisplayName(string itemName)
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
