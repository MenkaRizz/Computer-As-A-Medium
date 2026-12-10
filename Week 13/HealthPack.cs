using UnityEngine;

public class HealthPack : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private bool collected = false;

    void Start()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") &&
            playerHealth != null && !collected)
        {
            collected = true;

            if (playerHealth.health < 100)
            {
                playerHealth.health = Mathf.Min(
                    playerHealth.health + 10, 100);
            }

            Destroy(gameObject);
        }
    }
}
