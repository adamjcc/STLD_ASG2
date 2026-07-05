/*
 * Author: Adam Clark
 * Date: 5 July 2026
 * Description: Installs one energy cell into a spaceship casing and triggers the win after all casings are filled.
 */

using UnityEngine;

/// <summary>
/// Handles placing a specific energy cell into one spaceship casing.
/// </summary>
public class EnergyCasingScript : MonoBehaviour, IInteractible
{
    /// <summary>
    /// Name of the required energy cell for this casing.
    /// </summary>
    [SerializeField] private string requiredEnergyCellName = "EnergyCell1";

    /// <summary>
    /// Visual energy cell object shown after this casing is filled.
    /// </summary>
    [SerializeField] private GameObject installedEnergyCellVisual;

    /// <summary>
    /// Total number of casings needed to win.
    /// </summary>
    [SerializeField] private int totalCasingsRequired = 3;

    /// <summary>
    /// Whether this casing has already received its energy cell.
    /// </summary>
    private bool isFilled = false;

    /// <summary>
    /// Audio source used when an energy cell is installed.
    /// </summary>
    private AudioSource audioSource;

    /// <summary>
    /// Hides the installed energy cell visual until the casing is filled.
    /// </summary>
    private void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>(true);

        if (installedEnergyCellVisual != null)
        {
            installedEnergyCellVisual.SetActive(false);
        }
    }

    /// <summary>
    /// Gets the interaction prompt shown when the player looks at the casing.
    /// </summary>
    /// <returns>Casing interaction text.</returns>
    public string GetInteractText()
    {
        if (isFilled)
        {
            return "Energy cell installed";
        }

        return $"E to install {GetDisplayName(requiredEnergyCellName)}";
    }

    /// <summary>
    /// Installs the required energy cell if the player has it.
    /// </summary>
    public void Interact()
    {
        if (isFilled)
        {
            UIManager.instance.SetPromptText(true, "This casing is already powered.");
            return;
        }

        if (InventoryManager.instance.HasItem(requiredEnergyCellName) == false)
        {
            UIManager.instance.SetPromptText(true, $"{GetDisplayName(requiredEnergyCellName)} required.");
            return;
        }

        InventoryManager.instance.RemoveItem(requiredEnergyCellName);
        isFilled = true;

        if (installedEnergyCellVisual != null)
        {
            installedEnergyCellVisual.SetActive(true);
        }

        if (audioSource != null)
        {
            audioSource.Play();
        }

        UIManager.instance.SetPromptText(true, $"{GetDisplayName(requiredEnergyCellName)} installed.");

        if (GetFilledCasingCount() >= totalCasingsRequired)
        {
            GameManager.instance.SetGameWin();
        }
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

    /// <summary>
    /// Counts filled casings in the current scene.
    /// </summary>
    /// <returns>Number of casings that have received their energy cell.</returns>
    private int GetFilledCasingCount()
    {
        int count = 0;
        EnergyCasingScript[] casings = FindObjectsByType<EnergyCasingScript>(FindObjectsSortMode.None);

        foreach (EnergyCasingScript casing in casings)
        {
            if (casing.isFilled)
            {
                count++;
            }
        }

        return count;
    }
}
