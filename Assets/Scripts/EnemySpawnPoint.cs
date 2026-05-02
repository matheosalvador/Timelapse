using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    public GameObject monsterPrefab;
    private GameObject monster;
    public bool monsterIsDead = false;
    public bool tempDead = false;

    void Awake()
    {
        monsterIsDead = GameManager.Instance.IsDead(transform.position);
        GameManager.Instance.RegisterMonster(gameObject);
    }
    void Update()
    {
        if (!monsterIsDead && !tempDead && monster == null)
        {
            tempDead = true;
        }
    }

    public void SpawnEnemy()
    {
        if (!monsterIsDead && !tempDead)
        {
            monster = Instantiate(monsterPrefab, transform.position, transform.rotation);
        }
    }
}
