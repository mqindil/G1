using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    // Each bed reuses the same meshes. The first three nodes survive the second
    // morning at their previous size while the upper leaves and pods unfurl.
    sealed class GardenBean
    {
        const int Nodes=6;
        static Mesh vine,cluster,flowers,fruit;
        readonly Transform root,stem;
        readonly Transform[] leaves=new Transform[Nodes], pods=new Transform[3], blooms=new Transform[2];
        readonly int index;
        readonly bool mature;
        float progress=1;

        static Vector3 Axis(float t) => new(.043f*Mathf.Sin(7*t)*t,.82f*t,.038f*t*Mathf.Sin(10*t));
        static float Branch(int i) => .226f+i*.147f;
        static float Azimuth(int i) => 138*i+14;
        static float Ease(float f,float a,float b) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,f));

        public GardenBean(Transform parent,int bed,bool ripe)
        {
            if(!vine) BuildMeshes();
            index=bed;
            mature=ripe;
            root=Group(parent,"Climbing bean",Vector3.up*.317f);
            stem=StreetMesh.Place(root,vine,Vector3.zero);
            for(int i=0;i<(ripe?Nodes:3);i++)
                leaves[i]=StreetMesh.Place(root,cluster,Vector3.zero);
            if(ripe)
            {
                for(int i=0;i<pods.Length;i++) pods[i]=StreetMesh.Place(root,fruit,Vector3.zero);
                for(int i=0;i<blooms.Length;i++) blooms[i]=StreetMesh.Place(root,flowers,Vector3.zero);
            }
            Grow(1);
            Breeze(Time.time);
        }

        public void Breeze(float seconds)
        {
            float t=seconds*1.67f+index*2.1f;
            root.localRotation=Quaternion.Euler(1.3f*Mathf.Cos(t),18+index*62,
                2.6f*Mathf.Sin(t)+.93f*Mathf.Sin(2.49f*t)+Mathf.Sin(progress*8)*4*(1-progress));
        }

        public void Grow(float f)
        {
            progress=f;
            float rise=Ease(f,0,.746f);
            float size=mature?Mathf.Lerp(.438f,1,rise):Mathf.Lerp(.006f,.438f,rise);
            var stretch=new Vector3(.72f+.28f*size,size,.72f+.28f*size);
            stem.localScale=stretch;
            for(int i=0;i<(mature?Nodes:3);i++)
            {
                float delay=.06f+i%3*.158f;
                float open=mature && i<3?1:Ease(f,delay,delay+.47f);
                float scale=(mature?Mathf.Lerp(.57f,1,rise):.57f)*(i==5?.64f:i==0?.8f:1);
                var head=leaves[i];
                head.localPosition=Vector3.Scale(Axis(Branch(i)),stretch);
                head.localRotation=Quaternion.Euler(0,Azimuth(i),65*(1-open)+8*Mathf.Sin(open*Mathf.PI));
                head.localScale=Vector3.one*(.001f+open*scale);
            }
            if(!mature) return;
            for(int i=0;i<pods.Length;i++)
            {
                float ready=Ease(f,.5f+i*.06f,.92f+i*.04f);
                var branch=leaves[i+1];
                pods[i].localPosition=branch.localPosition+branch.localRotation*(new Vector3(.151f,.062f,0)*branch.localScale.x);
                pods[i].localRotation=Quaternion.Euler(0,Azimuth(i+1),11+37*(1-ready));
                pods[i].localScale=Vector3.one*(.001f+ready*(1-.076f*i));
            }
            for(int i=0;i<blooms.Length;i++)
            {
                var branch=leaves[i+3];
                blooms[i].localPosition=branch.localPosition+branch.localRotation*(new Vector3(.114f,.056f,0)*branch.localScale.x);
                blooms[i].localRotation=Quaternion.Euler(-12,Azimuth(i+3),28);
                blooms[i].localScale=Vector3.one*(.001f+Ease(f,.41f+.08f*i,.87f));
            }
        }

        public Transform NearestPod(Vector3 hand)
        {
            Transform best=pods[0];
            foreach(var pod in pods)
                if((pod.position-hand).sqrMagnitude<(best.position-hand).sqrMagnitude) best=pod;
            return best;
        }

        static void Tube(StreetMesh m,System.Func<float,Vector3> spine,System.Func<float,float> radius,
            int steps,int sides,Color start,Color end)
        {
            Vector3 x=Vector3.forward;
            for(int i=0;i<=steps;i++)
            {
                float u=(float)i/steps;
                // A fractional leaf profile is only defined on [0,1].
                Vector3 axis=(spine(Mathf.Clamp01(u+.012f))-spine(Mathf.Clamp01(u-.012f))).normalized;
                x=Vector3.ProjectOnPlane(x,axis).normalized;
                Vector3 y=Vector3.Cross(axis,x);
                float r=radius(u);
                int k=m.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*2*Mathf.PI/sides;
                    m.Vertex(spine(u)+r*(x*Mathf.Cos(a)+y*Mathf.Sin(a)),Color.Lerp(start,end,u)*(.95f+.05f*Mathf.Cos(a)));
                    if(i==0) continue;
                    int b=k+(j+1)%sides;
                    m.Quad(k+j-sides,b-sides,b,k+j);
                }
            }
        }

        // Two surfaces with separate normals. The raised midrib, secondary veins
        // and turned-down tip follow the same curved blade, never a billboard.
        static void Blade(StreetMesh m,Vector3 basePoint,Quaternion rot,float length,float width,bool petal)
        {
            Vector3 Point(float t,float v)
            {
                float breadth=.016f+Mathf.Pow(Mathf.Sin(t*Mathf.PI*.998f),.71f)*(1.31f-.67f*t);
                float fold=(.052f*Mathf.Abs(v)+.022f*Mathf.Sin(6*t+v))*breadth;
                float h=petal?.23f*t*t:.19f*Mathf.Sin(3.8f*t)-.16f*t*t;
                return basePoint+rot*new Vector3(t*length,(h+fold)*length,v*width*breadth);
            }
            Color dark=ColorOf(petal?"CF76AB":"236336"), bright=ColorOf(petal?"FFF7E8":"8DBF45");
            int n=petal?5:9;
            for(int side=0;side<2;side++)
            {
                for(int i=0;i<=n;i++)
                {
                    float u=(float)i/n;
                    for(int j=0;j<=4;j++)
                    {
                        float v=(j-2)*.5f;
                        Color c=Color.Lerp(dark,bright,.14f+.58f*u+.22f*Mathf.Abs(v));
                        if(!petal && j==2) c=Color.Lerp(c,bright,.56f);
                        int a=m.Count;
                        m.Vertex(Point(u,v),side==0?c:Color.Lerp(c,bright,.23f));
                        if(i==0 || j==0) continue;
                        if(side==0) m.Quad(a-6,a-5,a,a-1);
                        else m.Quad(a-6,a-1,a,a-5);
                    }
                }
            }
            if(petal) return;
            Vector3 ridge=rot*Vector3.up*.0014f;
            var lime=ColorOf("B5D467");
            Tube(m,t=>Point(t,0)+ridge,t=>.0029f-.0023f*t,9,4,bright,lime);
            for(int i=1;i<=3;i++)
                for(int s=-1;s<=1;s+=2)
                    Tube(m,t=>Point(.134f*i+.26f*t,t*s*.76f)+ridge,t=>.00125f-.00095f*t,3,3,lime,bright);
        }

        static void BuildMeshes()
        {
            var green=ColorOf("689F3B");
            var lime=ColorOf("C3D954");
            var m=new StreetMesh();
            Tube(m,Axis,t=>.018f-.012f*t,24,8,ColorOf("416534"),green);
            Tube(m,t=>Axis(1)+new Vector3(.041f*Mathf.Sin(t*7),.078f*t+.025f*Mathf.Sin(5*t),
                .038f*(1-Mathf.Cos(7*t))),t=>.006f-.005f*t,21,5,green,lime);
            vine=m.Finish("Twiners and crown");
            m=new StreetMesh();
            Tube(m,t=>new Vector3(.158f*t,.067f*t,0),t=>.007f-.003f*t,5,6,green,lime);
            Blade(m,new Vector3(.154f,.065f,0),Quaternion.Euler(2,0,6),.236f,.094f,false);
            for(int s=-1;s<=1;s+=2)
                Blade(m,new Vector3(.113f,.048f,0),Quaternion.Euler(11*s,61*s,9),.197f,.077f,false);
            cluster=m.Finish("Trifoliate leaves");
            m=new StreetMesh();
            for(int j=0;j<2;j++)
            {
                var basePoint=new Vector3(.008f,.038f,.043f*(j==0?1:-1));
                Tube(m,t=>basePoint*t,t=>.0034f,3,5,green,lime);
                for(int i=0;i<5;i++)
                    Blade(m,basePoint,Quaternion.Euler(0,72*i,10+i*3),i==0?.059f:.043f,.023f,true);
                Tube(m,t=>basePoint+Vector3.up*.018f*t,t=>.0008f+.012f*Mathf.Sin(t*3.12f),6,6,ColorOf("FD9E24"),ColorOf("FFF598"));
            }
            flowers=m.Finish("Bean blossoms");
            m=new StreetMesh();
            Tube(m,t=>new Vector3(.037f*Mathf.Sin(3.6f*t),-.257f*t,.012f*Mathf.Sin(t*5)),
                t=>.001f+Mathf.Min(1,Mathf.Min(t*8,(1-t)*5))*(.019f+.0031f*Mathf.Sin(t*32)),32,9,ColorOf("62952B"),lime);
            Tube(m,t=>new Vector3(.006f*t,-.034f*t,0),t=>.009f+.008f*t,4,6,green,green);
            fruit=m.Finish("Fresh bean pod");
        }
    }
}
