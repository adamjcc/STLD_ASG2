/*
 * Author: Adam Clark
 * Date: 5 July 2026
 * Description: Reveals the return bridge after all three energy cells are collected.
 */

using UnityEngine;

/// <summary>
/// Reveals the bridge once the inventory reports that all energy cells have been collected.
/// </summary>
public class BridgeScript : MonoBehaviour
{
    /// <summary>
    /// Bridge object to reveal. If empty, this script uses its own GameObject.
    /// </summary>
    [SerializeField] private GameObject bridgeVisual;

    /// <summary>
    /// Whether the bridge should start hidden.
    /// </summary>
    [SerializeField] private bool startsHidden = true;

    /// <summary>
    /// Whether this bridge is currently revealed.
    /// </summary>
    private bool isRevealed = false;

    /// <summary>
    /// Resolves the bridge object and subscribes to inventory progress.
    /// </summary>
    private void Start()
    {
        if (bridgeVisual == null)
        {
            bridgeVisual = gameObject;
        }

        if (InventoryManager.instance != null)
        {
            InventoryManager.instance.AllEnergyCellsCollected += RevealBridge;

            if (InventoryManager.instance.HasAllEnergyCells())
            {
                RevealBridge();
            }
        }

        if (startsHidden && isRevealed == false)
        {
            SetBridgeVisible(false);
        }
    }

    /// <summary>
    /// Unsubscribes from inventory events before destruction.
    /// </summary>
    private void OnDestroy()
    {
        if (InventoryManager.instance != null)
        {
            InventoryManager.instance.AllEnergyCellsCollected -= RevealBridge;
        }
    }

    /// <summary>
    /// Makes the bridge visible and usable.
    /// </summary>
    private void RevealBridge()
    {
        isRevealed = true;
        SetBridgeVisible(true);
    }

    /// <summary>
    /// Shows or hides bridge renderers and colliders without disabling this script object.
    /// </summary>
    /// <param name="isVisible">Whether the bridge should be visible and usable.</param>
    private void SetBridgeVisible(bool isVisible)
    {
        if (bridgeVisual == null)
        {
            return;
        }

        if (bridgeVisual != gameObject)
        {
            bridgeVisual.SetActive(isVisible);
            return;
        }

        foreach (Renderer bridgeRenderer in bridgeVisual.GetComponentsInChildren<Renderer>(true))
        {
            bridgeRenderer.enabled = isVisible;
        }

        foreach (Collider bridgeCollider in bridgeVisual.GetComponentsInChildren<Collider>(true))
        {
            bridgeCollider.enabled = isVisible;
        }
    }
}
