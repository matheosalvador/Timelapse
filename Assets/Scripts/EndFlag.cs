using UnityEngine;

public class EndFlag : MonoBehaviour
{
    [SerializeField] private GameObject EndMenu;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            EndMenu.SetActive(true);
        }
    }
}
