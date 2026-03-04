using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * speed;
        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            gm.AddScore(10);

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}