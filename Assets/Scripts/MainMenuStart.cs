using UnityEngine;
 
public class MainMenuStart : MonoBehaviour
{
    private void Start()
    {
        MusicManager.Instance.PlayMusic("MainMenu");
    }
}