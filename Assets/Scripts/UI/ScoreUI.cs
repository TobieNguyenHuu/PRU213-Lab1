/// <summary>
/// ScoreUI.cs
/// -----------
/// In-game HUD element that displays the live score during gameplay.
///
/// Updates every frame so the player sees their score change in real time
/// as they collect stars or get hit by asteroids.
///
/// Scene Setup:
///   Canvas (Screen Space — Overlay)
///   └── ScoreText (TextMeshProUGUI) ← assign to "scoreText" field
///       Position: top-left corner, e.g. Anchor = Top Left, Pos (20, -20)
///
/// Attach this script to the ScoreText GameObject (or any GameObject in the
/// Gameplay scene Canvas).
/// </summary>

using UnityEngine;
using TMPro;  // TextMeshPro — swap for UnityEngine.UI.Text if not using TMP

public class ScoreUI : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("The TextMeshProUGUI element that displays the score.")]
    [SerializeField] private TextMeshProUGUI scoreText;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Update()
    {
        // Refresh the displayed score every frame.
        if (scoreText != null && GameManager.Instance != null)
            scoreText.text = $"Score: {GameManager.Instance.Score}";
    }
}
