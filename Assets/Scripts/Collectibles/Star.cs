/// <summary>
/// Star.cs
/// --------
/// Represents a collectible star in the Gameplay scene.
///
/// Behaviour:
///   - Floats gently (optional subtle scale pulse for visual appeal).
///   - When the player's spaceship overlaps it, awards points and destroys itself.
///
/// Required Components (attach to the Star prefab):
///   - Collider2D   (Is Trigger: TRUE — so the player passes through without bouncing)
///   - SpriteRenderer (a star/circle sprite)
///
/// Tags:
///   - This GameObject must be tagged "Star".
///   - The player GameObject must be tagged "Player".
/// </summary>

using UnityEngine;

public class Star : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Header("Pulse Animation (optional)")]
    [Tooltip("Enable a subtle scale-pulse effect to make stars visible.")]
    [SerializeField] private bool enablePulse = true;

    [Tooltip("How fast the star pulses (cycles per second).")]
    [SerializeField] private float pulseFrequency = 1.5f;

    [Tooltip("How much the star scale changes during a pulse (0 = none, 0.2 = 20%).")]
    [SerializeField] private float pulseAmplitude = 0.15f;

    // -----------------------------------------------------------------------
    // Private state
    // -----------------------------------------------------------------------

    private Vector3 originalScale;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (enablePulse)
            AnimatePulse();
    }

    // -----------------------------------------------------------------------
    // Trigger Detection
    // -----------------------------------------------------------------------

    /// <summary>
    /// Fires when the player's collider overlaps this star's trigger collider.
    /// Awards points via GameManager and removes the star from the scene.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Award star points.
            GameManager.Instance.AddStarPoints();

            // Remove this star from the scene.
            Destroy(gameObject);
        }
    }

    // -----------------------------------------------------------------------
    // Visual helpers
    // -----------------------------------------------------------------------

    /// <summary>Applies a sinusoidal scale pulse to draw the player's attention.</summary>
    private void AnimatePulse()
    {
        float scale    = 1f + pulseAmplitude * Mathf.Sin(Time.time * pulseFrequency * Mathf.PI * 2f);
        transform.localScale = originalScale * scale;
    }
}
