// using UnityEngine;

// [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
// [ExecuteAlways] // cho phép hiển thị sóng ngay cả khi chưa Play
// public class LavaMeshGenerator2D : MonoBehaviour
// {
//     public enum AlignMode { Center, Left, Right }

//     [Header("Shape Settings")]
//     [Range(10, 200)] public int points = 60;  // số đỉnh
//     public float width = 20f;                 // chiều rộng
//     public float depth = 2f;                  // độ sâu
//     public AlignMode align = AlignMode.Center;

//     [Header("Wave Settings")]
//     public float waveHeight = 0.4f;
//     public float waveFrequency = 3f;
//     public float waveSpeed = 2f;

//     [Header("Debug")]
//     public bool showGizmos = true;
//     public Color gizmoColor = Color.red;

//     private Mesh mesh;
//     private Vector3[] vertices;
//     private Vector2[] uvs;

//     void OnEnable()
//     {
//         if (!mesh)
//         {
//             mesh = new Mesh();
//             mesh.name = "LavaMesh";
//             GetComponent<MeshFilter>().sharedMesh = mesh;
//         }
//         CreateMesh();
//     }

//     void Update()
//     {
//         if (Application.isPlaying)
//             AnimateWave();
//         else
//             CreateMesh(); // update khi kéo slider trong Editor
//     }

//     void CreateMesh()
//     {
//         vertices = new Vector3[(points + 1) * 2];
//         uvs = new Vector2[vertices.Length];
//         int[] triangles = new int[points * 6];

//         float step = width / points;

//         float startX = 0f;
//         if (align == AlignMode.Center) startX = -width / 2f;
//         else if (align == AlignMode.Right) startX = -width;

//         for (int i = 0; i <= points; i++)
//         {
//             float x = startX + i * step;
//             vertices[i] = new Vector3(x, 0, 0);
//             vertices[i + points + 1] = new Vector3(x, -depth, 0);

//             float u = (float)i / points;
//             uvs[i] = new Vector2(u, 1);
//             uvs[i + points + 1] = new Vector2(u, 0);
//         }

//         int t = 0;
//         for (int i = 0; i < points; i++)
//         {
//             int tl = i;
//             int tr = i + 1;
//             int bl = i + points + 1;
//             int br = i + points + 2;

//             triangles[t++] = tl;
//             triangles[t++] = bl;
//             triangles[t++] = tr;
//             triangles[t++] = tr;
//             triangles[t++] = bl;
//             triangles[t++] = br;
//         }

//         mesh.Clear();
//         mesh.vertices = vertices;
//         mesh.uv = uvs;
//         mesh.triangles = triangles;
//         mesh.RecalculateNormals();
//     }

//     void AnimateWave()
//     {
//         for (int i = 0; i <= points; i++)
//         {
//             float x = vertices[i].x;
//             float y = Mathf.Sin(Time.time * waveSpeed + x * waveFrequency) * waveHeight;
//             vertices[i].y = y;
//         }
//         mesh.vertices = vertices;
//         mesh.RecalculateNormals();
//     }

//     void OnDrawGizmos()
//     {
//         if (!showGizmos || vertices == null) return;
//         Gizmos.color = gizmoColor;
//         for (int i = 0; i <= points; i++)
//         {
//             Vector3 pos = transform.TransformPoint(vertices[i]);
//             Gizmos.DrawSphere(pos, 0.05f);
//         }
//     }
// }
