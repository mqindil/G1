using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class Bedroom
    {
        public static readonly Vector3 Origin=new(-StreetDetails.VillaX,.024f,StreetDetails.VillaZ);
        public static readonly Vector3 Door=Origin+Vector3.forward*1.32f;
        public const float Rise=2.891f, HalfRun=1.80f, FlightZ=-1.34f;
        public const int Treads=17;
        public static readonly Vector3 Upstairs=Origin+Vector3.up*Rise;
        public static readonly Vector3 Bed=Upstairs+new Vector3(-1.88f,0,.56f);
        public static readonly Vector3 Bedside=Bed+Vector3.right*1.06f;
        public static readonly Vector3 Wake=Upstairs+new Vector3(-.29f,.028f,.35f);

        // Local villa units. The opening matches the lintel and raised jambs.
        public static void Shell(Transform h,string plaster,float height)
        {
            Box(h,"Upper rear wall",0,3.625f,-1.91f,5.30f,2.55f,.18f,plaster,true,true);
            Box(h,"Upper facade",0,3.625f,1.91f,5.30f,2.55f,.18f,plaster,true,true);
            Box(h,"Ceiling",0,height-.042f,0,5.30f,.084f,4,plaster,true);
            Box(h,"Rear wall",0,1.175f,-1.91f,5.3f,2.35f,.18f,plaster,true,true);
            Box(h,"Header",0,2.18f,1.91f,1.08f,.34f,.18f,plaster,true,true);
            foreach(int side in new[]{-1,1})
            {
                Box(h,"Room wall",side*2.56f,height/2,0,.18f,height,3.64f,plaster,true,true);
                Box(h,"Entry wall",side*1.595f,1.175f,1.91f,2.11f,2.35f,.18f,plaster,true,true);
            }
            // World floor and patio meet at y=.024.
            Box(h,"Room floor",0,.01017f,0,5.12f,.02034f,3.86f,"DBB487",true);
        }

        // The ramp is continuous for the controller. Foot IK uses the visible oak treads.
        public static bool OnFlight(Vector3 p)
        {
            Vector3 local=p-Origin;
            return Mathf.Abs(local.z-FlightZ)<.655f && Mathf.Abs(local.x)<HalfRun+.21f;
        }

        // The return from the flight stays clear along the centre of the hall.
        // Put services under the left window, dining against the built-in settee.
        static void FamilyRoom(Transform hall)
        {
            const string wood="AD734C", linen="F1DFC8", paint="336E68", brass="DBAE62";
            Box(hall,"Kitchen base",-1.91f,.39f,1.47f,1.58f,.78f,.54f,paint,true);
            Box(hall,"Stone counter",-1.91f,.812f,1.47f,1.64f,.064f,.59f,linen,true);
            Box(hall,"Plinth",-1.91f,.048f,1.191f,1.54f,.096f,.025f,"234C49");
            for(int i=0;i<3;i++)
            {
                float x=-2.43f+i*.52f;
                Box(hall,"Cabinet door",x,.436f,1.19f,.506f,.65f,.033f,i==0?"343F45":"49877F");
                Box(hall,"Inset",x,.423f,1.168f,.428f,.522f,.017f,i==0?"182B33":paint);
                Box(hall,"Handle",x,.642f,1.144f,.217f,.024f,.044f,brass);
            }
            Box(hall,"Cooktop",-2.39f,.852f,1.45f,.506f,.016f,.45f,"25363A");
            Box(hall,"Basin lip",-1.565f,.854f,1.425f,.566f,.022f,.407f,"B3C2BC");
            Box(hall,"Basin",-1.565f,.866f,1.425f,.512f,.006f,.365f,"516F71");
            Shape(hall,"Drain",PrimitiveType.Cylinder,new(-1.55f,.87f,1.42f),new(.069f,.002f,.069f),"25363A");
            Box(hall,"Tap riser",-1.565f,.99f,1.647f,.041f,.291f,.041f,"9FAEAA");
            Box(hall,"Tap spout",-1.565f,1.124f,1.559f,.041f,.04f,.208f,"D2D9D6");
            Box(hall,"Aerator",-1.565f,1.088f,1.474f,.044f,.053f,.044f,"9FAEAA");
            Box(hall,"Dining top",1.473f,.709f,.525f,.739f,.072f,1.079f,wood,true);
            Box(hall,"Woven runner",1.44f,.748f,.525f,.282f,.006f,1.075f,"C75E43");
            Box(hall,"Stool seat",.838f,.431f,.542f,.39f,.065f,.409f,paint,true);
            foreach(int side in new[]{-1,1})
            {
                float x=-2.39f+.118f*side;
                Shape(hall,"Hob ring",PrimitiveType.Cylinder,new(x,.862f,1.45f),new(.193f,.003f,.193f),"819492");
                Shape(hall,"Hob",PrimitiveType.Cylinder,new(x,.866f,1.45f),new(.161f,.003f,.161f),"263437");
                foreach(int end in new[]{-1,1})
                {
                    Box(hall,"Dining leg",1.473f+.292f*side,.337f,.525f+.452f*end,.072f,.674f,.072f,wood,true);
                    Box(hall,"Stool leg",.838f+.15f*side,.2f,.542f+.149f*end,.056f,.4f,.056f,wood,true);
                }
                var at=new Vector3(1.478f,.76f,.524f+.305f*side);
                Shape(hall,"Plate",PrimitiveType.Cylinder,at,new(.243f,.009f,.243f),linen);
                Shape(hall,"Painted rim",PrimitiveType.Cylinder,at+Vector3.up*.01f,new(.212f,.002f,.212f),paint);
                Shape(hall,"Glaze",PrimitiveType.Cylinder,at+Vector3.up*.012f,new(.196f,.002f,.196f),linen);
            }
            Shape(hall,"Fruit bowl",PrimitiveType.Cylinder,new(1.466f,.786f,.525f),new(.298f,.037f,.247f),paint);
            for(int i=-1;i<=1;i++)
                Ball(hall,"Fruit",new(1.473f+i*.087f,.852f,.53f+i*i*.016f),new(.093f,.092f,.091f),i==0?"99AB44":"E79437");
            var fixture=Group(hall,"Dining pendant",new(1.47f,2.29f,.527f));
            Box(fixture,"Flex",0,.253f,0,.018f,.403f,.018f,"344647");
            Shape(fixture,"Shade",PrimitiveType.Cylinder,Vector3.zero,new(.41f,.103f,.41f),paint);
            Shape(fixture,"Diffuser",PrimitiveType.Cylinder,Vector3.down*.105f,new(.377f,.006f,.377f),"FFE6AD");
            var lamp=Group(fixture,"Warm fill",Vector3.down*.19f).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.color=ColorOf("FFEDCE");
            lamp.intensity=1.22f;
            lamp.range=4.45f;
            lamp.shadows=LightShadows.None;
        }

        static void Hall(Transform world)
        {
            var hall=Group(world,"Garden hall",Origin);
            const string oak="B27A50", trim="F2DFC0", blue="326B68";
            Box(hall,"Upper deck",0,Rise-.075f,.64f,5.59f,.15f,2.68f,trim,true);
            Box(hall,"Upper landing",2.295f,Rise-.075f,FlightZ,.99f,.15f,1.28f,trim,true);
            float run=2*HalfRun, depth=run/Treads, step=Rise/Treads;
            for(int i=0;i<Treads;i++)
            {
                float x=-HalfRun+(i+.5f)*depth, y=step*(i+1);
                Box(hall,"Stair riser",x,(y-.034f)/2,FlightZ,depth,y-.034f,1.28f,trim);
                Box(hall,"Oak tread",x,y-.017f,FlightZ,depth,.034f,1.28f,oak);
                Box(hall,"Tread edge",x-depth/2,y-.016f,FlightZ,.015f,.026f,1.28f,"754C39");
            }
            var ramp=Group(hall,"Stair slope",new(0,Rise/2,FlightZ));
            ramp.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(Rise,run)*Mathf.Rad2Deg);
            var floor=ramp.gameObject.AddComponent<BoxCollider>();
            floor.size=new Vector3(Mathf.Sqrt(run*run+Rise*Rise),.1f,1.28f);
            floor.center=Vector3.down*.05f;
            // Opposite ends open on opposite storeys. Guards prevent falling into the void.
            Box(hall,"Stair wall",.48f,Rise*.5f,-.697f,4.62f,Rise,.094f,trim,true);
            var guard=Group(hall,"Landing guard",new(-.49f,Rise+.48f,-.697f));
            guard.gameObject.AddComponent<BoxCollider>().size=new(4.6f,.96f,.093f);
            Box(guard,"Oak rail",0,.48f,0,4.60f,.065f,.106f,oak);
            for(int i=0;i<=24;i++)
                Box(guard,"Spindle",-2.27f+i*4.54f/24,0,0,.035f,.96f,.035f,blue);
            Box(hall,"Handrail",0,Rise/2+.91f,FlightZ-.556f,floor.size.x,.065f,.06f,oak)
                .localRotation=ramp.localRotation;
            for(int i=-1;i<=1;i++)
                Box(hall,"Rail bracket",i*1.46f,Rise*(.5f+i*1.46f/run)+.884f,
                    FlightZ-.612f,.046f,.058f,.131f,blue);
            Box(hall,"Family settee",2.32f,.221f,.53f,.79f,.442f,1.86f,blue,true);
            Box(hall,"Settee back",2.66f,.666f,.53f,.15f,.51f,1.86f,blue,true);
            for(int i=0;i<3;i++)
            {
                Box(hall,"Linen seat",2.248f,.463f,.53f+(i-1)*.599f,.64f,.071f,.589f,"76A099");
                Ball(hall,"Cushion",new(2.49f,.69f,.53f+(i-1)*.574f),new(.29f,.43f,.54f),i==1?"DF9551":trim);
            }
            Box(hall,"Entry rug",0,.004f,.64f,2.76f,.006f,1.66f,"549087");
            for(int i=-1;i<=1;i+=2)
            {
                Box(hall,"Woven edge",i*1.27f,.009f,.64f,.036f,.003f,1.65f,trim);
                Box(hall,"Door frame",i*.692f,1.19f,1.754f,.113f,2.38f,.098f,trim);
            }
            Box(hall,"Door crown",0,2.396f,1.79f,1.53f,.147f,.137f,trim);
            Box(hall,"Family shelf",.12f,1.27f,-.59f,1.83f,.055f,.205f,oak);
            for(int i=0;i<3;i++)
            {
                Box(hall,"Photo frame",-.47f+.57f*i,1.54f,-.614f,.46f,.485f,.053f,oak);
                Box(hall,"Landscape",-.47f+.57f*i,1.54f,-.583f,.4f,.425f,.011f,i==1?blue:"94C8CC");
                Ball(hall,"Sun",new(-.53f+.57f*i,1.598f,-.57f),new(.132f,.132f,.018f),"FFCC77");
            }
            FamilyRoom(hall);
            BakeBlocks(hall);
        }

        public static Transform Furnish(Transform world)
        {
            Hall(world);
            var room=Group(world,"Hamza's room",Upstairs);
            const string wood="875538", teal="287872", cream="FFEBC4";
            for(int i=0;i<18;i++)
                Box(room,"Oak plank",(i-8.5f)*.305f,.001f,.64f,.303f,.002f,2.657f,i%3==1?"DFB17B":"E1BB92");
            Box(room,"Kilim",.12f,.004f,.32f,2.43f,.005f,1.78f,"B85138");
            for(int i=-3;i<=3;i++)
            {
                Box(room,"Woven stripe",.12f,.007f,.32f+i*.265f,2.4f,.002f,.038f,cream);
                for(int j=-2;j<=2;j++)
                    Box(room,"Diamond",.12f+j*.43f,.009f,.32f+i*.257f,.135f,.003f,.135f,teal)
                        .localRotation=Quaternion.Euler(0,45,0);
            }
            var bed=Group(room,"Bed",Bed-Upstairs);
            Box(bed,"Frame",0,.20f,0,1.16f,.4f,2.14f,wood,true);
            Box(bed,"Headboard",0,.55f,-1.064f,1.2f,1.1f,.074f,wood,true);
            Box(bed,"Mattress",0,.475f,0,1.14f,.15f,2.07f,cream,true);
            Box(bed,"Quilt",0,.54f,.28f,1.15f,.103f,1.506f,teal);
            Ball(bed,"Cotton pillow",new(0,.573f,-.736f),new(.84f,.185f,.42f),"FFEDDB");
            for(int i=0;i<3;i++) Box(bed,"Linen band",0,.594f,.57f+.13f*i,1.152f,.008f,.054f,cream);
            Box(room,"Desk",1.02f,.75f,1.244f,1.79f,.084f,.598f,wood,true);
            foreach(int s in new[]{-1,1})
            {
                Box(room,"Desk trestle",1.02f+s*.76f,.353f,1.244f,.08f,.706f,.538f,wood,true);
                Box(room,"Curtain",s*2.718f,1.45f,0,.078f,1.99f,2.86f,teal);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(room,"Interior window",s*2.658f,1.47f,j*.92f,.042f,1.39f,.95f,"A4CCCD");
                    Box(room,"Sash",s*2.621f,1.47f,j*.92f,.042f,1.39f,.047f,cream);
                    Box(room,"Sash",s*2.621f,1.47f,j*.92f,.042f,.047f,.95f,cream);
                }
            }
            for(int i=0;i<6;i++)
                Box(room,"School book",.42f+i*.076f,.93f,1.409f,.07f,.276f,.206f,i%2==0?teal:"E49A4D");
            Box(room,"Open sketchbook",1.25f,.81f,1.132f,.49f,.034f,.32f,cream);
            Box(room,"Picture frame",0,1.65f,-1.94f,1.53f,1.04f,.07f,wood);
            Box(room,"Nile sky",0,1.65f,-1.895f,1.39f,.90f,.026f,"89CBD9");
            Box(room,"Nile",0,1.328f,-1.87f,1.39f,.25f,.026f,teal);
            Ball(room,"Setting sun",new(.31f,1.78f,-1.85f),new(.38f,.38f,.04f),"FFB348");
            Box(room,"Sail",-.22f,1.66f,-1.84f,.21f,.35f,.03f,cream).localRotation=Quaternion.Euler(0,0,-21);
            Box(room,"Felucca",-.21f,1.46f,-1.82f,.49f,.071f,.03f,wood);
            var windows=Group(world,"Front room windows",Origin);
            foreach(int side in new[]{-1,1})
            {
                float x=side*2.766f;
                Box(windows,"Side frame",x+side*.016f,1.605f,1.046f,.019f,1.381f,1.07f,cream);
                Box(windows,"Side light",x,1.605f,1.046f,.033f,1.282f,.976f,"A4CCCD");
                Box(windows,"Side sash",x-side*.023f,1.605f,1.046f,.026f,1.291f,.048f,cream);
                Box(windows,"Side sash",x-side*.027f,1.809f,1.046f,.026f,.047f,.991f,cream);
            }
            foreach(var floor in new[]{room,windows})
            foreach(int side in new[]{-1,1})
            {
                float x=side*1.808f;
                Box(floor,"Window lining",x,1.61f,1.796f,1.32f,1.56f,.045f,cream);
                Box(floor,"Sunlit glass",x,1.61f,1.761f,1.20f,1.45f,.021f,"A4CCCD");
                Box(floor,"Window bar",x,1.61f,1.742f,.046f,1.47f,.024f,cream);
                Box(floor,"Window bar",x,1.90f,1.741f,1.21f,.047f,.025f,cream);
                if(floor==windows && side<0)
                {
                    Box(floor,"Rolled blind",x,2.417f,1.684f,1.435f,.132f,.094f,teal);
                    Box(floor,"Blind binding",x,2.353f,1.663f,1.438f,.032f,.104f,wood);
                    continue;
                }
                Box(floor,"Sill",x,.804f,1.679f,1.41f,.095f,.246f,wood);
                Box(floor,"Curtain rail",x,2.453f,1.686f,1.607f,.042f,.044f,wood);
                for(int j=0;j<6;j++)
                    Box(floor,"Pleat",x+side*(.33f+j*.062f),1.69f,1.657f-.025f*(j%2),.081f,1.51f,.06f,j%2==0?"D69253":"F4BF77");
            }
            Box(room,"Landing window",0,1.67f,1.944f,1.13f,1.41f,.048f,"A4CCCD");
            Box(room,"Sash",0,1.67f,1.901f,.054f,1.41f,.039f,cream);
            for(int i=0;i<3;i++)
            {
                float x=-2.12f+.31f*i;
                Shape(room,"Terracotta pot",PrimitiveType.Cylinder,new(x,.939f,1.659f),new(.214f,.087f,.185f),"BB714C");
                for(int j=-2;j<=2;j++) Ball(room,"Basil",new(x+.033f*j,1.09f-.017f*Mathf.Abs(j),1.656f),
                    new(.071f,.172f,.081f),j%2==0?"629A49":"43764C").localRotation=Quaternion.Euler(0,0,-j*22);
            }
            Box(room,"Ceiling plate",0,2.718f,0,.215f,.09f,.215f,wood);
            Shape(room,"Lamp",PrimitiveType.Cylinder,new(0,2.59f,0),new(.496f,.102f,.496f),"FFE6AD");
            var lamp=Group(room,"Warm reading light",new(0,2.41f,0)).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.range=4.1f;
            lamp.intensity=1.75f;
            lamp.color=ColorOf("FFE1BA");
            lamp.shadows=LightShadows.None;
            BakeBlocks(windows);
            BakeBlocks(room);
            // A pocket door avoids a swing through a waiting player. It slides
            // on the inside face of the front wall, clear of the arch.
            var door=Group(world,"Sliding cedar door",Origin+Vector3.forward*1.918f);
            Box(door,"Cedar",0,1.178f,0,1.259f,2.356f,.086f,"235755",true);
            for(int i=-1;i<=1;i++)
                foreach(int s in new[]{-1,1})
                    Box(door,"Raised panel",i*.395f,1.12f,s*.047f,.335f,1.95f,.022f,teal);
            foreach(int s in new[]{-1,1})
                Box(door,"Brass pull",-.444f,1,s*.068f,.042f,.35f,.031f,"E4BA74");
            return door;
        }
    }
}
