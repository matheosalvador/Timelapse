using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            KillPlayer.instance.respawnPoint = this.transform;
            Debug.Log("Set Respawn Point");
        }
    }
}

