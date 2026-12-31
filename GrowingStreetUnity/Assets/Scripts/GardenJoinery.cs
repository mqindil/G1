using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Eight-sided sections and inset end grain. The renderer goes into the
    // existing trim batch, independent of the four original collision volumes.
    static class GardenJoinery
    {
        static readonly Dictionary<Vector3,Mesh> shapes=new();
        static Mesh Chamfer(Vector3 size)
        {
            if(shapes.TryGetValue(size,out var saved)) return saved;
            float x=size.x*.5f,y=size.y*.5f,z=size.z*.5f;
            float bevel=Mathf.Min(.02f,.58f*Mathf.Min(x,Mathf.Min(y,z)));
            var points=new List<Vector3>();
            var uv=new List<Vector2>();
            var faces=new List<int>();
            for(int j=0;j<4;j++)
            {
                bool end=j==0 || j==3;
                float u=(j<2?-1:1)*(end?x:x-bevel);
                float h=y-(end?bevel*.65f:0),d=z-(end?bevel*.65f:0);
                float r=end?bevel*.36f:bevel;
                foreach(var p in new Vector3[]{
                    new(u,h,-d+r),new(u,h,d-r),new(u,h-r,d),new(u,-h+r,d),
                    new(u,-h,d-r),new(u,-h,-d+r),new(u,-h+r,-d),new(u,h-r,-d)})
                {
                    int i=points.Count;
                    points.Add(p);
                    uv.Add(new Vector2(.5f+p.x+p.y*.35f,.5f+p.z+p.y*.92f));
                    if(j==0) continue;
                    int next=i%8==7?i-7:i+1;
                    faces.Add(i-8); faces.Add(next-8); faces.Add(next);
                    faces.Add(i-8); faces.Add(next); faces.Add(i);
                }
            }
            for(int i=1;i<=6;i++)
            {
                faces.Add(0); faces.Add(i+1); faces.Add(i);
                faces.Add(24); faces.Add(24+i); faces.Add(25+i);
            }
            var mesh=new Mesh { name="Eased edges" };
            mesh.SetVertices(points);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(faces,0);
            mesh.RecalculateNormals();
            return shapes[size]=mesh;
        }

        public static void Piece(Transform parent,Vector3 at,Vector3 size,string tint,string material,Vector3 angles=default)
        {
            var obj=Group(parent,material+" trim",at);
            obj.localRotation=Quaternion.Euler(angles);
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=Chamfer(size);
            obj.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Finish(tint,material);
        }

        public static void Bench(Transform bench)
        {
            void Solid(string key,Vector3 at,Vector3 size)
                => Group(bench,key,at).gameObject.AddComponent<BoxCollider>().size=size;
            Solid("Seat",new(0,.51f,0),new(2,.15f,.60f));
            Solid("Backrest",new(0,.85f,.29f),new(2,.31f,.085f));
            // Shallow saddle, raked back, contrasting top rail.
            for(int j=-2;j<=2;j++)
                Piece(bench,new(0,.536f+.004f*j*j,.115f*j),new(2,.066f,.103f),
                    j%2==0?"995335":"B97243","Cedar",new(-3*j,0,0));
            for(int j=0;j<3;j++)
                Piece(bench,new(0,.726f+.128f*j,.252f+.024f*j),new(2,.11f,.062f),
                    j==2?"AC6035":"8F4F31","Cedar",new(10,0,0));
            foreach(int side in new[]{-1,1})
            {
                float x=side*.75f;
                Solid("Stone bench support",new(x,.25f,.015f),new(.25f,.5f,.51f));
                Piece(bench,new(x,.056f,.015f),new(.29f,.112f,.55f),"C39570","Stone");
                Piece(bench,new(x,.26f,.015f),new(.21f,.32f,.40f),"DDB88D","Stone");
                Piece(bench,new(x,.454f,.015f),new(.27f,.108f,.54f),"CDA074","Stone");
                Piece(bench,new(x,.74f,.321f),new(.076f,.61f,.074f),"594032","Cedar",new(10,0,0));
                Piece(bench,new(x,.654f,-.193f),new(.077f,.195f,.069f),"80462A","Cedar",new(-12,0,0));
                Piece(bench,new(x,.762f,.015f),new(.112f,.061f,.556f),"BB7344","Cedar",new(3,0,0));
                for(int j=0;j<3;j+=2)
                    Piece(bench,new(x,.726f+.128f*j,.219f+.024f*j),new(.027f,.027f,.013f),"C89446",null);
            }
        }
    }
}
