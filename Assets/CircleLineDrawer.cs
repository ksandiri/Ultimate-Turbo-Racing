using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CircleLineDrawer : MonoBehaviour
{
    [Header("Circle Settings")]
    public float radius = 70f;       // Change this number in the Unity Inspector for each object!
    public int segments = 100;     // Determines how smooth and round the circle looks

    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        line.positionCount = segments;
        line.useWorldSpace = false; // Keeps the line locked to the object's position

        DrawCircle(line);
    }

    // Automatically updates the line preview in the Scene view when you tweak the Radius slider
    void OnValidate()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        if (line != null)
        {
            line.positionCount = segments;
            DrawCircle(line);
        }
    }

    void DrawCircle(LineRenderer line)
    {
        float deltaTheta = (2f * Mathf.PI) / segments;
        float theta = 0f;

        for (int i = 0; i < segments; i++)
        {
            float x = radius * Mathf.Cos(theta);
            float y = radius * Mathf.Sin(theta);

            line.SetPosition(i, new Vector3(x, y, 0));
            theta += deltaTheta;
        }
    }
}