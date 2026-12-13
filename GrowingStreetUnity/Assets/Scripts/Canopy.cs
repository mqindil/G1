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
            float brightness=Range(.77f,1f);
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
                    colors.Add(new Color(brightness*(.76f+.24f*t),brightness,.95f*brightness,t*t));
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
                Limb(root,fork-Vector3.up*.16f,joint,.16f*s);
                Limb(root,joint,tip,.088f*s);
                Fan(0,tip,1.63f*s,5,51);
                Fan(0,joint,1.75f*s,3,26);
                Limb(root,at+Vector3.up*.26f*s,at+dir*.51f*s,.105f*s);
            }
            Fan(0,fork+Vector3.up*s,2.25f*s,5,19);
        }

        void Palm(Transform root,Vector3 at,float height)
        {
            var crown=at+new Vector3(.32f,height,.25f);
            Limb(root,at,crown,.34f);
            var collider=Group(root,"Date palm",at).gameObject.AddComponent<CapsuleCollider>();
            collider.height=height; collider.center=Vector3.up*(height*.5f); collider.radius=.23f;
            for(int i=0;i<15;i++) Frond(2,crown,Quaternion.Euler(22+4*i,i*137.5f,9),
                1.66f,Range(2.4f,3.2f),1.16f);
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
                for(int i=0;i<6;i++)
                {
                    Vector3 p=new(side*(1.31f+i*.32f),1.31f,-6.54f);
                    Fan(i%3==0?0:1,p,Range(.80f,1.37f),3,18);
                }
                for(int j=0;j<5;j++)
                {
                    Vector3 p=new(side*1.35f,.16f+j*.61f,-6.49f);
                    Fan(1,p,.76f,3,18);
                }
            }
            for(int i=0;i<7;i++) Fan(1,new Vector3(4.12f+i*.47f,2.42f,5),.96f,4,78);
            for(int i=0;i<3;i++)
            {
                float size=CourtyardPot.Scale(i);
                Fan(i==1?1:3,CourtyardPot.Base(i)+Vector3.up*(.319f*size),.54f*size,3,17);
            }
            for(int i=0;i<26;i++)
            {
                var p=new Vector3(-9.9f+i*.79f,.025f,11.94f);
                Fan(i%3==0?1:3,p,Range(.95f,1.71f),3,21);
            }
        }

        public void Plant(Transform root)
        {
            Ficus(root,new Vector3(-4.1f,0,-4.31f),1.13f);
            Ficus(root,new Vector3(5.5f,0,-4.2f),1.20f);
            Ficus(root,new Vector3(-7.62f,0,3.18f),1.31f);
            Ficus(root,new Vector3(7.81f,0,-.8f),1.02f);
            Ficus(root,new Vector3(2.94f,0,8.36f),1.3f);
            Ficus(root,new Vector3(-8.29f,0,-2.73f),1.15f);
            Palm(root,new Vector3(-2.42f,0,-10.76f),5.6f);
            Palm(root,new Vector3(-7.9f,0,7.3f),4.9f);
            Palm(root,new Vector3(10.1f,0,-5.25f),6.1f);
            Palm(root,new Vector3(8.45f,0,8.2f),6.65f);
            Palm(root,new Vector3(-17.24f,.086f,-3.65f),6.85f);
            Flowers(root);
            // Tall crowns frame the distant intersections, outside the playable walls.
            for (int side=-1;side<=1;side+=2)
                for (int i=0;i<5;i++)
                {
                    float along=-20+i*9.6f+Range(-1,1);
                    Palm(root,new Vector3(side*24.1f,0,along),Range(7.5f,11.5f));
                    Palm(root,new Vector3(along,0,side*25.32f),Range(6.8f,10.8f));
                }
            var mesh=new Mesh { name="Maadi canopy and flower borders" };
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uvs);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateBounds();
            var host=Group(root,"Wind in the leaves",Vector3.zero).gameObject;
            host.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mat=new Material(Resources.Load<Shader>("Maadi/Canopy"));
            mat.SetTexture("_BaseMap",Resources.Load<Texture2D>("Maadi/Leaves"));
            host.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
}
