using UnityEngine;

public class PlayerInitialize : MonoBehaviour
{
    void Start()
    {
        if (GameManager.Instance.hasSpawnPoint){
            transform.position = GameManager.Instance.GetSpawnPoint();
        }
    }
}
