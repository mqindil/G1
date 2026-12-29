using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Bent, two-sided branch cards share a single cutout atlas. The tip weight drives wind.
    sealed class Canopy
    {
        readonly List<Vector3> positions = new();
        readonly List<Vector2> uvs = new();
        readonly List<Color32> colors = new();
        readonly List<int> triangles = new();
        readonly System.Random random = new(871);
        float Range(float min,float max) => Mathf.Lerp(min,max,(float)random.NextDouble());

        void Frond(int kind,Vector3 origin,Quaternion orientation,float width,float height,float bow)
        {
            int start=positions.Count;
            float brightness=Range(.77f,1f)*(kind==1?1.08f:1f);
            for(int j=0;j<4;j++)
            {
                float t=j/3f;
                float drop=bow*t*t;
                for(int k=0;k<3;k++)
                {
                    float u=k*.5f;
                    Vector3 p=new((u-.5f)*width,t*height-drop*.35f,drop-.09f*width*Mathf.Abs(k-1));
                    positions.Add(origin+orientation*p);
                    float left=kind==3 ? .51f:kind==2 ? .003f:(kind%2)*.50f+.004f;
                    float span=kind==2 ? .423f:kind==3 ? .481f:.49f;
                    uvs.Add(new Vector2(left+span*u,(kind<2 ? .504f:.004f)+t*.49f));
                    float crown=Mathf.Lerp(.73f,1,Mathf.Sqrt(t));
                    colors.Add(new Color(brightness*(.74f+.26f*t)*crown,brightness*crown,
                        brightness*(.96f-.12f*t)*crown,t*t));
                    if(j==0 || k==0) continue;
                    int b=start+j*3+k;
                    triangles.Add(b-4);triangles.Add(b-1);triangles.Add(b);
                    triangles.Add(b-4);triangles.Add(b);triangles.Add(b-3);
                }
            }
        }

        void Fan(int kind, Vector3 at,float size,int count,float tilt)
        {
            for(int j=0;j<count;j++)
            {
                float angle=j*137.508f+Range(0,20);
                float w=Range(.82f,1.18f)*size;
                Frond(kind,at,Quaternion.Euler(tilt+Range(-16,16),angle,Range(-12,12)),w,w*Range(.87f,1.15f),w*.22f);
            }
        }

        static void Limb(Transform root,Vector3 a,Vector3 b,float radius)
        {
            var diff=b-a;
            var limb=Shape(root,"Bark",PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(radius,diff.magnitude*.54f,radius),"775237");
            limb.localRotation=Quaternion.FromToRotation(Vector3.up,diff);
        }

        // Keep the lighter street crowns. Only accessible trunks need physics.
        static void BankTrunk(Transform root,Vector3 at,float width)
        {
            if(Mathf.Abs(at.z)>StreetDetails.EdgeZ) return;
            var stem=Group(root,"Promenade trunk",at+Vector3.up*1.05f);
            stem.gameObject.AddComponent<BoxCollider>().size=new(width,2.10f,width);
        }

        void AvenueTree(Transform root,Vector3 at,float size)
        {
            Vector3 fork=at+new Vector3(.07f,2.35f,-.09f)*size;
            Limb(root,at,fork,.28f*size);
            for(int j=0;j<4;j++)
            {
                float a=j*1.571f+Range(0,.56f);
                var tip=fork+new Vector3(Mathf.Sin(a),Range(.57f,1.47f),Mathf.Cos(a))*size;
                Limb(root,fork-Vector3.up*.13f,tip,.14f*size);
                // Seat foliage around the branch ends, including an underside layer.
                Fan(0,tip-Vector3.up*.39f*size,Range(1.6f,2.09f)*size,4,Range(32,61));
                Fan(0,tip-Vector3.up*.15f*size,1.32f*size,3,86);
            }
            Fan(0,fork+Vector3.up*size,2.23f*size,5,28);
        }

        void Streets(Transform root)
        {
            // Between the doors, at the curb and in the gaps between houses.
            for(int i=0;i<4;i++)
            {
                float z=(i-1.5f)*StreetDetails.BlockStep;
                AvenueTree(root,new Vector3(16.98f,.085f,z),Range(.85f,1.04f));
                for(int j=0;j<4;j++)
                    Fan(j==1?1:3,new Vector3(18.5f+j*.95f,.015f,z),1.16f,3,17);
            }
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<2;i++)
                    AvenueTree(root,new Vector3((i==0?-1:1)*3.76f,0,side*14.33f),.86f);
                for(int i=0;i<7;i++)
                {
                    float x=-17.4f+i*5.8f;
                    AvenueTree(root,new Vector3(x,0,side*28.67f),Range(1,1.56f));
                    Fan(i%2, new Vector3(x,0,side*26.1f),2.22f,3,22);
                }
                for(int i=0;i<13;i++)
                {
                    Fan(i%4==1?1:3,new Vector3((i-6)*2.87f,.033f,side*26.6f),1.76f,3,16);
                    Fan(0,new Vector3(25.8f,0,side*(i*1.93f+.85f)),2.05f,3,18);
                }
                for(int i=0;i<5;i++)
                {
                    float along=-17+i*8.55f;
                    Palm(root,new Vector3(along,0,side*26.4f),Range(6.6f,9.8f),false);
                    if(side>0) Palm(root,new Vector3(24.1f,0,along),Range(7.5f,10.6f),false);
                }
            }
            for(int i=0;i<7;i++)
            {
                float z=-21+i*7;
                var palm=new Vector3(-18.21f,.098f,i==3?-2.52f:z);
                Palm(root,palm,Range(5.25f,7.45f),false);
                BankTrunk(root,palm,.44f);
                for(int j=0;j<5;j++)
                {
                    float along=z-2.2f+j*1.14f;
                    // Open a viewing bay, preserving the bank plantings on both sides.
                    Fan(j%3==0?1:3,new Vector3(-19.91f,.098f,i==3?along+10:along),.63f,3,10);
                }
            }
            for(int i=0;i<4;i++)
            {
                var tree=new Vector3(-18.20f,.098f,-14.95f+i*9.82f);
                AvenueTree(root,tree,Range(.91f,1.1f));
                BankTrunk(root,tree,.36f);
            }
        }

        void Ficus(Transform root,Vector3 at,float s)
        {
            Vector3 fork=at+new Vector3(.17f,1.85f,.12f)*s;
            Limb(root,at,fork,.33f*s);
            var collider=Group(root,"Ficus trunk",at).gameObject.AddComponent<CapsuleCollider>();
            collider.height=s*2.22f; collider.radius=.215f*s; collider.center=new Vector3(.10f,s*1.11f,.05f);
            for(int i=0;i<6;i++)
            {
                float a=i*2.4f;
                Vector3 dir=new(Mathf.Sin(a),0,Mathf.Cos(a));
                Vector3 joint=fork+(dir*.66f+Vector3.up*Range(.40f,.94f))*s;
                Vector3 tip=joint+(dir*.58f+Vector3.up*Range(.05f,.68f))*s;
                // Maintain an air gap for both the cylinder radius and its end caps.
                if(at==PatioTrees[0]) { joint.x=Mathf.Max(joint.x,-2.78f); tip.x=Mathf.Max(tip.x,-2.78f); }
                if(at==PatioTrees[4]) { joint.z=Mathf.Max(joint.z,-2.76f); tip.z=Mathf.Max(tip.z,-2.76f); }
                Limb(root,fork-Vector3.up*.16f,joint,.16f*s);
                Limb(root,joint,tip,.088f*s);
                Fan(0,tip-Vector3.up*.26f*s,1.73f*s,5,54);
                Fan(0,joint,1.75f*s,3,26);
                Limb(root,at+Vector3.up*.26f*s,at+dir*.51f*s,.105f*s);
            }
            Fan(0,fork+Vector3.up*s,2.25f*s,5,19);
        }

        // Date palm leaflets and trunk share the canopy batch. Negative U
        // identifies opaque geometry rather than a cutout from the leaf atlas.
        void PalmPoint(Vector3 p,Color tone,float wind)
        {
            positions.Add(p);
            uvs.Add(new Vector2(-1,0));
            colors.Add(new Color(tone.r,tone.g,tone.b,wind));
        }

        void Strip(int b,int step)
        {
            triangles.Add(b-step-1); triangles.Add(b-1); triangles.Add(b);
            triangles.Add(b-step-1); triangles.Add(b); triangles.Add(b-step);
        }

        void Palm(Transform root,Vector3 at,float height,bool inside=true)
        {
            float spin=Range(0,6.28f);
            Vector3 lean=new Vector3(Mathf.Sin(spin),0,Mathf.Cos(spin))*(inside?.19f:.36f);
            var crown=at+lean+Vector3.up*height;
            int rows=inside?27:9, sides=inside?10:7;
            for(int row=0;row<=rows;row++)
            {
                float t=row/(float)rows;
                float r=.165f-.047f*t+.065f*t*t*t*t*t+(row==0?.054f:row%2==0?.009f:0);
                var mid=at+lean*(t*t)+Vector3.up*(height*t);
                for(int j=0;j<=sides;j++)
                {
                    float a=j*2*Mathf.PI/sides+.21f*row;
                    var point=mid+new Vector3(Mathf.Sin(a),0,Mathf.Cos(a))*r;
                    float v=(row%2==0?.87f:1.06f)*(.97f+.07f*Mathf.Sin(3*a));
                    PalmPoint(point,new Color(.51f*v,.342f*v,.205f*v),0);
                    if(row>0 && j>0) Strip(positions.Count-1,sides+1);
                }
            }
            if(inside)
            {
                var collider=Group(root,"Date palm",at).gameObject.AddComponent<CapsuleCollider>();
                collider.height=height; collider.center=Vector3.up*(height*.5f); collider.radius=.23f;
            }
            int fronds=inside?18:13;
            for(int i=0;i<fronds;i++)
            {
                float age=(i+.5f)/fronds;
                float a=spin+i*2.39996f+Range(-.134f,.134f);
                Vector3 ray=new(Mathf.Sin(a),0,Mathf.Cos(a));
                Vector3 cross=new(ray.z,0,-ray.x);
                float reach=Range(2.04f,2.61f)*(.40f+.65f*Mathf.Sin(age*2.35f));
                if(!inside) reach*=1.22f;
                // Shorten only the fronds turned towards the west villa.
                if(inside && at.z< -10 && ray.x<-.28f)
                    reach=Mathf.Min(reach,(crown.x+3.22f)/-ray.x);
                float lift=Range(1.67f,2.28f)*(1.19f-.69f*age);
                float fall=Range(.87f,1.12f)*(.67f+1.81f*age);
                float curl=Range(-.29f,.29f);
                float green=Range(.89f,1.12f);
                Color tone=new(.39f-.15f*age,.59f-.19f*age,.215f-.054f*age);
                var start=crown+ray*.055f-Vector3.up*(age*.31f);
                int count=inside?13:9;
                for(int j=0;j<=count;j++)
                {
                    float u=j/(float)count;
                    var rib=start+ray*(reach*u)+cross*(curl*u*u)+Vector3.up*(u*(lift-fall*u));
                    float wind=u*u*.78f;
                    float width=.029f-.022f*u;
                    var stem=new Color(.54f,.49f,.225f)*green;
                    PalmPoint(rib-cross*width,stem,wind);
                    PalmPoint(rib+cross*width,stem,wind);
                    if(j>0) Strip(positions.Count-1,2);
                }
                for(int j=1;j<count;j++)
                for(int side=-1;side<=1;side+=2)
                {
                    float u=(j+side*.15f+Range(-.081f,.081f))/count;
                    var basePoint=start+ray*(reach*u)+cross*(curl*u*u)+Vector3.up*(u*(lift-fall*u));
                    float angle=lift-2*fall*u;
                    Vector3 axis=(ray*reach+Vector3.up*angle+cross*(2*curl*u))/(2*count);
                    float span=(.145f+.47f*Mathf.Sin(Mathf.PI*u))*Range(.8f,1.09f);
                    Vector3 outwards=cross*(side*span)+ray*(.18f+.23f*u)+Vector3.up*(.14f*angle);
                    Vector3 tip=basePoint+outwards-Vector3.up*(span*(.29f+.49f*age));
                    Vector3 ridge=basePoint+.48f*outwards+Vector3.up*Range(-.042f,.083f);
                    var shade=tone*(green*Range(.8f,1.18f)*(.83f+.26f*u));
                    float wind=u*u*.78f;
                    int b=positions.Count;
                    PalmPoint(basePoint-axis*.84f,shade*.71f,wind);
                    PalmPoint(basePoint+axis*.84f,shade*.78f,wind);
                    PalmPoint(ridge+axis*.50f,shade*1.14f,wind+.07f);
                    PalmPoint(tip,shade*.91f,wind+.19f);
                    PalmPoint(ridge-axis*.50f,shade,wind+.07f);
                    triangles.Add(b); triangles.Add(b+1); triangles.Add(b+2);
                    triangles.Add(b); triangles.Add(b+2); triangles.Add(b+4);
                    triangles.Add(b+4); triangles.Add(b+2); triangles.Add(b+3);
                }
            }
        }

        void Flowers(Transform root)
        {
            foreach(int side in new[]{-1,1})
            {
                float x=side*6.55f;
                Box(root,"Border earth",x,.058f,-1,1.16f,.12f,7.4f,"79553E",true,true);
                for(int i=0;i<14;i++)
                {
                    float z=-4.4f+i*.52f;
                    Box(root,"Border stone",x-side*.58f,.10f,z,.17f,.19f,.50f,"AE896A",true,true);
                    Fan(i%4==0?1:3,new Vector3(x+Range(-.16f,.16f),.10f,z),Range(.52f,.92f),3,15);
                }
                // Plant behind the stone return. Leave the lantern, the tiled pier
                // and the whole moving gate clear, even during wind animation.
                var vine=new Vector3(side<0?-1.72f:2.80f,0,StreetDetails.GateZ+.32f);
                Limb(root,vine,vine+Vector3.up*1.39f,.068f);
                for(int j=0;j<4;j++)
                    Fan(j%3==0?0:1,vine+Vector3.up*(.12f+j*.34f),.67f,3,23);
                for(int i=0;i<4;i++)
                    Fan(i==0?0:1,new Vector3(side<0?-1.72f+i*.035f:2.45f+i*.18f,1.32f,StreetDetails.GateZ+.19f),
                        Range(.56f,.81f),3,28);
            }
            for(int i=0;i<7;i++) Fan(1,new Vector3(4.12f+i*.47f,2.42f,5),.96f,4,78);
            for(int i=0;i<3;i++)
            {
                float size=CourtyardPot.Scale(i);
                Fan(i==1?1:3,CourtyardPot.Base(i)+Vector3.up*(.319f*size),.54f*size,3,17);
            }
            // Low masonry retains the rear planting and keeps the avatar
            // out of the foliage when looking through the railings.
            Box(root,"Flower border",0,.176f,11.88f,20.85f,.352f,.84f,"CBAA85",true);
            for(int i=0;i<26;i++)
            {
                var p=new Vector3(-9.9f+i*.79f,.346f,11.88f);
                Fan(i%3==0?1:3,p,Range(.67f,1.16f),3,21);
            }
        }

        public static readonly Vector3[] PatioTrees={
            new(-4.52f,0,-.36f), new(5.5f,0,-4.2f), new(-7.62f,0,3.18f),
            new(7.81f,0,-.8f), new(-8.44f,0,1.12f)
        };
        static readonly float[] TrunkScale={1.13f,1.20f,1.31f,1.02f,1.15f};

        public void Plant(Transform root)
        {
            for(int i=0;i<4;i++) Ficus(root,PatioTrees[i],TrunkScale[i]);
            Ficus(root,new Vector3(2.36f,0,9.42f),1.07f);
            Ficus(root,PatioTrees[4],TrunkScale[4]);
            Palm(root,new Vector3(-1.55f,0,-11.57f),5.6f);
            Palm(root,new Vector3(-7.9f,0,7.3f),4.9f);
            Palm(root,new Vector3(10.1f,0,-5.25f),6.1f);
            Palm(root,new Vector3(8.45f,0,8.2f),6.65f);

            Flowers(root);
            foreach(var tree in PatioTrees)
            {
                // Planting wells leave the paved walking lanes open.
                Shape(root,"Tree well",PrimitiveType.Cylinder,tree+Vector3.up*.015f,
                    new Vector3(1.04f,.016f,1.04f),"725540",false);
                for(int i=0;i<6;i++)
                {
                    float a=i*Mathf.PI/3;
                    var p=tree+new Vector3(.34f*Mathf.Sin(a),.026f,.34f*Mathf.Cos(a));
                    Frond(3,p,Quaternion.Euler(38,i*60,0),.34f,.27f,.04f);
                }
            }
            for(int i=0;i<3;i++)
                Fan(i%2==0?1:3,StreetDetails.MarketPlanter(i),.68f,4,21);
            for(int side=-1;side<=1;side+=2)
            {
                // Planter under the paired windows on the approach to the market.
                float x=side<0?-1.55f:3.27f;
                Box(root,"Front stone",x,.16f,StreetDetails.VillaZ,.59f,.32f,3.31f,"BC966C",true);
                Box(root,"Border earth",x,.323f,StreetDetails.VillaZ,.51f,.022f,3.2f,"79553E");
                for(int i=-3;i<=3;i++)
                    Fan(i%3==0?1:3,new Vector3(x,.33f,StreetDetails.VillaZ+i*.416f),
                        Range(.42f,.61f),3,15);
                // A climbing vine follows the outer stone moulding, not the lanterns.
                for(int j=0;j<5;j++)
                {
                    float a=.16f+j*.199f;
                    var p=new Vector3(side*1.565f*Mathf.Cos(a),2.09f+1.57f*Mathf.Sin(a),StreetDetails.GateZ+.295f);
                    Fan(j%2==0?1:0,p,.38f+j*.03f,3,35);
                }
            }
            // Garden foliage and distant crowns use one atlas. Split the far
            // cards off to avoid rendering them again in the sun shadow map.
            var mat=new Material(Resources.Load<Shader>("Maadi/Canopy"));
            mat.SetTexture("_BaseMap",Resources.Load<Texture2D>("Maadi/Leaves"));
            Flush(root,mat,true);
            Streets(root);
            Flush(root,mat,false);
        }

        public void Balcony(Transform house,int floors,int variant)
        {
            for(int f=1;f<floors;f++)
            {
                var plant=new Vector3(.52f,f*2.45f+.45f,2.75f);
                var ledge=house.localPosition+house.localRotation*Vector3.Scale(plant,house.localScale);
                Fan(variant%2==0?1:3,ledge,.68f,4,30);
                if(variant%3==0)
                    Fan(1,ledge+house.localRotation*new Vector3(.16f,-.29f,.35f),.74f,3,86);
            }
        }

        void Flush(Transform root,Material mat,bool shadows)
        {
            var mesh=new Mesh { name="Maadi canopy and flower borders" };
            if(positions.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uvs);
            // Cull individual *triangles*, not tree origins. The inflated envelope
            // includes the roof, both rooms, balcony rails and maximum shader sway.
            int keep=0;
            var clear=new Bounds(Bedroom.Origin+new Vector3(0,3.17f,1.49f),new Vector3(9.13f,6.97f,9.96f));
            for(int i=0;i<triangles.Count;i+=3)
            {
                var face=new Bounds(positions[triangles[i]],Vector3.zero);
                face.Encapsulate(positions[triangles[i+1]]);
                face.Encapsulate(positions[triangles[i+2]]);
                if(clear.Intersects(face)) continue;
                for(int k=0;k<3;k++) triangles[keep++]=triangles[i+k];
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD || ZAR3A_CAPTURE
            Debug.Log($"Canopy triangles outside family envelope {keep/3}, pruned {(triangles.Count-keep)/3}");
#endif
            triangles.RemoveRange(keep,triangles.Count-keep);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            positions.Clear(); colors.Clear(); uvs.Clear(); triangles.Clear();
            var host=Group(root,"Wind in the leaves",Vector3.zero).gameObject;
            host.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=host.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            if(!shadows) renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
