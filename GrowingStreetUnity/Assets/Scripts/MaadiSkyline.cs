using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // The distant blocks use one vertex-colour mesh per direction and no colliders.
    sealed class MaadiSkyline
    {
        readonly List<Vector3> vertices = new();
        readonly List<Color32> colors = new();
        readonly List<int> indices = new();
        readonly System.Random random = new(396);
        readonly Color[] plaster = { ColorOf("D7B99C"), ColorOf("D2BCA3"), ColorOf("C99D79"),
            ColorOf("E9CDA7"), ColorOf("BCADA1"), ColorOf("DFC0A4") };
        readonly Color[] glass = { ColorOf("63838B"), ColorOf("816F61"), ColorOf("485C62"), ColorOf("A5BBBB") };
        readonly Color ivory=ColorOf("F1DCBC"), blue=ColorOf("668481"), shade=ColorOf("887565");

        float Range(float a,float b) => Mathf.Lerp(a,b,(float)random.NextDouble());

        public void Build(Transform root)
        {
            var mat = new Material(Resources.Load<Shader>("Maadi/Distance"));
            for (int side=0;side<4;side++)
            {
                vertices.Clear();
                colors.Clear();
                indices.Clear();
                // Fronts face inwards. A staggered second row closes the lines of sight down alleys.
                for (int row=0;row<2;row++)
                {
                    int count = row==0 ? 7 : 9;
                    float spacing = row==0 ? 7.75f : 9.8f;
                    for (int j=0;j<count;j++)
                    {
                        float x=(j-count/2)*spacing+Range(-.22f,.22f);
                        float z=row==0 ? Range(31.6f,33) : Range(49,52);
                        int floors=row==0 ? random.Next(2,6) : random.Next(4,9);
                        Apartment(x,z,spacing*Range(.74f,.86f),floors,row==0);
                    }
                }
                var mesh=new Mesh { name="Maadi rooftops" };
                if (vertices.Count>65535) mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(vertices);
                mesh.SetColors(colors);
                mesh.SetTriangles(indices,0);
                mesh.UploadMeshData(true);
                var block=Group(root,"Distant streets",Vector3.zero);
                block.localRotation=Quaternion.Euler(0,90*side,0);
                block.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=block.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=mat;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
            }
        }

        void Apartment(float x,float z,float width,int floors,bool near)
        {
            Color baseTone=plaster[random.Next(plaster.Length)];
            float h=3.03f*floors;
            float half=width*.5f;
            Solid(x,-.22f,z,width,h+.22f,6,baseTone);
            Solid(x,h,z-.15f,width+.42f,.27f,6.32f,ivory);
            Solid(x+.16f*width,h+.25f,z+1.15f,2.46f,Range(1.3f,2.4f),2.3f,baseTone*.85f);
            if (random.Next(3)!=0)
            {
                Solid(x-half+1,h+.27f,z+.81f,1.22f,1.29f,1.22f,blue);
                Solid(x-half+1,h+1.5f,z+.76f,1.33f,.12f,1.32f,shade);
            }
            if (random.Next(2)==0)
            {
                float mast=x+half-1.1f;
                Quad(mast-.042f,h,mast+.042f,h+3.5f,z+.23f,shade);
                for (int i=0;i<3;i++)
                    Quad(mast-.59f,h+2.7f+.29f*i,mast+.59f,h+2.76f+.29f*i,z+.23f,shade);
            }
            int balcony=random.Next(3);
            for (int floor=0;floor<floors;floor++)
            {
                float y=floor*3.03f;
                for (int j=0;j<3;j++)
                {
                    float cx=x+(j-1)*width*.292f;
                    Color pane=glass[random.Next(glass.Length)];
                    Quad(cx-.72f,y+.62f,cx+.72f,y+2.37f,z-.035f,baseTone*.76f);
                    Quad(cx-.60f,y+.69f,cx+.60f,y+2.25f,z-.067f,pane);
                    if (!near) continue;
                    Quad(cx-.022f,y+.69f,cx+.022f,y+2.25f,z-.085f,ivory);
                    if (j==balcony && floor>0)
                    {
                        Solid(cx,y+.13f,z-.79f,2.21f,.19f,.83f,ivory);
                        Quad(cx-1.04f,y+.34f,cx+1.04f,y+1.04f,z-.78f,baseTone*.88f);
                        Quad(cx-1.05f,y+1.04f,cx+1.05f,y+1.12f,z-.8f,blue);
                    }
                    else
                    {
                        Quad(cx-.81f,y+.55f,cx+.81f,y+.67f,z-.098f,ivory);
                        if (random.Next(3)==0)
                            Quad(cx-.67f,y+.68f,cx-.18f,y+2.28f,z-.1f,blue);
                    }
                }
                if (near)
                    for (int s=-1;s<=1;s+=2)
                        for (int k=0;k<2;k++)
                        {
                            float sx=x+s*(half+.024f);
                            float dz=z+1.03f+k*2.9f;
                            Side(sx,y+.82f,y+2.25f,dz,dz+1.23f,glass[2]);
                        }
            }
        }

        void Solid(float x,float y,float z,float w,float h,float d,Color c)
        {
            float l=x-w*.5f, r=x+w*.5f;
            Quad(l,y,r,y+h,z,c);
            Side(l,y,y+h,z,z+d,c*.73f);
            Side(r,y,y+h,z,z+d,c*.85f);
            Face(new(l,y+h,z),new(r,y+h,z),new(r,y+h,z+d),new(l,y+h,z+d),c);
        }

        void Quad(float l,float b,float r,float t,float z,Color c) =>
            Face(new(l,b,z),new(l,t,z),new(r,t,z),new(r,b,z),c);

        void Side(float x,float b,float t,float z,float end,Color c) =>
            Face(new(x,b,z),new(x,t,z),new(x,t,end),new(x,b,end),c);

        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int i=0;i<4;i++) colors.Add(tint);
            indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            indices.Add(n); indices.Add(n+2); indices.Add(n+3);
        }
    }
}
