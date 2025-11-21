using UnityEngine;
using UnityEngine.UI;

public class DottedLineWaveform : MonoBehaviour
{
    public RawImage rawImage;
    public int width = 512;
    public int height = 256;

    public int dotSpacing = 10; // Distance between regular dots
    public int extendedGapMultiplier = 3; // Size of the extended gap (3x dotSpacing)
    public int dotsBeforeExtendedGap = 50; // Number of dots before the extended gap
    public int lineYPosition = 128; // Vertical position of the line
    public int dotSize = 2; // Size of each dot
    public float scrollSpeed = 50f; // Speed at which the dotted line scrolls
    public Color waveformColor = Color.green; // Color of the dotted line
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
        // Clear the texture before redrawing
        ClearTexture();

        // Update scrolling offset
        offset += Time.deltaTime * scrollSpeed;

        // Calculate dot position and spacing
        int totalSpacing = dotSpacing;
        int dotCounter = 0;

        for (int x = 0; x < width; x++)
        {
            // Adjust spacing after every "dotsBeforeExtendedGap" dots
            if (dotCounter >= dotsBeforeExtendedGap)
            {
                totalSpacing = dotSpacing * extendedGapMultiplier; // Larger gap
            }
            else
            {
                totalSpacing = dotSpacing; // Regular spacing
            }

            // Check if this is a valid position to draw a dot
            if (((x + (int)offset) % totalSpacing) == 0)
            {
                if (dotCounter >= dotsBeforeExtendedGap)
                {
                    dotCounter = 0; // Reset counter after extended gap
                }
                else
                {
                    dotCounter++;
                }

                DrawDot(x, lineYPosition, dotSize);
            }
        }

        // Apply the texture
        texture.SetPixels(pixels);
        texture.Apply();
    }

    void ClearTexture()
    {
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = backgroundColor;
    }

    void DrawDot(int centerX, int centerY, int size)
    {
        // Draw a square-shaped dot
        for (int x = -size / 2; x <= size / 2; x++)
        {
            for (int y = -size / 2; y <= size / 2; y++)
            {
                int pixelX = Mathf.Clamp(centerX + x, 0, width - 1);
                int pixelY = Mathf.Clamp(centerY + y, 0, height - 1);
                pixels[pixelX + pixelY * width] = waveformColor;
            }
        }
    }
}
