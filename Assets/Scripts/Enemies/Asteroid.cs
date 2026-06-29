/// <summary>
/// Asteroid.cs
/// ------------
/// Drives a single asteroid's random movement and rotation in the Gameplay scene.
///
/// Behaviour:
///   - On spawn, chooses a random direction and speed within inspector-set ranges.
///   - Rotates continuously to give a natural tumbling look.
///   - Wraps around the screen edges (exits one side, reappears on the opposite side)
///     so the scene always feels full of asteroids.
///   - Collision with the player is handled in PlayerController.OnCollisionEnter2D.
///
/// Required Components (attach to the Asteroid prefab):
///   - Rigidbody2D  (Body Type: Kinematic, Gravity Scale: 0)
///   - Collider2D   (Is Trigger: false)
///   - SpriteRenderer
///
/// Tags:
///   - This GameObject must be tagged "Asteroid".
/// </summary>

using UnityEngine;

public class Asteroid : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Header("Movement")]
    [Tooltip("Minimum movement speed (units/second).")]
    [SerializeField] private float minSpeed = 1f;

    [Tooltip("Maximum movement speed (units/second).")]
    [SerializeField] private float maxSpeed = 3f;

    [Header("Rotation")]
    [Tooltip("Minimum rotation speed (degrees/second).")]
    [SerializeField] private float minRotationSpeed = 20f;

    [Tooltip("Maximum rotation speed (degrees/second).")]
    [SerializeField] private float maxRotationSpeed = 90f;

    // -----------------------------------------------------------------------
    // Private state
    // -----------------------------------------------------------------------

    private Vector2 moveDirection;    // Randomised on Start
    private float   moveSpeed;        // Randomised on Start
    private float   rotationSpeed;    // Randomised on Start

    private Camera  mainCamera;
    private float   camHalfHeight;
    private float   camHalfWidth;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        mainCamera    = Camera.main;
        camHalfHeight = mainCamera.orthographicSize;
        camHalfWidth  = mainCamera.orthographicSize * mainCamera.aspect;

        // Pick a random direction (any angle), speed, and rotation speed.
        float angle   = Random.Range(0f, 360f);
        moveDirection = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad),
                                    Mathf.Sin(angle * Mathf.Deg2Rad));

        moveSpeed     = Random.Range(minSpeed, maxSpeed);
        rotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed)
                        * (Random.value > 0.5f ? 1f : -1f); // random CW or CCW
    }

    private void Update()
    {
        Move();
        WrapAroundScreen();
    }

    // -----------------------------------------------------------------------
    // Private helpers
    // -----------------------------------------------------------------------

    /// <summary>Translates the asteroid along its randomised direction each frame.</summary>
    private void Move()
    {
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// If the asteroid moves beyond a screen edge, teleport it to the opposite side.
    /// This creates an infinite-field illusion without spawning/destroying objects.
    /// </summary>
    private void WrapAroundScreen()
    {
        Vector3 pos = transform.position;

        if (pos.x >  camHalfWidth)  pos.x = -camHalfWidth;
        if (pos.x < -camHalfWidth)  pos.x =  camHalfWidth;
        if (pos.y >  camHalfHeight) pos.y = -camHalfHeight;
        if (pos.y < -camHalfHeight) pos.y =  camHalfHeight;

        transform.position = pos;
    }
}
