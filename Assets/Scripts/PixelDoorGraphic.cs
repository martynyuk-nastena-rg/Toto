using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class PixelDoorGraphic : MonoBehaviour
{
    private const int Width = 64;
    private const int Height = 80;
    private const float PixelsPerUnit = 64f;

    private Texture2D texture;
    private Sprite sprite;

    private void OnEnable()
    {
        Rebuild();
    }

    private void OnDisable()
    {
        ReleaseGeneratedAssets();
    }

    private void OnDestroy()
    {
        ReleaseGeneratedAssets();
    }

    public void Rebuild()
    {
        ReleaseGeneratedAssets();

        texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false, true)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "ForestDoorTexture"
        };

        var pixels = new Color[Width * Height];
        for (var i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        var outline = new Color32(17, 19, 23, 255);
        var shadow = new Color32(55, 59, 66, 255);
        var stoneDark = new Color32(96, 102, 110, 255);
        var stone = new Color32(151, 156, 161, 255);
        var stoneLight = new Color32(184, 187, 188, 255);
        var woodDark = new Color32(72, 43, 26, 255);
        var wood = new Color32(139, 79, 35, 255);
        var woodLight = new Color32(190, 119, 51, 255);
        var metal = new Color32(210, 165, 88, 255);

        // Dark silhouette: two pillars and a stepped arch, with transparent corners.
        Fill(pixels, 0, 0, 14, 80, outline);
        Fill(pixels, 50, 0, 14, 80, outline);
        Fill(pixels, 0, 52, 64, 8, outline);
        Fill(pixels, 4, 60, 56, 8, outline);
        Fill(pixels, 10, 68, 44, 7, outline);
        Fill(pixels, 18, 75, 28, 5, outline);

        // Stone pillars and arch stones.
        Fill(pixels, 3, 3, 8, 74, stoneDark);
        Fill(pixels, 53, 3, 8, 74, stoneDark);
        Fill(pixels, 3, 55, 58, 5, stone);
        Fill(pixels, 7, 63, 50, 5, stoneLight);
        Fill(pixels, 13, 70, 38, 5, stone);
        Fill(pixels, 21, 76, 22, 3, stoneLight);

        // Door opening and warm wooden planks.
        Fill(pixels, 10, 0, 44, 55, shadow);
        Fill(pixels, 14, 3, 36, 50, woodDark);
        Fill(pixels, 17, 5, 30, 46, wood);
        Fill(pixels, 20, 5, 3, 46, woodLight);
        Fill(pixels, 29, 5, 3, 46, woodDark);
        Fill(pixels, 38, 5, 3, 46, woodLight);
        Fill(pixels, 47, 5, 3, 46, woodDark);
        Fill(pixels, 14, 28, 36, 3, woodDark);
        Fill(pixels, 14, 49, 36, 3, woodDark);

        // Stone block seams and highlights make the arch read as masonry.
        Fill(pixels, 3, 20, 8, 2, shadow);
        Fill(pixels, 53, 20, 8, 2, shadow);
        Fill(pixels, 3, 39, 8, 2, shadow);
        Fill(pixels, 53, 39, 8, 2, shadow);
        Fill(pixels, 3, 58, 8, 2, shadow);
        Fill(pixels, 53, 58, 8, 2, shadow);
        Fill(pixels, 12, 63, 4, 2, stoneDark);
        Fill(pixels, 48, 63, 4, 2, stoneDark);
        Fill(pixels, 20, 70, 4, 2, stoneDark);
        Fill(pixels, 40, 70, 4, 2, stoneDark);

        Fill(pixels, 42, 24, 5, 6, outline);
        Fill(pixels, 43, 25, 5, 4, metal);
        Fill(pixels, 44, 26, 3, 2, new Color32(240, 204, 125, 255));

        texture.SetPixels32(ToColor32(pixels));
        texture.Apply(false, false);
        sprite = Sprite.Create(texture, new Rect(0, 0, Width, Height), new Vector2(0.5f, 0f), PixelsPerUnit);
        sprite.name = "ForestDoor_Runtime";
        sprite.hideFlags = HideFlags.HideAndDontSave;
        GetComponent<SpriteRenderer>().sprite = sprite;
    }

    private static Color32[] ToColor32(Color[] source)
    {
        var result = new Color32[source.Length];
        for (var i = 0; i < source.Length; i++) result[i] = source[i];
        return result;
    }

    private static void Fill(Color[] pixels, int x, int y, int width, int height, Color color)
    {
        for (var row = y; row < y + height && row < Height; row++)
        {
            for (var column = x; column < x + width && column < Width; column++)
            {
                if (column >= 0 && row >= 0) pixels[row * Width + column] = color;
            }
        }
    }

    private void ReleaseGeneratedAssets()
    {
        if (sprite != null)
        {
            if (Application.isPlaying) Destroy(sprite);
            else DestroyImmediate(sprite);
            sprite = null;
        }

        if (texture != null)
        {
            if (Application.isPlaying) Destroy(texture);
            else DestroyImmediate(texture);
            texture = null;
        }
    }
}
