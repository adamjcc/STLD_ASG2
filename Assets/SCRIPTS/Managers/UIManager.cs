/*
 * Author: Adam Clark
 * Date: 9 June 2026
 * Description: Controls start menu, pause menu, sub-panels, win panel, prompts, health, and inventory UI.
 */

using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Updates all game UI panels and player-facing text.
/// </summary>
public class UIManager : MonoBehaviour
{
    /// <summary>
    /// Global access point for the active UI manager instance.
    /// </summary>
    public static UIManager instance { get; private set; }

    [Header("Menu Panels")]
    [SerializeField] private GameObject GameStartPanel;
    [SerializeField] private GameObject HowToPlayPanel;
    [SerializeField] private GameObject OptionsPanel;
    [SerializeField] private GameObject CreditsPanel;
    [SerializeField] private GameObject MenuPanel;
    [SerializeField] private GameObject GameWinPanel;
    [SerializeField] private GameObject GameLosePanel;

    [Header("Gameplay Text")]
    [SerializeField] private TMP_Text InteractText;
    [SerializeField] private TMP_Text HealthText;
    [SerializeField] private TMP_Text PromptText;
    [SerializeField] private TMP_Text InventoryText;
    [SerializeField] private TMP_Text WinMessageText;

    [Header("Audio")]
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private TMP_Text BGMButtonText;

    [Header("Prompt Timing")]
    [SerializeField] private float defaultPromptDuration = 2.5f;

    /// <summary>
    /// Tracks whether background music should currently play.
    /// </summary>
    private bool isMusicOn = true;

    /// <summary>
    /// Current timer used to hide temporary feedback prompts.
    /// </summary>
    private Coroutine promptHideCoroutine;

