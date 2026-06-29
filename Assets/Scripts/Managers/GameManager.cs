/// <summary>
/// GameManager.cs
/// ---------------
/// Singleton that persists across scenes and serves as the central hub for:
///   - Score tracking (add / deduct / reset)
///   - Scene transitions (MainMenu → Gameplay → EndGame)
///   - Game-state signaling (game over)
///
/// Usage:
///   Attach this script to an empty GameObject called "GameManager" in the
///   MainMenu scene.  DontDestroyOnLoad keeps it alive for the entire session.
/// </summary>

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // -----------------------------------------------------------------------
    // Singleton
    // -----------------------------------------------------------------------

    /// <summary>Global access point — use GameManager.Instance anywhere.</summary>
    public static GameManager Instance { get; private set; }

    // -----------------------------------------------------------------------
    // Scene name constants (must match the names in Build Settings)
    // -----------------------------------------------------------------------

    public const string SCENE_MAIN_MENU = "MainMenu";
    public const string SCENE_GAMEPLAY  = "Gameplay";
    public const string SCENE_END_GAME  = "EndGame";

    // -----------------------------------------------------------------------
    // Score
    // -----------------------------------------------------------------------

    /// <summary>Current score — read-only from outside; modified via public methods.</summary>
    public int Score { get; private set; }

    /// <summary>Points awarded for each collected star.</summary>
    [Tooltip("Points awarded per star collected.")]
    [SerializeField] private int pointsPerStar = 10;

    /// <summary>Points deducted when the spaceship is hit by an asteroid.</summary>
    [Tooltip("Points deducted on asteroid collision.")]
    [SerializeField] private int pointsDeductedPerAsteroid = 5;

    // -----------------------------------------------------------------------
    // Unity Lifecycle
    // -----------------------------------------------------------------------

    private void Awake()
    {
        // --- Singleton enforcement ---
        if (Instance != null && Instance != this)
        {
            // A GameManager already exists; destroy this duplicate.
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Keep this object alive when loading new scenes.
        DontDestroyOnLoad(gameObject);
    }

    // -----------------------------------------------------------------------
    // Score API
    // -----------------------------------------------------------------------

    /// <summary>Call this when the player collects a star.</summary>
    public void AddStarPoints()
    {
        Score += pointsPerStar;
        Debug.Log($"[GameManager] Star collected! Score = {Score}");
    }

    /// <summary>Call this when an asteroid hits the player.</summary>
    public void DeductAsteroidPoints()
    {
        Score = Mathf.Max(0, Score - pointsDeductedPerAsteroid); // clamp to 0
        Debug.Log($"[GameManager] Asteroid hit! Score = {Score}");
    }

    /// <summary>Resets the score to zero — call before starting a new game.</summary>
    public void ResetScore()
    {
        Score = 0;
    }

    // -----------------------------------------------------------------------
    // Scene Transition API
    // -----------------------------------------------------------------------

    /// <summary>Loads the main menu scene.</summary>
    public void LoadMainMenu()
    {
        ResetScore();
        SceneManager.LoadScene(SCENE_MAIN_MENU);
    }

    /// <summary>Starts a new game: resets score and loads the gameplay scene.</summary>
    public void StartGame()
    {
        ResetScore();
        SceneManager.LoadScene(SCENE_GAMEPLAY);
    }

    /// <summary>Ends the game and transitions to the end-game scene.</summary>
    public void EndGame()
    {
        Debug.Log($"[GameManager] Game over! Final score = {Score}");
        SceneManager.LoadScene(SCENE_END_GAME);
    }

    /// <summary>Quits the application (works in builds; no-op in the Editor).</summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
