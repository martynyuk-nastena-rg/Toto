using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Sprite openSprite;
    [SerializeField] private bool liftWhenOpened;
    [SerializeField] private float openHeight = 2.2f;
    [SerializeField] private float moveSpeed = 4f;

    private SpriteRenderer spriteRenderer;
    private Collider2D doorCollider;
    private Sprite closedSprite;
    private Vector3 closedPosition;
    private int activePlatesCount;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();
        closedSprite = spriteRenderer != null ? spriteRenderer.sprite : null;
        closedPosition = transform.position;
        UpdateDoorState();
    }

    private void Update()
    {
        if (!liftWhenOpened || activePlatesCount <= 0)
        {
            if (liftWhenOpened && activePlatesCount == 0 && transform.position != closedPosition)
                transform.position = Vector3.MoveTowards(transform.position, closedPosition, moveSpeed * Time.deltaTime);
            return;
        }

        var raisedPosition = closedPosition + Vector3.up * openHeight;
        transform.position = Vector3.MoveTowards(transform.position, raisedPosition, moveSpeed * Time.deltaTime);
    }

    public void Open()
    {
        activePlatesCount++;
        UpdateDoorState();
    }

    public void Close()
    {
        activePlatesCount = Mathf.Max(0, activePlatesCount - 1);
        UpdateDoorState();
    }

    public void OpenDoor() => Open();
    public void CloseDoor() => Close();

    private void UpdateDoorState()
    {
        var isOpen = activePlatesCount > 0;
        if (liftWhenOpened)
        {
            // Keep the closed door artwork visible while it physically rises.
            if (spriteRenderer != null) spriteRenderer.sprite = closedSprite;
            if (doorCollider != null) doorCollider.enabled = true;
            return;
        }

        if (spriteRenderer != null)
            spriteRenderer.sprite = isOpen && openSprite != null ? openSprite : closedSprite;

        if (doorCollider != null)
            doorCollider.enabled = !isOpen;
    }
}