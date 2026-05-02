using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class PauseManager : MonoBehaviour
{
    private PlayerInputActions InputActions;
    public GameObject PauseMenu;
    public static bool GameIsPaused = false;

    void Awake()
    {
        InputActions = new PlayerInputActions();
    }

    public void Menu()
    {
        if (GameIsPaused)
        {
            Debug.Log("Resume");
            Resume();
        } else
        {
            Debug.Log("Pause");
            Pause();
        }
    }

    public void Resume()
    {
        SoundManager.Instance.PlaySound2D("start");
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void Pause()
    { 
        
        SoundManager.Instance.PlaySound2D("quit");
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void LoadMenu()
    {
        SoundManager.Instance.PlaySound2D("slider");
        Time.timeScale = 1f;
        GameManager.Instance.currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }

    public void QuitGame()
    {
        SoundManager.Instance.PlaySound2D("quit");
        Application.Quit();
    }
    public void OnEnable()
    {
        InputActions.Player.Enable();
        InputActions.Player.Pause.performed += ctx => Menu();
    }
    public void OnDisable()
    {
        InputActions.Player.Disable();
        InputActions.Player.Pause.performed -= ctx => Menu();
    }
}
