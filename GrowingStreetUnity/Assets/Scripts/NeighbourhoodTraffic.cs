using UnityEngine;
using static GrowingStreet.CourtyardArt;
using static GrowingStreet.StreetDetails;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        readonly Transform[] cars=new Transform[3];
        readonly Transform[,] wheels=new Transform[3,4];
        float trafficTime;

        void BuildTraffic()
        {
            Mesh wheel=Wheel();
            string[] paint={"37878C","ECD7AE","C95F44"};
            for(int i=0;i<cars.Length;i++)
            {
                cars[i]=StreetMesh.Place(scenery,Hatchback(ColorOf(paint[i]),i==1),Vector3.zero);
                for(int j=0;j<4;j++)
                    wheels[i,j]=StreetMesh.Place(cars[i],wheel,
                        new Vector3(j%2==0?-.72f:.72f,.287f,j<2?-1.14f:1.16f));
            }
            Drive(0);
        }

        // Each straight and its tangent arc are parameterized by distance. Both lanes
        // stay outside the iron railings, including at the four corners.
        void Drive(float dt)
        {
            trafficTime+=dt;
            const float bend=3.3f, x=StreetX-bend, z=StreetZ-bend;
            for(int i=0;i<cars.Length;i++)
            {
                bool outside=i<2;
                float radius=outside?bend+1.12f:bend-1.12f;
                float speed=outside?4.78f:-4.04f;
                float arc=radius*Mathf.PI*.5f;
                float half=2*(x+z+arc);
                float d=Mathf.Repeat(trafficTime*speed+(i==0?12:i==1?half+19:33),2*half);
                float sign=d<half?1:-1;
                if(sign<0) d-=half;
                Vector3 p;
                float angle;
                if(d<2*z)
                {
                    p=new Vector3(x+radius,0,d-z);
                    angle=0;
                }
                else if((d-=2*z)<arc)
                {
                    float a=d/radius;
                    p=new Vector3(x+radius*Mathf.Cos(a),0,z+radius*Mathf.Sin(a));
                    angle=-a*Mathf.Rad2Deg;
                }
                else if((d-=arc)<2*x)
                {
                    p=new Vector3(x-d,0,z+radius);
                    angle=-90;
                }
                else
                {
                    float a=(d-2*x)/radius;
                    p=new Vector3(-x-radius*Mathf.Sin(a),0,z+radius*Mathf.Cos(a));
                    angle=-90-a*Mathf.Rad2Deg;
                }
                if(sign<0) angle+=180;
                if(!outside) angle+=180;
                cars[i].localPosition=p*sign+Vector3.up*.013f;
                cars[i].localRotation=Quaternion.Euler(0,angle,0);
                var roll=Quaternion.Euler(trafficTime*Mathf.Abs(speed)/.285f*Mathf.Rad2Deg,0,0);
                for(int j=0;j<4;j++) wheels[i,j].localRotation=roll;
            }
        }

        static Mesh Hatchback(Color paint,bool taxi)
        {
            var m=new StreetMesh();
            Color glass=ColorOf("284653"), chrome=ColorOf("D6DBCD"), rubber=ColorOf("222B31");
            // Clockwise around the roof as seen from above.
            Vector3[] Ring(float y,float x,float back,float front) => new Vector3[]{
                new(-x+.14f,y,front),new(x-.14f,y,front),new(x,y,front-.21f),
                new(x,y,back+.18f),new(x-.17f,y,back),new(-x+.17f,y,back),
                new(-x,y,back+.18f),new(-x,y,front-.21f)};
            void Join(Vector3[] a,Vector3[] b,Color c,bool windows=false)
            {
                for(int j=0;j<8;j++)
                {
                    int k=(j+1)%8;
                    m.Panel(a[j],a[k],b[k],b[j],windows && j%2==1?paint:c);
                }
            }
            var floor=Ring(.22f,.71f,-1.66f,1.66f);
            var belt=Ring(.49f,.78f,-1.79f,1.76f);
            var hood=Ring(.784f,.762f,-1.72f,1.65f);
            var sill=Ring(.842f,.738f,-1.52f,.96f);
            var top=Ring(1.31f,.61f,-1.21f,.36f);
            var roof=Ring(1.37f,.574f,-1.19f,.31f);
            Join(floor,belt,paint*.72f);
            Join(belt,hood,paint);
            Join(hood,sill,paint);
            Join(sill,top,glass,true);
            Join(top,roof,paint);
            for(int j=0;j<8;j++)
                m.Triangle(roof[j],roof[(j+1)%8],new Vector3(0,1.40f,-.44f),paint);
            void Block(Vector3 center,Vector3 dimensions,Color tint)
            {
                Vector3 h=dimensions*.5f;
                for(int j=0;j<3;j++)
                {
                    Vector3 normal=Vector3.zero, u=Vector3.zero,v=Vector3.zero;
                    normal[j]=h[j]; u[(j+1)%3]=h[(j+1)%3]; v[(j+2)%3]=h[(j+2)%3];
                    for(int s=-1;s<=1;s+=2)
                    {
                        Vector3 p=center+normal*s;
                        m.Panel(p-u-v*s,p+u-v*s,p+u+v*s,p-u+v*s,tint);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                m.Panel(new Vector3(s*.742f,.84f,-.22f),new Vector3(s*.742f,.84f,-.22f-s*.093f),
                    new Vector3(s*.613f,1.31f,-.35f-s*.093f),new Vector3(s*.613f,1.31f,-.35f),rubber);
                Block(new Vector3(.485f*s,.64f,1.709f),new Vector3(.258f,.128f,.086f),ColorOf("FFF1B6"));
                Block(new Vector3(.47f*s,.643f,-1.759f),new Vector3(.25f,.144f,.06f),ColorOf("C7342C"));
                Block(new Vector3(.794f*s,.878f,.52f),new Vector3(.18f,.094f,.123f),paint);
                Block(new Vector3(0,.391f,s*1.734f),new Vector3(1.36f,.097f,.111f),rubber);
                Block(new Vector3(0,.501f,s*1.787f),new Vector3(.365f,.143f,.028f),chrome);
                for(int j=0;j<2;j++)
                    Block(new Vector3(s*.764f,.72f,-1+j*.97f),new Vector3(.025f,.033f,.16f),chrome);
            }
            Block(new Vector3(0,.626f,1.72f),new Vector3(.56f,.085f,.057f),rubber);
            if(taxi) Block(new Vector3(0,1.435f,-.29f),new Vector3(.39f,.11f,.19f),ColorOf("FFBF42"));
            return m.Finish(taxi?"Neighbourhood taxi":"City hatchback");
        }

        static Mesh Wheel()
        {
            var m=new StreetMesh();
            Color tread=ColorOf("2C2C30"), rim=ColorOf("9FA7AB"), cap=ColorOf("DEE1D6");
            for(int j=0;j<16;j++)
            {
                Vector3 Point(float x,float r,int k)
                {
                    float a=k*Mathf.PI/8;
                    return new Vector3(x,r*Mathf.Cos(a),r*Mathf.Sin(a));
                }
                m.Panel(Point(-.091f,.285f,j),Point(-.091f,.285f,j+1),Point(.091f,.285f,j+1),Point(.091f,.285f,j),tread);
                for(int s=-1;s<=1;s+=2)
                {
                    int k=j+s;
                    float x=.091f*s;
                    m.Panel(Point(x,.285f,j),Point(x,.285f,k),Point(x,.18f,k),Point(x,.18f,j),tread);
                    m.Panel(Point(x,.18f,j),Point(x,.18f,k),Point(x*1.13f,.06f,k),Point(x*1.13f,.06f,j),j%2==0?rim:cap);
                    m.Triangle(Point(x*1.13f,.06f,j),Point(x*1.13f,.06f,k),Point(x*1.16f,0,k),rim);
                }
            }
            return m.Finish("Alloy wheel");
        }
    }
}
