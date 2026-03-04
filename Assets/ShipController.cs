using System.Collections;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    public float rotationSpeed = 150f;
    public float thrustForce = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    private bool isInvincible = false;
    public GameObject explosionPrefab;

    Rigidbody2D rb;
    GameManager gm;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        RotateShip();
        Thrust();
        Shoot();
        WrapScreen();
    }

    void RotateShip()
    {
        float rotation = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.forward * -rotation * rotationSpeed * Time.deltaTime);
    }

    void Thrust()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rb.AddForce(transform.up * thrustForce);
        }
    }

    void Shoot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        }
    }

    void WrapScreen()
    {
        Vector3 pos = transform.position;

        if (pos.x > 9f) pos.x = -9f;
        if (pos.x < -9f) pos.x = 9f;

        if (pos.y > 5f) pos.y = -5f;
        if (pos.y < -5f) pos.y = 5f;

        transform.position = pos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid") && !isInvincible)
        {
            FindFirstObjectByType<GameManager>().LoseLife();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            StartCoroutine(Respawn());
        }
    }
    IEnumerator Respawn()
    {
        isInvincible = true;

        // Disable ship temporarily
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(2f);

        transform.position = Vector2.zero;

        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        yield return new WaitForSeconds(2f); // extra safe time

        isInvincible = false;
    }

}