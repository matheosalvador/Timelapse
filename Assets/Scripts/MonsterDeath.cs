using UnityEngine;

public class MonsterDeath : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform collisionTransform;
    private MonsterMovement monsterMovement;
    private MonsterShoot monsterShoot;
    private MonsterSight monsterSight;
    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private float destroyDelay = 2f;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        monsterMovement = GetComponent<MonsterMovement>();
        monsterShoot = GetComponent<MonsterShoot>();
        monsterSight = GetComponent<MonsterSight>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("KillMonster"))
        {
            SoundManager.Instance.PlaySound2D("monster");
            monsterMovement.enabled = false;
            monsterShoot.enabled = false;
            monsterSight.enabled = false;
            collisionTransform = collision.transform;
            GetComponent<SpriteRenderer>().color = Color.red;
            if (rb.bodyType != RigidbodyType2D.Dynamic)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
            }
            rb.linearVelocity = -(collisionTransform.position - transform.position).normalized * knockbackForce;
            Invoke(nameof(DestroySelf), destroyDelay);
        }
    }
    private void DestroySelf()
    {
        Destroy(gameObject);
    }
}
