using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            SoundManager.Instance.PlaySound2D("checkpoint");
            GameManager.Instance.hasSpawnPoint = true;
            GameManager.Instance.SetSpawnPoint(transform.position);
            GameManager.Instance.SaveDeadMonsters();
        }
    }
}

