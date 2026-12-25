using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    [SerializeField] float speed = 12f;
    [SerializeField] float lifeTime = 3f;
    [SerializeField] GameObject hitEffect;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = transform.up * speed;

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Obstacle obstacle =
            other.GetComponentInParent<Obstacle>();

        if (obstacle == null) return;

        if (hitEffect != null)
        {
            GameObject effect =
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            Destroy(effect, 2f);
        }

        obstacle.HitByLaser();
        Destroy(gameObject);
    }
}