using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] float minSpeed = 0.03f;
    [SerializeField] float maxSpeed = 0.08f;
    [SerializeField] float borderPadding = 0.5f;

    Rigidbody2D rb;
    Camera mainCamera;
    bool destroyed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        rb.gravityScale = 0f;
        rb.linearDamping = 1.5f;
        rb.angularDamping = 3f;
        rb.angularVelocity = 0f;

        rb.constraints =
            RigidbodyConstraints2D.FreezeRotation;
    }

    void Start()
    {
        Vector2 direction = Random.insideUnitCircle;

        if (direction.sqrMagnitude < 0.01f)
            direction = Vector2.right;

        rb.linearVelocity =
            direction.normalized *
            Random.Range(minSpeed, maxSpeed);

        rb.angularVelocity = Random.Range(-8f, 8f);
    }

    void FixedUpdate()
    {
        if (rb == null || mainCamera == null)
            return;

        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        float left =
            mainCamera.transform.position.x -
            halfWidth +
            borderPadding;

        float right =
            mainCamera.transform.position.x +
            halfWidth -
            borderPadding;

        float bottom =
            mainCamera.transform.position.y -
            halfHeight +
            borderPadding;

        float top =
            mainCamera.transform.position.y +
            halfHeight -
            borderPadding;

        Vector2 position = rb.position;
        Vector2 velocity = rb.linearVelocity;

        if (position.x <= left && velocity.x < 0)
        {
            position.x = left;
            velocity.x = -velocity.x;
        }

        if (position.x >= right && velocity.x > 0)
        {
            position.x = right;
            velocity.x = -velocity.x;
        }

        if (position.y <= bottom && velocity.y < 0)
        {
            position.y = bottom;
            velocity.y = -velocity.y;
        }

        if (position.y >= top && velocity.y > 0)
        {
            position.y = top;
            velocity.y = -velocity.y;
        }

        rb.position = position;
        rb.linearVelocity =
            Vector2.ClampMagnitude(velocity, maxSpeed);
    }

    public void HitByLaser()
    {
        if (destroyed)
            return;

        destroyed = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1);
            GameManager.Instance.ObstacleDestroyed();
        }

        Destroy(gameObject);
    }
}