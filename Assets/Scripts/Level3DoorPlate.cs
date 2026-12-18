using UnityEngine;

public sealed class Level3DoorPlate : MonoBehaviour
{
    [SerializeField] private RisingWall targetWall;
    [SerializeField] private SpriteRenderer buttonRenderer;
    [SerializeField] private Color normalColor = new Color(1f, 0.32f, 0.08f, 1f);
    [SerializeField] private Color pressedColor = new Color(0.25f, 0.9f, 0.25f, 1f);

    private CharacterController2D[] players;
    private bool pressed;

    private void Awake()
    {
        if (buttonRenderer == null) buttonRenderer = GetComponent<SpriteRenderer>();
        players = FindObjectsByType<CharacterController2D>();
        if (buttonRenderer != null) buttonRenderer.color = normalColor;
    }

    private void FixedUpdate()
    {
        if (buttonRenderer == null) return;

        Bounds plate = buttonRenderer.bounds;
        bool occupied = false;
        foreach (var player in players)
        {
            if (player == null || !player.gameObject.activeInHierarchy) continue;
            var collider = player.GetComponent<Collider2D>();
            if (collider == null || !collider.enabled) continue;

            Bounds feet = collider.bounds;
            if (feet.max.x < plate.min.x || feet.min.x > plate.max.x) continue;
            if (feet.min.y < plate.min.y - 0.18f || feet.min.y > plate.max.y + 0.30f) continue;
            occupied = true;
            break;
        }

        if (occupied == pressed) return;
        pressed = occupied;
        if (targetWall != null)
        {
            if (pressed) targetWall.Open();
            else targetWall.Close();
        }
        buttonRenderer.color = pressed ? pressedColor : normalColor;
    }

    private void OnDisable()
    {
        if (!pressed || targetWall == null) return;
        pressed = false;
        targetWall.Close();
    }
}
