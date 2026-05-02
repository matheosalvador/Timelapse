using UnityEngine;

public class Ammo : MonoBehaviour
{

    void Start()
    {
        Destroy(gameObject, 1.0f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
