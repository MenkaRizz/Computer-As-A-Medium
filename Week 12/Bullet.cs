using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float destroyTime = 3f;

    public Rigidbody2D rb;

    void Start()
    {
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            enemy.enemyHealth -= 10;
            Destroy(gameObject);
        }
    }
}