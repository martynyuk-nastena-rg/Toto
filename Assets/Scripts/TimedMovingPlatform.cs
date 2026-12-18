using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class TimedMovingPlatform : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float travelHeight = 3f;
    [SerializeField, Min(0.1f)] private float travelDuration = 2.8f;
    [SerializeField, Min(0f)] private float pauseDuration = 1.5f;

    private Rigidbody2D body;
    private Vector2 lowerPosition;
    private Vector2 upperPosition;
    private float pauseTimer;
    private bool movingUp = true;
    private bool paused = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        lowerPosition = body.position;
        upperPosition = lowerPosition + Vector2.up * travelHeight;
        pauseTimer = pauseDuration;
    }

    private void FixedUpdate()
    {
        if (paused)
        {
            pauseTimer -= Time.fixedDeltaTime;
            if (pauseTimer > 0f) return;
            paused = false;
        }

        var target = movingUp ? upperPosition : lowerPosition;
        var speed = travelHeight / Mathf.Max(travelDuration, 0.1f);
        var next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        body.MovePosition(next);

        if ((next - target).sqrMagnitude > 0.0001f) return;
        movingUp = !movingUp;
        paused = true;
        pauseTimer = pauseDuration;
    }
}
