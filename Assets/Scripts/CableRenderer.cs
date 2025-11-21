using UnityEngine;

public class CableRenderer : MonoBehaviour
{
    public Transform[] cablePoints; // Array of points through which the cable passes
    private LineRenderer lineRenderer;

    void Start()
    {
        // Get the LineRenderer component
        lineRenderer = GetComponent<LineRenderer>();

        // Set the number of positions in the Line Renderer
        lineRenderer.positionCount = cablePoints.Length;

        // Set the positions of the Line Renderer
        UpdateCablePoints();
    }

    void Update()
    {
        // Update the cable in real-time if points move
        UpdateCablePoints();
    }

    void UpdateCablePoints()
    {
        for (int i = 0; i < cablePoints.Length; i++)
        {
            lineRenderer.SetPosition(i, cablePoints[i].position);
        }
    }
}
