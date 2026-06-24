using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DottedTrackLine : MonoBehaviour
{
    [Header("Lane Dimensions")]
    public float radius = 90f;       // Matches your preferred large radius
    public int resolution = 120;     // Number of points used to make a perfectly smooth circle

    [Header("Dotted Appearance")]
    public float dashScale = 50f;    // Controls how many dashes fit around the entire track

    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // Setup the default line material to tile cleanly
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        // Use full texture tiling mode
        lineRenderer.textureMode = LineTextureMode.RepeatPerSegment;

        // Force the line renderer to form a closed continuous circuit loop
        lineRenderer.loop = true;
        lineRenderer.positionCount = resolution;

        GenerateSmoothCircle();
    }

    void GenerateSmoothCircle()
    {
        float angleStep = 360f / resolution;

        for (int i = 0; i < resolution; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;

            // Math coordinates for a smooth circular track layout
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            lineRenderer.SetPosition(i, new Vector3(x, y, 0));
        }

        // Dynamically adjust texture tiling to scale with your massive transform settings
        lineRenderer.materials[0].mainTextureScale = new Vector2(dashScale, 1);
    }
}