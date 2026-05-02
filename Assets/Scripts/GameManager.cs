using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public string currentSceneName = "Game";
    public List<GameObject> monsterList = new List<GameObject>();
    public Vector3 spawnPoint;
    public bool hasSpawnPoint = false;
    private Dictionary<Vector3, bool> deadSpawnPoints = new Dictionary<Vector3, bool>();

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        monsterList.Clear();
        foreach (EnemySpawnPoint sp in FindObjectsOfType<EnemySpawnPoint>())
        {
            monsterList.Add(sp.gameObject);
        }
        SpawnMonsters();
    }

    public void RegisterMonster(GameObject m)
    {
        monsterList.Add(m);
    }
    public void UnregisterMonster(GameObject m)
    {
        monsterList.Remove(m);
    }
    public void SpawnMonsters()
    {
        foreach (GameObject monster in monsterList){
            monster.GetComponent<EnemySpawnPoint>().SpawnEnemy();
        }
    }
    public void SetSpawnPoint(Vector3 newSpawnPoint)
    {
        spawnPoint = newSpawnPoint;
    }
    public Vector3 GetSpawnPoint()
    {
        return spawnPoint;
    }
    public bool IsDead(Vector3 position)
    {
        return deadSpawnPoints.ContainsKey(position) && deadSpawnPoints[position];
    }
    public void SetDead(Vector3 position, bool dead)
    {
        deadSpawnPoints[position] = dead;
    }
    public void SaveDeadMonsters()
    {
        foreach (GameObject m in monsterList)
        {
            EnemySpawnPoint esp = m.GetComponent<EnemySpawnPoint>();
            if (esp.tempDead)
            {
                esp.monsterIsDead = true;
                SetDead(esp.transform.position, true);
                esp.tempDead = false;
            }
        }
    }
    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
