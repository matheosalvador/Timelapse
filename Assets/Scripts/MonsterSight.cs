using UnityEngine;

public class MonsterSight : MonoBehaviour
{
    private MonsterMovement monsterMovement;
    private MonsterShoot monsterShoot;
    private Transform player;
    private CircleCollider2D circleCollider;
    [Header("Sight Settings")]
    [SerializeField] private float detectionDistance = 10f;
    void Awake(){
        monsterMovement = GetComponent<MonsterMovement>();
        monsterShoot = GetComponent<MonsterShoot>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        circleCollider = GetComponent<CircleCollider2D>();
    }

    void Update(){
        if (InSight()){
            monsterMovement.enabled = true;
            monsterShoot.enabled = true;
        } else {
            monsterMovement.enabled = false;
            monsterShoot.enabled = false;
        }
    }
    bool InSight(){
        Vector2 directionToTarget = (Vector2)(player.position - transform.position).normalized;
        Vector2 directionToTargetUp = (directionToTarget + Vector2.up * 0.1f).normalized;
        Vector2 directionToTargetDown = (directionToTarget - Vector2.up * 0.1f).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, detectionDistance);
        RaycastHit2D hit2 = Physics2D.Raycast(transform.position, directionToTargetUp, detectionDistance);
        RaycastHit2D hit3 = Physics2D.Raycast(transform.position, directionToTargetDown, detectionDistance);
        return (hit.collider != null && hit.collider.CompareTag("Player")) || (hit2.collider != null && hit2.collider.CompareTag("Player")) || (hit3.collider != null && hit3.collider.CompareTag("Player"));
    }
}
