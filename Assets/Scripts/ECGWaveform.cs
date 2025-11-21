using UnityEngine;
using UnityEngine.UI;

public class ECGWaveform : MonoBehaviour
{
    public RawImage rawImage;
    public int width = 512; // Screen width
    public int height = 256; // Screen height

    public float scrollSpeed = 50f; // Speed of waveform movement
    public Color waveformColor = Color.green; // Color of the ECG waveform
    public Color backgroundColor = Color.black; // Background color

    private Texture2D texture;
    private Color[] pixels;
    private float offset = 0;

    void Start()
    {
        texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        rawImage.texture = texture;
        pixels = new Color[width * height];
        ClearTexture();
    }

    void Update()
    {
        // Clear the texture
        ClearTexture();

        offset += Time.deltaTime * scrollSpeed;

        int previousY = -1; // Track the last Y position to connect lines
        for (int x = 0; x < width; x++)
        {
            // Generate the ECG waveform
            float ecgY = GenerateECGWave(x + offset);

            // Convert to screen coordinates
            int y = Mathf.Clamp((int)(height / 2 + ecgY * height / 3), 0, height - 1);

            // Draw a continuous line (connect previous point to current)
            if (previousY != -1)
            {
                DrawLine(x - 1, previousY, x, y, waveformColor);
            }

            previousY = y; // Update last Y position
        }

        texture.SetPixels(pixels);
        texture.Apply();
    }

    float GenerateECGWave(float x)
    {
        // Simulate an ECG wave using sinusoidal components
        float wave = 0;

        // P-wave (small bump)
        wave += Mathf.Sin((x * 0.05f) % (2 * Mathf.PI)) * 0.1f;

        // QRS complex (sharp spike)
        wave += Mathf.Exp(-Mathf.Pow((x % 80 - 40) / 5, 2)) * 1.5f; // R peak
        wave -= Mathf.Exp(-Mathf.Pow((x % 80 - 20) / 8, 2)) * 0.5f; // Q dip
        wave -= Mathf.Exp(-Mathf.Pow((x % 80 - 60) / 8, 2)) * 0.5f; // S dip

        // T-wave (broad bump)
        wave += Mathf.Sin((x * 0.02f) % (2 * Mathf.PI)) * 0.2f;

        return wave;
    }

    void ClearTexture()
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = backgroundColor;
        }
    }

    void DrawLine(int x0, int y0, int x1, int y1, Color color)
    {
        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            SetPixel(x0, y0, color);

            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy) { err -= dy; x0 += sx; }
            if (e2 < dx) { err += dx; y0 += sy; }
        }
    }

    void SetPixel(int x, int y, Color color)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            pixels[x + y * width] = color;
        }
    }
}
