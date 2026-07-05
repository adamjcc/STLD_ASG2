/*
 * Author: Adam Clark
 * Date: 10 June 2026
 * Description: Controls game start, pause menu, win state, restart, and quit behaviour.
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Controls high-level game state such as start menu, gameplay, pause, and win.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// Global access point for the active game manager instance.
    /// </summary>
    public static GameManager instance { get; private set; }

    /// <summary>
    /// Tracks whether gameplay has started from the start menu.
    /// </summary>
    private bool hasGameStarted = false;

    /// <summary>
    /// Tracks whether the game is currently paused.
    /// </summary>
    private bool isPaused = false;

    /// <summary>
    /// Tracks whether the player has completed the game.
    /// </summary>
    private bool hasGameEnded = false;

    /// <summary>
    /// Tracks whether the ended game is a win rather than a loss.
    /// </summary>
    private bool hasGameWon = false;

    /// <summary>
    /// Tracks whether the How To Play panel is currently waiting for a key press.
    /// </summary>
    private bool isHowToPlayOpen = false;

    /// <summary>
    /// Starter Assets input component used to stop camera/player input while menus are open.
    /// </summary>
    [SerializeField] private StarterAssetsInputs starterAssetsInputs;

    /// <summary>
    /// Small delay after winning so the same interact key cannot instantly quit.
    /// </summary>
    [SerializeField] private float winInputDelay = 0.5f;

    /// <summary>
    /// Small delay after opening How To Play so the button input cannot instantly close it.
    /// </summary>
    [SerializeField] private float howToPlayInputDelay = 0.25f;

    /// <summary>
    /// How long the first mission message stays on screen after pressing Play.
    /// </summary>
    [SerializeField] private float startMissionPromptDuration = 6f;

    /// <summary>
    /// Time when the win screen became active.
    /// </summary>
    private float winShownTime = 0f;

    /// <summary>
    /// Time when the How To Play panel became active.
    /// </summary>
    private float howToPlayShownTime = 0f;

    /// <summary>
    /// Whether player movement and interactions should currently be accepted.
    /// </summary>
    public bool IsGameplayActive
    {
        get { return hasGameStarted && isPaused == false && hasGameEnded == false; }
    }

    /// <summary>
    /// Sets up the singleton reference and removes duplicate game managers.
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log($"ERROR! Duplicate GameManager found: {instance}");
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    /// <summary>
    /// Starts the game frozen on the game start panel.
    /// </summary>
    private void Start()
    {
        ResolveSceneReferences();
        hasGameStarted = false;
        isPaused = false;
        hasGameEnded = false;
        hasGameWon = false;
        isHowToPlayOpen = false;

        Time.timeScale = 0f;
        SetMenuInputState(true);

        UIManager.instance.ShowStartMenu();
    }

    /// <summary>
    /// Keeps player movement and camera look disabled while menus or win screen are active.
    /// </summary>
    private void Update()
    {
        if (IsGameplayActive == false)
        {
            ClearPlayerInput();
        }

        if (hasGameEnded && hasGameWon && CanQuitFromWinInput())
        {
            QuitGame();
        }

        if (isHowToPlayOpen && CanReturnFromHowToPlayInput())
        {
            BackToStartMenu();
        }
    }

    /// <summary>
    /// Called by the Play button to begin gameplay.
    /// </summary>
    public void PlayGame()
    {
        hasGameStarted = true;
        isPaused = false;
        hasGameEnded = false;
        hasGameWon = false;
        isHowToPlayOpen = false;

        Time.timeScale = 1f;
        SetMenuInputState(false);

        UIManager.instance.ShowGameplayUI();
        UIManager.instance.SetPromptText(true, "Oh no, my ship has crashed.\nI need to find 3 lost energy orbs so I can leave this planet.", startMissionPromptDuration);
    }

    /// <summary>
    /// Opens or closes the pause menu when the menu input is pressed.
    /// </summary>
    public void TogglePause()
    {
        if (hasGameStarted == false || hasGameEnded == true)
        {
            return;
        }

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>
    /// Pauses gameplay and shows the pause menu.
    /// </summary>
    public void PauseGame()
    {
        if (hasGameStarted == false || hasGameEnded == true)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;
        SetMenuInputState(true);

        UIManager.instance.ShowPauseMenu();
    }

    /// <summary>
    /// Resumes gameplay from the pause menu.
    /// </summary>
    public void ResumeGame()
    {
        if (hasGameStarted == false || hasGameEnded == true)
        {
            return;
        }

        isPaused = false;
        Time.timeScale = 1f;
        SetMenuInputState(false);

        UIManager.instance.ShowGameplayUI();
    }

    /// <summary>
    /// Shows the How To Play panel from the start menu.
    /// </summary>
    public void OpenHowToPlay()
    {
        isHowToPlayOpen = true;
        howToPlayShownTime = Time.unscaledTime;

        SetMenuInputState(true);
        UIManager.instance.ShowHowToPlayPanel();
    }

    /// <summary>
    /// Shows the Options panel from the start menu.
    /// </summary>
    public void OpenOptions()
    {
        isHowToPlayOpen = false;

        SetMenuInputState(true);
        UIManager.instance.ShowOptionsPanel();
    }

    /// <summary>
    /// Shows the Credits panel from the start menu.
    /// </summary>
    public void OpenCredits()
    {
        isHowToPlayOpen = false;

        SetMenuInputState(true);
        UIManager.instance.ShowCreditsPanel();
    }

    /// <summary>
    /// Returns from a sub-panel back to the game start panel.
    /// </summary>
    public void BackToStartMenu()
    {
        isHowToPlayOpen = false;

        SetMenuInputState(true);
        UIManager.instance.ShowStartMenu();
    }

    /// <summary>
    /// Called by the BGM button to switch music on or off.
    /// </summary>
    public void ToggleMusic()
    {
        UIManager.instance.ToggleMusic();
    }

    /// <summary>
    /// Displays the win panel and freezes gameplay.
    /// </summary>
    public void SetGameWin()
    {
        hasGameEnded = true;
        hasGameWon = true;
        isPaused = false;
        isHowToPlayOpen = false;
        winShownTime = Time.unscaledTime;

        Time.timeScale = 0f;
        SetMenuInputState(true);

        UIManager.instance.ShowWinPanel();
    }

    /// <summary>
    /// Displays the lose panel and freezes gameplay.
    /// </summary>
    public void SetGameLose()
    {
        if (hasGameEnded)
        {
            return;
        }

        hasGameStarted = true;
        hasGameEnded = true;
        hasGameWon = false;
        isPaused = false;
        isHowToPlayOpen = false;

        Time.timeScale = 0f;
        SetMenuInputState(true);

        UIManager.instance.ShowLosePanel();
    }

    /// <summary>
    /// Reloads the current scene from the beginning.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Restarts the scene from the game over panel.
    /// </summary>
    public void RespawnPlayer()
    {
        RestartGame();
    }

    /// <summary>
    /// Quits the built game or stops play mode in the Unity editor.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    /// <summary>
    /// Resolves optional scene references by type or object name.
    /// </summary>
    private void ResolveSceneReferences()
    {
        if (starterAssetsInputs == null)
        {
            starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
        }

        AddMissingMessageTriggerScripts();
    }

    /// <summary>
    /// Adds message trigger scripts to named scene trigger objects if they do not already have one.
    /// </summary>
    private void AddMissingMessageTriggerScripts()
    {
        foreach (GameObject sceneObject in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (sceneObject.scene.IsValid() == false || sceneObject.name.StartsWith("MessageTrigger_") == false)
            {
                continue;
            }

            if (sceneObject.GetComponent<Collider>() == null || sceneObject.GetComponent<MessageTriggerScript>() != null)
            {
                continue;
            }

            sceneObject.AddComponent<MessageTriggerScript>();
        }
    }

    /// <summary>
    /// Shows the cursor for menus and disables camera look while menu UI is active.
    /// </summary>
    /// <param name="isMenuOpen">True when a menu panel is active.</param>
    private void SetMenuInputState(bool isMenuOpen)
    {
        Cursor.visible = isMenuOpen;
        Cursor.lockState = isMenuOpen ? CursorLockMode.None : CursorLockMode.Locked;

        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.cursorLocked = isMenuOpen == false;
            starterAssetsInputs.cursorInputForLook = isMenuOpen == false;

            if (isMenuOpen)
            {
                ClearPlayerInput();
            }
        }
    }

    /// <summary>
    /// Clears held movement/look inputs so menu clicks do not move or rotate the player.
    /// </summary>
    private void ClearPlayerInput()
    {
        if (starterAssetsInputs == null)
        {
            return;
        }

        starterAssetsInputs.MoveInput(Vector2.zero);
        starterAssetsInputs.LookInput(Vector2.zero);
        starterAssetsInputs.JumpInput(false);
        starterAssetsInputs.SprintInput(false);
    }

    /// <summary>
    /// Checks whether the player pressed a keyboard key after the win panel appeared.
    /// </summary>
    /// <returns>True when win-screen input should quit the game.</returns>
    private bool CanQuitFromWinInput()
    {
        if (Time.unscaledTime - winShownTime < winInputDelay)
        {
            return false;
        }

#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
#else
        return Input.anyKeyDown;
#endif
    }

    /// <summary>
    /// Checks whether the player pressed a keyboard key after the How To Play panel appeared.
    /// </summary>
    /// <returns>True when the How To Play panel should return to the start menu.</returns>
    private bool CanReturnFromHowToPlayInput()
    {
        if (Time.unscaledTime - howToPlayShownTime < howToPlayInputDelay)
        {
            return false;
        }

#if ENABLE_INPUT_SYSTEM
        bool keyboardPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool leftMousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        return keyboardPressed || leftMousePressed;
#else
        return Input.anyKeyDown || Input.GetMouseButtonDown(0);
#endif
    }
}
