using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // One indexed surface per terrace. Contact shade is stored in vertex colour
    // once at construction. A single shared texture is reused at varied rotations.
    static class Limestone
    {
        static readonly int StepsId=Shader.PropertyToID("_StreetSteps");
        static readonly Color[] tones={ColorOf("FDF4E9"),ColorOf("EBE5E0"),
            ColorOf("F6ECDC"),ColorOf("F0E8E4"),ColorOf("FBEFD9")};
        static readonly Color deepGrass=ColorOf("79984D"),sunGrass=ColorOf("A2B964");
        static readonly float[] samples={0,.011f,.5f,.989f,1};

        public static void Footprints(Vector3 left,Vector3 right)
            => Shader.SetGlobalVector(StepsId,new Vector4(left.x,left.z,right.x,right.z));

        public static void Build(Transform parent,Texture2D texture)
        {
            var material=new Material(Resources.Load<Shader>("Maadi/Limestone"));
            material.SetTexture("_Stone",texture);
            Surface(parent,material,24,16,.88f,.89f,-7.745f,.024f,false);
            Surface(parent,material,8,7,.78375f,5.79f/7,-18.535f,.032f,true);
        }

        // Smooth distance from low objects to prevent black rectangles.
        static float Shade(float x,float z,bool market)
        {
            float shade=0;
            void Contact(float dx,float dz,float w,float d,float spread,float amount)
            {
                dx=Mathf.Max(0,Mathf.Abs(dx)-w);
                dz=Mathf.Max(0,Mathf.Abs(dz)-d);
                float falloff=Mathf.Clamp01(1-(dx*dx+dz*dz)/(spread*spread));
                shade=Mathf.Max(shade,amount*falloff*falloff);
            }
            if(market)
            {
                var stand=StreetDetails.Stand;
                Contact(x-stand.x,z-stand.z,1.38f,.46f,.51f,.40f);
                Contact(x-stand.x+1.68f,z-stand.z+.86f,.27f,.87f,.34f,.36f);
                Contact(x-stand.x-1.54f,z-stand.z+.94f,.136f,.83f,.32f,.32f);
                Contact(x+1.785f,z+18.105f,1.21f,.271f,.32f,.30f);
                Contact(x+2.46f,z+16.16f,.24f,.91f,.44f,.28f);
                Contact(Mathf.Abs(x)-3.32f,z+15.6f,.16f,3.2f,.44f,.31f);
            }
            else
            {
                var tap=StreetDetails.WaterPoint;
                float a=Mathf.Abs(x);
                Contact(x,z,GardenReach.HalfWidth,GardenReach.HalfDepth,.39f,.42f);
                Contact(a-2.7f,z,GardenReach.HalfWidth,GardenReach.HalfDepth,.39f,.42f);
                Contact(x-tap.x,z-tap.z,.49f,.32f,.38f,.35f);
                Contact(x-tap.x+.29f,z-tap.z+1.8f,.61f,.21f,.39f,.32f);
                Contact(a-6.55f,z+1,.66f,3.7f,.39f,.31f);
                Contact(x-5.55f,z-5.66f,.94f,.27f,.43f,.29f);
                Contact(a-2.12f,z-StreetDetails.GateZ,1,.30f,.43f,.33f);
                Contact(a-StreetDetails.VillaX,z-StreetDetails.VillaZ,x<0?3.45f:3.03f,2.28f,.61f,.35f);
                foreach(Vector3 tree in Canopy.PatioTrees)
                    Contact(x-tree.x,z-tree.z,.12f,.12f,.73f,.38f);
            }
            return 1-shade;
        }

        static void Surface(Transform root,Material material,int cols,int rows,
            float w,float d,float z0,float height,bool market)
        {
            int n=samples.Length;
            int count=cols*rows*n*n;
            var pos=new List<Vector3>(count);
            var uv=new List<Vector2>(count);
            var colors=new List<Color32>(count);
            var triangles=new List<int>(cols*rows*(n-1)*(n-1)*6);
            var rng=new System.Random(633);
            for(int j=0;j<rows;j++)
            for(int i=0;i<cols;i++)
            {
                float centre=(i-cols*.5f+.5f)*w;
                // First terrace row crosses the villa's floor by 58 cm.
                // Trim it to the entry instead of drawing two equal-depth planes.
                float start=!market && j==0 && centre< -2.89f && centre> -10.56f ?
                    StreetDetails.VillaZ+2.02f*1.09f:z0+j*d;
                bool lawn=!market && !(Mathf.Abs(centre)<.91f && j<9 ||
                    j<=1 && centre< -5.25f && centre> -8.15f ||
                    j==5 && centre> -7.15f && centre<6.3f || j==9 && Mathf.Abs(centre)<5.36f ||
                    Mathf.Abs(Mathf.Abs(centre)-4.84f)<.65f && j>=5 ||
                    j>=14 && centre< -1.8f);
                int col=Mathf.Abs(2*i-cols+1);
                Color tone=tones[rng.Next(tones.Length)];
                int turn=rng.Next(4);
                bool border=market?col==7:(col==5 && (j<6 || j>=11));
                for(int v=0;v<n;v++)
                for(int u=0;u<n;u++)
                {
                    float a=samples[u], b=samples[v];
                    float x=(i-cols*.5f+a)*w, z=Mathf.Lerp(start,z0+(j+1)*d,b);
                    bool edge=u==0 || v==0 || u==n-1 || v==n-1;
                    if(lawn) tone=Color.Lerp(deepGrass,sunGrass,
                        .5f+.26f*Mathf.Sin(1.1f*x+.84f*z)+.21f*Mathf.Cos(2.2f*z-x));
                    Color tint=tone*Shade(x,z,market)*(edge && !lawn?.56f:1);
                    // Alpha identifies the inlay and UV.xy remains tile-local.
                    tint.a=lawn?.5f:border?1:0;
                    int k=pos.Count;
                    pos.Add(new Vector3(x,edge?height-.006f:height,z));
                    colors.Add(tint);
                    uv.Add(turn switch {0=>new(a,b),1=>new(1-b,a),2=>new(1-a,1-b),_=>new(b,1-a)});
                    if(v==0 || u==0) continue;
                    triangles.Add(k-n-1); triangles.Add(k-1); triangles.Add(k);
                    triangles.Add(k-n-1); triangles.Add(k); triangles.Add(k-n);
                }
            }
            var mesh=new Mesh { name="Maadi limestone" };
            mesh.SetVertices(pos); mesh.SetUVs(0,uv); mesh.SetColors(colors);
            mesh.SetTriangles(triangles,0);
            mesh.UploadMeshData(true);
            var obj=Group(root,market?"Souk paving":"Courtyard paving",Vector3.zero).gameObject;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
        }
    }
}
