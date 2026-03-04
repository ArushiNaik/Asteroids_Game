using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 1f;
    private Transform ship;
    public GameObject explosionPrefab;

    void Start()
    {
        ship = FindFirstObjectByType<ShipController>().transform;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        Vector2 direction = (ship.position - transform.position).normalized;

        rb.linearVelocity = direction * speed;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(collision.gameObject);
            Destroy(gameObject);

            FindFirstObjectByType<GameManager>().AddScore(10);
        }
    }
}