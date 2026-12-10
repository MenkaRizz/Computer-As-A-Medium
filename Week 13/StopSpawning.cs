using UnityEngine;

public class StopSpawning : MonoBehaviour
{
    public SpawnEnemy spawnEnemy;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawnEnemy.isSpawning = false;
        }
    }
}