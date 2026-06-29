/// <summary>
/// StarSpawner.cs
/// ---------------
/// Scatters collectible stars throughout the Gameplay scene and respawns them
/// as they are collected so there are always stars to chase.
///
/// Inspector Setup:
///   - Drag the Star prefab into "starPrefab".
///   - Set targetStarCount — the spawner will top up to this count periodically.
///   - Set spawnCheckInterval — how often (seconds) the spawner checks and tops up.
/// </summary>

using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("Star prefab to instantiate.")]
    [SerializeField] private GameObject starPrefab;

    [Tooltip("Number of stars to maintain in the scene at all times.")]
    [SerializeField] private int targetStarCount = 8;

    [Tooltip("How often (seconds) the spawner checks and tops up star count.")]
    [SerializeField] private float spawnCheckInterval = 2f;

    [Tooltip("Margin from screen edges to avoid spawning stars right at the border.")]
    [SerializeField] private float edgeMargin = 0.5f;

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

        // Spawn the initial batch of stars immediately.
        TopUpStars();

        // Periodically check and replenish collected stars.
        InvokeRepeating(nameof(TopUpStars), spawnCheckInterval, spawnCheckInterval);
    }

    // -----------------------------------------------------------------------
    // Spawn logic
    // -----------------------------------------------------------------------

    /// <summary>
    /// Counts current stars in the scene and spawns more until targetStarCount is reached.
    /// </summary>
    private void TopUpStars()
    {
        int currentCount = GameObject.FindGameObjectsWithTag("Star").Length;
        int deficit      = targetStarCount - currentCount;

        for (int i = 0; i < deficit; i++)
            SpawnStar();
    }

    /// <summary>Instantiates a star at a random position inside the visible play area.</summary>
    private void SpawnStar()
    {
        Vector2 spawnPos = new Vector2(
            Random.Range(-camHalfWidth  + edgeMargin, camHalfWidth  - edgeMargin),
            Random.Range(-camHalfHeight + edgeMargin, camHalfHeight - edgeMargin)
        );

        Instantiate(starPrefab, spawnPos, Quaternion.identity);
    }
}
