using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BezierRope : MonoBehaviour
{
    public Transform startPoint; // P0
    public Transform controlPoint1; // P1
    public Transform controlPoint2; // P2
    public Transform endPoint; // P3

    public int resolution = 20; // Number of points along the curve
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = resolution + 1; // +1 to include the last point
        UpdateCurve();
    }

    void Update()
    {
        UpdateCurve(); // Update in real-time if control points move
    }

    void UpdateCurve()
    {
        for (int i = 0; i <= resolution; i++)
        {
            float t = i / (float)resolution;
            Vector3 point = CalculateBezierPoint(t, startPoint.position, controlPoint1.position, controlPoint2.position, endPoint.position);
            lineRenderer.SetPosition(i, point);
        }
    }

    // Calculate a point on the Bezier curve
    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 point = (uuu * p0) +
                        (3 * uu * t * p1) +
                        (3 * u * tt * p2) +
                        (ttt * p3);

        return point;
    }
}
