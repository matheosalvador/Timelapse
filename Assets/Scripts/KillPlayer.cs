
using UnityEngine;

public class KillPlayer : MonoBehaviour
{
    private Rigidbody2D rb;
    public Transform respawnPoint;

    public static KillPlayer instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("KillPlayer"))
        {
            transform.position = respawnPoint.position;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
