using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public static class CourtyardCharacter
    {
        // Elliptical cross sections describe the hem, waist, chest, shoulders and collar.
        public static Transform Garment(Transform parent, string name, string dye, params Vector3[] rings)
        {
            return RingMesh(parent, name, dye, rings, false);
        }

        public static Transform CurlyHair(Transform parent)
        {
            return RingMesh(parent, "Hamza curls", "493025", new Vector3[] {
                new(.196f,1.659f,.198f), new(.215f,1.682f,.211f),
                new(.219f,1.733f,.216f), new(.196f,1.782f,.195f),
                new(.146f,1.816f,.151f), new(.076f,1.835f,.084f),
                new(0,1.843f,0)
            }, true);
        }

        static Transform RingMesh(Transform parent, string name, string dye, Vector3[] rings, bool hair)
        {
            int sides = hair ? 64 : 20;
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
                    if (hair)
                    {
                        float curl = Mathf.Cos(angle * 11 + row * .95f) * .011f
                            + Mathf.Cos(angle * 7 - row * .8f) * .007f;
                        float edge = 1f - (float)row / (rings.Length - 1);
                        vertices[a].x += Mathf.Sin(angle) * curl * edge;
                        vertices[a].z += Mathf.Cos(angle) * curl * edge - .008f;
                        vertices[a].y += edge * edge * (.071f * Mathf.Cos(angle) + curl);
                    }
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
