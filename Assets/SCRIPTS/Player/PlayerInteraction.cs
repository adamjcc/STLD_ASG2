/*
 * Author: Adam Clark
 * Date: 9 June 2026
 * Description: Handles player interactions with third-person proximity checks and menu input.
 */

using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player input for finding nearby interactable objects and interacting with them.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    /// <summary>
    /// Maximum distance the player can be from an interactable object before it stops being detected.
    /// </summary>
    [SerializeField] private float interactionRange = 2f;

    /// <summary>
    /// Height from the player's feet used as the centre of the interaction search.
    /// </summary>
    [SerializeField] private float interactionHeightOffset = 1f;

    /// <summary>
    /// Maximum angle from the camera forward direction before nearby objects stop being offered.
    /// </summary>
    [SerializeField] private float maxCameraAngle = 110f;

    /// <summary>
    /// Layers that the interaction raycast is allowed to hit.
    /// </summary>
    [SerializeField] private LayerMask raycastLayer;

    /// <summary>
    /// Current interactable object detected near the player.
    /// </summary>
    private IInteractible currentInteractible;

    /// <summary>
    /// Reused buffer for nearby collider checks to avoid creating garbage every frame.
    /// </summary>
    private readonly Collider[] nearbyColliders = new Collider[32];

    /// <summary>
    /// Checks every frame whether the player is looking at an interactable object.
    /// </summary>
    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameplayActive == false)
        {
            currentInteractible = null;
            UIManager.instance.SetInteractText(false);
            return;
        }

        FindNearestInteractible();
    }

    /// <summary>
    /// Finds the best nearby interactable for a third-person camera setup.
    /// </summary>
    private void FindNearestInteractible()
    {
        currentInteractible = GetBestInteractible();

        if (currentInteractible != null)
        {
            UIManager.instance.SetInteractText(true, currentInteractible.GetInteractText());
            return;
        }

        UIManager.instance.SetInteractText(false);
    }

    /// <summary>
    /// Scores nearby trigger/collider objects and returns the most natural interaction target.
    /// </summary>
    /// <returns>Best interactable in range, or null when none are nearby.</returns>
    private IInteractible GetBestInteractible()
    {
        Camera mainCamera = Camera.main;
        Vector3 searchOrigin = transform.position + Vector3.up * interactionHeightOffset;
        float effectiveRange = Mathf.Max(interactionRange, 0.1f);
        int layerMask = raycastLayer.value == 0 ? Physics.DefaultRaycastLayers : raycastLayer.value;
        int hitCount = Physics.OverlapSphereNonAlloc(searchOrigin, effectiveRange, nearbyColliders, layerMask, QueryTriggerInteraction.Collide);

        IInteractible bestInteractible = null;
        float bestScore = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider nearbyCollider = nearbyColliders[i];

            if (nearbyCollider == null || nearbyCollider.transform.IsChildOf(transform))
            {
                continue;
            }

            IInteractible interactible = GetInteractibleFromCollider(nearbyCollider);

            if (interactible == null)
            {
                continue;
            }

            Vector3 closestPoint = nearbyCollider.ClosestPoint(searchOrigin);
            float distance = Vector3.Distance(searchOrigin, closestPoint);

            if (distance > effectiveRange)
            {
                continue;
            }

            float score = distance;

            if (mainCamera != null)
            {
                Vector3 cameraTargetPoint = nearbyCollider.bounds.center;
                Vector3 cameraToTarget = cameraTargetPoint - mainCamera.transform.position;

                if (Vector3.Dot(mainCamera.transform.forward, cameraToTarget) <= 0f)
                {
                    continue;
                }

                float cameraAngle = Vector3.Angle(mainCamera.transform.forward, cameraToTarget);

                float effectiveMaxCameraAngle = Mathf.Max(maxCameraAngle, 110f);

                if (cameraAngle > effectiveMaxCameraAngle)
                {
                    continue;
                }

                score += cameraAngle * 0.02f;
            }

            if (score < bestScore)
            {
                bestScore = score;
                bestInteractible = interactible;
            }
        }

        return bestInteractible;
    }

    /// <summary>
    /// Gets an interactable script from a collider object or one of its parents.
    /// </summary>
    /// <param name="targetCollider">Collider that was found by the interaction search.</param>
    /// <returns>Interactable script if one exists.</returns>
    private IInteractible GetInteractibleFromCollider(Collider targetCollider)
    {
        if (targetCollider.TryGetComponent(out IInteractible interactible))
        {
            return interactible;
        }

        return targetCollider.GetComponentInParent<IInteractible>();
    }

    /// <summary>
    /// Closes an open door when the player leaves its trigger area.
    /// </summary>
    /// <param name="other">Collider that the player stopped overlapping.</param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out DoorScript doorScript))
        {
            doorScript.CloseDoor();
        }
    }

    /// <summary>
    /// Input System callback for pressing the interact button.
    /// </summary>
    /// <param name="value">Input value passed by Unity's Input System.</param>
    private void OnInteract(InputValue value)
    {
        if (GameManager.instance != null && GameManager.instance.IsGameplayActive == false)
        {
            return;
        }

        currentInteractible?.Interact();
    }

    /// <summary>
    /// Input System callback for opening or closing the pause menu.
    /// </summary>
    /// <param name="value">Input value passed by Unity's Input System.</param>
    private void OnMenu(InputValue value)
    {
        GameManager.instance.TogglePause();
    }
}
