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
            mat.SetVector("_SailingCentres",SailingCentres);
            for (int side=0;side<4;side++)
            {
                vertices.Clear();
                colors.Clear();
                indices.Clear();
                // Side three looks west. The first building row gives way
                // to the Nile and the second row sits on the opposite bank.
                bool west=side==3;
                if(west) Nile();
                // Keep the quay and its sightlines open. Small lanes join
                // gaps in the first row to fields between the back streets.
                Solid(0,-.46f-.013f*side,west?47:30.6f,140,.32f,west?24:40,ColorOf("93A15D"));
                if(!west)
                {
                    int lane=side==1?2:side==0?3:4;
                    for(int i=0;i<7;i++)
                    {
                        float x=(i-3)*7.75f;
                        if(i==lane)
                        {
                            Solid(x,-.16f,30.65f,3.18f,.17f,16.5f,ColorOf("BCA985"));
                            Orchard(x-2.6f,32.2f,3.33f);
                            Orchard(x+2.61f,38.3f,4.4f);
                            continue;
                        }
                        float z=31.68f+((i+side)%3)*1.12f;
                        Apartment(x,z,Range(5.84f,6.54f),1+(i+side)%2,true);
                    }
                    Solid(0,-.17f,44.9f,62,.203f,2.3f,ColorOf("BCA985"));
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        // North and south plots occupy the shared corners.
                        // Keep the eastern row out of their terrace footprint.
                        if(side==1) continue;
                        for(int i=0;i<3;i++)
                        {
                            float x=sign*(30.4f+i*6.42f);
                            Plot(x,31.24f,6.22f,11.4f,i+side);
                            Orchard(x+sign*1.9f,35+i*2,3.15f+.51f*i);
                        }
                    }
                }
                // The first ten metres inland on the far bank are farmland.
                // Rooflines recede toward orchard lanes instead of a high wall.
                for(int j=0;j<9;j++)
                {
                    float x=(j-4)*9.8f+Range(-.35f,.35f);
                    if((j+side)%4==1)
                    {
                        Orchard(x-1.8f,52.8f,4.55f);
                        Orchard(x+1.58f,55.6f,5.2f);
                        continue;
                    }
                    float z=(west?56.9f:48.9f)+((j+side)%3)*2.22f;
                    Apartment(x,z,Range(6.6f,8.03f),1+(j*2+side)%3,false);
                }
                // Low, irregular tree belts beyond the fields close the
                // empty horizon between houses, including diagonal views.
                for(int i=-11;i<=11;i++)
                {
                    float x=i*6.1f,z=Range(68.04f,69.2f),h=Range(1.86f,3.47f);
                    Face(new(x-3.56f,-.23f,z-.36f),new(x-2.96f,h,z),new(x+2.91f,h*.91f,z),
                        new(x+3.56f,-.23f,z+.38f),ColorOf(i%2==0?"607E56":"71935B"));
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

        // Shaded, offset crowns have a side silhouette at oblique corners.
        // Use the same distance material and four direction batches.
        void Orchard(float x,float z,float height)
        {
            Solid(x,-.21f,z,.23f,height+.24f,.24f,shade);
            for(int j=-1;j<=1;j++)
            {
                float a=x+j*.97f,b=height-.58f*Mathf.Abs(j),d=z-.12f+.24f*j;
                Color green=ColorOf(j==0?"749644":j>0?"558044":"3F6B43");
                Face(new(a-1.27f,b,d),new(a-.73f,b+1.18f,d+.22f),
                    new(a+.52f,b+1.31f,d+.22f),new(a+1.28f,b,d),green);
                Face(new(a+1.28f,b,d),new(a+.69f,b-.91f,d+.18f),
                    new(a-.84f,b-.88f,d+.18f),new(a-1.27f,b,d),green*.78f);
                Face(new(a,b-.83f,d-1),new(a,b+1.05f,d-.51f),
                    new(a,b+.67f,d+1.17f),new(a,b-.68f,d+.79f),green*.88f);
            }
        }

        void Plot(float x,float z,float width,float depth,int crop)
        {
            Color leaf=ColorOf(crop%3==0?"97AD54":crop%3==1?"649350":"CFB065");
            Solid(x,-.21f,z,width,.26f,depth,ColorOf("967A55"));
            // A shallow terrace gives the rows a visible profile from the quay.
            for(int i=0;i<6;i++)
                Solid(x,.045f,z+i*depth/6,width-.23f,.21f+i*.159f,depth*.146f,
                    i%2==0?leaf:leaf*.86f);
        }

        bool floating;
        // Local pivots shared by mesh generation and the distance shader.
        static readonly Vector4 SailingCentres=new(-4.2f,32f,9.4f,39f);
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
                var band=Color.Lerp(teal,blueWater,Mathf.Clamp01(.15f+i*.022f+Pick(-.043f,.043f)));
                // Short spans let the existing vertex shader carry coherent
                // ripples along the river instead of flashing 60 m strips.
                for(int strip=0;strip<15;strip++)
                    Ribbon(-end+strip*4,shore+i*depth,4,depth,band,y);
            }
            for(int i=0;i<285;i++)
            {
                float z=Pick(shore+.35f,across-.22f);
                Ribbon(Pick(-29,28),z,Pick(.17f,1.28f),Pick(.024f,.087f),
                    Color.Lerp(teal,sparkle,Pick(.08f,.62f)),y+.012f);
            }
            // The towpath meets the crop terraces. Protect the open view
            // over the field opposite the interaction point.
            Solid(0,-.21f,across,60,.49f,2.4f,ivory);
            Solid(0,-.21f,shore-.13f,2*StreetDetails.RiverEnd,.37f,.13f,shade);
            for(int side=-1;side<=1;side+=2)
                Solid(side*30.28f,-.22f,shore,.62f,.58f,across-shore,shade);
            for(int i=0;i<10;i++)
            {
                float x=-27+i*6;
                Plot(x,across+2.54f,5.88f,7.13f,i);
                if(i==1 || i==4 || i==5 || i==8) continue;
                Orchard(x,across+Pick(.71f,1.71f),Pick(2.6f,4.4f));
                if(i%3==0) Orchard(x+2.37f,across+1.98f,Pick(2.06f,3.08f));
            }
            // Plant the two unoccupied field boundaries, leaving the central
            // gap open for the river interaction and its reverse camera.
            Orchard(-9.08f,across+1.13f,3.17f);
            Orchard(9.08f,across+1.22f,3.82f);
            Solid(-6.7f,.25f,shore,2.22f,.14f,4.95f,ColorOf("85573C"));
            foreach(int side in new[]{-1,1})
                for(int i=0;i<3;i++) Solid(-6.7f+side*.99f,y,21+i*2,.16f,.88f,.15f,shade);
            floating=true;
            Felucca(SailingCentres.x,SailingCentres.y,.89f,1);
            Felucca(SailingCentres.z,SailingCentres.w,.79f,-1);
            floating=false;
        }

        void Felucca(float x,float z,float scale,float heading)
        {
            // Reserve a continuous submerged keel through both phases of
            // the small shader bob. Each bow starts tangent to its own path.
            Vector3 Hull(float a,float b,float c)=>new(x+heading*a*scale,-.09f+b*scale,z+heading*c*scale);
            Color wood=ColorOf("774832"),deck=ColorOf("BB8250"),sail=ColorOf("FFF2CE");
            var paint=ColorOf(heading>0?"1D5E6A":"264D77");
            float[] stations={-2.68f,-2.21f,-1.39f,.24f,1.54f,2.08f,2.45f};
            float[] breadth={.009f,.347f,.556f,.624f,.519f,.289f,.012f};
            float[] rail={.53f,.42f,.35f,.33f,.38f,.46f,.59f};
            Vector3 Rim(int k,int side,float inset,float drop)=>
                Hull(stations[k],rail[k]-drop,side*breadth[k]*inset);
            for(int k=0;k<stations.Length-1;k++)
            {
                int n=k+1;
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 Keel(int j)=>Hull(stations[j]*.88f,-.134f,s*breadth[j]*.64f);
                    Face(Keel(k),Keel(n),Rim(n,s,.97f,.109f),Rim(k,s,.97f,.109f),paint);
                    Face(Rim(k,s,.97f,.109f),Rim(n,s,.97f,.109f),Rim(n,s,1,.041f),Rim(k,s,1,.041f),ivory);
                    Face(Rim(k,s,1,.041f),Rim(n,s,1,.041f),Rim(n,s,1,0),Rim(k,s,1,0),wood);
                    Face(Rim(k,s,1,0),Rim(n,s,1,0),Rim(n,s,.84f,.082f),Rim(k,s,.84f,.082f),deck);
                }
                Face(Rim(k,-1,.84f,.082f),Rim(n,-1,.84f,.082f),Rim(n,1,.84f,.082f),Rim(k,1,.84f,.082f),wood);
            }
            for(int i=0;i<4;i++)
            {
                float u=-1.32f+i*.81f;
                float width=i==0 || i==3?.45f:.491f;
                Face(Hull(u,.351f,-width),Hull(u+.17f,.351f,-width),Hull(u+.17f,.351f,width),Hull(u,.351f,width),deck);
                foreach(int side in new[]{-1,1})
                {
                    float edge=side*.35f;
                    Face(Hull(u,.351f,edge),Hull(u+.17f,.351f,edge),
                        Hull(u+.17f,.241f,edge),Hull(u,.241f,edge),wood);
                }
            }
            Solid(x-heading*.54f*scale,-.09f+.237f*scale,z-.043f*scale,.084f*scale,3.49f*scale,.086f*scale,wood);
            // The yard crosses the mast. The two panels share a curved seam.
            Face(Hull(-1.56f,5.62f,0),Hull(-1.47f,5.68f,0),Hull(.82f,.92f,0),Hull(.75f,.86f,0),wood);
            Face(Hull(-1.44f,5.53f,0),Hull(-.38f,3.32f,0),Hull(.81f,3.21f,.34f),Hull(-.38f,4.64f,.17f),sail);
            Face(Hull(-.38f,3.32f,0),Hull(.76f,1,0),Hull(2.09f,1.35f,.112f),Hull(.81f,3.21f,.34f),ColorOf("F3DCB4"));
            Face(Hull(-1.49f,5.58f,0),Hull(-.61f,4.58f,0),Hull(-.61f,4.82f,0),Hull(-1.49f,5.74f,0),ColorOf("B14536"));
            Face(Hull(2.09f,1.35f,.112f),Hull(2.11f,1.35f,.112f),Hull(2.01f,.42f,.02f),Hull(1.99f,.42f,.02f),wood);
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
            if(floating) tint.a=a.x<0?.22f:.29f;
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int i=0;i<4;i++) colors.Add(tint);
            indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            indices.Add(n); indices.Add(n+2); indices.Add(n+3);
        }
    }
}
