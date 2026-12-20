
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GableWall : MonoBehaviour
{
    public float width = 8f;
    public float height = 2.25f;

    private void OnEnable()
    {
        GenerateMesh();
    }

    private void OnValidate()
    {
        GenerateMesh();
    }

    private void GenerateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "GableWallMesh";

        mesh.vertices = new Vector3[]
        {
            new Vector3(-width / 2, 0, 0),
            new Vector3(width / 2, 0, 0),
            new Vector3(0, height, 0)
        };

        mesh.triangles = new int[]
        {
            0, 2, 1,
            0, 1, 2
        };

        mesh.uv = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0.5f, 1)
        };

        mesh.RecalculateBounds();

        mesh.normals = new Vector3[]
        {
            Vector3.back,
            Vector3.back,
            Vector3.back
        };

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
