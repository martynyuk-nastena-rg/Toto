using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Camera))]
public sealed class ForestCreekCamera : MonoBehaviour
{
    [SerializeField] private SpriteRenderer forest;
    [SerializeField] private SpriteRenderer shade;
    [SerializeField] private float orthographicSize = 5f;

    private void LateUpdate()
    {
        var view = GetComponent<Camera>();
        view.orthographicSize = orthographicSize;
        float height = 2f * view.orthographicSize;
        float width = height * view.aspect;
        var artSize = forest.sprite.bounds.size;
        float cover = Mathf.Max(width / artSize.x, height / artSize.y);
        forest.transform.localScale = new Vector3(cover, cover, 1f);
        shade.transform.localScale = new Vector3(width + .05f, height + .05f, 1f);

        // Keep the backdrop centered on the moving camera so the clear-color edges never show.
        CenterOnCamera(forest, transform.position);
        CenterOnCamera(shade, transform.position);
    }

    private static void CenterOnCamera(SpriteRenderer renderer, Vector3 cameraPosition)
    {
        var offset = new Vector3(
            cameraPosition.x - renderer.bounds.center.x,
            cameraPosition.y - renderer.bounds.center.y,
            0f);
        renderer.transform.position += offset;
    }
}
