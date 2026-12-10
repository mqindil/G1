using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public static class CourtyardCharacter
    {
        // Elliptical cross sections describe the hem, waist, chest, shoulders and collar.
        public static Transform Garment(Transform parent, string name, string dye, params Vector3[] rings)
        {
            const int sides = 20;
            var vertices = new Vector3[rings.Length * sides];
            var triangles = new int[(rings.Length - 1) * sides * 6];
            int index = 0;
            for (int row = 0; row < rings.Length; row++)
            {
                Vector3 ring = rings[row];
                for (int side = 0; side < sides; side++)
                {
                    int a = row * sides + side, b = row * sides + (side + 1) % sides;
                    float angle = side * (2 * Mathf.PI / sides);
                    vertices[a] = new Vector3(Mathf.Sin(angle) * ring.x, ring.y, Mathf.Cos(angle) * ring.z);
                    if (row == rings.Length - 1) continue;
                    triangles[index++] = a; triangles[index++] = b; triangles[index++] = a + sides;
                    triangles[index++] = b; triangles[index++] = b + sides; triangles[index++] = a + sides;
                }
            }
            var mesh = new Mesh { name = name, vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            var item = Group(parent, name, Vector3.zero);
            item.gameObject.layer = 2;
            item.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Paint(dye);
            return item;
        }
    }
}
