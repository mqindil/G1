using System.Collections.Generic;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Vertex A controls bending. The low-frequency normals are transferred from
    // each parent bough, so the highlights continue across the smaller clusters.
    sealed class GardenCrown
    {
        static Material bark;
        readonly List<Vector3> points=new(), normals=new();
        readonly List<Color32> colours=new();
        readonly List<int> faces=new();
        readonly int level;
        readonly bool blossom;
        GardenCrown(int lod,bool purple) { level=lod; blossom=purple; }

        void Join(int a,int b,int c,int d)
        {
            faces.Add(a); faces.Add(b); faces.Add(c);
            faces.Add(b); faces.Add(d); faces.Add(c);
        }

        void Branch(Vector3 a,Vector3 b,float bottom,float top,int sides,string tone)
        {
            int first=points.Count;
            var turn=Quaternion.FromToRotation(Vector3.up,b-a);
            for(int i=0;i<sides;i++)
            {
                var n=turn*Quaternion.Euler(0,i*360f/sides,0)*Vector3.forward;
                points.Add(a+n*bottom); points.Add(b+n*top);
                normals.Add(n); normals.Add(n);
                Color paint=ColorOf(tone)*(.92f+.08f*Mathf.Sin(i*4)); paint.a=0;
                colours.Add(paint); colours.Add(paint);
                int k=first+2*i, next=first+2*((i+1)%sides);
                Join(k,next,k+1,next+1);
            }
        }

        void Leaf(Vector3 p,Vector3 centre,Vector3 local,Color pigment,float wash)
        {
            Vector3 transfer=(p-centre).normalized;
            points.Add(p);
            normals.Add((transfer*.72f+local*.28f).normalized);
            Color tint=pigment*(wash+.12f*transfer.y+.07f*local.y);
            tint.a=Mathf.Clamp01(.48f+p.y*.13f);
            colours.Add(tint);
        }

        // A ridged, asymmetric mass around a branch fork, with a broken
        // fringe of opaque folded leaves. No discarded pixels in either pass.
        void Cluster(Vector3 centre,Vector3 parent,float size,int id,bool tip=false)
        {
            int sides=tip?(level==0?6:4):level==0?9:6;
            Color pigment=ColorOf(blossom && tip && id%3!=0 ?
                (id%2==0?"AC83C3":"CBA1D7"):tip?
                (id%3==0?"A4BA4F":id%3==1?"58934C":"78A343"):"497C48");
            int first=points.Count;
            float phase=id*2.398f;
            for(int j=0;j<2;j++)
            for(int i=0;i<sides;i++)
            {
                float a=phase+(i+.32f*j)*2*Mathf.PI/sides;
                Vector3 axis=new(Mathf.Sin(a),0,Mathf.Cos(a));
                float rough=.88f+.17f*Mathf.Sin(id+4*i+j*8);
                Vector3 v=axis*(rough*(j==0?.85f:1))+
                    Vector3.up*((j==0?-.29f:.19f)+.14f*Mathf.Sin(3*a+id));
                Leaf(centre+v*size,parent,v.normalized,pigment,j==0?.78f:.98f);
            }
            int peak=points.Count;
            Leaf(centre+new Vector3(.11f,.51f,-.12f)*size,parent,Vector3.up,pigment,1.04f);
            Leaf(centre+new Vector3(-.11f,-.45f,.06f)*size,parent,Vector3.down,pigment,.74f);
            for(int i=0;i<sides;i++)
            {
                int a=first+i,b=first+(i+1)%sides;
                Join(a,b,a+sides,b+sides);
                faces.Add(a+sides); faces.Add(b+sides); faces.Add(peak);
                faces.Add(b); faces.Add(a); faces.Add(peak+1);
            }
            if(!tip) return;
            for(int k=0;k<(level==0?3:2);k++)
            {
                float a=phase+2.094f*k;
                Vector3 dir=new(Mathf.Sin(a),.21f*Mathf.Cos(id+k*7)-.04f,Mathf.Cos(a));
                Vector3 width=(Vector3.Cross(Vector3.up,dir)*.24f+Vector3.up*(.14f*Mathf.Sin(k*4+phase)))*size;
                Vector3 start=centre+.22f*size*dir;
                Vector3 mid=start+.58f*size*dir;
                int v=points.Count;
                Leaf(start,parent,dir,pigment,.79f);
                Leaf(mid+width,parent,dir,pigment,.93f);
                Leaf(mid+Vector3.up*(size*.13f),parent,dir,pigment,1.14f);
                Leaf(mid-width,parent,dir,pigment,1.03f);
                Leaf(mid+size*(dir*(.31f+.08f*Mathf.Sin(id+8*k))-Vector3.up*.19f),parent,dir,pigment,1.12f);
                Join(v,v+1,v+2,v+4);
                Join(v,v+2,v+3,v+4);
            }
        }

        void Bough(Vector3 head,float radius,int i)
        {
            Cluster(head,head,radius*(level==2?1:.76f),i);
            if(level==2) return;
            for(int t=0;t<(level==0?8:3);t++)
            {
                int seed=i*8+t;
                float a=t*2.4f+i*1.35f;
                float lift=.35f*Mathf.Sin(seed*5)+.09f;
                Vector3 side=new(Mathf.Cos(a),0,Mathf.Sin(a));
                Vector3 at=head+radius*(side*(.66f+.135f*Mathf.Cos(seed*3))+Vector3.up*lift);
                if(level==0 && t%3==0) Branch(head-Vector3.up*.18f,at,.042f,.012f,4,"896443");
                Cluster(at,head,radius*((level==0?.437f:.56f)+.068f*Mathf.Sin(seed*8)),seed,true);
            }
        }

        Mesh Sculpt()
        {
            Vector3 joint=new(.14f,1.73f,.085f);
            Branch(Vector3.zero,joint,.226f,.148f,level==0?10:6,"805137");
            if(level<2)
            {
                // Curved root flare seated inside a fifteen-centimetre stone kerb.
                int count=level==0?18:10;
                for(int i=0;i<count;i++)
                {
                    Vector3 p=Quaternion.Euler(0,360f*i/count,0)*Vector3.forward*.54f;
                    Vector3 q=Quaternion.Euler(0,360f/count,0)*p;
                    Vector3 lift=Vector3.up*.147f;
                    int start=points.Count;
                    foreach(Vector3 v in new[]{p,q,p+lift,q+lift,p*.82f+lift,q*.82f+lift,p*.82f,q*.82f})
                    {
                        points.Add(v);
                        normals.Add((v.normalized+Vector3.up).normalized);
                        Color stone=ColorOf(i%3==0?"CEAE7A":"E5CD97"); stone.a=0;
                        colours.Add(stone);
                    }
                    for(int j=start;j<start+6;j+=2) Join(j,j+1,j+2,j+3);
                }
            }
            for(int i=0;i<6;i++)
            {
                Vector3 dir=Quaternion.Euler(0,i*60,0)*Vector3.forward;
                var knee=joint+dir*.54f+Vector3.up*(.44f+.12f*(i%3));
                var head=knee+dir*.57f+Vector3.up*(.54f+.20f*Mathf.Sin(i*7));
                if(level<2)
                {
                    Branch(joint-Vector3.up*.14f,knee,.105f,.07f,5,"785037");
                    Branch(knee,head,.076f,.035f,5,"88583D");
                    Branch(new Vector3(0,.42f,0),dir*.424f+Vector3.up*.045f,.13f,.026f,5,"81553A");
                }
                else Branch(joint,head,.115f,.036f,3,"7B5137");
                Bough(head,.96f+.12f*Mathf.Cos(i*5),i);
            }
            Bough(joint+Vector3.up*1.68f,1.12f,6);
            int tris=faces.Count/3;
            Debug.Assert(level==0?tris>=1800 && tris<=2800:level==1?tris>=700 && tris<=1000:tris<=250);
            var mesh=new Mesh {name="S1 crown LOD "+level};
            mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetColors(colours);
            mesh.SetTriangles(faces,0);
            mesh.UploadMeshData(true);
            return mesh;
        }
        static readonly Mesh[,] models=new Mesh[2,3];
        public static void Plant(Transform root,Vector3 at,float size,bool purple)
        {
            if(!bark)
            {
                bark=new Material(Resources.Load<Shader>("Maadi/GardenCrown")) {enableInstancing=true};
                bark.SetTexture("_Wash",Resources.Load<Texture2D>("Maadi/LeafWash"));
            }
            var tree=Group(root,purple?"Jacaranda":"Ficus",at);
            tree.localScale=Vector3.one*size;
            if(at==Canopy.PatioTrees[0]) tree.localRotation=Quaternion.Euler(0,-125,0);
            var group=tree.gameObject.AddComponent<LODGroup>();
            var levels=new LOD[3];
            for(int i=0;i<3;i++)
            {
                int type=purple?1:0;
                if(!models[type,i]) models[type,i]=new GardenCrown(i,purple).Sculpt();
                var child=Group(tree,"Branches "+i,Vector3.zero).gameObject;
                child.AddComponent<MeshFilter>().sharedMesh=models[type,i];
                var r=child.AddComponent<MeshRenderer>();
                r.sharedMaterial=bark;
                levels[i]=new LOD(i==0?.205f:i==1?.084f:.004f,new Renderer[]{r});
            }
            group.SetLODs(levels);
            group.RecalculateBounds();
        }
    }
}