    /// <summary>
    /// Sets up the singleton reference and removes duplicate UI managers.
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log($"ERROR! Duplicate UIManager found: {instance}");
            Destroy(gameObject);
            return;
        }

        instance = this;
        ResolveSceneReferences();
    }

    /// <summary>
    /// Hides all panels and clears gameplay text at startup.
    /// </summary>
    private void Start()
    {
        SetInteractText(false);
        SetPromptText(false);
        SetInventoryText(new List<string>());
        SetMusicEnabled(true);
        ShowStartMenu();
    }

    /// <summary>
    /// Shows only the game start menu.
    /// </summary>
    public void ShowStartMenu()
    {
        HideAllPanels();
        SetPanelVisible(GameStartPanel, true);
    }

    /// <summary>
    /// Shows normal gameplay UI with no menu panel active.
    /// </summary>
    public void ShowGameplayUI()
    {
        HideAllPanels();
    }

    /// <summary>
    /// Shows only the pause menu.
    /// </summary>
    public void ShowPauseMenu()
    {
        HideAllPanels();
        SetPanelVisible(MenuPanel, true);
    }

    /// <summary>
    /// Shows only the How To Play panel.
    /// </summary>
    public void ShowHowToPlayPanel()
    {
        HideAllPanels();
        SetPanelVisible(HowToPlayPanel, true);
    }

    /// <summary>
    /// Shows only the Options panel.
    /// </summary>
    public void ShowOptionsPanel()
    {
        HideAllPanels();
        SetPanelVisible(OptionsPanel, true);
        RefreshMusicButtonText();
    }

    /// <summary>
    /// Shows only the Credits panel.
    /// </summary>
    public void ShowCreditsPanel()
    {
        HideAllPanels();
        SetPanelVisible(CreditsPanel, true);
    }

    /// <summary>
    /// Shows the win panel after the ship is repaired.
    /// </summary>
    public void ShowWinPanel()
    {
        HideAllPanels();
        SetPanelVisible(GameWinPanel, true);

        if (WinMessageText != null)
        {
            WinMessageText.text = "Spaceship restored. You escaped!";
        }
    }

    /// <summary>
    /// Shows the lose panel after the player runs out of health.
    /// </summary>
    public void ShowLosePanel()
    {
        HideAllPanels();
        SetPanelVisible(GameLosePanel, true);
    }

    /// <summary>
    /// Toggles background music on or off from the options menu.
    /// </summary>
    public void ToggleMusic()
    {
        SetMusicEnabled(isMusicOn == false);
    }

    /// <summary>
    /// Sets background music state and updates the options button label.
    /// </summary>
    /// <param name="isOn">True when music should play.</param>
    public void SetMusicEnabled(bool isOn)
    {
        isMusicOn = isOn;

        if (bgmAudioSource != null)
        {
            if (isMusicOn)
            {
                if (bgmAudioSource.isPlaying == false)
                {
                    bgmAudioSource.Play();
                }
            }
            else
            {
                bgmAudioSource.Stop();
            }
        }

        RefreshMusicButtonText();
    }

    /// <summary>
    /// Shows or hides the interaction prompt.
    /// </summary>
    /// <param name="isVisible">Whether the prompt should be visible.</param>
    /// <param name="interactMessage">Message to show when visible.</param>
    public void SetInteractText(bool isVisible, string interactMessage = "")
    {
        if (InteractText == null)
        {
            return;
        }

        InteractText.enabled = isVisible;
        InteractText.text = interactMessage;
    }

    /// <summary>
    /// Shows or hides the general prompt text.
    /// </summary>
    /// <param name="isVisible">Whether the prompt should be visible.</param>
    /// <param name="promptMessage">Message to show when visible.</param>
    /// <param name="promptDuration">Custom duration before hiding, or a negative value to use the default.</param>
    public void SetPromptText(bool isVisible, string promptMessage = "", float promptDuration = -1f)
    {
        if (PromptText == null)
        {
            return;
        }

        if (promptHideCoroutine != null)
        {
            StopCoroutine(promptHideCoroutine);
            promptHideCoroutine = null;
        }

        PromptText.enabled = isVisible;
        PromptText.text = promptMessage;

        float duration = promptDuration >= 0f ? promptDuration : defaultPromptDuration;

        if (isVisible && string.IsNullOrWhiteSpace(promptMessage) == false && duration > 0f)
        {
            promptHideCoroutine = StartCoroutine(HidePromptAfterDelay(duration));
        }
    }

    /// <summary>
    /// Hides temporary prompt feedback after a short real-time delay.
    /// </summary>
    /// <param name="delay">Seconds before the prompt is hidden.</param>
    /// <returns>Coroutine delay instruction.</returns>
    private IEnumerator HidePromptAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (PromptText != null)
        {
            PromptText.enabled = false;
            PromptText.text = "";
        }

        promptHideCoroutine = null;
    }

    /// <summary>
    /// Updates the health text.
    /// </summary>
    /// <param name="currentHealth">Current player health.</param>
    /// <param name="maxHealth">Maximum player health.</param>
    public void SetHealthText(int currentHealth, int maxHealth)
    {
        if (HealthText == null)
        {
            return;
        }

        HealthText.text = $"Health: {currentHealth} / {maxHealth}";
    }

    /// <summary>
    /// Updates the inventory text and energy cell progress.
    /// </summary>
    /// <param name="inventoryList">Items currently held by the player.</param>
    public void SetInventoryText(List<string> inventoryList)
    {
        if (InventoryText == null)
        {
            return;
        }

        StringBuilder text = new StringBuilder();
        int energyCellCount = CountEnergyCells(inventoryList);

        text.AppendLine($"Energy Cells: {energyCellCount} / 3");

        if (inventoryList != null && inventoryList.Count > 0)
        {
            text.AppendLine("Inventory:");

            foreach (string item in inventoryList)
            {
                text.AppendLine("- " + GetDisplayName(item));
            }
        }

        InventoryText.text = text.ToString();
        InventoryText.enabled = true;
    }

    /// <summary>
    /// Hides every full-screen menu panel controlled by this manager.
    /// </summary>
    private void HideAllPanels()
    {
        SetPanelVisible(GameStartPanel, false);
        SetPanelVisible(HowToPlayPanel, false);
        SetPanelVisible(OptionsPanel, false);
        SetPanelVisible(CreditsPanel, false);
        SetPanelVisible(MenuPanel, false);
        SetPanelVisible(GameWinPanel, false);
        SetPanelVisible(GameLosePanel, false);
    }

    /// <summary>
    /// Finds scene UI/audio objects by the names already used in this project.
    /// </summary>
    private void ResolveSceneReferences()
    {
        GameStartPanel = ResolveGameObject(GameStartPanel, "GameStartPanel");
        HowToPlayPanel = ResolveGameObject(HowToPlayPanel, "HowToPlayPanel");
        OptionsPanel = ResolveGameObject(OptionsPanel, "OptionsPanel");
        CreditsPanel = ResolveGameObject(CreditsPanel, "CreditsPanel");
        MenuPanel = ResolveGameObject(MenuPanel, "MenuPanel");
        GameWinPanel = ResolveGameObject(GameWinPanel, "GameWinPanel");
        GameLosePanel = ResolveGameObject(GameLosePanel, "GameLosePanel");

        if (GameLosePanel == null)
        {
            GameLosePanel = ResolveGameObject(null, "GameOverPanel");
        }

        if (bgmAudioSource == null)
        {
            GameObject bgmObject = ResolveGameObject(null, "BGM");
            if (bgmObject != null)
            {
                bgmAudioSource = bgmObject.GetComponent<AudioSource>();
            }
        }

        if (BGMButtonText == null)
        {
            GameObject bgmButton = ResolveGameObject(null, "BGMButton");
            if (bgmButton != null)
            {
                BGMButtonText = bgmButton.GetComponentInChildren<TMP_Text>(true);
            }
        }
    }

    /// <summary>
    /// Uses an assigned panel if present, otherwise finds it by object name.
    /// </summary>
    /// <param name="currentValue">Current inspector value.</param>
    /// <param name="objectName">Scene object name to search for.</param>
    /// <returns>Resolved GameObject or null.</returns>
    private GameObject ResolveGameObject(GameObject currentValue, string objectName)
    {
        if (currentValue != null)
        {
            return currentValue;
        }

        GameObject activeObject = GameObject.Find(objectName);
        if (activeObject != null)
        {
            return activeObject;
        }

        foreach (GameObject sceneObject in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (sceneObject.name == objectName && sceneObject.scene.IsValid())
            {
                return sceneObject;
            }
        }

        return null;
    }

    /// <summary>
    /// Updates the music toggle button text.
    /// </summary>
    private void RefreshMusicButtonText()
    {
        if (BGMButtonText != null)
        {
            BGMButtonText.text = isMusicOn ? "Music - ON" : "Music - OFF";
        }
    }

    /// <summary>
    /// Safely shows or hides a panel if it has been assigned.
    /// </summary>
    /// <param name="panel">Panel object to change.</param>
    /// <param name="isVisible">Whether the panel should be visible.</param>
    private void SetPanelVisible(GameObject panel, bool isVisible)
    {
        if (panel != null)
        {
            panel.SetActive(isVisible);
        }
    }

    /// <summary>
    /// Counts the collected energy cells inside the inventory list.
    /// </summary>
    /// <param name="inventoryList">Current player inventory.</param>
    /// <returns>Number of held energy cells.</returns>
    private int CountEnergyCells(List<string> inventoryList)
    {
        if (inventoryList == null)
        {
            return 0;
        }

        int count = 0;

        foreach (string item in inventoryList)
        {
            if (item == "EnergyCell1" || item == "EnergyCell2" || item == "EnergyCell3")
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Converts object names into cleaner player-facing names.
    /// </summary>
    /// <param name="itemName">Raw inventory item name.</param>
    /// <returns>Readable item name.</returns>
    private string GetDisplayName(string itemName)
    {
        switch (itemName)
        {
            case "Key_Cave":
                return "Cave Key";
            case "Key_House":
                return "House Key";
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
