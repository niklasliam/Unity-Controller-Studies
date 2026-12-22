using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// This class has the logic,
/// for the main menu navigation.
/// </summary>
public class MainMenu : MonoBehaviour
{
    private const string Game = "Game";

    [SerializeField] private GameObject mainMenuPanel;

    [SerializeField] private GameObject optionsPanel;

    [SerializeField] private Button selectButtonMainMenu;

    [SerializeField] private Button selectButtonOption;

    //To show the mouse cursor
    private void Awake()
    {
        Cursor.visible = true;
    }

    /// <summary>
    /// Will load the game.
    /// </summary>
    public void StartGame()
    {
        SceneManager.LoadScene(Game);
    }

    /// <summary>
    /// Will make the options menu visible
    /// and the main menu invisible.
    /// </summary>
    public void Options()
    {
        optionsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        selectButtonOption.Select();
    }

    /// <summary>
    /// Will make the main menu visible
    /// and the options menu invisible.
    /// </summary>
    public void Return()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        selectButtonMainMenu.Select();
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
