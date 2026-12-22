using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This class is responsible,
/// for the main menu logic.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;

    [SerializeField] private GameObject optionsPanel;

    /// <summary>
    /// Will load the game.
    /// </summary>
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    /// <summary>
    /// Will make the options menu visible
    /// and the main menu invisible.
    /// </summary>
    public void Options()
    {
        optionsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }

    /// <summary>
    /// Will make the main menu visible
    /// and the options menu invisible.
    /// </summary>
    public void Return()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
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
}
