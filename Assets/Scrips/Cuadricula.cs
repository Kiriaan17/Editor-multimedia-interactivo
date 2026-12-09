
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Cuadricula : MonoBehaviour
{
    [Header("Configuracion de la cuadricula")]
    public int gridSize = 100;
    public float cellSize = 1f;
    public float lineWidth = 0.025f;

    [Header("Color")]
    public Color gridColor = new Color(0.15f, 0.25f, 0.15f, 1f);

    void Start()
    {
        CreateGrid();
    }

    void CreateGrid()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        float halfSize = gridSize * cellSize / 2f;

        for (int i = 0; i <= gridSize; i++)
        {
            float position = -halfSize + i * cellSize;

            // Lineas paralelas al eje Z
            AddLine(
                new Vector3(position, 0, -halfSize),
                new Vector3(position, 0, halfSize),
                vertices, triangles
            );

            // Lineas paralelas al eje X
            AddLine(
                new Vector3(-halfSize, 0, position),
                new Vector3(halfSize, 0, position),
                vertices, triangles
            );
        }

        Mesh gridMesh = new Mesh();
        gridMesh.name = "CityGrid";
        gridMesh.SetVertices(vertices);
        gridMesh.SetTriangles(triangles, 0);
        gridMesh.RecalculateNormals();
        gridMesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = gridMesh;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = gridColor;

        GetComponent<MeshRenderer>().material = material;
    }

    void AddLine(
        Vector3 start,
        Vector3 end,
        List<Vector3> vertices,
        List<int> triangles)
    {
        Vector3 direction = (end - start).normalized;
        Vector3 perpendicular = new Vector3(
            -direction.z, 0, direction.x
        ) * lineWidth / 2f;

        int index = vertices.Count;

        vertices.Add(start - perpendicular);
        vertices.Add(start + perpendicular);
        vertices.Add(end + perpendicular);
        vertices.Add(end - perpendicular);

        triangles.Add(index);
        triangles.Add(index + 1);
        triangles.Add(index + 2);

        triangles.Add(index);
        triangles.Add(index + 2);
        triangles.Add(index + 3);
    }
}
