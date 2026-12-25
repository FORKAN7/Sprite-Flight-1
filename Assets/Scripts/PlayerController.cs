using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float thrustForce = 0.15f;
    [SerializeField] float maxSpeed = 2.5f;

    [Header("Effects")]
    [SerializeField] GameObject boosterFlame;
    [SerializeField] GameObject hitEffect;

    [Header("Laser")]
    [SerializeField] Transform firePoint;
    [SerializeField] GameObject laserPrefab;
    [SerializeField] float laserCooldown = 0.25f;

    Rigidbody2D rb;
    Camera mainCamera;

    Vector2 moveDirection;
    bool thrusting;
    bool crashed;
    float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearDamping = 1.5f;
        }

        if (boosterFlame != null)
            boosterFlame.SetActive(false);
    }

    void Update()
    {
        if (crashed)
        {
            if (boosterFlame != null)
                boosterFlame.SetActive(false);

            return;
        }

        thrusting =
            Mouse.current != null &&
            Mouse.current.leftButton.isPressed;

        if (boosterFlame != null)
            boosterFlame.SetActive(thrusting);

        if (thrusting && rb != null && mainCamera != null)
        {
            Vector2 mouseScreenPosition =
                Mouse.current.position.ReadValue();

            Vector3 mouseWorldPosition =
                mainCamera.ScreenToWorldPoint(
                    new Vector3(
                        mouseScreenPosition.x,
                        mouseScreenPosition.y,
                        -mainCamera.transform.position.z
                    )
                );

            moveDirection =
                (Vector2)mouseWorldPosition - rb.position;

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                moveDirection.Normalize();
                transform.up = moveDirection;
            }
        }
        else
        {
            moveDirection = Vector2.zero;
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            Time.time >= nextFireTime)
        {
            ShootLaser();
            nextFireTime = Time.time + laserCooldown;
        }
    }

    void FixedUpdate()
    {
        if (rb != null && thrusting)
        {
            rb.AddForce(moveDirection * thrustForce);

            rb.linearVelocity =
                Vector2.ClampMagnitude(
                    rb.linearVelocity,
                    maxSpeed
                );
        }
    }

    void ShootLaser()
    {
        if (laserPrefab == null || firePoint == null)
        {
            Debug.LogError(
                "«—»ÿ Fire Point Ê Laser Prefab ›Ì Player Inspector"
            );

            return;
        }

        Instantiate(
            laserPrefab,
            firePoint.position,
            firePoint.rotation
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (crashed)
            return;

        Obstacle obstacle =
            collision.collider.GetComponentInParent<Obstacle>();

        if (obstacle == null)
            return;

        crashed = true;

        if (hitEffect != null)
        {
            GameObject effect =
                Instantiate(
                    hitEffect,
                    transform.position,
                    Quaternion.identity
                );

            Destroy(effect, 2f);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        Invoke(nameof(Respawn), 1f);
    }

    void Respawn()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        crashed = false;
    }
}