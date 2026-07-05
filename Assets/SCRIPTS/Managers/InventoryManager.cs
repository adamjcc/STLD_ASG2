/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Stores player keys and energy cells, then updates the inventory UI.
 */

using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores collected keys and energy cells for the current play session.
/// </summary>
public class InventoryManager : MonoBehaviour
{
    /// <summary>
    /// Global access point for the active inventory manager instance.
    /// </summary>
    public static InventoryManager instance { get; private set; }

    /// <summary>
    /// Fired when the player has collected every required energy cell.
    /// </summary>
    public event Action AllEnergyCellsCollected;

    /// <summary>
    /// Names of all currently held inventory items.
    /// </summary>
    private readonly List<string> inventoryList = new List<string>();

    /// <summary>
    /// The exact energy cell object names expected in the game.
    /// </summary>
    private readonly string[] requiredEnergyCells =
    {
        "EnergyCell1",
        "EnergyCell2",
        "EnergyCell3"
    };

    /// <summary>
    /// Sets up the singleton reference and removes duplicate inventory managers.
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log($"ERROR! Duplicate InventoryManager found: {instance}");
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    /// <summary>
    /// Sends the empty inventory to the UI when gameplay starts.
    /// </summary>
    private void Start()
    {
        RefreshInventoryUI();
    }

    /// <summary>
    /// Checks whether the player has a named item.
    /// </summary>
    /// <param name="itemName">Name of the key or energy cell to check.</param>
    /// <returns>True if the item is currently in the inventory.</returns>
    public bool HasItem(string itemName)
    {
        return string.IsNullOrWhiteSpace(itemName) == false
            && inventoryList.Contains(itemName);
    }

    /// <summary>
    /// Adds a named item to the inventory if it is not already held.
    /// </summary>
    /// <param name="itemName">Name of the key or energy cell to add.</param>
    public void AddItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
        {
            Debug.LogWarning("InventoryManager tried to add an empty item name.");
            return;
        }

        if (inventoryList.Contains(itemName))
        {
            return;
        }

        inventoryList.Add(itemName);
        RefreshInventoryUI();

        if (IsEnergyCell(itemName) && HasAllEnergyCells())
        {
            AllEnergyCellsCollected?.Invoke();
            UIManager.instance.SetPromptText(true, "All energy cells collected. The bridge has appeared.");
        }
    }

    /// <summary>
    /// Removes a named item from the inventory if it exists.
    /// </summary>
    /// <param name="itemName">Name of the key or energy cell to remove.</param>
    /// <returns>True if the item was removed.</returns>
    public bool RemoveItem(string itemName)
    {
        if (HasItem(itemName) == false)
        {
            Debug.LogWarning($"InventoryManager could not remove missing item: {itemName}");
            return false;
        }

        inventoryList.Remove(itemName);
        RefreshInventoryUI();
        return true;
    }

    /// <summary>
    /// Checks whether the item name is one of the three energy cells.
    /// </summary>
    /// <param name="itemName">Item name to check.</param>
    /// <returns>True if the item is an energy cell.</returns>
    public bool IsEnergyCell(string itemName)
    {
        foreach (string energyCellName in requiredEnergyCells)
        {
            if (itemName == energyCellName)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Counts how many required energy cells the player currently has.
    /// </summary>
    /// <returns>Number of collected energy cells.</returns>
    public int GetEnergyCellCount()
    {
        int count = 0;

        foreach (string energyCellName in requiredEnergyCells)
        {
            if (HasItem(energyCellName))
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Checks whether the player has every required energy cell.
    /// </summary>
    /// <returns>True if all energy cells are in the inventory.</returns>
    public bool HasAllEnergyCells()
    {
        return GetEnergyCellCount() == requiredEnergyCells.Length;
    }

    /// <summary>
    /// Sends the current inventory list to the UI.
    /// </summary>
    private void RefreshInventoryUI()
    {
        UIManager.instance.SetInventoryText(inventoryList);
    }
}
