/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Legacy compatibility manager for old score-based scripts.
 */

using UnityEngine;

/// <summary>
/// Keeps older imported scripts compiling while the assignment uses inventory instead of score.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    /// <summary>
    /// Global access point for the active score manager instance.
    /// </summary>
    public static ScoreManager instance { get; private set; }

    /// <summary>
    /// Legacy event kept for old secret wall/button scripts.
    /// </summary>
    public System.Action SecretButtonEvent;

    /// <summary>
    /// Sets up the singleton reference and removes duplicate score managers.
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log($"ERROR! Duplicate ScoreManager found: {instance}");
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    /// <summary>
    /// Legacy method kept for old coin scripts. This game does not use score.
    /// </summary>
    /// <param name="newScore">Ignored score amount.</param>
    public void AddScore(int newScore)
    {
        Debug.Log($"Score ignored for this assignment: {newScore}");
    }

    /// <summary>
    /// Legacy method kept for old gem scripts. Energy cells should use GemScript directly.
    /// </summary>
    /// <param name="newScore">Ignored score amount.</param>
    public void AddGem(int newScore)
    {
        Debug.Log($"Gem score ignored for this assignment: {newScore}");
    }

    /// <summary>
    /// Legacy method kept for old UI and win-panel code.
    /// </summary>
    /// <returns>Always zero because score is not used.</returns>
    public int GetScore()
    {
        return 0;
    }

    /// <summary>
    /// Legacy method kept for old secret button scripts.
    /// </summary>
    /// <param name="buttonName">Ignored button name.</param>
    public void AddSecretButton(string buttonName)
    {
        Debug.Log($"Secret button ignored for this assignment: {buttonName}");
        SecretButtonEvent?.Invoke();
    }
}
