using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class FamilyFaces
    {
        static Material portraits;
        // Chin to crown. Radius, height above chin, front depth and sagittal offset.
        static readonly Vector4[] Profile =
        {
            new(.012f,.001f,.028f,.079f), new(.076f,.019f,.102f,.045f),
            new(.118f,.052f,.145f,.023f), new(.146f,.091f,.165f,.011f),
            new(.164f,.126f,.168f,.004f), new(.172f,.146f,.171f,0),
            new(.177f,.165f,.175f,0), new(.177f,.184f,.175f,0),
            new(.179f,.208f,.172f,-.002f), new(.178f,.229f,.173f,-.003f),
            new(.179f,.249f,.181f,-.004f), new(.176f,.274f,.181f,-.006f),
            new(.169f,.315f,.17f,-.01f), new(.138f,.351f,.141f,-.012f),
            new(.077f,.382f,.090f,-.013f),new(.001f,.4f,.001f,-.012f)
        };

        public static Transform Create(Transform parent,int id,Vector3 chin,float scale)
        {
            Transform head=Group(parent,"Portrait",chin);
            head.localScale=Vector3.one*scale;
            const int segments=64;
            var verts=new Vector3[Profile.Length*segments];
            var uv=new Vector2[verts.Length];
            var tris=new int[(Profile.Length-1)*segments*6];
            int cursor=0;
            for(int row=0;row<Profile.Length;row++)
            {
                Vector4 p=Profile[row];
                for(int j=0;j<segments;j++)
                {
                    float a=j*2*Mathf.PI/segments;
                    float x=Mathf.Sin(a)*p.x;
                    float front=Mathf.Cos(a);
                    float z=p.z*front+p.w;
                    if (front>0)
                    {
                        float bridge=(p.y-.165f)/.047f;
                        float socket=(p.y-.217f)/.027f;
                        float cheek=(Mathf.Abs(x)-.075f)/.042f;
                        z+=.042f*Mathf.Exp(-x*x/.00096f-bridge*bridge);
                        z-=.012f*Mathf.Exp(-cheek*cheek-socket*socket);
                    }
                    int i=row*segments+j;
                    verts[i]=new Vector3(x,p.y,z);
                    float u=front>0?Mathf.Clamp(.5f-x/.292f,.014f,.986f):.014f;
                    float v=front>0?Mathf.Clamp(p.y/.314f,.012f,.986f):.56f;
                    uv[i]=new Vector2((id%2+u)*.5f,(1-id/2+v)*.5f);
                    if(row==Profile.Length-1) continue;
                    int b=row*segments+(j+1)%segments;
                    tris[cursor++]=i;tris[cursor++]=b;tris[cursor++]=i+segments;
                    tris[cursor++]=b;tris[cursor++]=b+segments;tris[cursor++]=i+segments;
                }
            }
            if(!portraits)
            {
                portraits=new Material(Paint("FFFFFF"));
                portraits.SetTexture("_BaseMap",Resources.Load<Texture2D>("Maadi/Faces"));
                portraits.SetFloat("_Smoothness",.17f);
            }
            var mesh=new Mesh {name="Sculpted face",vertices=verts,uv=uv,triangles=tris};
            mesh.RecalculateNormals();
            head.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            head.gameObject.AddComponent<MeshRenderer>().sharedMaterial=portraits;
            foreach(int side in new[]{-1,1})
                Ball(head,"Ear",new Vector3(side*.169f,.179f,0),new Vector3(.053f,.089f,.055f),id==1?"A15F3F":"C67F56");
            string hair=id==2?"934765":id==3?"B5AFA1":id==1?"2F211F":"39261F";
            Ball(head,"Nape",new Vector3(0,.213f,-.073f),new Vector3(.364f,.334f,.268f),hair);
            Ball(head,"Crown",new Vector3(0,.335f,-.017f),new Vector3(.382f,.189f,.381f),hair);
            if(id<2) Curls(head,id);
            if(id==2)
            {
                Ball(head,"Headscarf",new Vector3(0,.143f,-.10f),new Vector3(.434f,.58f,.311f),hair);
                foreach(int s in new[]{-1,1})
                    Ball(head,"Scarf fold",new Vector3(s*.165f,.148f,.011f),new Vector3(.09f,.398f,.249f),hair);
                Ball(head,"Scarf collar",new Vector3(0,-.028f,.047f),new Vector3(.404f,.126f,.311f),"C0808A");
            }
            return head;
        }

        // Small interlocking curls are baked into a single indexed mesh.
        static void Curls(Transform head,int id)
        {
            const int count=104, rings=5, sides=7;
            var v=new Vector3[count*rings*sides];
            var uv=new Vector2[v.Length];
            var t=new int[count*(rings-1)*sides*6];
            int cursor=0;
            for(int i=0;i<count;i++)
            {
                float a=i*2.39996f;
                float h=(i+.5f)/count;
                float y=Mathf.Lerp(.14f+.155f*Mathf.Cos(a),1,h);
                float radial=Mathf.Sqrt(1-y*y);
                var center=new Vector3(Mathf.Sin(a)*radial*.164f,.288f+y*.116f,Mathf.Cos(a)*radial*.162f-.011f);
                float radius=(.033f+.010f*Mathf.Sin(i*41.31f))*(id==1 ? .89f:1.14f);
                for(int r=0;r<rings;r++)
                    for(int k=0;k<sides;k++)
                    {
                        float theta=Mathf.PI*r/(rings-1), phi=k*2*Mathf.PI/sides;
                        int n=(i*rings+r)*sides+k;
                        uv[n]=new Vector2(k/(float)sides,r/(float)(rings-1));
                        v[n]=center+new Vector3(Mathf.Sin(theta)*Mathf.Sin(phi),-Mathf.Cos(theta),Mathf.Sin(theta)*Mathf.Cos(phi))*radius;
                        if(r==rings-1) continue;
                        int next=(i*rings+r)*sides+(k+1)%sides;
                        t[cursor++]=n;t[cursor++]=next;t[cursor++]=n+sides;
                        t[cursor++]=next;t[cursor++]=next+sides;t[cursor++]=n+sides;
                    }
            }
            var mesh=new Mesh{name="Soft curls",vertices=v,uv=uv,triangles=t};
            mesh.RecalculateNormals();
            var crown=Group(head,"Curls",Vector3.zero);
            crown.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            crown.gameObject.AddComponent<MeshRenderer>().sharedMaterial=CourtyardCharacter.Textile(3);
        }
    }
}
