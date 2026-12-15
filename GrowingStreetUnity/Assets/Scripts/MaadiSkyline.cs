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
                // Side three looks west. The first building row gives way
                // to the Nile and the second row sits on the opposite bank.
                bool west=side==3;
                if(west) Nile();
                // Fronts face inwards. A staggered second row closes the lines of sight down alleys.
                for (int row=west?1:0;row<2;row++)
                {
                    int count = row==0 ? 7 : 9;
                    float spacing = row==0 ? 7.75f : 9.8f;
                    for (int j=0;j<count;j++)
                    {
                        float x=(j-count/2)*spacing+Range(-.22f,.22f);
                        float z=row==0 ? Range(31.6f,33) : Range(49,52);
                        int floors=west ? random.Next(1,4) : row==0 ? random.Next(2,4) : random.Next(2,6);
                        if(row==1 && j%3==1) z+=4.5f;
                        Apartment(x,z,spacing*Range(.74f,.86f),floors,row==0);
                    }
                }
                // Continue the ground behind alleys and into oblique views.
                // Solid starts at its front edge. Leave the river surface open.
                Solid(0,-.46f-.013f*side,west?47:30.6f,116,.32f,west?19:40,ColorOf("93A15D"));
                for(int sign=-1;sign<=1;sign+=2)
                for(int strip=0;strip<5;strip++)
                {
                    float a=sign*(29.6f+3.85f*strip);
                    float z=west?47.8f:32;
                    Solid(a,-.16f-.015f*side,z,3.78f,.136f,14,ColorOf(strip%2==0?"A5AF68":"80975B"));
                    Solid(a,-.036f,z+2.6f,3.83f,.073f,.38f,ColorOf("CCB58A"));
                    float x=a+sign*1.26f, h=2.95f+.53f*(strip%3);
                    Quad(x-.11f,0,x+.11f,h,z+1,shade);
                    for(int j=-1;j<=1;j++)
                    {
                        float l=x+.79f*j, b=h-.65f*Mathf.Abs(j);
                        Face(new(l-.91f,b,z+1),new(l-.52f,b+1.44f,z+1),
                            new(l+.62f,b+1.38f,z+1),new(l+1,b,z+1),ColorOf(j==0?"668744":"527741"));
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

        bool floating;
        void Nile()
        {
            // Local +Z is west and local +X is north. The water sits below
            // the pavement and above the distant ground mesh.
            const float shore=StreetDetails.Bank, across=46.5f, y=-.09f;
            const float end=30;
            var teal=ColorOf("357F82");
            var blueWater=ColorOf("509BA0");
            var sparkle=ColorOf("B6D9CB");
            var rng=new System.Random(304);
            float Pick(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
            void Ribbon(float x,float z,float w,float d,Color c,float level)
            {
                c.a=0; // Animated water tag in the distance pass.
                Face(new(x,level,z),new(x+w,level,z),new(x+w,level,z+d),new(x,level,z+d),c);
            }
            for(int i=0;i<32;i++)
            {
                float depth=(across-shore)/32;
                Ribbon(-end,shore+i*depth,2*end,depth,
                    Color.Lerp(teal,blueWater,Mathf.Clamp01(.15f+i*.022f+Pick(-.09f,.09f))),y);
            }
            for(int i=0;i<285;i++)
            {
                float z=Pick(shore+.35f,across-.22f);
                Ribbon(Pick(-29,28),z,Pick(.23f,1.96f),Pick(.037f,.145f),
                    Color.Lerp(teal,sparkle,Pick(.08f,.74f)),y+.018f);
            }
            // A shaded quay, a long line of distant crowns and a landing.
            Solid(0,-.21f,across,60,.49f,2.4f,ivory);
            Solid(0,-.21f,shore-.13f,2*StreetDetails.RiverEnd,.37f,.13f,shade);
            for(int side=-1;side<=1;side+=2)
                Solid(side*30.28f,-.22f,shore,.62f,.58f,across-shore,shade);
            for(int i=0;i<50;i++)
            {
                float x=-29+i*1.19f, z=across+Pick(.29f,1.64f);
                float h=Pick(1.65f,4.8f);
                var green=Color.Lerp(ColorOf("264D40"),ColorOf("698944"),Pick(.04f,.83f));
                Quad(x-.12f,.24f,x+.12f,h,z,shade);
                for(int j=-1;j<=1;j++)
                {
                    float cx=x+j*.87f, cy=h-.56f*Mathf.Abs(j);
                    Face(new(cx-1.21f,cy,z),new(cx-.68f,cy+1.42f,z),new(cx+.76f,cy+1.35f,z),
                        new(cx+1.16f,cy,z),green);
                    Face(new(cx-1.21f,cy,z),new(cx-.54f,cy-.84f,z),new(cx+.68f,cy-.85f,z),
                        new(cx+1.16f,cy,z),green*.82f);
                }
            }
            // Patchwork fields and a towpath continue between the villages.
            // Batched in the existing distant mesh, without scene colliders.
            for(int i=0;i<12;i++)
            {
                float x=-33+i*6;
                Solid(x,-.115f,across+2.5f,5.98f,.19f,12,ColorOf(i%3==0?"9EA45D":i%3==1?"798E51":"AF975E"));
                Solid(x,.08f,across+2,6,.04f,.47f,ColorOf("BCAC85"));
                if(i%3==0) Solid(x,.04f,across+4,2.6f,2.8f,2.3f,ivory);
            }
            Solid(-6.7f,.25f,shore,2.22f,.14f,4.95f,ColorOf("85573C"));
            foreach(int side in new[]{-1,1})
                for(int i=0;i<3;i++) Solid(-6.7f+side*.99f,y,21+i*2,.16f,.88f,.15f,shade);
            floating=true;
            Felucca(-9.4f,27.5f,1);
            Felucca(9.4f,35,.79f);
            floating=false;
        }

        void Felucca(float x,float z,float scale)
        {
            Vector3 Hull(float a,float b,float c)=>new(x+a*scale,-.157f+b*scale,z+c*scale);
            var wood=ColorOf("784D31");
            var sail=ColorOf("FFF2CE");
            for(int s=-1;s<=1;s+=2)
            {
                Face(Hull(-2.68f,.51f,0),Hull(-1.68f,.02f,s*.51f),Hull(1.73f,.02f,s*.51f),
                    Hull(2.40f,.43f,0),wood);
                Face(Hull(-2.68f,.51f,0),Hull(-1.72f,.41f,s*.56f),Hull(1.69f,.40f,s*.56f),
                    Hull(2.40f,.43f,0),blue);
                Face(Hull(-1.72f,.41f,s*.56f),Hull(-1.68f,.02f,s*.51f),Hull(1.73f,.02f,s*.51f),
                    Hull(1.69f,.40f,s*.56f),blue);
            }
            Solid(x-.54f*scale,.2f,z,.085f*scale,4.22f*scale,.095f*scale,wood);
            Face(Hull(-1.56f,5.62f,0),Hull(-1.47f,5.68f,0),Hull(.82f,.92f,0),Hull(.75f,.86f,0),wood);
            Face(Hull(-1.43f,5.54f,0),Hull(.76f,1,0),Hull(2.12f,1.4f,.12f),Hull(.32f,3.72f,.52f),sail);
            Face(Hull(-1.49f,5.58f,0),Hull(-.61f,4.58f,0),Hull(-.61f,4.82f,0),Hull(-1.49f,5.74f,0),ColorOf("B14536"));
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
            if(floating) tint.a=.25f;
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int i=0;i<4;i++) colors.Add(tint);
            indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            indices.Add(n); indices.Add(n+2); indices.Add(n+3);
        }
    }
}
