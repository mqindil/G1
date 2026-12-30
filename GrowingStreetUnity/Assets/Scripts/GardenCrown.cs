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

        void Cluster(Vector3 centre,Vector3 parent,float size,int id)
        {
            int sides=level==0?8:level==1?6:5;
            int rows=level==0?4:level==1?3:2;
            int first=points.Count;
            Color paint=ColorOf(blossom && id%3!=0 ? (id%2==0?"AF86C8":"C79CDE"):
                id%3==0?"94B651":id%3==1?"538C4D":"729D42");
            for(int j=0;j<=rows;j++)
            for(int i=0;i<sides;i++)
            {
                float a=(i+.38f*j)*2*Mathf.PI/sides;
                float h=(j/(float)rows-.5f)*Mathf.PI;
                Vector3 n=new(Mathf.Sin(a)*Mathf.Cos(h),Mathf.Sin(h),Mathf.Cos(a)*Mathf.Cos(h));
                float rough=1+.12f*Mathf.Sin(id+3*i+j*9)*Mathf.Cos(h);
                var point=centre+Vector3.Scale(n,new Vector3(1,.67f,.95f))*size*rough;
                points.Add(point);
                var transfer=(point-parent).normalized;
                normals.Add((n*.36f+transfer*.64f).normalized);
                Color tint=paint*(.88f+.21f*transfer.y+.09f*n.y+.05f*Mathf.Cos(i+id));
                tint.a=Mathf.Clamp01(.48f+point.y*.13f);
                colours.Add(tint);
                if(j==0) continue;
                int k=first+j*sides+i, next=first+j*sides+(i+1)%sides;
                Join(k-sides,next-sides,k,next);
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
                Cluster(head,head,.89f,i);
                if(level==2) continue;
                int tufts=level==0?4:1;
                for(int t=0;t<tufts;t++)
                {
                    Vector3 side=Quaternion.Euler(0,t*111f+i,0)*dir;
                    Cluster(head+.67f*side+Vector3.up*(t%2==1?.34f:-.16f),head,.56f,i*4+t);
                }
            }
            Cluster(joint+Vector3.up*1.57f,joint+Vector3.up*1.57f,1.13f,4);
            var mesh=new Mesh {name="S1 crown LOD "+level};
            mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetColors(colours);
            mesh.SetTriangles(faces,0);
            mesh.UploadMeshData(true);
            return mesh;
        }
        static readonly Mesh[,] models=new Mesh[2,3];
        public static void Plant(Transform root,Vector3 at,float size,bool purple)
        {
            if(!bark) bark=new Material(Resources.Load<Shader>("Maadi/GardenCrown")) {enableInstancing=true};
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
