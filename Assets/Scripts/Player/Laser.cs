/// <summary>
/// Laser.cs
/// ---------
/// Controls a single laser projectile fired by the spaceship.
///
/// Responsibilities:
///   - Move upward (in +Y direction) at a constant speed.
///   - Destroy itself when it exits the visible camera area.
///   - Destroy an Asteroid it hits (and destroy itself on impact).
///
/// Required Components (attach to the Laser prefab):
///   - Rigidbody2D  (Body Type: Kinematic, Gravity Scale: 0)
///   - Collider2D   (Is Trigger: true — so it passes through but fires OnTriggerEnter2D)
///   - SpriteRenderer (a thin vertical rectangle sprite works well)
///
/// Tags:
///   - The Laser prefab should be tagged "Laser".
///   - Asteroid GameObjects should be tagged "Asteroid".
/// </summary>

using UnityEngine;

public class Laser : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("Speed at which the laser travels upward (units/second).")]
    [SerializeField] private float speed = 10f;

    [Tooltip("How long (seconds) before the laser auto-destroys if nothing is hit.")]
    [SerializeField] private float lifetime = 3f;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        // Auto-destroy after 'lifetime' seconds to avoid infinite lasers.
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Move the laser upward in world space each frame.
        transform.Translate(Vector2.up * speed * Time.deltaTime, Space.World);
    }

    // -----------------------------------------------------------------------
    // Collision / Trigger Detection
    // -----------------------------------------------------------------------

    /// <summary>
    /// Because the laser Collider2D is set to "Is Trigger", this method fires
    /// when the laser overlaps another collider.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            // Destroy the asteroid.
            Destroy(other.gameObject);

            // Destroy this laser.
            Destroy(gameObject);
        }
    }
}
