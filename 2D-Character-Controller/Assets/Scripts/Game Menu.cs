using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This class is responsible,
/// for the game menu logic.
/// </summary>
public class GameMenu : MonoBehaviour
{
    [SerializeField] private GameObject gameMenuPanel;

    private static bool isPaused;

    #region Pausing
    /// <summary>
    /// The logic for the pausing 
    /// and unpasuing the game.
    /// </summary>
    public void Pause() 
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
        {
            //Freezing game
            Time.timeScale = 0f; 
            isPaused = true;
            gameMenuPanel.SetActive(true);
        }

        else if (Input.GetKeyDown(KeyCode.Escape) && isPaused)
        {
            //Unfreeze the game
            Time.timeScale = 1f;
            isPaused = false;
            gameMenuPanel.SetActive(false);
        }
    }
    void Update()
    {
    Pause();
    }
    #endregion

    #region Button-Logic
    /// <summary>
    /// Will load the main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Main Menu");

        //Unfreeze the game
        Time.timeScale = 1f;
        isPaused = false;
    }
  
    public void Return()
    {
        //Unfreeze the game
        Time.timeScale = 1f;
        isPaused = false;
        gameMenuPanel.SetActive(false);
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
