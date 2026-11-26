using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Component kindly offered by https://github.com/Radishmouse22/UILineRenderer
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class LineRendererUI : MaskableGraphic
{
    public float Thickness => thickness;

    [SerializeField]
    private List<Vector2> points = new();
    [SerializeField]
    private float thickness = 10;
    [SerializeField]
    private bool center = true;

    public void SetPoints(Vector2[] _points)
    {
        points.Clear();
        points.AddRange(_points);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper _vh)
    {
        _vh.Clear();

        if (points.Count < 2)
            return;

        for (int i = 0; i < points.Count - 1; i++)
        {
            // Create a line segment between the next two points
            CreateLineSegment(points[i], points[i + 1], _vh);

            int index = i * 5;

            // Add the line segment to the triangles array
            _vh.AddTriangle(index, index + 1, index + 3);
            _vh.AddTriangle(index + 3, index + 2, index);

            // These two triangles create the beveled edges
            // between line segments using the end point of
            // the last line segment and the start points of this one
            if (i != 0)
            {
                _vh.AddTriangle(index, index - 1, index - 3);
                _vh.AddTriangle(index + 1, index - 1, index - 2);
            }
        }
    }

    private void CreateLineSegment(Vector3 _point1, Vector3 _point2, VertexHelper _vh)
    {
        Vector3 offset = center ? (rectTransform.sizeDelta / 2) : Vector2.zero;

        // Create vertex template
        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        // Create the start of the segment
        Quaternion point1Rotation = Quaternion.Euler(0, 0, RotatePointTowards(_point1, _point2) + 90);
        vertex.position = point1Rotation * new Vector3(-thickness / 2, 0);
        vertex.position += _point1 - offset;
        _vh.AddVert(vertex);
        vertex.position = point1Rotation * new Vector3(thickness / 2, 0);
        vertex.position += _point1 - offset;
        _vh.AddVert(vertex);

        // Create the end of the segment
        Quaternion point2Rotation = Quaternion.Euler(0, 0, RotatePointTowards(_point2, _point1) - 90);
        vertex.position = point2Rotation * new Vector3(-thickness / 2, 0);
        vertex.position += _point2 - offset;
        _vh.AddVert(vertex);
        vertex.position = point2Rotation * new Vector3(thickness / 2, 0);
        vertex.position += _point2 - offset;
        _vh.AddVert(vertex);

        // Also add the end point
        vertex.position = _point2 - offset;
        _vh.AddVert(vertex);
    }

    private float RotatePointTowards(Vector2 _vertex, Vector2 _target)
    {
        return (float)(Mathf.Atan2(_target.y - _vertex.y, _target.x - _vertex.x) * (180 / Mathf.PI));
    }
}
