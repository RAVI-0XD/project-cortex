using UnityEngine;

namespace Cortex.Space
{
    /// <summary>
    /// Builds a double-sided flat planetary ring mesh between innerRadius and outerRadius.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class PlanetaryRing : MonoBehaviour
    {
        [SerializeField] private int segments = 72;
        [SerializeField] private float innerRadius = 0.72f;
        [SerializeField] private float outerRadius = 1.25f;

        private void Awake()
        {
            BuildRingMesh();
        }

        private void BuildRingMesh()
        {
            MeshFilter mf = GetComponent<MeshFilter>();
            Mesh mesh = new Mesh { name = "PlanetaryRingMesh" };

            int vertCount = (segments + 1) * 4;
            Vector3[] vertices = new Vector3[vertCount];
            Vector3[] normals = new Vector3[vertCount];
            Vector2[] uvs = new Vector2[vertCount];
            int[] triangles = new int[segments * 12];

            for (int i = 0; i <= segments; i++)
            {
                float t = (float)i / segments;
                float angle = t * Mathf.PI * 2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);

                Vector3 inner = new Vector3(cos * innerRadius, 0f, sin * innerRadius);
                Vector3 outer = new Vector3(cos * outerRadius, 0f, sin * outerRadius);

                int idx = i * 4;
                vertices[idx] = inner;
                vertices[idx + 1] = outer;
                normals[idx] = Vector3.up;
                normals[idx + 1] = Vector3.up;
                uvs[idx] = new Vector2(0f, t);
                uvs[idx + 1] = new Vector2(1f, t);

                vertices[idx + 2] = inner;
                vertices[idx + 3] = outer;
                normals[idx + 2] = Vector3.down;
                normals[idx + 3] = Vector3.down;
                uvs[idx + 2] = new Vector2(0f, t);
                uvs[idx + 3] = new Vector2(1f, t);
            }

            int tri = 0;
            for (int i = 0; i < segments; i++)
            {
                int a = i * 4;
                int b = (i + 1) * 4;

                triangles[tri++] = a;
                triangles[tri++] = b;
                triangles[tri++] = a + 1;

                triangles[tri++] = a + 1;
                triangles[tri++] = b;
                triangles[tri++] = b + 1;

                triangles[tri++] = a + 2;
                triangles[tri++] = a + 3;
                triangles[tri++] = b + 2;

                triangles[tri++] = a + 3;
                triangles[tri++] = b + 3;
                triangles[tri++] = b + 2;
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            mf.sharedMesh = mesh;
        }
    }
}
