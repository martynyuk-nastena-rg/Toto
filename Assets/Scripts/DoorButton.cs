using UnityEngine;

public sealed class DoorButton : MonoBehaviour
{
    [SerializeField] private Door targetDoor;
    [SerializeField] private RisingLog targetLift;
    [SerializeField] private SpriteRenderer buttonRenderer;
    [SerializeField] private Color normalColor = new Color(1f, 0.32f, 0.08f, 1f);
    [SerializeField] private Color pressedColor = new Color(0.25f, 0.9f, 0.25f, 1f);

    private int objectsOnButton;

    private void Awake()
    {
        if (buttonRenderer == null) buttonRenderer = GetComponent<SpriteRenderer>();
        if (buttonRenderer != null) buttonRenderer.color = normalColor;
    }

    private static bool IsPressingObject(Collider2D collision)
    {
        return collision.CompareTag("Player")
            || collision.GetComponent<CharacterController2D>() != null
            || collision.GetComponent<Rigidbody2D>() != null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsPressingObject(collision)) return;

        objectsOnButton++;
        if (objectsOnButton != 1) return;

        if (targetDoor != null) targetDoor.Open();
        if (targetLift != null) targetLift.Open();
        if (buttonRenderer != null) buttonRenderer.color = pressedColor;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsPressingObject(collision)) return;

        objectsOnButton = Mathf.Max(0, objectsOnButton - 1);
        if (objectsOnButton != 0) return;

        if (targetDoor != null) targetDoor.Close();
        if (targetLift != null) targetLift.Close();
        if (buttonRenderer != null) buttonRenderer.color = normalColor;
    }
}
