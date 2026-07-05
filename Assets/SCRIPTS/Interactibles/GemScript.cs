/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Collects EnergyCell1, EnergyCell2, or EnergyCell3 into the inventory.
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Handles energy cell collection and inventory feedback.
/// </summary>
public class GemScript : MonoBehaviour, IInteractible
{
    /// <summary>
    /// Delay before fully disabling the energy cell so pickup audio can finish.
    /// </summary>
    [SerializeField] private float delayTime = 2f;

    /// <summary>
    /// Optional override if the GameObject name is not EnergyCell1, EnergyCell2, or EnergyCell3.
    /// </summary>
    [SerializeField] private string itemNameOverride = "";

    /// <summary>
    /// Audio source used to play the pickup sound.
    /// </summary>
    private AudioSource audioSource;

    /// <summary>
    /// Inventory item name for this energy cell.
    /// </summary>
    private string energyCellName;

    /// <summary>
    /// Whether this cell has already been collected.
    /// </summary>
    private bool isCollected = false;

    /// <summary>
    /// Stores the inventory item name and caches audio.
    /// </summary>
    private void Start()
    {
        energyCellName = string.IsNullOrWhiteSpace(itemNameOverride) ? gameObject.name : itemNameOverride;
        audioSource = GetComponentInChildren<AudioSource>(true);
    }

    /// <summary>
    /// Gets the interaction prompt shown when the player looks at the energy cell.
    /// </summary>
    /// <returns>Energy cell pickup interaction text.</returns>
    public string GetInteractText()
    {
        return $"E to collect {GetDisplayName(energyCellName)}";
    }

    /// <summary>
    /// Plays pickup feedback, hides the cell, and adds it to the inventory.
    /// </summary>
    public void Interact()
    {
        if (isCollected)
        {
            return;
        }

        if (InventoryManager.instance.IsEnergyCell(energyCellName) == false)
        {
            Debug.LogWarning($"Energy cell has unexpected name: {energyCellName}");
        }

        isCollected = true;

        if (audioSource != null)
        {
            audioSource.Play();
        }

        SetVisualsAndCollidersEnabled(false);
        InventoryManager.instance.AddItem(energyCellName);
        UIManager.instance.SetPromptText(true, GetCollectionStoryMessage(), 5f);

        StartCoroutine(DelaySequence());
    }

    /// <summary>
    /// Gets story feedback based on how many energy cells the player has collected.
    /// </summary>
    /// <returns>Temporary story prompt for this pickup.</returns>
    private string GetCollectionStoryMessage()
    {
        int collectedCount = InventoryManager.instance.GetEnergyCellCount();

        if (collectedCount >= 3)
        {
            return "I found all 3 energy cells!\nTime to go home, and looks like a bridge appeared near the coast.";
        }

        if (collectedCount == 2)
        {
            return "Second energy cell secured.\nOnly 1 more left. I wonder what is waiting up ahead...";
        }

        if (collectedCount == 1)
        {
            return "Wow, I found the first energy cell!\n2 more to go before I can leave this planet.";
        }

        return $"Collected {GetDisplayName(energyCellName)}.";
    }

    /// <summary>
    /// Hides or shows all visible/collidable child parts of the energy cell.
    /// </summary>
    /// <param name="isEnabled">Whether visuals and colliders should be enabled.</param>
    private void SetVisualsAndCollidersEnabled(bool isEnabled)
    {
        foreach (Renderer cellRenderer in GetComponentsInChildren<Renderer>())
        {
            cellRenderer.enabled = isEnabled;
        }

        foreach (Collider cellCollider in GetComponentsInChildren<Collider>())
        {
            cellCollider.enabled = isEnabled;
        }
    }

    /// <summary>
    /// Waits before disabling the energy cell so audio is not cut off immediately.
    /// </summary>
    /// <returns>Coroutine delay instruction.</returns>
    private IEnumerator DelaySequence()
    {
        yield return new WaitForSeconds(delayTime);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Converts energy cell names into clean player-facing names.
    /// </summary>
    /// <param name="itemName">Raw inventory item name.</param>
    /// <returns>Readable energy cell name.</returns>
    private string GetDisplayName(string itemName)
    {
        switch (itemName)
        {
            case "EnergyCell1":
                return "Energy Cell 1";
            case "EnergyCell2":
                return "Energy Cell 2";
            case "EnergyCell3":
                return "Energy Cell 3";
            default:
                return itemName;
        }
    }
}
