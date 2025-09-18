using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private float _spawnTimer;
    private float _spawnInterval = 1f;
    public GameObject prefab;
    [SerializeField] private ObjectPooler pool;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _spawnTimer -= Time.deltaTime;
        if( _spawnTimer <= 0) {
            _spawnTimer = _spawnInterval;
            SpawnEnemy();
        }
    }
    void SpawnEnemy() {
        GameObject spawnObject = pool.GetPoolObject();
        spawnObject.transform.position = transform.position;
        spawnObject.SetActive(true);
    }
}
