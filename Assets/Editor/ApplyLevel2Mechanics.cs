using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class ApplyLevel2Mechanics
{
    private const string ScenePath = "Assets/Scenes/Level_2.unity";

    [MenuItem("Window/Level 2/Apply mechanics")]
    public static void ApplyFromMenu()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        try { Build(); }
        catch (System.Exception exception) { Debug.LogException(exception); }
    }

    internal static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        SceneManager.SetActiveScene(scene);

        RemoveByName("Crate slash A");
        RemoveByName("Crate slash B");

        var rockSprite = RequireSprite("Assets/Sprites/земля.png", "земля_5");
        var logSprite = RequireSprite("Assets/Sprites/земля.png", "земля_20");
        var platformSprite = RequireSprite("Assets/Sprites/земля.png", "земля_0");
        var doorSprite = RequireSprite("Assets/Sprites/монеткибез.png", "монеткибез_6");
        var openDoorSprite = RequireSprite("Assets/Sprites/монеткибез.png", "монеткибез_9");
        var buttonSprite = RequireSprite("Assets/Sprites/монеткибез.png", "монеткибез_13");

        RemoveByName("Door at fork");
        RemoveByName("Fork marker");
        RemoveByName("Exit star");
        RemoveByName("Exit star core");
        var doorObject = new GameObject("Door at fork", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Door));
        ConfigureDoor(doorObject, doorSprite, openDoorSprite);

        RemoveByName("Pushable stone");
        RemoveByName("Upper crate");
        var rockObject = new GameObject("Pushable stone", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D));
        ConfigureRock(rockObject, rockSprite);

        RemoveByName("Button platform");
        RemoveByName("Upper bar");
        RemoveByName("Lower step 2");
        RemoveByName("Lower step 4");

        var button = GameObject.Find("Door button");
        if (button == null) button = new GameObject("Door button", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(DoorButton));
        ConfigureButton(button, buttonSprite, doorObject.GetComponent<Door>());

        RemoveByName("Rising log");
        RemoveByName("Upper pillar");
        var logObject = new GameObject("Rising log", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(RisingLog));
        ConfigureLog(logObject, logSprite);

        RemoveByName("Timed lift platform");
        var movingPlatform = new GameObject("Timed lift platform", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D), typeof(TimedMovingPlatform));
        ConfigureTimedMovingPlatform(movingPlatform, platformSprite);

        var buttonLogic = button.GetComponent<DoorButton>();
        var risingLog = logObject.GetComponent<RisingLog>();
        var buttonSettings = new SerializedObject(buttonLogic);
        buttonSettings.FindProperty("targetDoor").objectReferenceValue = doorObject.GetComponent<Door>();
        buttonSettings.FindProperty("targetLift").objectReferenceValue = risingLog;
        buttonSettings.ApplyModifiedPropertiesWithoutUndo();

        RemoveByName("Level 2 physics");
        var physicsSetup = new GameObject("Level 2 physics", typeof(Level2PhysicsSetup));
        physicsSetup.transform.position = Vector3.zero;
        ExtendStartPlatform();
        ConfigureStartingPositions();
        NormalizeGroundCollidersInEditor();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("LEVEL2_MECHANICS_SAVED");
    }

    private static void ConfigureDoor(GameObject target, Sprite sprite, Sprite openSprite)
    {
        const float desiredWidth = 1.45f;
        var exitPlatform = GameObject.Find("Common platform");
        var platformRenderer = exitPlatform != null ? exitPlatform.GetComponent<SpriteRenderer>() : null;
        var platformTop = platformRenderer != null ? platformRenderer.bounds.max.y : -1.56f;
        var nativeSize = sprite.bounds.size;
        var uniformScale = desiredWidth / Mathf.Max(nativeSize.x, 0.01f);
        // This atlas sprite has a bottom-left pivot, so offset the transform to keep
        // the door centered at its existing scene position while sitting on the platform.
        target.transform.position = new Vector3(9.55f - desiredWidth * 0.5f, platformTop - 0.25f, 0f);
        target.transform.localScale = new Vector3(uniformScale, uniformScale, 1f);

        var renderer = target.GetComponent<SpriteRenderer>() ?? target.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 4;

        var collider = target.GetComponent<BoxCollider2D>() ?? target.AddComponent<BoxCollider2D>();
        collider.isTrigger = false;
        var blockerHeight = 2.6f / uniformScale;
        collider.size = new Vector2(sprite.bounds.size.x * 1.2f, blockerHeight);
        collider.offset = new Vector2(sprite.bounds.center.x, blockerHeight * 0.5f);

        var door = target.GetComponent<Door>() ?? target.AddComponent<Door>();
        var settings = new SerializedObject(door);
        settings.FindProperty("openSprite").objectReferenceValue = openSprite;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
    }

    private static void ConfigureRock(GameObject target, Sprite sprite)
    {
        target.transform.localScale = new Vector3(0.36f, 0.36f, 1f);

        var renderer = target.GetComponent<SpriteRenderer>() ?? target.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 5;

        var upperRoute = GameObject.Find("Upper route");
        var upperRenderer = upperRoute != null ? upperRoute.GetComponent<SpriteRenderer>() : null;
        var routeTop = upperRenderer != null ? upperRenderer.bounds.max.y : 1.9f;
        var rockBottomOffset = sprite.bounds.min.y * target.transform.localScale.y;
        target.transform.position = new Vector3(-4.6f, routeTop - rockBottomOffset, 0f);

        var collider = target.GetComponent<BoxCollider2D>() ?? target.AddComponent<BoxCollider2D>();
        collider.isTrigger = false;
        collider.size = sprite.bounds.size;
        collider.offset = sprite.bounds.center;

        var body = target.GetComponent<Rigidbody2D>() ?? target.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.mass = 6f;
        body.linearDamping = 1.8f;
        body.gravityScale = 1f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        EditorUtility.SetDirty(target);
    }

    private static void ConfigureButton(GameObject target, Sprite sprite, Door door)
    {
        const float buttonCenterX = -0.8f;
        const float scaleX = 0.42f;
        const float scaleY = 0.224f;
        var upperRoute = GameObject.Find("Upper route");
        var upperRenderer = upperRoute != null ? upperRoute.GetComponent<SpriteRenderer>() : null;
        var platformTop = upperRenderer != null ? upperRenderer.bounds.max.y : 1.9f;
        var spriteBounds = sprite.bounds;
        target.transform.localScale = new Vector3(scaleX, scaleY, 1f);
        target.transform.position = new Vector3(
            buttonCenterX - spriteBounds.center.x * scaleX,
            platformTop - spriteBounds.min.y * scaleY,
            0f);

        var renderer = target.GetComponent<SpriteRenderer>() ?? target.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = new Color(1f, 0.32f, 0.08f, 1f);
        renderer.sortingOrder = 6;

        var collider = target.GetComponent<BoxCollider2D>() ?? target.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = spriteBounds.size;
        collider.offset = spriteBounds.center;

        var logic = target.GetComponent<DoorButton>() ?? target.AddComponent<DoorButton>();
        var settings = new SerializedObject(logic);
        settings.FindProperty("targetDoor").objectReferenceValue = door;
        settings.FindProperty("buttonRenderer").objectReferenceValue = renderer;
        settings.FindProperty("normalColor").colorValue = new Color(1f, 0.32f, 0.08f, 1f);
        settings.FindProperty("pressedColor").colorValue = new Color(0.25f, 0.9f, 0.25f, 1f);
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
    }

    private static void ConfigureLog(GameObject target, Sprite sprite)
    {
        const float scaleX = 0.72f;
        const float scaleY = 1.55f;
        var upperRoute = GameObject.Find("Upper route");
        var upperRenderer = upperRoute != null ? upperRoute.GetComponent<SpriteRenderer>() : null;
        var platformTop = upperRenderer != null ? upperRenderer.bounds.max.y : 1.9f;
        target.transform.localScale = new Vector3(scaleX, scaleY, 1f);
        target.transform.position = new Vector3(1.7f, platformTop - sprite.bounds.min.y * scaleY, 0f);

        var renderer = target.GetComponent<SpriteRenderer>() ?? target.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 4;

        var collider = target.GetComponent<BoxCollider2D>() ?? target.AddComponent<BoxCollider2D>();
        collider.isTrigger = false;
        collider.size = sprite.bounds.size;
        collider.offset = sprite.bounds.center;

        var lift = target.GetComponent<RisingLog>() ?? target.AddComponent<RisingLog>();
        var settings = new SerializedObject(lift);
        settings.FindProperty("liftHeight").floatValue = 3f;
        settings.FindProperty("moveSpeed").floatValue = 4f;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
    }

    private static Sprite RequireSprite(string path, string name)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
        var sprite = sprites.FirstOrDefault(item => item.name == name);
        if (sprite == null && path.EndsWith(".svg", System.StringComparison.OrdinalIgnoreCase))
            sprite = sprites.FirstOrDefault();
        if (sprite == null) throw new System.InvalidOperationException($"Missing sprite {name} in {path}");
        return sprite;
    }

    private static void NormalizeGroundCollidersInEditor()
    {
        var names = new[]
        {
            "Start platform", "Branch platform", "Upper route", "Lower step 1",
            "Lower step 3", "Common platform"
        };

        foreach (var name in names)
        {
            var ground = GameObject.Find(name);
            if (ground == null) continue;
            ground.layer = 8;
            var renderer = ground.GetComponent<SpriteRenderer>();
            var collider = ground.GetComponent<BoxCollider2D>();
            if (renderer == null || renderer.sprite == null || collider == null) continue;
            collider.enabled = true;
            collider.isTrigger = false;
            collider.size = renderer.sprite.bounds.size;
            collider.offset = renderer.sprite.bounds.center;
            EditorUtility.SetDirty(ground);
        }
    }

    private static void ConfigureStartingPositions()
    {
        var platform = GameObject.Find("Start platform");
        if (platform == null) return;
        var startX = platform.transform.position.x;

        var heroA = GameObject.Find("Hero_A");
        if (heroA != null)
            heroA.transform.position = new Vector3(startX - 1.15f, heroA.transform.position.y, heroA.transform.position.z);

        var heroB = GameObject.Find("Hero_B");
        if (heroB != null)
            heroB.transform.position = new Vector3(startX - 0.25f, heroB.transform.position.y, heroB.transform.position.z);
    }

    private static void ConfigureTimedMovingPlatform(GameObject target, Sprite sprite)
    {
        const float scaleX = 0.11f;
        const float scaleY = 0.12f;
        var startPlatform = GameObject.Find("Start platform");
        var upperRoute = GameObject.Find("Upper route");
        var startRenderer = startPlatform != null ? startPlatform.GetComponent<SpriteRenderer>() : null;
        var upperRenderer = upperRoute != null ? upperRoute.GetComponent<SpriteRenderer>() : null;
        if (startRenderer == null || upperRenderer == null)
            throw new System.InvalidOperationException("Start platform or Upper route is missing.");

        var halfHeight = sprite.bounds.extents.y * scaleY;
        var spriteCenterOffset = sprite.bounds.center.y * scaleY;
        var lowerCenterY = startRenderer.bounds.max.y + halfHeight;
        var upperCenterY = upperRenderer.bounds.max.y - halfHeight;
        var travelHeight = upperCenterY - lowerCenterY;
        if (travelHeight <= 0.1f)
            throw new System.InvalidOperationException("Upper route must be above the start platform for the lift.");

        target.transform.position = new Vector3(
            startRenderer.bounds.center.x + 0.8f,
            lowerCenterY - spriteCenterOffset,
            0f);
        target.transform.localScale = new Vector3(scaleX, scaleY, 1f);
        target.layer = 8;

        var renderer = target.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 2;

        var collider = target.GetComponent<BoxCollider2D>();
        collider.enabled = true;
        collider.isTrigger = false;
        collider.size = sprite.bounds.size;
        collider.offset = sprite.bounds.center;

        var body = target.GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.simulated = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        var mover = target.GetComponent<TimedMovingPlatform>();
        var settings = new SerializedObject(mover);
        settings.FindProperty("travelHeight").floatValue = travelHeight;
        settings.FindProperty("travelDuration").floatValue = 2.8f;
        settings.FindProperty("pauseDuration").floatValue = 1.5f;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
    }

    private static void ExtendStartPlatform()
    {
        const float targetWidth = 5.3f;
        var platform = GameObject.Find("Start platform");
        var renderer = platform != null ? platform.GetComponent<SpriteRenderer>() : null;
        if (platform == null || renderer == null || renderer.sprite == null) return;

        var nativeWidth = renderer.sprite.bounds.size.x;
        if (nativeWidth <= 0.01f) return;

        var rightEdge = renderer.bounds.max.x;
        var transform = platform.transform;
        var scale = transform.localScale;
        scale.x = targetWidth / nativeWidth;
        transform.localScale = scale;
        transform.position = new Vector3(
            rightEdge - targetWidth * 0.5f,
            transform.position.y,
            transform.position.z);
        EditorUtility.SetDirty(platform);
    }

    private static void RemoveByName(string name)
    {
        var target = GameObject.Find(name);
        if (target != null) Object.DestroyImmediate(target);
    }
}
