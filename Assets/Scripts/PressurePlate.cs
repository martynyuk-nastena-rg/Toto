using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [Header("Связанная дверь")]
    [SerializeField] private Door targetDoor;

    [Header("Визуальное нажатие")]
    [SerializeField] private SpriteRenderer plateRenderer;
    [SerializeField] private Color normalColor = Color.gray;
    [SerializeField] private Color pressedColor = Color.green;

    private int objectsOnPlate = 0;

    private void Awake()
    {
        if (plateRenderer == null)
        {
            plateRenderer = GetComponent<SpriteRenderer>();
        }

        if (plateRenderer != null)
        {
            plateRenderer.color = normalColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что наступил персонаж
        if (collision.CompareTag("Player") || collision.GetComponent<CharacterController2D>() != null || collision.GetComponent<Rigidbody2D>() != null)
        {
            objectsOnPlate++;
            if (objectsOnPlate == 1)
            {
                if (targetDoor != null) targetDoor.Open();
                if (plateRenderer != null) plateRenderer.color = pressedColor;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.GetComponent<CharacterController2D>() != null || collision.GetComponent<Rigidbody2D>() != null)
        {
            objectsOnPlate = Mathf.Max(0, objectsOnPlate - 1);
            if (objectsOnPlate == 0)
            {
                if (targetDoor != null) targetDoor.Close();
                if (plateRenderer != null) plateRenderer.color = normalColor;
            }
        }
    }
}