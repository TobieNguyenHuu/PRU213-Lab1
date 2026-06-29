/// <summary>
/// EndGameUI.cs
/// -------------
/// Controls the End Game scene UI.
///
/// Features:
///   - Displays the final score retrieved from GameManager.
///   - "Play Again" button → restarts the game.
///   - "Main Menu"  button → returns to the main menu.
///   - "Quit"       button → closes the application.
///
/// Scene Setup (Hierarchy example):
///   Canvas
///   └── EndGamePanel
///       ├── GameOverText   (TextMeshProUGUI)
///       ├── ScoreText      (TextMeshProUGUI) ← assign to "scoreText" field
///       ├── PlayAgainButton (Button) ← OnClick → EndGameUI.OnPlayAgainClicked
///       ├── MainMenuButton  (Button) ← OnClick → EndGameUI.OnMainMenuClicked
///       └── QuitButton      (Button) ← OnClick → EndGameUI.OnQuitClicked
/// </summary>

using UnityEngine;
using TMPro;  // TextMeshPro — if not using TMP, swap for UnityEngine.UI.Text

public class EndGameUI : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("Text element that displays the final score.")]
    [SerializeField] private TextMeshProUGUI scoreText;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        DisplayScore();
    }

    // -----------------------------------------------------------------------
    // Private helpers
    // -----------------------------------------------------------------------

    /// <summary>Reads the final score from GameManager and updates the UI text.</summary>
    private void DisplayScore()
    {
        if (scoreText != null && GameManager.Instance != null)
            scoreText.text = $"Final Score: {GameManager.Instance.Score}";
    }

    // -----------------------------------------------------------------------
    // Button Callbacks
    // -----------------------------------------------------------------------

    /// <summary>Called by the Play Again button — resets and reloads the gameplay scene.</summary>
    public void OnPlayAgainClicked()
    {
        GameManager.Instance.StartGame();
    }

    /// <summary>Called by the Main Menu button — returns to the main menu.</summary>
    public void OnMainMenuClicked()
    {
        GameManager.Instance.LoadMainMenu();
    }

    /// <summary>Called by the Quit button — exits the application.</summary>
    public void OnQuitClicked()
    {
        GameManager.Instance.QuitGame();
    }
}
