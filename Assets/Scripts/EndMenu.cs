using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class EndMenu : MonoBehaviour
{
    private PlayerInputActions InputActions;
    public string nextSceneName;

    void Awake()
    {
        InputActions = new PlayerInputActions();
    }
    public void loadNextScene()
    {
        SoundManager.Instance.PlaySound2D("slider");
        Time.timeScale = 1f;
        GameManager.Instance.spawnPoint = new Vector3(-8, 0, 0);
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        MusicManager.Instance.PlayMusic(nextSceneName);
    }
    public void LoadMenu()
    {
        SoundManager.Instance.PlaySound2D("slider");
        Time.timeScale = 1f;
        GameManager.Instance.currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
    public void OnEnable()
    {
        InputActions.Player.Enable();
        Time.timeScale = 0f;
    }
    public void OnDisable()
    {
        InputActions.Player.Disable();
        Time.timeScale = 1f;
    }
}
