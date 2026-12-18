using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Level3Builder
{
    private const string Source = "Assets/Scenes/Level_2.unity";
    private const string Target = "Assets/Scenes/Level_3.unity";
    private const string ArtFolder = "Assets/Generated/Level3";
    private static readonly Vector2 Level3ExitZoneSize = new Vector2(3.0f, 2.8f);

    [MenuItem("Tools/Codex/Build Level 3")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Target) != null)
        {
            Debug.LogError("Level_3.unity already exists; keeping it intact.");
            return;
        }

        if (!AssetDatabase.CopyAsset(Source, Target))
            throw new InvalidOperationException("Could not copy Level_2 scene.");
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.OpenScene(Target, OpenSceneMode.Additive);
        try
        {
            BuildScene(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save Level_3 scene.");
        }
        finally
        {
            EditorSceneManager.CloseScene(scene, true);
        }

        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(s => s.path == Target))
        {
            scenes.Add(new EditorBuildSettingsScene(Target, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        WireLevel2WinButton();
        AssetDatabase.SaveAssets();
        Debug.Log("Level 3 created, saved, and added to Build Settings.");
    }

    private static readonly string[] Level3PlatformNames = {
        "L3 Start", "L3 First step", "L3 Spike crossing", "L3 Lower patrol",
        "L3 Left climb", "L3 Middle route", "L3 Right climb", "L3 Upper route",
        "L3 Left upper step"
    };

    [MenuItem("Tools/Codex/Update Level 3 Platforms and Walls")]
    public static void UpdateLevel3PlatformsAndWalls()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Target)
        {
            Debug.LogError("Open Level_3 before updating its platforms and walls.");
            return;
        }

        MakePlatformsSolid(scene);
        var leftClimb = Find(scene, "L3 Left climb");
        leftClimb.transform.position = new Vector3(-10.6f, -1.9f, leftClimb.transform.position.z);
        var leftCoin = Find(scene, "L3 Coin left climb");
        leftCoin.transform.position = new Vector3(-10.6f, -0.8f, leftCoin.transform.position.z);

        // Leave enough headroom for either character to jump through the gap
        // between the middle and upper routes.
        Find(scene, "L3 Upper route").transform.position = new Vector3(2.4f, 1.20f, 0f);
        Find(scene, "L3 Button 2").transform.position = new Vector3(4.5f, 1.64f, 0f);
        Find(scene, "L3 Coin upper").transform.position = new Vector3(-0.9f, 2.25f, 0f);
        Find(scene, "L3 Upper enemy").transform.position = new Vector3(-6.35f, 1.99f, 0f);
        Find(scene, "L3 Upper spikes").transform.position = new Vector3(8.7f, 1.70f, 0f);
        Find(scene, "L3 Exit star").transform.position = new Vector3(11.45f, 2.50f, 0f);
        Find(scene, "L3 Exit zone").transform.position = new Vector3(11.45f, 2.00f, 0f);
        Find(scene, "L3 Exit zone").GetComponent<BoxCollider2D>().size = Level3ExitZoneSize;
        foreach (var heroName in new[] { "Hero_A", "Hero_B" })
        {
            var hero = Find(scene, heroName).GetComponent<CharacterController2D>();
            var heroData = new SerializedObject(hero);
            heroData.FindProperty("jumpForce").floatValue = 7.1f;
            heroData.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(hero);
        }
        const string wallPath = "Assets/Sprites/стена.PNG";
        var wallImporter = (TextureImporter)AssetImporter.GetAtPath(wallPath);
        if (wallImporter != null)
        {
            wallImporter.filterMode = FilterMode.Point;
            wallImporter.mipmapEnabled = false;
            wallImporter.textureCompression = TextureImporterCompression.Uncompressed;
            wallImporter.SaveAndReimport();
        }
        var wallSprite = AssetDatabase.LoadAllAssetsAtPath(wallPath).OfType<Sprite>().FirstOrDefault();
        if (wallSprite == null) throw new InvalidOperationException("Stone wall sprite was not imported.");
        ConfigureRisingWall(scene, "L3 Left door", wallSprite);
        ConfigureRisingWall(scene, "L3 Right door", wallSprite);

        for (int i = 1; i <= 2; i++)
        {
            var button = Find(scene, "L3 Button " + i);
            var wall = Find(scene, i == 1 ? "L3 Left door" : "L3 Right door").GetComponent<RisingWall>();
            var oldButton = button.GetComponent<DoorButton>();
            if (oldButton != null) UnityEngine.Object.DestroyImmediate(oldButton);
            var plate = button.GetComponent<Level3DoorPlate>();
            if (plate == null) plate = button.AddComponent<Level3DoorPlate>();
            var plateData = new SerializedObject(plate);
            plateData.FindProperty("targetWall").objectReferenceValue = wall;
            plateData.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(button);
        }
        StyleWinPanel(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Level 3 platforms and buttons updated with solid platform collisions.");
    }

    [MenuItem("Tools/Codex/Make Level 3 Platforms Solid")]
    public static void MakeLevel3PlatformsSolid()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Target)
        {
            Debug.LogError("Open Level_3 before making its platforms solid.");
            return;
        }

        MakePlatformsSolid(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save solid platform collisions to Level_3.");
        AssetDatabase.SaveAssets();
        Debug.Log("Level 3 platforms now block characters from below and above.");
    }

    private static void MakePlatformsSolid(Scene scene)
    {
        foreach (var name in Level3PlatformNames)
        {
            var platform = Find(scene, name);
            if (platform == null) throw new InvalidOperationException("Missing platform " + name);

            var collider = platform.GetComponent<BoxCollider2D>();
            if (collider == null) collider = platform.AddComponent<BoxCollider2D>();
            collider.enabled = true;
            collider.isTrigger = false;
            collider.usedByEffector = false;

            var effector = platform.GetComponent<PlatformEffector2D>();
            if (effector != null) UnityEngine.Object.DestroyImmediate(effector);
            EditorUtility.SetDirty(platform);
        }
    }

    [MenuItem("Tools/Codex/Add Level 3 Left Upper Step")]
    public static void AddLeftUpperStep()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Target)
        {
            Debug.LogError("Open Level_3 before adding its left upper step.");
            return;
        }

        const string stepName = "L3 Left upper step";
        if (Find(scene, stepName) != null)
        {
            Debug.LogWarning("L3 Left upper step already exists; keeping it in place.");
            return;
        }

        var template = Find(scene, "L3 Left climb");
        if (template == null) throw new InvalidOperationException("Missing L3 Left climb platform.");

        Platform(scene, template, stepName, -10.6f, 1.45f, 3.0f);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save Level_3 after adding its left upper step.");
        Debug.Log("Added L3 Left upper step beside the upper route.");
    }

    [MenuItem("Tools/Codex/Expand Level 3 Exit Zone")]
    public static void ExpandLevel3ExitZone()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Target)
        {
            Debug.LogError("Open Level_3 before expanding its exit zone.");
            return;
        }

        var exit = Find(scene, "L3 Exit zone");
        if (exit == null) throw new InvalidOperationException("Missing L3 Exit zone.");
        var collider = exit.GetComponent<BoxCollider2D>();
        if (collider == null) collider = exit.AddComponent<BoxCollider2D>();
        collider.enabled = true;
        collider.isTrigger = true;
        collider.offset = Vector2.zero;
        collider.size = Level3ExitZoneSize;
        EditorUtility.SetDirty(exit);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the expanded Level 3 exit zone.");
        Debug.Log("Level 3 exit zone expanded so both characters can reach the door.");
    }

    [MenuItem("Tools/Codex/Replace Level 3 Doors with Rising Stone Walls")]
    public static void ReplaceDoorsWithRisingStoneWalls()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Target)
        {
            Debug.LogError("Open Level_3 before replacing its doors with rising walls.");
            return;
        }

        const string wallPath = "Assets/Sprites/стена.PNG";
        var wallImporter = (TextureImporter)AssetImporter.GetAtPath(wallPath);
        if (wallImporter != null)
        {
            wallImporter.filterMode = FilterMode.Point;
            wallImporter.mipmapEnabled = false;
            wallImporter.textureCompression = TextureImporterCompression.Uncompressed;
            wallImporter.SaveAndReimport();
        }

        var wallSprite = AssetDatabase.LoadAllAssetsAtPath(wallPath).OfType<Sprite>().FirstOrDefault();
        if (wallSprite == null) throw new InvalidOperationException("Stone wall sprite was not imported.");

        ConfigureRisingWall(scene, "L3 Left door", wallSprite);
        ConfigureRisingWall(scene, "L3 Right door", wallSprite);

        for (int i = 1; i <= 2; i++)
        {
            var button = Find(scene, "L3 Button " + i);
            var wall = Find(scene, i == 1 ? "L3 Left door" : "L3 Right door").GetComponent<RisingWall>();
            var oldButton = button.GetComponent<DoorButton>();
            if (oldButton != null) UnityEngine.Object.DestroyImmediate(oldButton);
            var plate = button.GetComponent<Level3DoorPlate>();
            if (plate == null) plate = button.AddComponent<Level3DoorPlate>();
            var plateData = new SerializedObject(plate);
            plateData.FindProperty("targetWall").objectReferenceValue = wall;
            plateData.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(button);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save Level_3 after replacing its doors.");
        Debug.Log("Level 3 doors replaced with rising stone walls.");
    }

    private static void ConfigureRisingWall(Scene scene, string name, Sprite wallSprite)
    {
        const float wallHeight = 2.80f;
        var wall = Find(scene, name);
        var renderer = wall.GetComponent<SpriteRenderer>();
        if (renderer == null) renderer = wall.AddComponent<SpriteRenderer>();
        Vector3 visualCenter = renderer.bounds.center;

        var oldDoor = wall.GetComponent<Door>();
        if (oldDoor != null) UnityEngine.Object.DestroyImmediate(oldDoor);
        foreach (var oldCollider in wall.GetComponents<Collider2D>())
            UnityEngine.Object.DestroyImmediate(oldCollider);
        var oldLift = wall.GetComponent<RisingWall>();
        if (oldLift != null) UnityEngine.Object.DestroyImmediate(oldLift);

        renderer.sprite = wallSprite;
        renderer.color = Color.white;
        float scale = wallHeight / wallSprite.bounds.size.y;
        float wallWidth = wallSprite.bounds.size.x * scale;
        wall.transform.localScale = Vector3.one * scale;
        // The wall sprite uses a bottom-left pivot, so place that corner while
        // keeping the art centered over the old door location.
        wall.transform.position = new Vector3(
            visualCenter.x - wallWidth * 0.5f,
            visualCenter.y - wallHeight * 0.5f,
            visualCenter.z);

        var collider = wall.AddComponent<BoxCollider2D>();
        collider.size = wallSprite.bounds.size;
        collider.offset = wallSprite.bounds.center;
        collider.isTrigger = false;

        var lift = wall.AddComponent<RisingWall>();
        var liftData = new SerializedObject(lift);
        liftData.FindProperty("liftHeight").floatValue = 3.35f;
        liftData.FindProperty("moveSpeed").floatValue = 4.5f;
        liftData.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(wall);
    }

    private static void StyleWinPanel(Scene scene)
    {
        var panel = Find(scene, "WinPanel");
        var image = panel.GetComponent<Image>();
        image.color = new Color(0.10f, 0.16f, 0.17f, 0.94f);
        panel.GetComponent<RectTransform>().sizeDelta = new Vector2(450f, 220f);

        var title = panel.GetComponentInChildren<Text>(true);
        title.color = new Color(1f, 0.94f, 0.78f, 1f);
        title.fontSize = 34;
        title.alignment = TextAnchor.MiddleCenter;
        title.rectTransform.sizeDelta = new Vector2(430f, 90f);
        title.rectTransform.anchoredPosition = new Vector2(0f, 35f);

        var menu = panel.GetComponentInChildren<Button>(true);
        var menuRect = menu.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.pivot = new Vector2(0.5f, 0.5f);
        menuRect.anchoredPosition = new Vector2(0f, -62f);
        menuRect.sizeDelta = new Vector2(180f, 42f);
        var menuText = menu.GetComponentInChildren<Text>(true);
        menuText.fontSize = 22;

        EditorUtility.SetDirty(panel);
        EditorUtility.SetDirty(title);
        EditorUtility.SetDirty(menu);
    }

    private static void BuildScene(Scene scene)
    {
        var platformTemplate = Find(scene, "Start platform");
        var coinTemplate = Find(scene, "Coin");
        var doorTemplate = Find(scene, "Door at fork");
        var buttonTemplate = Find(scene, "Door button");
        var exitTemplate = Find(scene, "Exit zone");
        var toto = Find(scene, "Hero_A").GetComponent<CharacterController2D>();
        var chernysh = Find(scene, "Hero_B").GetComponent<CharacterController2D>();
        var winPanel = Find(scene, "WinPanel");
        if (platformTemplate == null || coinTemplate == null || doorTemplate == null ||
            buttonTemplate == null || exitTemplate == null || toto == null || chernysh == null || winPanel == null)
            throw new InvalidOperationException("A required Level 2 template is missing.");

        MakeArt();
        var enemySprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/enemy.png");
        var spikesSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/spikes.png");
        var starSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/exit_star.png");

        // The three routes retain the proportions of the supplied diagram while
        // keeping every climb within the existing characters' jump height.
        Platform(scene, platformTemplate, "L3 Start", -11.2f, -4.1f, 4.7f);
        Platform(scene, platformTemplate, "L3 First step", -6.9f, -3.55f, 2.5f);
        Platform(scene, platformTemplate, "L3 Spike crossing", -2.35f, -3.75f, 5.2f);
        Platform(scene, platformTemplate, "L3 Lower patrol", 4.6f, -3.55f, 6.7f);
        Platform(scene, platformTemplate, "L3 Left climb", -10.6f, -1.65f, 2.6f);
        Platform(scene, platformTemplate, "L3 Middle route", 0.15f, -1.30f, 17.4f);
        Platform(scene, platformTemplate, "L3 Right climb", 10.65f, -1.60f, 2.8f);
        Platform(scene, platformTemplate, "L3 Upper route", 2.4f, 0.55f, 20.8f);

        // The two doors guard side coins. Both exits can be reached without them.
        var leftDoor = DoorAt(scene, doorTemplate, "L3 Left door", -4.2f, -0.31f);
        var rightDoor = DoorAt(scene, doorTemplate, "L3 Right door", 6.35f, -0.31f);
        ButtonAt(scene, buttonTemplate, "L3 Button 1", -6.7f, -0.85f, leftDoor);
        ButtonAt(scene, buttonTemplate, "L3 Button 2", 4.5f, 0.99f, rightDoor);

        CoinAt(scene, coinTemplate, "L3 Coin start", -6.8f, -2.45f);
        CoinAt(scene, coinTemplate, "L3 Coin left climb", -10.6f, -0.55f);
        CoinAt(scene, coinTemplate, "L3 Coin lower", -0.3f, -2.60f);
        CoinAt(scene, coinTemplate, "L3 Coin upper", -0.9f, 1.60f);
        CoinAt(scene, coinTemplate, "L3 Bonus coin left", -2.2f, -0.10f);
        CoinAt(scene, coinTemplate, "L3 Bonus coin right", 7.7f, -0.10f);

        Spikes(scene, spikesSprite, "L3 Lower spikes", -2.15f, -3.25f, 2.25f);
        Spikes(scene, spikesSprite, "L3 Upper spikes", 8.7f, 1.05f, 1.65f);
        Spikes(scene, spikesSprite, "L3 Right climb spikes", 11.1f, -1.1f, 1.1f);
        Enemy(scene, enemySprite, "L3 Upper enemy", -6.35f, 1.34f, -6.65f, -4.4f, 1.15f);
        Enemy(scene, enemySprite, "L3 Lower enemy", 4.5f, -2.77f, 3.2f, 6.55f, 1.45f);

        var star = new GameObject("L3 Exit star");
        SceneManager.MoveGameObjectToScene(star, scene);
        star.transform.position = new Vector3(11.45f, 1.85f, 0f);
        var starRenderer = star.AddComponent<SpriteRenderer>();
        starRenderer.sprite = starSprite;
        starRenderer.sortingOrder = 20;
        star.transform.localScale = Vector3.one * 1.3f;

        var exit = Clone(scene, exitTemplate, "L3 Exit zone");
        exit.transform.position = new Vector3(11.45f, 1.35f, 0f);
        exit.transform.localScale = Vector3.one;
        var exitCollider = exit.GetComponent<BoxCollider2D>();
        exitCollider.isTrigger = true;
        exitCollider.offset = Vector2.zero;
        exitCollider.size = Level3ExitZoneSize;

        var controllerObject = Find(scene, "Forest Creek");
        UnityEngine.Object.DestroyImmediate(controllerObject.GetComponent<ForestCreek>());
        var controller = controllerObject.AddComponent<Level3Controller>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("toto").objectReferenceValue = toto;
        serialized.FindProperty("chernysh").objectReferenceValue = chernysh;
        serialized.FindProperty("exitZone").objectReferenceValue = exitCollider;
        serialized.FindProperty("winPanel").objectReferenceValue = winPanel;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        controllerObject.name = "Level 3 controller";

        toto.transform.position = new Vector3(-12.15f, -2.85f, 0f);
        chernysh.transform.position = new Vector3(-11.15f, -3.00f, 0f);
        foreach (var character in new[] { toto, chernysh })
        {
            character.gameObject.layer = 6;
            var body = character.GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.simulated = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        string[] remove = {
            "Start platform", "Branch platform", "Upper route", "Lower step 1", "Lower step 2",
            "Lower step 3", "Lower step 4", "Common platform", "Button platform", "Timed lift platform",
            "Pushable stone", "Rising log", "Door at fork", "Door button", "Exit zone",
            "Coin", "Coin_2", "Coin route 3", "Coin route 4", "Coin on mossy island",
            "Level 2 physics"
        };
        foreach (var name in remove)
        {
            var old = Find(scene, name);
            if (old != null) UnityEngine.Object.DestroyImmediate(old);
        }
    }

    private static GameObject Find(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects())
            foreach (var node in root.GetComponentsInChildren<Transform>(true))
                if (node.name == name) return node.gameObject;
        return null;
    }

    private static GameObject Clone(Scene scene, GameObject source, string name)
    {
        var copy = UnityEngine.Object.Instantiate(source);
        copy.name = name;
        copy.transform.SetParent(null);
        SceneManager.MoveGameObjectToScene(copy, scene);
        copy.SetActive(true);
        return copy;
    }

    private static GameObject Platform(Scene scene, GameObject source, string name, float x, float y, float width)
    {
        var platform = Clone(scene, source, name);
        var sprite = platform.GetComponent<SpriteRenderer>().sprite;
        float heightScale = source.transform.localScale.y;
        platform.transform.position = new Vector3(x, y, 0f);
        platform.transform.localScale = new Vector3(width / sprite.bounds.size.x, heightScale, 1f);
        platform.layer = 8;
        var collider = platform.GetComponent<BoxCollider2D>();
        collider.enabled = true;
        collider.isTrigger = false;
        collider.usedByEffector = false;
        collider.size = sprite.bounds.size;
        collider.offset = sprite.bounds.center;
        var effector = platform.GetComponent<PlatformEffector2D>();
        if (effector != null) UnityEngine.Object.DestroyImmediate(effector);
        return platform;
    }

    private static void CoinAt(Scene scene, GameObject source, string name, float x, float y)
    {
        var coin = Clone(scene, source, name);
        coin.transform.position = new Vector3(x, y, 0f);
    }

    private static Door DoorAt(Scene scene, GameObject source, string name, float x, float y)
    {
        var door = Clone(scene, source, name);
        var sprite = door.GetComponent<SpriteRenderer>().sprite;
        door.transform.position = new Vector3(x, y, 0f);
        door.transform.localScale = new Vector3(1.25f / sprite.bounds.size.x, 2.15f / sprite.bounds.size.y, 1f);
        foreach (var collider in door.GetComponents<Collider2D>()) UnityEngine.Object.DestroyImmediate(collider);
        var blocker = door.AddComponent<BoxCollider2D>();
        blocker.size = sprite.bounds.size;
        blocker.offset = sprite.bounds.center;
        blocker.isTrigger = false;
        return door.GetComponent<Door>();
    }

    private static void ButtonAt(Scene scene, GameObject source, string name, float x, float y, Door target)
    {
        var button = Clone(scene, source, name);
        var sprite = button.GetComponent<SpriteRenderer>().sprite;
        button.transform.position = new Vector3(x, y, 0f);
        button.transform.localScale = new Vector3(0.95f / sprite.bounds.size.x, 0.3f / sprite.bounds.size.y, 1f);
        foreach (var collider in button.GetComponents<Collider2D>()) UnityEngine.Object.DestroyImmediate(collider);
        var trigger = button.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(sprite.bounds.size.x, sprite.bounds.size.y * 1.7f);
        var serialized = new SerializedObject(button.GetComponent<DoorButton>());
        serialized.FindProperty("targetDoor").objectReferenceValue = target;
        serialized.FindProperty("targetLift").objectReferenceValue = null;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Spikes(Scene scene, Sprite sprite, string name, float x, float y, float width)
    {
        var spikes = new GameObject(name);
        SceneManager.MoveGameObjectToScene(spikes, scene);
        spikes.transform.position = new Vector3(x, y, 0f);
        spikes.transform.localScale = new Vector3(width / sprite.bounds.size.x, 0.55f / sprite.bounds.size.y, 1f);
        var renderer = spikes.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 15;
        var trigger = spikes.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(sprite.bounds.size.x * 0.9f, sprite.bounds.size.y * 0.76f);
        trigger.offset = new Vector2(0f, -sprite.bounds.size.y * 0.05f);
        spikes.AddComponent<Level3Hazard>();
    }

    private static void Enemy(Scene scene, Sprite sprite, string name, float x, float y,
        float left, float right, float speed)
    {
        var enemy = new GameObject(name);
        SceneManager.MoveGameObjectToScene(enemy, scene);
        enemy.transform.position = new Vector3(x, y, 0f);
        enemy.transform.localScale = Vector3.one * 1.08f;
        var renderer = enemy.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 18;
        var trigger = enemy.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(0.85f, 0.64f);
        var patrol = enemy.AddComponent<Level3Enemy>();
        var serialized = new SerializedObject(patrol);
        serialized.FindProperty("leftX").floatValue = left;
        serialized.FindProperty("rightX").floatValue = right;
        serialized.FindProperty("speed").floatValue = speed;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void WireLevel2WinButton()
    {
        var level2 = SceneManager.GetSceneByPath(Source);
        if (!level2.IsValid() || !level2.isLoaded) return;
        var panel = Find(level2, "WinPanel");
        var managerObject = Find(level2, "GameplayManager");
        if (panel == null || managerObject == null) return;
        var manager = managerObject.GetComponent<LevelManager>();
        var button = panel.GetComponentsInChildren<Button>(true).FirstOrDefault();
        if (manager == null || button == null) return;
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);
        UnityEventTools.AddVoidPersistentListener(button.onClick, manager.LoadNextLevel);
        button.name = "Btn_Next_Level_3";
        var label = button.GetComponentInChildren<Text>(true);
        if (label != null) label.text = "Уровень 3";
        EditorUtility.SetDirty(button);
        EditorSceneManager.MarkSceneDirty(level2);
        EditorSceneManager.SaveScene(level2);
    }

    private static void MakeArt()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Generated")) AssetDatabase.CreateFolder("Assets", "Generated");
        if (!AssetDatabase.IsValidFolder(ArtFolder)) AssetDatabase.CreateFolder("Assets/Generated", "Level3");
        WriteSprite("enemy.png", 32, 24, (x, y) =>
        {
            float dx = (x - 15.5f) / 12f;
            float dy = (y - 10f) / 7f;
            bool body = dx * dx + dy * dy <= 1f;
            int spike = Math.Abs(x - 16) < 3 ? 5 : (x % 8 < 3 ? 3 : 0);
            bool thorn = y >= 16 && y < 16 + spike && x > 3 && x < 29;
            if (!body && !thorn) return new Color32(0, 0, 0, 0);
            bool outline = dx * dx + dy * dy > 0.72f || (thorn && y >= 18 + spike - 3);
            if (outline) return new Color32(34, 30, 34, 255);
            if (y >= 10 && y <= 13 && (x == 10 || x == 21)) return new Color32(30, 28, 31, 255);
            if (y >= 10 && y <= 14 && ((x >= 8 && x <= 11) || (x >= 20 && x <= 23)))
                return new Color32(255, 246, 225, 255);
            return y > 12 ? new Color32(239, 96, 94, 255) : new Color32(183, 54, 65, 255);
        });
        WriteSprite("spikes.png", 48, 20, (x, y) =>
        {
            int within = x % 16;
            int height = 17 - Math.Abs(within - 7) * 2;
            if (y > height || height < 1) return new Color32(0, 0, 0, 0);
            if (y == 0 || y >= height - 1 || within == 0 || within == 15)
                return new Color32(32, 34, 39, 255);
            return within < 7 ? new Color32(178, 181, 184, 255) : new Color32(99, 107, 111, 255);
        });
        var fill = new bool[32, 32];
        var points = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
            float radius = i % 2 == 0 ? 14f : 6f;
            points[i] = new Vector2(15.5f + Mathf.Cos(angle) * radius, 15.5f + Mathf.Sin(angle) * radius);
        }
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++) fill[x, y] = Inside(points, x + 0.5f, y + 0.5f);
        WriteSprite("exit_star.png", 32, 32, (x, y) =>
        {
            if (!fill[x, y]) return new Color32(0, 0, 0, 0);
            bool edge = x == 0 || y == 0 || x == 31 || y == 31 ||
                !fill[Mathf.Max(0, x - 1), y] || !fill[Mathf.Min(31, x + 1), y] ||
                !fill[x, Mathf.Max(0, y - 1)] || !fill[x, Mathf.Min(31, y + 1)];
            return edge ? new Color32(62, 42, 84, 255) : new Color32(204, 150, 247, 255);
        });
    }

    private static bool Inside(Vector2[] vertices, float x, float y)
    {
        bool inside = false;
        for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
        {
            if ((vertices[i].y > y) != (vertices[j].y > y) &&
                x < (vertices[j].x - vertices[i].x) * (y - vertices[i].y) /
                (vertices[j].y - vertices[i].y) + vertices[i].x)
                inside = !inside;
        }
        return inside;
    }

    private static void WriteSprite(string file, int width, int height, Func<int, int, Color32> pixel)
    {
        string path = ArtFolder + "/" + file;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        var colors = new Color32[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) colors[y * width + x] = pixel(x, y);
        texture.SetPixels32(colors);
        texture.Apply();
        File.WriteAllBytes(Path.Combine(Application.dataPath, "Generated", "Level3", file), texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }
}
