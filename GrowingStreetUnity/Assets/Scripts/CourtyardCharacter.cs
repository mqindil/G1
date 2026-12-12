using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public static class CourtyardCharacter
    {
        static readonly Dictionary<int, Material> Cloth = new();
        public static Material Textile(int cell)
        {
            if (Cloth.TryGetValue(cell,out var value) && value) return value;
            var fabric=new Material(Paint("FFFFFF"));
            fabric.SetTexture("_BaseMap",Resources.Load<Texture2D>("Maadi/Textiles"));
            fabric.SetTextureScale("_BaseMap",new Vector2(.48f,.48f));
            fabric.SetTextureOffset("_BaseMap",new Vector2(cell%2*.5f+.01f,(1-cell/2)*.5f+.01f));
            fabric.SetFloat("_Smoothness",.095f);
            Cloth[cell]=fabric;
            return fabric;
        }

        public static Transform Garment(Transform parent, string name, string dye, params Vector3[] rings)
        {
            const int sides=24;
            int rowSize=sides+1;
            var vertices=new Vector3[rings.Length*rowSize];
            var uv=new Vector2[vertices.Length];
            var triangles=new int[(rings.Length-1)*sides*6];
            int index=0;
            int cell=name switch
            {
                "Oxford overshirt" or "Rolled sleeve" => 0,
                "Trouser thigh" or "Trouser leg" => 1,
                "Waxed canvas rucksack" or "Canvas gusset pocket" => 2,
                _ => -1
            };
            for(int row=0;row<rings.Length;row++)
            {
                Vector3 ring=rings[row];
                for(int side=0;side<=sides;side++)
                {
                    int i=row*rowSize+side;
                    float angle=side*(2*Mathf.PI/sides)-Mathf.PI*.5f;
                    float drape=cell>=0?1+.023f*Mathf.Cos(angle*8+.42f*row):1;
                    vertices[i]=new Vector3(Mathf.Sin(angle)*ring.x*drape,ring.y,Mathf.Cos(angle)*ring.z*drape);
                    uv[i]=new Vector2(side/(float)sides,Mathf.InverseLerp(rings[0].y,rings[rings.Length-1].y,ring.y));
                    if(row==rings.Length-1 || side==sides) continue;
                    triangles[index++]=i; triangles[index++]=i+1; triangles[index++]=i+rowSize;
                    triangles[index++]=i+1; triangles[index++]=i+rowSize+1; triangles[index++]=i+rowSize;
                }
            }
            var mesh=new Mesh{name=name,vertices=vertices,uv=uv,triangles=triangles};
            mesh.RecalculateNormals();
            var item=Group(parent,name,Vector3.zero);
            item.gameObject.layer=2;
            item.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            item.gameObject.AddComponent<MeshRenderer>().sharedMaterial=cell>=0?Textile(cell):Paint(dye);
            return item;
        }
    }
}
