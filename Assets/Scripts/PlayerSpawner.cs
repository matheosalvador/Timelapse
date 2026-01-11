using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;  

    void Start()
    {
        Debug.Log("PlayerSpawner Start called.");

        if (playerPrefab == null)
        {
            Debug.LogError("Player prefab is null! Did you assign it in the Inspector?");
            return;
        }

        Instantiate(playerPrefab, transform.position, Quaternion.identity);
    }


}