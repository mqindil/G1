using UnityEngine;
using static GrowingStreet.CourtyardArt;
using static GrowingStreet.StreetDetails;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        readonly Transform[] cars=new Transform[3];
        readonly Transform[,] wheels=new Transform[3,4];
        readonly float[] carClocks=new float[3];

        bool CrossingClear()
        {
            foreach(var car in cars)
                if(car && car.localPosition.x< -12 && Mathf.Abs(car.localPosition.z-PatioRoute.CrossZ)<3.82f)
                    return false;
            return true;
        }

        void BuildTraffic()
        {
            Mesh wheel=Wheel();
            string[] paint={"317578","F3EAD5","A54234"};
            for(int i=0;i<cars.Length;i++)
            {
                cars[i]=StreetMesh.Place(scenery,CarBody(ColorOf(paint[i]),i),Vector3.zero);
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
            // Reserve the crossing before the player reaches either kerb.
            // Vehicles already past their stop line finish crossing first.
            bool waiting=EscortInTraffic || (hero && hero.position.x< -8.2f && Mathf.Abs(hero.position.z-PatioRoute.CrossZ)<4.6f);
            dt=Mathf.Min(dt,.1f);
            const float bend=3.3f, x=StreetX-bend, z=StreetZ-bend;
            for(int i=0;i<cars.Length;i++)
            {
                bool outside=i<2;
                float radius=outside?bend+1.12f:bend-1.12f;
                float speed=outside?4.78f:-4.04f;
                float arc=radius*Mathf.PI*.5f;
                float half=2*(x+z+arc);
                float trafficTime=carClocks[i]+dt;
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
                p*=sign;
                p.x-=WestShift*Mathf.Clamp01(-p.x/9);
                float approach=(p.z-PatioRoute.CrossZ)*Mathf.Sign(speed);
                if(waiting && p.x< -12 && approach>=3.90f && approach<4.5f) continue;
                if(outside && dt>0 && p.x< -14 && approach>4.5f)
                {
                    var lead=cars[1-i].localPosition;
                    if(lead.x< -14 && p.z>lead.z && p.z-lead.z<4.8f) continue;
                }
                carClocks[i]=trafficTime;
                cars[i].localPosition=p+Vector3.up*.013f;
                cars[i].localRotation=Quaternion.Euler(0,angle,0);
                var roll=Quaternion.Euler(trafficTime*Mathf.Abs(speed)/.285f*Mathf.Rad2Deg,0,0);
                for(int j=0;j<4;j++) wheels[i,j].localRotation=roll;
            }
        }

        static Mesh CarBody(Color paint,int style)
        {
            var m=new StreetMesh();
            Color glass=ColorOf("284653"), chrome=ColorOf("D6DBCD"), rubber=ColorOf("222B31");
            bool taxi=style==1, compact=style==2;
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
            // Short rear window and a real boot on the taxi, broad roof on the wagon.
            float rear=taxi?-1.15f:compact?-1.46f:-1.61f;
            float rearTop=taxi?-.67f:compact?-1.03f:-1.38f;
            float frontTop=taxi?.26f:compact?.45f:.38f;
            float high=taxi?1.25f:compact?1.29f:1.385f;
            var sill=Ring(.842f,.738f,rear,.96f);
            var top=Ring(high,.61f,rearTop,frontTop);
            var roof=Ring(high+.06f,.574f,rearTop+.024f,frontTop-.05f);
            Join(floor,belt,paint*.72f);
            Join(belt,hood,paint);
            Join(hood,sill,paint);
            Join(sill,top,glass,true);
            Join(top,roof,paint);
            for(int j=0;j<8;j++)
                m.Triangle(roof[j],roof[(j+1)%8],new Vector3(0,high+.095f,(rearTop+frontTop)*.5f),paint);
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
                // Reflect the sky in a narrow band along the side windows.
                Vector3 Side(float z,float t) => new(s*Mathf.Lerp(.742f,.614f,t),
                    Mathf.Lerp(.842f,high,t),z);
                void Strip(float z1,float z2,float back,float front,Color tint)
                {
                    var a=Side(z1,0); var b=Side(z2,1);
                    var c=Side(back,1); var d=Side(front,0);
                    if(s>0) m.Panel(a,b,c,d,tint);
                    else m.Panel(a,d,c,b,tint);
                }
                Strip(-.29f,-.31f,-.236f,-.215f,rubber);
                Strip(rear+.171f,rearTop+.175f,rearTop+.236f,rear+.224f,paint);
                Strip(.678f,frontTop-.26f,frontTop-.204f,.755f,paint);
                Color glint=ColorOf("567684");
                float t=.835f;
                Vector3 a=Side(Mathf.Lerp(rear,rearTop,t)+.243f,t);
                Vector3 b=Side(Mathf.Lerp(.96f,frontTop,t)-.27f,t);
                a.x+=s*.002f;
                b.x+=s*.002f;
                Vector3 up=new Vector3(-s*.014f,.048f,0);
                m.Panel(a,a+up,b+up,b,glint);
                m.Panel(b,b+up,a+up,a,glint);
                Block(new Vector3(.76f*s,.84f,(rear+.96f)*.5f),
                    new Vector3(.039f,.033f,.56f-rear),chrome);
                Block(new Vector3(.485f*s,.64f,1.709f),new Vector3(.278f,.146f,.086f),rubber);
                Block(new Vector3(.485f*s,.658f,1.737f),new Vector3(.254f,.085f,.05f),ColorOf("FFF1C0"));
                Block(new Vector3(.574f*s,.589f,1.739f),new Vector3(.073f,.038f,.04f),ColorOf("FFAA47"));
                Block(new Vector3(.47f*s,.643f,-1.759f),new Vector3(.28f,.144f,.066f),ColorOf("A52225"));
                Block(new Vector3(.417f*s,.66f,-1.795f),new Vector3(.14f,.046f,.02f),ColorOf("FFD8A1"));
                Block(new Vector3(.779f*s,.867f,.51f),new Vector3(.138f,.044f,.062f),rubber);
                Block(new Vector3(.846f*s,.901f,.52f),new Vector3(.154f,.095f,.137f),paint);
                Block(new Vector3(.846f*s,.901f,.449f),new Vector3(.13f,.066f,.018f),chrome);
                Block(new Vector3(0,.391f,s*1.734f),new Vector3(1.27f,.096f,.113f),rubber);
                Block(new Vector3(0,.486f,s*1.804f),new Vector3(.365f,.139f,.031f),chrome);
                Block(new Vector3(0,.54f,s*1.823f),new Vector3(.365f,.03f,.011f),ColorOf("287FBB"));
                Block(new Vector3(.777f*s,.37f,0),new Vector3(.035f,.078f,1.62f),rubber);
                for(int j=0;j<2;j++)
                    Block(new Vector3(s*.768f,.725f,-.85f+j*.78f),new Vector3(.025f,.033f,.16f),chrome);
                if(taxi)
                    for(int j=0;j<19;j++)
                        Block(new Vector3(s*.78f,.612f+(j%2)*.075f,-.90f+j*.1f),
                            new Vector3(.021f,.074f,.10f),rubber);
                if(style==0)
                    Block(new Vector3(.433f*s,high+.10f,-.50f),new Vector3(.044f,.06f,1.26f),rubber);
            }
            Block(new Vector3(0,.658f,1.719f),new Vector3(.586f,.155f,.086f),rubber);
            for(int j=0;j<3;j++)
                Block(new Vector3(0,.615f+j*.043f,1.765f),new Vector3(.518f,.012f,.012f),chrome);
            Block(new Vector3(0,.659f,1.773f),new Vector3(.076f,.076f,.023f),chrome);
            Block(new Vector3(0,.782f,-1.733f),new Vector3(.92f,.035f,.024f),chrome);
            if(taxi)
            {
                Block(new Vector3(0,high+.151f,-.22f),new Vector3(.47f,.134f,.19f),ColorOf("FFB636"));
                for(int j=-2;j<=2;j++)
                    Block(new Vector3(.078f*j,high+.143f,-.22f),new Vector3(.041f,.049f,.20f),rubber);
            }
            return m.Finish(taxi?"Maadi taxi":compact?"City hatchback":"Family wagon");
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
                    m.Panel(Point(x,.18f,j),Point(x,.18f,k),Point(x*1.13f,.06f,k),Point(x*1.13f,.06f,j),j%2==0?rim:tread);
                    m.Triangle(Point(x*1.13f,.06f,j),Point(x*1.13f,.06f,k),Point(x*1.16f,0,k),cap);
                }
            }
            return m.Finish("Alloy wheel");
        }
    }
}
