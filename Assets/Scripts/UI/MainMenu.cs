/// <summary>
/// MainMenu.cs
/// ------------
/// Controls the Main Menu scene UI.
///
/// Features:
///   - Play button  → calls GameManager.StartGame() to load the Gameplay scene.
///   - Instructions button → toggles an Instructions panel on/off.
///   - Close/Back button on the Instructions panel → hides the panel.
///
/// Scene Setup (Hierarchy example):
///   Canvas
///   ├── MainMenuPanel
///   │   ├── TitleText          (TextMeshProUGUI)
///   │   ├── PlayButton         (Button) ← wire OnClick to MainMenu.OnPlayClicked
///   │   └── InstructionsButton (Button) ← wire OnClick to MainMenu.OnInstructionsClicked
///   └── InstructionsPanel      ← assign to "instructionsPanel" field; default Active = false
///       ├── InstructionsText   (TextMeshProUGUI)
///       └── CloseButton        (Button) ← wire OnClick to MainMenu.OnCloseInstructionsClicked
/// </summary>

using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Inspector-exposed fields
    // -----------------------------------------------------------------------

    [Tooltip("The panel GameObject that displays game instructions. Set inactive by default.")]
    [SerializeField] private GameObject instructionsPanel;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Start()
    {
        // Ensure the instructions panel is hidden when the scene loads.
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    // -----------------------------------------------------------------------
    // Button Callbacks  (wire these up in the Inspector via Button.OnClick())
    // -----------------------------------------------------------------------

    /// <summary>
    /// Called by the Play button.
    /// Resets score and loads the Gameplay scene.
    /// </summary>
    public void OnPlayClicked()
    {
        GameManager.Instance.StartGame();
    }

    /// <summary>
    /// Called by the Instructions button.
    /// Toggles the instructions panel visibility.
    /// </summary>
    public void OnInstructionsClicked()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
    }

    /// <summary>
    /// Called by the Close/Back button inside the Instructions panel.
    /// Hides the instructions panel.
    /// </summary>
    public void OnCloseInstructionsClicked()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }
}
