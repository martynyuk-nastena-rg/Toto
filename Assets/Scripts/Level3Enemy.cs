using UnityEngine;

public sealed class Level3Enemy : MonoBehaviour
{
    [SerializeField] private float leftX;
    [SerializeField] private float rightX;
    [SerializeField] private float speed = 1.4f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        float distance = Mathf.Max(0.01f, rightX - leftX);
        float x = leftX + Mathf.PingPong(Time.fixedTime * speed, distance);
        if (spriteRenderer != null)
            spriteRenderer.flipX = x < transform.position.x;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CharacterController2D>() != null)
            Level3Controller.Instance?.Lose();
    }
}
