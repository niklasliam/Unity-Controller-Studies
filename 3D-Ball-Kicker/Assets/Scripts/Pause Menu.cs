using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/// <summary>
/// This class has the logic,
/// for the Pause menu navigation.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    private const string MainMenu = "Main Menu";

    //Using the Input system
    private PauseControls inputActions;
    
    public GameObject pausePanel;
    
    private bool isPaused = false;

    [SerializeField] private Button selectButtonOption;

    #region Pause Menu Logic
    private void Awake()
    {
        //Initializes the controls of the input system
        inputActions = new PauseControls(); 
    }

    //Will activate the input when script is active
    private void OnEnable()
    {
        inputActions.Pause.Enable(); 
    }

    //Will deactivate the input when script is inactive
    private void OnDisable()
    {
        inputActions.Pause.Disable(); 
    }

    private void Update()
    {
        //When the binded key was pressed, the menu activates 
        if (inputActions.Pause.PauseMenu.triggered)
        {
            ActivatePauseMenu();
        }
    }

    /// <summary>
    /// When this method is called, it will either activate,
    /// or deactivate the pause menu, depending on the current state.
    /// </summary>
    private void ActivatePauseMenu()
    {
        isPaused = !isPaused;

        //Activate/Deactivate
        pausePanel.SetActive(isPaused);

        //Will update the pause state in the Player Movement script
        FindObjectOfType<PlayerMovement>().CheckPause(isPaused);

        if (isPaused)
        {
            selectButtonOption.Select();
            //Freeze time
            Time.timeScale = 0f;
        }
        else
        {
            //Unfreeze time
            Time.timeScale = 1f;
        }
    }
    #endregion

    #region Buttons

    /// <summary>
    /// Will load the main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(MainMenu);
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Will return back to game.
    /// </summary>
    public void Return()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    /// <summary>
    /// When using the Unity Editor, it will close Playmode.
    /// When using the real application, it will close the program.
    /// </summary>
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
Application.Quit();
#endif
    }
    #endregion
}
