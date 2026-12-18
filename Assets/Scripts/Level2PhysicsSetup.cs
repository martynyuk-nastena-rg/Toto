using UnityEngine;

public sealed class Level2PhysicsSetup : MonoBehaviour
{
    private static readonly string[] GroundNames =
    {
        "Start platform",
        "Branch platform",
        "Upper route",
        "Lower step 1",
        "Lower step 2",
        "Lower step 3",
        "Lower step 4",
        "Common platform",
        "Button platform",
        "Timed lift platform"
    };

    private static readonly string[] CharacterNames = { "Hero_A", "Hero_B" };

    private void Awake()
    {
        ApplyPhysicsSettings();
    }

    private void Start()
    {
        ApplyPhysicsSettings();
    }

    private static void ApplyPhysicsSettings()
    {
        foreach (var name in GroundNames)
        {
            var ground = GameObject.Find(name);
            if (ground == null) continue;

            ground.layer = 8;
            var spriteRenderer = ground.GetComponent<SpriteRenderer>();
            var sprite = spriteRenderer != null ? spriteRenderer.sprite : null;
            foreach (var collider in ground.GetComponents<Collider2D>())
            {
                collider.enabled = true;
                collider.isTrigger = false;
                if (collider is BoxCollider2D box && sprite != null)
                {
                    // Platform transforms already scale the sprite to its level size;
                    // the collider must use the sprite's local dimensions as well.
                    box.size = sprite.bounds.size;
                    box.offset = sprite.bounds.center;
                }
            }
        }

        foreach (var name in CharacterNames)
        {
            var character = GameObject.Find(name);
            if (character == null) continue;

            character.layer = 6;
            foreach (var collider in character.GetComponents<Collider2D>())
            {
                collider.enabled = true;
                collider.isTrigger = false;
            }

            var body = character.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.simulated = true;
                body.bodyType = RigidbodyType2D.Dynamic;
                body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }
        }

        Physics2D.IgnoreLayerCollision(6, 8, false);
        Physics2D.SyncTransforms();
    }
}
