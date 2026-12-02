using UnityEngine;
using System.Collections;

public class DisableEnemy : MonoBehaviour
{
    public SpawnEnemy enemySpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySpawn.isSpawning = false;
        }
    }
}
