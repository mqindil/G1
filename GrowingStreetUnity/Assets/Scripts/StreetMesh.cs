using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Solid vertex colours use the same lighting, shadow and day cycle as the family.
    sealed class StreetMesh
    {
        static Material finish;
        readonly List<Vector3> points=new();
        readonly List<Color32> colors=new();
        readonly List<int> triangles=new();

        public int Count => points.Count;

        public void Vertex(Vector3 p,Color32 tint)
        {
            points.Add(p);
            colors.Add(tint);
        }

        public void Face(int a,int b,int c)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
        }

        public void Quad(int a,int b,int c,int d)
        {
            Face(a,b,c);
            Face(a,c,d);
        }

        public void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 tint)
        {
            int k=Count;
            Vertex(a,tint); Vertex(b,tint); Vertex(c,tint); Vertex(d,tint);
            Quad(k,k+1,k+2,k+3);
        }

        public void Triangle(Vector3 a,Vector3 b,Vector3 c,Color32 tint)
        {
            int k=Count;
            Vertex(a,tint); Vertex(b,tint); Vertex(c,tint);
            triangles.Add(k); triangles.Add(k+1); triangles.Add(k+2);
        }

        public void Board(float x,float y,float z,float w,float h,float d,string tint)
        {
            Color32 c=ColorOf(tint);
            Vector3 a=new(x-w/2,y-h/2,z+d/2), b=new(x+w/2,y-h/2,z+d/2);
            Vector3 u=Vector3.up*h, v=Vector3.back*d;
            Panel(a,b,b+u,a+u,c);
            Panel(b+v,a+v,a+v+u,b+v+u,c);
            Panel(a+v,a,a+u,a+u+v,c);
            Panel(b,b+v,b+u+v,b+u,c);
            Panel(a+u,b+u,b+u+v,a+u+v,c);
            Panel(a+v,b+v,b,a,c);
        }

        public void Clear()
        {
            points.Clear();
            colors.Clear();
            triangles.Clear();
        }

        public void WriteTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
        }

        public Mesh Finish(string name)
        {
            var mesh=new Mesh { name=name };
            WriteTo(mesh);
            mesh.UploadMeshData(true);
            return mesh;
        }

        public static Transform Place(Transform parent, Mesh mesh,Vector3 at)
        {
            if(!finish) finish=new Material(Resources.Load<Shader>("Maadi/Family")) {enableInstancing=true};
            var item=Group(parent,mesh.name,at);
            item.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            item.gameObject.AddComponent<MeshRenderer>().sharedMaterial=finish;
            return item;
        }
    }
}
