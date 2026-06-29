/// <summary>
/// SpaceExplorerSetup.cs  (Editor-only)
/// ----------------------------------------
/// One-click scene-setup tool for the Space Explorer Lab 1 project.
///
/// Run via: Unity menu  →  Tools → Space Explorer → Setup All Scenes
///
/// What it does:
///   1. Creates Prefabs: Spaceship, Laser, Asteroid, Star
///   2. Builds MainMenu scene hierarchy and wires up buttons
///   3. Builds Gameplay scene hierarchy and assigns prefab references
///   4. Builds EndGame scene hierarchy and wires up buttons
/// </summary>

using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using TMPro;
using UnityEngine.EventSystems;

public static class SpaceExplorerSetup
{
    // -----------------------------------------------------------------------
    // Menu items
    // -----------------------------------------------------------------------

    [MenuItem("Tools/Space Explorer/Setup All Scenes")]
    public static void SetupAll()
    {
        // Save current scene first
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

        // Step 1 — prefabs (must exist before scenes reference them)
        CreatePrefabs();

        // Step 2 — scenes
        SetupMainMenuScene();
        SetupGameplayScene();
        SetupEndGameScene();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SpaceExplorer] ✓ All scenes and prefabs created successfully!");
    }

    [MenuItem("Tools/Space Explorer/Create Prefabs Only")]
    public static void CreatePrefabsOnly()
    {
        CreatePrefabs();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    // -----------------------------------------------------------------------
    // Prefab creation
    // -----------------------------------------------------------------------

    static void CreatePrefabs()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Materials");

        CreateSpaceshipPrefab();
        CreateLaserPrefab();
        CreateAsteroidPrefab();
        CreateStarPrefab();

        Debug.Log("[SpaceExplorer] Prefabs created in Assets/Prefabs/");
    }

    static void CreateSpaceshipPrefab()
    {
        GameObject go = new GameObject("Spaceship");

        // Sprite renderer — triangle sprite, cyan colour
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetBuiltinSprite("Triangle");
        sr.color = new Color(0f, 1f, 1f);  // cyan

        // Physics
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        var col = go.AddComponent<PolygonCollider2D>();

        // Script
        go.AddComponent<PlayerController>();

        // Tag
        go.tag = "Player";

        SavePrefab(go, "Assets/Prefabs/Spaceship.prefab");
    }

    static void CreateLaserPrefab()
    {
        GameObject go = new GameObject("Laser");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetBuiltinSprite("Capsule");
        sr.color = Color.red;
        go.transform.localScale = new Vector3(0.15f, 0.5f, 1f);

        var col = go.AddComponent<CapsuleCollider2D>();
        col.isTrigger = true;

        go.AddComponent<Laser>();
        go.tag = "Laser";

        SavePrefab(go, "Assets/Prefabs/Laser.prefab");
    }

    static void CreateAsteroidPrefab()
    {
        GameObject go = new GameObject("Asteroid");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetBuiltinSprite("Circle");
        sr.color = new Color(0.6f, 0.4f, 0.2f);  // brown

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = false;

        go.AddComponent<Asteroid>();
        go.tag = "Asteroid";

        SavePrefab(go, "Assets/Prefabs/Asteroid.prefab");
    }

    static void CreateStarPrefab()
    {
        GameObject go = new GameObject("Star");

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetBuiltinSprite("Circle");
        sr.color = Color.yellow;
        go.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        go.AddComponent<Star>();
        go.tag = "Star";

        SavePrefab(go, "Assets/Prefabs/Star.prefab");
    }

    // -----------------------------------------------------------------------
    // MainMenu scene
    // -----------------------------------------------------------------------

    static void SetupMainMenuScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);

        // Clear existing objects
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // ── Camera ──────────────────────────────────────────────────────────
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.15f);
        camGo.AddComponent<AudioListener>();

        // ── GameManager ─────────────────────────────────────────────────────
        var gmGo = new GameObject("GameManager");
        gmGo.AddComponent<GameManager>();

        // ── EventSystem ─────────────────────────────────────────────────────
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<StandaloneInputModule>();

        // ── Canvas ──────────────────────────────────────────────────────────
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        // Background image (dark blue panel)
        var bgGo = CreateUIPanelUnder(canvasGo, "Background", new Color(0.05f, 0.05f, 0.2f, 1f));
        var bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;

        // Title text
        var titleGo = CreateTMPTextUnder(canvasGo, "TitleText", "SPACE EXPLORER", 64, Color.white);
        SetAnchoredPosition(titleGo, new Vector2(0, 150));

        // Play button
        var playBtn = CreateButtonUnder(canvasGo, "PlayButton", "▶  PLAY", new Color(0.1f, 0.6f, 0.1f));
        SetAnchoredPosition(playBtn, new Vector2(0, 30));

        // Instructions button
        var instrBtn = CreateButtonUnder(canvasGo, "InstructionsButton", "ℹ  HOW TO PLAY", new Color(0.1f, 0.3f, 0.7f));
        SetAnchoredPosition(instrBtn, new Vector2(0, -60));

        // Instructions panel (hidden by default)
        var instrPanelGo = CreateUIPanelUnder(canvasGo, "InstructionsPanel", new Color(0f, 0f, 0.1f, 0.95f));
        instrPanelGo.SetActive(false);
        var panelRect = instrPanelGo.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.2f, 0.15f);
        panelRect.anchorMax = new Vector2(0.8f, 0.85f);
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;

        var instrTextGo = CreateTMPTextUnder(instrPanelGo, "InstructionsText",
            "CONTROLS\n\nArrow Keys — Move\nSpace      — Fire laser\n\nOBJECTIVE\n\nCollect stars (+10 pts each)\nShoot asteroids to clear the way\nAVOID asteroids — they end the game!",
            22, Color.white);
        var instrTextRect = instrTextGo.GetComponent<RectTransform>();
        instrTextRect.anchorMin = new Vector2(0.05f, 0.15f);
        instrTextRect.anchorMax = new Vector2(0.95f, 0.9f);
        instrTextRect.offsetMin = instrTextRect.offsetMax = Vector2.zero;

        var closeBtn = CreateButtonUnder(instrPanelGo, "CloseButton", "✕  CLOSE", new Color(0.6f, 0.1f, 0.1f));
        SetAnchoredPosition(closeBtn, new Vector2(0, -120));

        // ── MainMenu script ──────────────────────────────────────────────────
        var mainMenuScript = canvasGo.AddComponent<MainMenu>();
        SetPrivateField(mainMenuScript, "instructionsPanel", instrPanelGo);

        // ── Wire button OnClick events ───────────────────────────────────────
        WireButtonClick(playBtn.GetComponent<Button>(), mainMenuScript, "OnPlayClicked");
        WireButtonClick(instrBtn.GetComponent<Button>(), mainMenuScript, "OnInstructionsClicked");
        WireButtonClick(closeBtn.GetComponent<Button>(), mainMenuScript, "OnCloseInstructionsClicked");

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[SpaceExplorer] MainMenu scene built.");
    }

    // -----------------------------------------------------------------------
    // Gameplay scene
    // -----------------------------------------------------------------------

    static void SetupGameplayScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity", OpenSceneMode.Single);

        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // ── Camera ──────────────────────────────────────────────────────────
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.1f);
        camGo.AddComponent<AudioListener>();

        // ── Event System ────────────────────────────────────────────────────
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<StandaloneInputModule>();

        // ── Load prefabs ─────────────────────────────────────────────────────
        var spaceshipPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Spaceship.prefab");
        var asteroidPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Asteroid.prefab");
        var starPrefab      = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Star.prefab");
        var laserPrefab     = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Laser.prefab");

        // ── Spaceship ────────────────────────────────────────────────────────
        GameObject spaceship;
        if (spaceshipPrefab != null)
        {
            spaceship = (GameObject)PrefabUtility.InstantiatePrefab(spaceshipPrefab);
            spaceship.name = "Spaceship";
        }
        else
        {
            spaceship = new GameObject("Spaceship");
            spaceship.tag = "Player";
            var sr = spaceship.AddComponent<SpriteRenderer>();
            sr.sprite = GetBuiltinSprite("Triangle");
            sr.color = Color.cyan;
            var rb = spaceship.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            spaceship.AddComponent<PolygonCollider2D>();
            spaceship.AddComponent<PlayerController>();
        }
        spaceship.transform.position = new Vector3(0, -3f, 0);

        // Wire laser prefab into PlayerController
        var pc = spaceship.GetComponent<PlayerController>();
        if (pc != null && laserPrefab != null)
            SetPrivateField(pc, "laserPrefab", laserPrefab);

        // ── Spawners ─────────────────────────────────────────────────────────
        var spawnersParent = new GameObject("Spawners");

        var asteroidSpawnerGo = new GameObject("AsteroidSpawner");
        asteroidSpawnerGo.transform.SetParent(spawnersParent.transform);
        var asteroidSpawner = asteroidSpawnerGo.AddComponent<AsteroidSpawner>();
        if (asteroidPrefab != null)
            SetPrivateField(asteroidSpawner, "asteroidPrefab", asteroidPrefab);

        var starSpawnerGo = new GameObject("StarSpawner");
        starSpawnerGo.transform.SetParent(spawnersParent.transform);
        var starSpawner = starSpawnerGo.AddComponent<StarSpawner>();
        if (starPrefab != null)
            SetPrivateField(starSpawner, "starPrefab", starPrefab);

        // ── HUD Canvas ──────────────────────────────────────────────────────
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        var scoreTextGo = CreateTMPTextUnder(canvasGo, "ScoreText", "Score: 0", 36, Color.white);
        var scoreRect = scoreTextGo.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0, 1);
        scoreRect.anchorMax = new Vector2(0, 1);
        scoreRect.pivot     = new Vector2(0, 1);
        scoreRect.anchoredPosition = new Vector2(20, -20);
        scoreRect.sizeDelta = new Vector2(300, 60);

        var scoreUI = scoreTextGo.AddComponent<ScoreUI>();
        SetPrivateField(scoreUI, "scoreText", scoreTextGo.GetComponent<TextMeshProUGUI>());

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[SpaceExplorer] Gameplay scene built.");
    }

    // -----------------------------------------------------------------------
    // EndGame scene
    // -----------------------------------------------------------------------

    static void SetupEndGameScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/EndGame.unity", OpenSceneMode.Single);

        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // ── Camera ──────────────────────────────────────────────────────────
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.02f, 0.05f);
        camGo.AddComponent<AudioListener>();

        // ── EventSystem ─────────────────────────────────────────────────────
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<StandaloneInputModule>();

        // ── Canvas ──────────────────────────────────────────────────────────
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        // Background
        var bgGo = CreateUIPanelUnder(canvasGo, "Background", new Color(0.05f, 0.02f, 0.08f, 1f));
        var bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;

        // EndGame panel
        var panelGo = CreateUIPanelUnder(canvasGo, "EndGamePanel", new Color(0, 0, 0, 0));
        var panelRect = panelGo.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.2f, 0.1f);
        panelRect.anchorMax = new Vector2(0.8f, 0.9f);
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;

        var gameOverGo = CreateTMPTextUnder(panelGo, "GameOverText", "GAME OVER", 72, Color.red);
        SetAnchoredPosition(gameOverGo, new Vector2(0, 180));

        var scoreTextGo = CreateTMPTextUnder(panelGo, "ScoreText", "Final Score: 0", 48, Color.white);
        SetAnchoredPosition(scoreTextGo, new Vector2(0, 80));

        var playAgainBtn = CreateButtonUnder(panelGo, "PlayAgainButton", "▶  PLAY AGAIN", new Color(0.1f, 0.6f, 0.1f));
        SetAnchoredPosition(playAgainBtn, new Vector2(0, -30));

        var mainMenuBtn = CreateButtonUnder(panelGo, "MainMenuButton", "⌂  MAIN MENU", new Color(0.1f, 0.3f, 0.7f));
        SetAnchoredPosition(mainMenuBtn, new Vector2(0, -110));

        var quitBtn = CreateButtonUnder(panelGo, "QuitButton", "✕  QUIT", new Color(0.5f, 0.1f, 0.1f));
        SetAnchoredPosition(quitBtn, new Vector2(0, -190));

        // ── EndGameUI script ─────────────────────────────────────────────────
        var endGameUI = panelGo.AddComponent<EndGameUI>();
        SetPrivateField(endGameUI, "scoreText", scoreTextGo.GetComponent<TextMeshProUGUI>());

        WireButtonClick(playAgainBtn.GetComponent<Button>(), endGameUI, "OnPlayAgainClicked");
        WireButtonClick(mainMenuBtn.GetComponent<Button>(),  endGameUI, "OnMainMenuClicked");
        WireButtonClick(quitBtn.GetComponent<Button>(),      endGameUI, "OnQuitClicked");

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[SpaceExplorer] EndGame scene built.");
    }

    // -----------------------------------------------------------------------
    // UI helpers
    // -----------------------------------------------------------------------

    static GameObject CreateUIPanelUnder(GameObject parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400, 300);
        return go;
    }

    static GameObject CreateTMPTextUnder(GameObject parent, string name, string text, int fontSize, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(600, 80);
        return go;
    }

    static GameObject CreateButtonUnder(GameObject parent, string name, string label, Color bgColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = bgColor * 1.3f;
        colors.pressedColor     = bgColor * 0.7f;
        btn.colors = colors;

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(280, 60);

        // Label
        var labelGo = new GameObject("Text");
        labelGo.transform.SetParent(go.transform, false);
        var tmp = labelGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        var lrt = labelGo.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;

        return go;
    }

    static void SetAnchoredPosition(GameObject go, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt != null) rt.anchoredPosition = pos;
    }

    // -----------------------------------------------------------------------
    // Reflection helper — sets a [SerializeField] private field
    // -----------------------------------------------------------------------

    static void SetPrivateField(object target, string fieldName, object value)
    {
        var type = target.GetType();
        while (type != null)
        {
            var fi = type.GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            if (fi != null) { fi.SetValue(target, value); return; }
            type = type.BaseType;
        }
        Debug.LogWarning($"[SpaceExplorer] Field '{fieldName}' not found on {target.GetType().Name}");
    }

    // -----------------------------------------------------------------------
    // Button onClick wiring
    // -----------------------------------------------------------------------

    static void WireButtonClick(Button btn, object target, string methodName)
    {
        if (btn == null) return;
        var method = target.GetType().GetMethod(methodName,
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        if (method == null)
        {
            Debug.LogWarning($"[SpaceExplorer] Method '{methodName}' not found.");
            return;
        }
        var action = (UnityEngine.Events.UnityAction)
            System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, method);
        UnityEventTools.AddPersistentListener(btn.onClick, action);
    }

    // -----------------------------------------------------------------------
    // Asset helpers
    // -----------------------------------------------------------------------

    static void SavePrefab(GameObject go, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            var parts = path.Split('/');
            var parent = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var full = parent + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(full))
                    AssetDatabase.CreateFolder(parent, parts[i]);
                parent = full;
            }
        }
    }

    static Sprite GetBuiltinSprite(string name)
    {
        // Load Unity's built-in primitive sprites
        var allSprites = Resources.FindObjectsOfTypeAll<Sprite>();
        foreach (var s in allSprites)
            if (s.name == name) return s;

        // Fallback: use a plain white square
        var tex = new Texture2D(64, 64);
        var pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
    }
}
