/// <summary>
/// AsteroidSpawner.cs
/// -------------------
/// Populates the Gameplay scene with a set number of asteroids at random positions
/// along the screen edges, then periodically spawns additional asteroids over time
/// to keep the difficulty increasing.
///
/// Inspector Setup:
///   - Drag the Asteroid prefab into "asteroidPrefab".
///   - Set initialCount for the asteroids present at game start.
///   - Set spawnInterval to control how often new asteroids appear.
///   - Set maxAsteroids to cap total active asteroids.
/// </summary>

using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("Asteroid prefab to instantiate.")]
    [SerializeField] private GameObject asteroidPrefab;

    [Tooltip("Number of asteroids spawned immediately at game start.")]
    [SerializeField] private int initialCount = 6;

    [Tooltip("Seconds between each periodic spawn after the initial batch.")]
    [SerializeField] private float spawnInterval = 4f;

    [Tooltip("Maximum number of asteroids allowed in the scene at once.")]
    [SerializeField] private int maxAsteroids = 15;

    // -----------------------------------------------------------------------
    // Private state
    // -----------------------------------------------------------------------

    private Camera mainCamera;
    private float  camHalfHeight;
    private float  camHalfWidth;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        mainCamera    = Camera.main;
        camHalfHeight = mainCamera.orthographicSize;
        camHalfWidth  = mainCamera.orthographicSize * mainCamera.aspect;

        // Spawn the initial batch.
        for (int i = 0; i < initialCount; i++)
            SpawnAsteroid();

        // Schedule periodic spawning.
        InvokeRepeating(nameof(TrySpawnAsteroid), spawnInterval, spawnInterval);
    }

    // -----------------------------------------------------------------------
    // Spawn logic
    // -----------------------------------------------------------------------

    /// <summary>
    /// Spawns one asteroid only if the current count is below the cap.
    /// Called by InvokeRepeating.
    /// </summary>
    private void TrySpawnAsteroid()
    {
        // Count active asteroids using the tag (lightweight for small counts).
        if (GameObject.FindGameObjectsWithTag("Asteroid").Length < maxAsteroids)
            SpawnAsteroid();
    }

    /// <summary>
    /// Instantiates an asteroid at a random position along one of the four screen edges
    /// so it appears to fly in from outside the play area.
    /// </summary>
    private void SpawnAsteroid()
    {
        Vector2 spawnPos = GetRandomEdgePosition();
        Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
    }

    /// <summary>Returns a world-space point randomly chosen on one of the four screen edges.</summary>
    private Vector2 GetRandomEdgePosition()
    {
        // Pick which edge: 0 = top, 1 = bottom, 2 = left, 3 = right.
        int edge = Random.Range(0, 4);

        return edge switch
        {
            0 => new Vector2(Random.Range(-camHalfWidth, camHalfWidth),  camHalfHeight),
            1 => new Vector2(Random.Range(-camHalfWidth, camHalfWidth), -camHalfHeight),
            2 => new Vector2(-camHalfWidth, Random.Range(-camHalfHeight, camHalfHeight)),
            _ => new Vector2( camHalfWidth, Random.Range(-camHalfHeight, camHalfHeight)),
        };
    }
}
