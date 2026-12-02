using UnityEngine;
using System.Collections;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPack;
    public float spawnRangeX;
    public float spawnRangeY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(healthPack, spawnPosition, Quaternion.identity);
    }
}
