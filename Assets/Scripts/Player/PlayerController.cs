/// <summary>
/// PlayerController.cs
/// --------------------
/// Controls the player's spaceship in the Gameplay scene.
///
/// Responsibilities:
///   - Move the spaceship in all four directions using the Arrow Keys.
///   - Clamp the spaceship within the visible camera bounds so it cannot fly off-screen.
///   - Fire laser projectiles when the player presses Space.
///   - Detect collision with asteroids → deduct points → trigger Game Over.
///   - Detect collision with stars    → add points (handled by Star.cs).
///
/// Required Components (attach to the same GameObject):
///   - Rigidbody2D  (Body Type: Kinematic, Gravity Scale: 0)
///   - Collider2D   (e.g. PolygonCollider2D or CircleCollider2D, Is Trigger: false)
///   - SpriteRenderer
///
/// Inspector Setup:
///   - Drag a Laser prefab into the "laserPrefab" field.
///   - Adjust moveSpeed, fireRate, and laserSpawnOffset as needed.
/// </summary>

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Header("Movement")]
    [Tooltip("Units per second the spaceship moves.")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Shooting")]
    [Tooltip("Laser prefab to instantiate when firing.")]
    [SerializeField] private GameObject laserPrefab;

    [Tooltip("Seconds between laser shots (fire rate limiter).")]
    [SerializeField] private float fireRate = 0.3f;

    [Tooltip("Local offset from the ship centre where lasers spawn (tip of the ship).")]
    [SerializeField] private Vector2 laserSpawnOffset = new Vector2(0f, 0.5f);

    // -----------------------------------------------------------------------
    // Private state
    // -----------------------------------------------------------------------

    private Rigidbody2D rb;
    private float nextFireTime;   // Earliest time the player may fire again
    private Camera mainCamera;
    private Vector2 screenBoundsMin;
    private Vector2 screenBoundsMax;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void Start()
    {
        // Cache the world-space screen edges so we can clamp the ship position.
        float camHalfHeight = mainCamera.orthographicSize;
        float camHalfWidth  = mainCamera.orthographicSize * mainCamera.aspect;
        Vector3 camPos      = mainCamera.transform.position;

        screenBoundsMin = new Vector2(camPos.x - camHalfWidth,  camPos.y - camHalfHeight);
        screenBoundsMax = new Vector2(camPos.x + camHalfWidth,  camPos.y + camHalfHeight);
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    // -----------------------------------------------------------------------
    // Movement
    // -----------------------------------------------------------------------

    /// <summary>
    /// Reads Arrow Key input and moves the Rigidbody2D accordingly.
    /// Clamps position within screen bounds each frame.
    /// </summary>
    private void HandleMovement()
    {
        // GetAxisRaw gives -1, 0, or 1 with no smoothing — good for a spaceship feel.
        float horizontal = Input.GetAxisRaw("Horizontal"); // ← / →
        float vertical   = Input.GetAxisRaw("Vertical");   // ↑ / ↓

        Vector2 direction = new Vector2(horizontal, vertical).normalized;
        Vector2 newPos    = rb.position + direction * moveSpeed * Time.deltaTime;

        // Clamp within screen edges so the ship stays visible.
        newPos.x = Mathf.Clamp(newPos.x, screenBoundsMin.x, screenBoundsMax.x);
        newPos.y = Mathf.Clamp(newPos.y, screenBoundsMin.y, screenBoundsMax.y);

        rb.MovePosition(newPos);
    }

    // -----------------------------------------------------------------------
    // Shooting
    // -----------------------------------------------------------------------

    /// <summary>
    /// Spawns a Laser prefab above the spaceship when Space is pressed,
    /// respecting the fire-rate cooldown.
    /// </summary>
    private void HandleShooting()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            // Calculate world-space spawn position.
            Vector2 spawnPos = (Vector2)transform.position + laserSpawnOffset;

            Instantiate(laserPrefab, spawnPos, Quaternion.identity);
        }
    }

    // -----------------------------------------------------------------------
    // Collision Detection
    // -----------------------------------------------------------------------

    /// <summary>
    /// Called by the physics engine when this collider contacts another.
    /// Asteroids trigger the Game Over flow; stars are handled by Star.cs via triggers.
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            // Deduct points for hitting an asteroid.
            GameManager.Instance.DeductAsteroidPoints();

            // Destroy the asteroid on impact.
            Destroy(collision.gameObject);

            // End the game.
            GameManager.Instance.EndGame();
        }
    }
}
