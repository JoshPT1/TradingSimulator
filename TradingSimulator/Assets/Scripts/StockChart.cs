using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Draws a line chart of the price history onto a RawImage texture.
/// Attach to the RawImage UI element on your monitor canvas.
/// Set the RawImage's texture to None — this script creates it at runtime.
/// </summary>
[RequireComponent(typeof(RawImage))]
public class StockChart : MonoBehaviour
{
    [Header("References")]
    public StockSimulator stock;

    [Header("Chart Appearance")]
    public int   textureWidth  = 256;
    public int   textureHeight = 128;
    public Color backgroundColor = new Color(0.05f, 0.05f, 0.1f);
    public Color lineColorUp     = new Color(0.2f, 1f, 0.4f);   // green  - price above open
    public Color lineColorDown   = new Color(1f, 0.3f, 0.3f);   // red    - price below open
    public Color gridColor       = new Color(0.15f, 0.15f, 0.2f);
    public int   gridLines       = 4;

    private Texture2D _texture;
    private RawImage  _rawImage;

    void Awake()
    {
        _rawImage = GetComponent<RawImage>();
        _texture  = new Texture2D(textureWidth, textureHeight, TextureFormat.RGB24, false);
        _texture.filterMode = FilterMode.Bilinear;
        _rawImage.texture   = _texture;

        ClearTexture();
        _texture.Apply();
    }

    void OnEnable()
    {
        if (stock != null)
            stock.OnPriceUpdated.AddListener(RedrawChart);
    }

    void OnDisable()
    {
        if (stock != null)
            stock.OnPriceUpdated.RemoveListener(RedrawChart);
    }

    void RedrawChart()
    {
        var history = stock.PriceHistory;
        if (history.Count < 2) return;

        ClearTexture();

        // Find min/max with padding
        float min = float.MaxValue, max = float.MinValue;
        foreach (float p in history) { if (p < min) min = p; if (p > max) max = p; }
        float range = Mathf.Max(max - min, 0.01f);
        min -= range * 0.1f;
        max += range * 0.1f;
        range = max - min;

        // Draw horizontal grid lines
        for (int g = 1; g < gridLines; g++)
        {
            int y = Mathf.RoundToInt((g / (float)gridLines) * textureHeight);
            for (int x = 0; x < textureWidth; x++)
                _texture.SetPixel(x, y, gridColor);
        }

        // Draw open-price reference line
        float openY = (stock.OpenPrice - min) / range;
        int   openRow = Mathf.RoundToInt(openY * (textureHeight - 1));
        openRow = Mathf.Clamp(openRow, 0, textureHeight - 1);
        for (int x = 0; x < textureWidth; x++)
            _texture.SetPixel(x, openRow, new Color(0.6f, 0.6f, 0.2f, 0.8f));

        // Plot price line
        int count = history.Count;
        for (int i = 1; i < count; i++)
        {
            float t0 = (float)(i - 1) / (count - 1);
            float t1 = (float)i        / (count - 1);

            int x0 = Mathf.RoundToInt(t0 * (textureWidth  - 1));
            int x1 = Mathf.RoundToInt(t1 * (textureWidth  - 1));
            int y0 = Mathf.RoundToInt(((history[i - 1] - min) / range) * (textureHeight - 1));
            int y1 = Mathf.RoundToInt(((history[i]     - min) / range) * (textureHeight - 1));

            x0 = Mathf.Clamp(x0, 0, textureWidth  - 1);
            x1 = Mathf.Clamp(x1, 0, textureWidth  - 1);
            y0 = Mathf.Clamp(y0, 0, textureHeight - 1);
            y1 = Mathf.Clamp(y1, 0, textureHeight - 1);

            Color lineColor = history[i] >= stock.OpenPrice ? lineColorUp : lineColorDown;
            DrawLine(x0, y0, x1, y1, lineColor);
        }

        _texture.Apply();
    }

    // Bresenham line algorithm
    void DrawLine(int x0, int y0, int x1, int y1, Color color)
    {
        int dx  =  Mathf.Abs(x1 - x0);
        int dy  =  Mathf.Abs(y1 - y0);
        int sx  =  x0 < x1 ? 1 : -1;
        int sy  =  y0 < y1 ? 1 : -1;
        int err =  dx - dy;

        while (true)
        {
            if (x0 >= 0 && x0 < textureWidth && y0 >= 0 && y0 < textureHeight)
                _texture.SetPixel(x0, y0, color);

            if (x0 == x1 && y0 == y1) break;

            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 <  dx) { err += dx; y0 += sy; }
        }
    }

    void ClearTexture()
    {
        Color[] pixels = new Color[textureWidth * textureHeight];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = backgroundColor;
        _texture.SetPixels(pixels);
    }
}
