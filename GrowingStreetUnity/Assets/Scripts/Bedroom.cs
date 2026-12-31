using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class Bedroom
    {
        public static readonly Vector3 Origin=new(-StreetDetails.HomeX,.024f,StreetDetails.VillaZ);
        public static readonly Vector3 Door=Origin+Vector3.forward*1.32f;
        public const float Rise=2.891f, HalfRun=1.80f, FlightZ=-2.03f;
        public const int Treads=17;
        public const float DoorTrack=1.89f, DoorTravel=1.32f;
        public static readonly Vector3 Upstairs=Origin+Vector3.up*Rise;
        public const float BedOffset=1.16f, DeskOffset=1.06f;
        public static readonly Vector3 Bed=Upstairs+new Vector3(-1.98f-BedOffset,0,1.505f);
        public static readonly Vector3 Letter=Upstairs+new Vector3(-1.98f-DeskOffset+.060f,.838f,4.039f);
        public static readonly Vector3 Bedside=Bed+Vector3.right*BedOffset;
        public static readonly Vector3 Wake=Upstairs+new Vector3(-1.98f,.028f,1.42f);

        // Local villa units. The opening matches the lintel and raised jambs.
        public static void Shell(Transform h,string plaster,float height)
        {
            Box(h,"Upper rear wall",0,3.625f,-2.67f,5.30f,2.55f,.18f,plaster,true,true);
            // Upper rooms span a shaded veranda. Openings are built in
            // metres in Furnish so their thresholds share the walkable deck.
            Box(h,"Porch roof",0,height-.042f,3.12f,5.3f,.084f,2.24f,plaster,true);
            Box(h,"Ceiling",0,height-.042f,-.38f,5.30f,.084f,4.76f,plaster,true);
            Box(h,"Rear wall",0,1.175f,-2.67f,5.3f,2.35f,.18f,plaster,true,true);
            Box(h,"Header",0,2.18f,1.91f,1.08f,.34f,.18f,plaster,true,true);
            foreach(int side in new[]{-1,1})
            {
                Box(h,"Room wall",side*2.56f,height/2,-.38f,.18f,height,4.40f,plaster,true,true);
                Box(h,"Upper return",side*2.56f,3.625f,3.03f,.18f,2.55f,2.42f,plaster,true,true);
                Box(h,"Veranda pier",side*2.24f,1.158f,3.97f,.202f,2.316f,.202f,"F1DFC8",true);
                Box(h,"Pier base",side*2.24f,.23f,3.97f,.27f,.46f,.27f,"C99972");
                Box(h,"Entry wall",side*1.595f,1.175f,1.91f,2.11f,2.35f,.18f,plaster,true,true);
            }
            // World floor and patio meet at y=.024.
            Box(h,"Room floor",0,.01017f,-.38f,5.12f,.02034f,4.80f,"DBB487",true);
        }

        // The ramp is continuous for the controller. Foot IK uses the visible stone treads.
        public static bool OnFlight(Vector3 p)
        {
            Vector3 local=p-Origin;
            return Mathf.Abs(local.z-FlightZ)<.775f && Mathf.Abs(local.x)<HalfRun+.21f;
        }

        // The return from the flight stays clear along the centre of the hall.
        // Put services under the left window, dining against the built-in settee.
        // One shared rounded rectangular cushion, including the tapered
        // corners where the two cloth panels meet. The seam is in local XZ.
        static Mesh pillowMesh;
        static Transform Cushion(Transform parent,Vector3 at,Vector3 size,string colour)
        {
            if(!pillowMesh)
            {
                var mesh=new StreetMesh();
                const int steps=12;
                Color32 white=ColorOf("FFFFFF");
                float Curve(float t)=>Mathf.Sign(t)*Mathf.Sqrt(Mathf.Abs(t));
                mesh.Vertex(Vector3.down*.5f,white);
                for(int row=-4;row<=4;row++)
                {
                    float angle=row*Mathf.PI/10;
                    float r=.5f*Mathf.Cos(angle);
                    for(int i=0;i<steps;i++)
                    {
                        float a=i*(2*Mathf.PI/steps);
                        mesh.Vertex(new(r*Curve(Mathf.Cos(a)),.5f*Mathf.Sin(angle),r*Curve(Mathf.Sin(a))),white);
                    }
                }
                int top=mesh.Count;
                mesh.Vertex(Vector3.up*.5f,white);
                for(int i=0;i<steps;i++)
                {
                    int j=(i+1)%steps;
                    mesh.Face(0,1+i,1+j);
                    for(int row=0;row<8;row++)
                    {
                        int k=1+steps*row;
                        mesh.Quad(k+i,k+i+steps,k+j+steps,k+j);
                    }
                    mesh.Face(top,top-steps+j,top-steps+i);
                }
                pillowMesh=new Mesh { name="Cotton cushion" };
                mesh.WriteTo(pillowMesh);
            }
            var cushion=Group(parent,"Cotton pillow",at);
            cushion.localScale=size;
            cushion.gameObject.AddComponent<MeshFilter>().sharedMesh=pillowMesh;
            cushion.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Finish(colour,null);
            return cushion;
        }

        static Light FamilyRoom(Transform hall)
        {
            const string wood="AD734C", linen="F1DFC8", paint="336E68", brass="DBAE62";
            // Store tall pieces against the blind section of the west wall.
            var pantry=Group(hall,"West pantry",new(-3.65f,0,-.27f));
            pantry.localRotation=Quaternion.Euler(0,-90,0);
            Box(pantry,"Tall pantry",0,1.04f,0,.426f,2.08f,.60f,paint,true);
            Box(pantry,"Pantry shaker",0,1.04f,-.31f,.397f,2.02f,.029f,"508E84");
            Box(pantry,"Pantry pull",.126f,1.03f,-.342f,.029f,.25f,.035f,brass);

            var rack=Group(hall,"Crockery",new(-3.015f,0,1.44f));
            var bounds=rack.gameObject.AddComponent<BoxCollider>();
            bounds.size=new Vector3(.55f,.844f,.60f);
            bounds.center=Vector3.up*(bounds.size.y*.5f);
            Box(rack,"Counter return",0,.812f,0,.55f,.064f,.60f,linen);
            Box(rack,"Timber back",0,.39f,.281f,.48f,.78f,.038f,wood);
            foreach(int side in new[]{-1,1})
                Box(rack,"Stile",side*.2575f,.39f,0,.035f,.78f,.60f,paint);
            for(int level=0;level<2;level++)
            {
                float y=.08f+level*.36f;
                Box(rack,"Shelf",0,y-.022f,-.019f,.48f,.044f,.562f,wood);
                for(int plate=0;plate<4;plate++)
                    Shape(rack,"Glazed plate",PrimitiveType.Cylinder,new(0,y+.012f+.024f*plate,-.085f),
                        new(.342f,.012f,.342f),plate%2==level?linen:paint);
            }
            // A narrow cabinet supports the three packing compartments by the door.
            Box(hall,"Packing cabinet",-.955f,.39f,1.63f,.33f,.78f,.46f,paint,true);
            Box(hall,"Packing shelf",-.94f,.812f,1.63f,.30f,.064f,.49f,wood,true);
            Box(hall,"Packing drawer",-.955f,.56f,1.393f,.296f,.341f,.014f,"508E84");
            Box(hall,"Packing pull",-.955f,.605f,1.375f,.129f,.02f,.025f,brass);
            Box(hall,"Kitchen base",-1.91f,.39f,1.47f,1.58f,.78f,.54f,paint,true);
            Box(hall,"Stone counter",-1.91f,.812f,1.47f,1.64f,.064f,.59f,linen,true);
            // Glazed eight-point tiles around the brass tap and a lidded crock
            // on the return, leaving the sorting and food-prep surfaces free.
            Box(hall,"Tile grout",-1.94f,1.206f,1.727f,1.68f,.72f,.022f,linen);
            var tiles=new StreetMesh();
            for(int row=0;row<4;row++)
            for(int col=0;col<10;col++)
            {
                float tx=(col-4.5f)*.167f,ty=(row-1.5f)*.178f;
                Vector3 mid=new(tx,ty,0);
                var dye=ColorOf((row+col)%2==0?"3D8884":"92B5A8");
                var r=Vector3.right*.081f;
                var u=Vector3.up*.086f;
                tiles.Panel(mid-r-u,mid-r+u,mid+r+u,mid+r-u,dye);
                mid+=Vector3.back*.002f;
                tiles.Panel(mid-r*.88f,mid+u*.88f,mid+r*.88f,mid-u*.88f,ColorOf("F4D8A6"));
                tiles.Panel(mid-r*.42f,mid+u*.42f,mid+r*.42f,mid-u*.42f,ColorOf("296862"));
            }
            StreetMesh.Place(hall,tiles.Finish("Glazed diamonds"),new(-1.94f,1.206f,1.707f));
            var jar=Group(hall,"Compost crock",new(-3.036f,.844f,1.406f));
            Shape(jar,"Jar",PrimitiveType.Cylinder,new(0,.149f,0),new(.263f,.145f,.263f),"B65B3E");
            Shape(jar,"Glaze",PrimitiveType.Cylinder,new(0,.217f,0),new(.27f,.026f,.27f),"F1C779");
            Shape(jar,"Lid",PrimitiveType.Cylinder,new(0,.306f,0),new(.287f,.019f,.287f),paint);
            Box(jar,"Lid pull",0,.346f,0,.086f,.045f,.05f,wood);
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
            Box(hall,"Tap riser",-1.565f,.99f,1.647f,.041f,.291f,.041f,brass);
            Box(hall,"Tap spout",-1.565f,1.124f,1.559f,.041f,.04f,.208f,brass);
            Box(hall,"Aerator",-1.565f,1.088f,1.474f,.044f,.053f,.044f,brass);
            Box(hall,"Dining top",1.473f,.709f,.525f,.739f,.072f,1.079f,wood,true);
            Box(hall,"Woven runner",1.44f,.748f,.525f,.282f,.006f,1.075f,"C75E43");
            Box(hall,"Stool seat",.838f,.431f,.542f,.39f,.065f,.409f,paint,true);
            Box(hall,"Dining back",.663f,.64f,.542f,.05f,.424f,.388f,paint,true);
            Box(hall,"End chair",1.473f,.431f,-.282f,.383f,.065f,.382f,paint,true);
            Box(hall,"Back rest",1.473f,.64f,-.449f,.374f,.423f,.05f,paint,true);
            foreach(int side in new[]{-1,1})
            {
                float x=-2.39f+.118f*side;
                Shape(hall,"Hob ring",PrimitiveType.Cylinder,new(x,.862f,1.45f),new(.193f,.003f,.193f),"819492");
                Shape(hall,"Hob",PrimitiveType.Cylinder,new(x,.866f,1.45f),new(.161f,.003f,.161f),"263437");
                foreach(int end in new[]{-1,1})
                {
                    Box(hall,"Dining leg",1.473f+.292f*side,.337f,.525f+.452f*end,.072f,.674f,.072f,wood,true);
                    Box(hall,"Chair leg",1.473f+.147f*side,.2f,-.282f+.147f*end,.054f,.4f,.054f,wood,true);
                    Box(hall,"Stool leg",.838f+.15f*side,.2f,.542f+.149f*end,.056f,.4f,.056f,wood,true);
                }
                var at=new Vector3(1.478f,.76f,.524f+.305f*side);
                Shape(hall,"Plate",PrimitiveType.Cylinder,at,new(.243f,.009f,.243f),linen);
                Shape(hall,"Painted rim",PrimitiveType.Cylinder,at+Vector3.up*.01f,new(.212f,.002f,.212f),paint);
                Shape(hall,"Glaze",PrimitiveType.Cylinder,at+Vector3.up*.012f,new(.196f,.002f,.196f),linen);
            }
            Shape(hall,"Fruit bowl",PrimitiveType.Cylinder,new(1.466f,.786f,.525f),new(.298f,.037f,.247f),"B8643D");
            for(int i=-1;i<=1;i++)
                Ball(hall,"Fruit",new(1.473f+i*.087f,.852f,.53f+i*i*.016f),new(.093f,.092f,.091f),i==0?"99AB44":"E79437");
            var fixture=Group(hall,"Dining pendant",new(1.47f,2.29f,.527f));
            Box(fixture,"Flex",0,.253f,0,.018f,.403f,.018f,"344647");
            Shape(fixture,"Shade",PrimitiveType.Cylinder,Vector3.zero,new(.41f,.103f,.41f),paint);
            var lamp=Group(fixture,"Warm fill",Vector3.down*.19f).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.color=ColorOf("FFEDCE");
            lamp.intensity=.91f;
            lamp.range=4.45f;
            lamp.shadows=LightShadows.None;
            return lamp;
        }

        static Light Hall(Transform world)
        {
            var hall=Group(world,"Garden hall",Origin);
            const string oak="88583A", trim="F2DFC0", blue="326B68";
            Box(hall,"Upper deck",0,Rise-.075f,2.25f,7.95f,.15f,7.02f,trim,true);
            Box(hall,"Upper landing",2.883f,Rise-.075f,FlightZ,2.166f,.15f,1.54f,trim,true);
            float run=2*HalfRun, depth=run/Treads, step=Rise/Treads;
            for(int i=0;i<Treads;i++)
            {
                float x=-HalfRun+(i+.5f)*depth, y=step*(i+1);
                Box(hall,"Stair riser",x,(y-.034f)/2,FlightZ,depth,y-.034f,1.54f,trim);
                Box(hall,"Oak tread",x,y-.017f,FlightZ,depth,.034f,1.54f,"995E35");
                // Thin open spindles follow the same incline as the physical ramp.
                if(i%2==0)
                {
                    Box(hall,"Oak spindle",x,y+.398f,FlightZ-.637f,.036f,.815f,.036f,oak);
                    Box(hall,"Bronze ferrule",x,y+.112f,FlightZ-.637f,.046f,.044f,.046f,"C99959");
                }
                Box(hall,"Tread edge",x-depth/2,y-.016f,FlightZ,.015f,.026f,1.54f,"CF945A");
            }
            var ramp=Group(hall,"Stair slope",new(0,Rise/2,FlightZ));
            ramp.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(Rise,run)*Mathf.Rad2Deg);
            var floor=ramp.gameObject.AddComponent<BoxCollider>();
            floor.size=new Vector3(Mathf.Sqrt(run*run+Rise*Rise),.1f,1.54f);
            floor.center=Vector3.down*.05f;
            // Opposite ends open on opposite storeys. Guards prevent falling into the void.
            // The guard still spans the whole stairwell. Open the upper triangle
            // to the family room without changing navigation or the ramp collider.
            var barrier=Group(hall,"Stair guard",new(1.08f,Rise*.5f,-1.23f));
            barrier.gameObject.AddComponent<BoxCollider>().size=new(5.78f,Rise,.094f);
            Box(hall,"Stair wall",2.886f,Rise*.5f,-1.23f,2.164f,Rise,.094f,trim);
            Box(hall,"Oak rail",0,Rise/2+.895f,FlightZ+.722f,floor.size.x,.058f,.06f,oak)
                .localRotation=ramp.localRotation;
            for(int i=0;i<Treads;i++)
                Box(hall,"Spindle",-HalfRun+(i+.5f)*depth,(i+1)*step+.405f,FlightZ+.722f,.035f,.81f,.035f,oak);
            var guard=Group(hall,"Landing guard",new(-1.08f,Rise+.48f,-1.23f));
            guard.gameObject.AddComponent<BoxCollider>().size=new(5.78f,.96f,.093f);
            Box(guard,"Oak rail",0,.48f,0,5.78f,.065f,.106f,oak);
            for(int i=0;i<=24;i++)
                Box(guard,"Spindle",-2.87f+i*5.74f/24,0,0,.035f,.96f,.035f,"333B3C");
            Box(hall,"Handrail",0,Rise/2+.91f,FlightZ-.637f,floor.size.x,.065f,.06f,oak)
                .localRotation=ramp.localRotation;
            for(int i=-1;i<=1;i++)
                Box(hall,"Rail bracket",i*1.46f,Rise*(.5f+i*1.46f/run)+.884f,
                    FlightZ-.71f,.046f,.058f,.131f,blue);
            Box(hall,"Family settee",3.458f,.221f,.53f,.79f,.442f,1.86f,oak,true);
            Box(hall,"Settee back",3.788f,.666f,.53f,.15f,.51f,1.86f,"D3B995",true);
            for(int i=0;i<3;i++)
            {
                Box(hall,"Linen seat",3.386f,.463f,.53f+(i-1)*.599f,.64f,.071f,.589f,"F2E4CA");
                Cushion(hall,new(3.614f,.702f,.53f+(i-1)*.574f),new(.414f,.177f,.482f),i==1?trim:blue)
                    .localRotation=Quaternion.Euler(0,0,77);
            }
            Box(hall,"Entry rug",0,.004f,.64f,2.76f,.006f,1.66f,"3E7268");
            for(int i=-1;i<=1;i+=2)
            {
                Box(hall,"Woven edge",i*1.27f,.009f,.64f,.036f,.003f,1.65f,trim);
                Box(hall,"Door frame",i*.692f,1.19f,1.754f,.113f,2.38f,.098f,trim);
            }
            Box(hall,"Door crown",0,2.396f,1.79f,1.53f,.147f,.137f,trim);
            Box(hall,"Family shelf",.12f,1.27f,-1.15f,1.83f,.055f,.205f,oak);
            for(int i=0;i<3;i++)
            {
                Box(hall,"Photo frame",-.47f+.57f*i,1.54f,-1.174f,.46f,.485f,.053f,oak);
                Box(hall,"Landscape",-.47f+.57f*i,1.54f,-1.143f,.4f,.425f,.011f,i==1?blue:"94C8CC");
                Ball(hall,"Sun",new(-.53f+.57f*i,1.598f,-1.13f),new(.132f,.132f,.018f),"FFCC77");
            }
            var pendant=FamilyRoom(hall);
            BakeBlocks(hall,painted:true);
            return pendant;
        }

        static void MakeBed(Transform room,Vector3 position,float width,string cover,bool shared)
        {
            const string wood="875538",cream="FFEDDB";
            var bed=Group(room,shared?"Double bed":"Single bed",position);
            if(shared) bed.localRotation=Quaternion.Euler(0,-90,0);
            // One physical envelope inside the bedding. Open space below
            // the timber rails keeps the foot end light and the floor visible.
            var bounds=bed.gameObject.AddComponent<BoxCollider>();
            bounds.center=new(0,.294f,0);
            bounds.size=new(width,.588f,1.96f);
            foreach(int side in new[]{-1,1})
            {
                foreach(int end in new[]{-1,1})
                    Box(bed,"Oak leg",side*(width*.5f-.084f),.108f,end*.859f,.076f,.216f,.076f,wood);
                Box(bed,"Timber rail",side*(width*.5f-.033f),.244f,0,.06f,.126f,1.921f,wood);
            }
            Box(bed,"Slat support",0,.264f,0,width-.07f,.069f,1.90f,"61412D");
            Box(bed,"Foot rail",0,.246f,.945f,width,.13f,.058f,wood);
            Box(bed,"Oak headboard",0,.511f,-.969f,width,1.022f,.066f,wood,true);
            Box(bed,"Upholstery",0,.738f,-.912f,width-.12f,.428f,.054f,shared?"CCAA84":"986749");
            Box(bed,"Top rail",0,1.021f,-.97f,width+.013f,.044f,.087f,"B5784C");
            Cushion(bed,new(0,.40f,.01f),new(width-.012f,.222f,1.9f),cream);
            Box(bed,"Piped seam",0,.354f,.012f,width-.022f,.01f,1.876f,"D4B794");
            string sheet=shared?"F6E7CC":cover;
            Cushion(bed,new(0,.524f,.218f),new(width+.03f,.139f,1.49f),sheet);
            for(int row=0;row<3;row++)
                Box(bed,"Woven stripe",0,.616f,.578f+row*.049f,width+.015f,.007f,.021f,row==1?"A65739":"FFF0C8");
            Box(bed,"Turned sheet",0,.584f,-.367f,width+.014f,.03f,.225f,cream);
            Cushion(bed,new(0,.578f,-.261f),new(width+.024f,.071f,.099f),cream);
            Box(bed,"Runner",0,.594f,.704f,width+.041f,.038f,.464f,shared?cover:"DFC7A4");
            foreach(int sign in new[]{-1,1})
            {
                float x=sign*(width*.5f+.003f);
                Box(bed,"Duvet drape",x,.445f,.216f,.039f,.24f,1.456f,sheet);
                Box(bed,"Runner end",x+sign*.022f,.47f,.704f,.025f,.258f,.465f,shared?cover:"DFC7A4");
                for(int k=0;k<2;k++)
                    Box(bed,"Woven band",0,.615f,.7f+sign*(.167f+.023f*k),width+.037f,.005f,.009f,shared?"BEDDD0":"9B6247");
            }
            if(!shared && position.x < -2)
                for(int i=-3;i<=3;i++)
                    Box(bed,"Check",i*.128f,.614f,.704f,.026f,.002f,.46f,"BA856E");
            Box(bed,"Soft foot drape",0,.455f,.947f,width+.028f,.222f,.032f,sheet);
            for(int n=0;n<(shared?2:1);n++)
            {
                float x=shared?(n-.5f)*.707f:0;
                Cushion(bed,new(x,.647f,-.673f),new(.698f,.222f,.459f),cream)
                    .localRotation=Quaternion.Euler(29,0,0);
                if(shared)
                    Ball(bed,"Teal cushion",new(x*.72f,.686f,-.50f),new(.435f,.326f,.222f),n==0?cover:"266763")
                        .localRotation=Quaternion.Euler(-18,9*n-4,0);
            }
        }

        static void Study(Transform room,float x,int sign)
        {
            const string oak="AB734D",teal="287872";
            var desk=Group(room,"Study",new(x,0,4.115f));
            Box(desk,"Desk",0,.75f,0,.838f,.084f,.55f,oak,true);
            foreach(int s in new[]{-1,1})
            {
                Box(desk,"Desk trestle",s*.354f,.353f,0,.06f,.706f,.49f,oak,true);
                Box(desk,"Chair leg",s*.163f,.21f,-.587f,.044f,.42f,.31f,oak);
            }
            Box(desk,"Chair seat",0,.426f,-.587f,.42f,.063f,.402f,teal,true);
            Box(desk,"Chair back",0,.634f,-.765f,.411f,.425f,.058f,teal,true);
            for(int j=0;j<3;j++) Box(desk,"School book",sign*(.301f-.061f*j),.923f,.107f,.056f,.26f,.171f,j==0?teal:"ECA84E");
            if(sign<0)
            {
                // Omar left the empty packet on the open sketchbook.
                var note=Group(desk,"Omar's envelope",new(.060f,.824f,-.076f));
                note.localRotation=Quaternion.Euler(0,-8,0);
                Box(note,"Paper",0,.005f,0,.207f,.010f,.146f,"E7B762");
                Box(note,"Flap",0,.011f,.029f,.205f,.003f,.083f,"F5D48E");
                Ball(note,"Leaf seal",new(0,.014f,0),new(.058f,.005f,.031f),"477E49")
                    .localRotation=Quaternion.Euler(0,-34,0);
                Box(note,"Stem",-.021f,.016f,-.014f,.037f,.002f,.004f,"34675F")
                    .localRotation=Quaternion.Euler(0,-34,0);
                Shape(desk,"Lamp foot",PrimitiveType.Cylinder,new(.303f,.802f,.081f),new(.122f,.01f,.122f),oak);
                Ball(desk,"Clay base",new(.303f,.866f,.081f),new(.133f,.134f,.133f),"B66945");
                Box(desk,"Lamp stem",.303f,.957f,.081f,.019f,.094f,.019f,"B38C49");
                Shape(desk,"Lamp shade",PrimitiveType.Cylinder,new(.303f,1.052f,.081f),new(.202f,.067f,.202f),"FFDF9C");
            }
            Box(desk,"Sketchbook",-sign*.060f,.808f,-.076f,.342f,.032f,.241f,sign<0?"F3E1B4":"BBD9E9");
        }

        // Single surface for the woven diamonds. Adjacent bands share an
        // edge so the pattern needs neither decals nor stacked transparent rugs.
        static void Runner(Transform room)
        {
            var weave=new StreetMesh();
            Color32 rust=ColorOf("A0533F"), flax=ColorOf("E3C69D"), green=ColorOf("356960");
            for(int row=0;row<3;row++)
            {
                float z=(row-1)*.574f;
                Vector3 Point(int i,float radius)=>new(
                    i==1?radius:i==3?-radius:0,0,z+(i==0?radius:i==2?-radius:0));
                for(int i=0;i<4;i++)
                {
                    int j=(i+1)%4;
                    weave.Triangle(new(0,0,z),Point(i,.065f),Point(j,.065f),green);
                    void Band(float outer,float inner,Color32 dye)=>
                        weave.Panel(Point(i,outer),Point(j,outer),Point(j,inner),Point(i,inner),dye);
                    Band(.109f,.065f,flax);
                    Band(.187f,.109f,rust);
                    Band(.208f,.187f,green);
                    Band(.248f,.208f,flax);
                }
            }
            foreach(int side in new[]{-1,1})
            {
                float x=side*.428f;
                foreach(int edge in new[]{-1,1})
                {
                    float u=x+edge*.042f;
                    weave.Panel(new(u-.009f,0,-.91f),new(u-.009f,0,.91f),new(u+.009f,0,.91f),new(u+.009f,0,-.91f),flax);
                }
                for(int i=-10;i<=10;i++)
                {
                    float z=i*.085f;
                    weave.Panel(new(x-.03f,0,z-.02f),new(x-.03f,0,z+.02f),new(x+.03f,0,z+.02f),new(x+.03f,0,z-.02f),green);
                }
            }
            Box(room,"Kilim",-1.98f,.009f,1.86f,1.02f,.006f,1.94f,"934535");
            StreetMesh.Place(room,weave.Finish("Brothers' runner"),new(-1.98f,.014f,1.86f));
        }

        public sealed class HouseCues
        {
            float nextDrop;
            readonly Transform world;
            readonly Light hallLight;
            readonly Renderer diffuser;
            readonly Transform rocker;
            Transform leakRoot,bead,ripple,maintenance;
            bool switchedOff;
            Mesh packingMesh,rippleMesh,mealMesh;
            Transform servings;
            int mealState=-1;

            public void Release()
            {
                if(mealMesh) Object.Destroy(mealMesh);
                if(rippleMesh) Object.Destroy(rippleMesh);
                if(packingMesh) Object.Destroy(packingMesh);
                if(signMesh) Object.Destroy(signMesh);
            }

            Transform carrier;
            int packingRevision=-1;
            Transform invitation;
            Mesh signMesh;
            int signState=-1;
            bool packingArabic;

            public HouseCues(Transform root,Light pendant)
            {
                world=root;
                // Keep these moving parts outside the baked geometry. The light
                // belongs to the existing pendant, never to a second fixture.
                hallLight=pendant;
                diffuser=Shape(pendant.transform.parent,"Diffuser",PrimitiveType.Cylinder,
                    Vector3.down*.105f,new(.377f,.006f,.377f),"FFE6AD").GetComponent<Renderer>();
                var plate=Group(world,"Lounge switch",Origin+new Vector3(2.50f,1.10f,-1.169f));
                Box(plate,"Rocker surround",0,0,0,.162f,.212f,.03f,"EEE2C7");
                rocker=Box(plate,"Rocker",0,0,.027f,.096f,.138f,.044f,"28655E");
                Box(plate,"Switch mark",0,.085f,.017f,.043f,.009f,.005f,"BD893C");
                SetHouseLight(false);
            }

            void SetHouseLight(bool off)
            {
                switchedOff=off;
                hallLight.enabled=!off;
                rocker.localRotation=Quaternion.Euler(off?14:-14,0,0);
                diffuser.sharedMaterial=Paint(off?"857E73":"FFE6AD");
            }

            void FitLeak()
            {
                leakRoot=Group(world,"Kitchen leak",Origin);
                bead=Ball(leakRoot,"Water bead",Vector3.zero,Vector3.one*.03f,"7DE9FA");
                var mesh=new StreetMesh();
                Color32 tint=ColorOf("AFF5FF");
                Vector3 Rim(int i)
                {
                    float angle=i*Mathf.PI/10;
                    return new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                }
                for(int i=0;i<20;i++)
                {
                    Vector3 a=Rim(i),b=Rim(i+1);
                    mesh.Panel(a*.81f,b*.81f,b,a,tint);
                }
                rippleMesh=mesh.Finish("Basin ripple");
                ripple=StreetMesh.Place(leakRoot,rippleMesh,new(-1.565f,.875f,1.474f));

                // Pin a work order to the timber jamb, away from the wet area.
                maintenance=Group(leakRoot,"Reported to adult",new(-1.93f,1.39f,1.735f));
                Box(maintenance,"Clip",0,.081f,.026f,.022f,.025f,.027f,"285551");
                Box(maintenance,"Service tag",0,0,0,.175f,.214f,.026f,"EBAE44");
                Ball(maintenance,"Pin",new(0,.081f,-.016f),Vector3.one*.019f,"285551");
                var tool=Group(maintenance,"Spanner",new(0,-.012f,-.018f));
                tool.localRotation=Quaternion.Euler(0,0,-35);
                Box(tool,"Shaft",0,-.012f,0,.024f,.124f,.011f,"285551");
                Box(tool,"Jaw",0,.042f,0,.074f,.018f,.011f,"285551");
                foreach(int side in new[]{-1,1})
                    Box(tool,"Prong",side*.028f,.063f,0,.018f,.024f,.011f,"285551");
            }

            // A canvas insert fits Hamza's existing bag. The alternative is
            // a rigid borrowed case. All geometry is local to the same shelf.
            // Coordinates are local to the hall. The two glazed dishes are
            // baked into the table. Only the late guest needs another saucer.
            static void ServeTable(StreetMesh mesh,CornerProject model)
            {
                void Disc(float x,float y,float z,float radius,float thickness,string tint)
                {
                    Color32 top=ColorOf(tint);
                    Vector3 Rim(int i,float h)
                    {
                        float a=i*(Mathf.PI/6);
                        return new(x+radius*Mathf.Cos(a),h,z+radius*Mathf.Sin(a));
                    }
                    float high=y+thickness;
                    for(int i=0;i<12;i++)
                    {
                        var a=Rim(i,high);
                        var b=Rim(i+1,high);
                        mesh.Triangle(new(x,high,z),b,a,top);
                        mesh.Panel(Rim(i,y),a,b,Rim(i+1,y),top);
                    }
                }
                for(int i=0;i<model.Guests;i++)
                {
                    float x=i==2?1.202f:1.478f;
                    float z=i==2?.524f:.524f+(2*i-1)*.305f;
                    float y=.774f;
                    if(i==2)
                    {
                        Disc(x,.745f,z,.087f,.015f,"F1E7D1");
                        Disc(x,.760f,z,.079f,.003f,"28716C");
                        y=.763f;
                    }
                    if((model.Served&(1<<i))==0) continue;
                    Disc(x,y,z,.074f,.019f,"D99953");
                    Disc(x-.022f,y+.019f,z,.031f,.009f,"C54A35");
                    Disc(x+.031f,y+.019f,z+.015f,.022f,.012f,"618644");
                    Disc(x+.021f,y+.019f,z-.027f,.019f,.012f,"86A849");
                }
                // Keep edible leftovers separate from the peel. The brown
                // layer represents dry leaves, never finished compost.
                if(model.Phase<1) return;
                mesh.Board(1.704f,.765f,.219f,.166f,.04f,.196f,"DBE8D8");
                Disc(1.704f,.785f,.219f,.065f,.018f,"D99953");
                if(model.Phase>=2) mesh.Board(1.704f,.81f,.219f,.17f,.014f,.20f,"29746A");
                mesh.Board(1.704f,.751f,.829f,.16f,.012f,.182f,"916041");
                for(int i=-1;i<=1;i++)
                    mesh.Board(1.704f+.034f*i,model.Phase<3?.753f:.765f,model.Phase<3?.526f+i*i*.017f:.813f+i*i*.017f,
                        .029f,.016f,.063f,"EB8C29");
                if(model.CompostStarted)
                    for(int i=-1;i<=1;i++)
                        mesh.Board(1.704f,.776f,.825f+i*.035f,.102f,.006f,.024f,i==0?"BC863B":"E0B65D");
            }

            void SyncMeal(CornerProject project)
            {
                if(project.Number!=3)
                {
                    if(servings && servings.gameObject.activeSelf) servings.gameObject.SetActive(false);
                    return;
                }
                if(project.Served==0 && !servings) return;
                if(!servings)
                {
                    mealMesh=new Mesh { name="Family portions" };
                    servings=StreetMesh.Place(world,mealMesh,Origin);
                }
                if(!servings.gameObject.activeSelf) servings.gameObject.SetActive(true);
                int state=project.Served | (project.Phase<<3) | (project.CompostStarted?32:0);
                if(mealState==state) return;
                var mesh=new StreetMesh();
                ServeTable(mesh,project);
                mesh.WriteTo(mealMesh);
                mealState=state;
            }

            static void PackTray(StreetMesh mesh,CornerProject model,bool arabic)
            {
                const string teal="276662", gold="E8AD4C", paper="FFE7B8";
                string shell=model.Borrowed?teal:"975332";
                mesh.Board(0,.006f,0,.284f,.012f,.138f,shell);
                for(int i=0;i<4;i++)
                    mesh.Board((i-1.5f)*.09f,.043f,0,.009f,.062f,.118f,shell);
                foreach(int sign in new[]{-1,1})
                {
                    mesh.Board(0,.043f,sign*.064f,.28f,.062f,.01f,shell);
                    mesh.Board(0,.07f,sign*.069f,.28f,.008f,.004f,gold);
                    if(model.Borrowed)
                    {
                        mesh.Board(sign*.136f,.096f,0,.009f,.044f,.112f,teal);
                        mesh.Board(sign*.136f,.123f,0,.011f,.01f,.144f,gold);
                    }
                    else mesh.Board(sign*.096f,.039f,-.072f,.025f,.076f,.006f,"66351E");
                }
                for(int i=0;i<3;i++)
                {
                    int item=model.AtSlot(i);
                    if(item<0) continue;
                    float x=(arabic?1-i:i-1)*.09f;
                    // Slotted inserts hold the thin items upright. The bottle
                    // stands on its own base in the full-width compartment.
                    if(item!=2)
                    {
                        foreach(int sign in new[]{-1,1})
                        {
                            mesh.Board(x,.048f,sign*.013f,.08f,.072f,.01f,shell);
                            if(item!=0) mesh.Board(x+sign*.024f,.048f,0,.032f,.072f,.016f,shell);
                        }
                    }
                    if(item==0)
                    {
                        mesh.Board(x,.08f,0,.075f,.136f,.014f,paper);
                        mesh.Triangle(new(x-.037f,.148f,-.0075f),new(x+.037f,.148f,-.0075f),
                            new(x,.111f,-.0075f),ColorOf("D49958"));
                        mesh.Board(x,.11f,-.008f,.016f,.016f,.002f,teal);
                    }
                    else if(item==2)
                    {
                        // Twelve-sided reusable bottle with integral shoulders.
                        Vector3 Rim(int k,float y,float r)
                        {
                            float a=k*Mathf.PI/6;
                            return new(x+r*Mathf.Cos(a),y,r*Mathf.Sin(a));
                        }
                        void Band(float y,float r,float top,float end,string tint)
                        {
                            Color32 c=ColorOf(tint);
                            for(int j=0;j<12;j++)
                                mesh.Panel(Rim(j,y,r),Rim(j,top,end),Rim(j+1,top,end),Rim(j+1,y,r),c);
                        }
                        Band(.012f,.033f,.11f,.033f,"398BB4");
                        Band(.11f,.033f,.136f,.033f,paper);
                        Band(.136f,.033f,.173f,.033f,"398BB4");
                        Band(.173f,.033f,.194f,.018f,"398BB4");
                        Band(.194f,.018f,.214f,.018f,teal);
                        for(int j=0;j<12;j++)
                            mesh.Triangle(new(x,.214f,0),Rim(j+1,.214f,.018f),Rim(j,.214f,.018f),ColorOf(teal));
                    }
                    else
                    {
                        mesh.Board(x,.089f,0,.015f,.154f,.015f,item==1?gold:"DC6452");
                        mesh.Board(x,.171f,0,.016f,.01f,.016f,paper);
                        mesh.Board(x,.183f,0,.015f,.014f,.015f,"DC856B");
                    }
                }
            }

            // One movable copy. The rear clamp meets either the solid wall or
            // the window mullion. Simulate the reading aid only on the board.
            void SyncInvitation(CornerProject project)
            {
                if(project.Number<7) return;
                int state=(project.SignAtWindow?1:0)|(project.Readable?2:0)|(project.Lamp?4:0);
                if(state==signState) return;
                signState=state;
                if(!invitation)
                {
                    signMesh=new Mesh { name="Meeting invitation" };
                    invitation=StreetMesh.Place(world,signMesh,Origin);
                }
                bool window=project.SignAtWindow;
                invitation.localPosition=Origin+new Vector3(-3.85f,1.405f,window?1.046f:-.87f);
                var board=new StreetMesh();
                float depth=window?.052f:.101f;
                board.Board(-depth*.5f,0,0,depth,.235f,.034f,"815133");
                board.Board(0,0,0,.034f,.366f,.514f,"266A65");
                board.Board(.019f,0,0,.008f,.312f,.462f,project.Readable?"FFEDC5":"34484B");
                if(project.Readable)
                {
                    board.Board(.025f,0,-.056f,.008f,.054f,.218f,"224A45");
                    board.Triangle(new(.029f,-.104f,.048f),new(.029f,.104f,.048f),
                        new(.029f,0,.174f),ColorOf("224A45"));
                }
                if(project.Lamp)
                {
                    board.Board(.04f,.174f,0,.08f,.024f,.297f,"A07746");
                    board.Board(.061f,.158f,0,.036f,.009f,.274f,"FFDC76");
                }
                board.WriteTo(signMesh);
            }

            void SyncTray(CornerProject project,bool arabic)
            {
                if(packingRevision==project.Revision && packingArabic==arabic) return;
                packingArabic=arabic;
                packingRevision=project.Revision;
                bool selected=project.Number==6 && project.Phase>0;
                if(!selected)
                {
                    if(carrier && carrier.gameObject.activeSelf) carrier.gameObject.SetActive(false);
                    return;
                }
                if(!carrier)
                {
                    packingMesh=new Mesh { name="Packing tray" };
                    carrier=StreetMesh.Place(world,packingMesh,Origin+new Vector3(-.94f,.844f,1.63f));
                }
                var mesh=new StreetMesh();
                PackTray(mesh,project,arabic);
                mesh.WriteTo(packingMesh);
            }

            public void Sync(CornerProject project,Vector3 observer,bool playing,bool arabic,AudioSource audio,AudioClip pour)
            {
                SyncMeal(project);
                SyncTray(project,arabic);
                SyncInvitation(project);
                if(switchedOff!=project.LightOff) SetHouseLight(project.LightOff);
                if(!project.Dripping) return;
                Vector3 tap=new(-1.565f,1.0465f,1.474f);
                float distance=Vector3.Distance(observer,Origin+tap);
                bool near=distance<6 && playing;
                if(!near)
                {
                    if(leakRoot && leakRoot.gameObject.activeSelf) leakRoot.gameObject.SetActive(false);
                    return;
                }
                if(!leakRoot) FitLeak();
                if(!leakRoot.gameObject.activeSelf) leakRoot.gameObject.SetActive(true);
                if(maintenance.gameObject.activeSelf!=project.Reported) maintenance.gameObject.SetActive(project.Reported);
                float now=Time.unscaledTime;
                float phase=Mathf.Repeat(now,CornerProject.DripPeriod);
                var frame=CornerProject.DripAt(phase);
                bool falling=phase<CornerProject.FallTime;
                if(bead.gameObject.activeSelf!=falling) bead.gameObject.SetActive(falling);
                if(falling) bead.localPosition=new Vector3(tap.x,frame.height,tap.z);
                bool spreading=frame.radius>0;
                if(ripple.gameObject.activeSelf!=spreading) ripple.gameObject.SetActive(spreading);
                if(spreading) ripple.localScale=Vector3.one*frame.radius;
                if(spreading && phase<CornerProject.FallTime+.13f && now>=nextDrop && pour && audio)
                {
                    nextDrop=now+CornerProject.DripPeriod*.9f;
                    audio.PlayOneShot(pour,.17f/(1+distance));
                }
            }
        }

        public static Transform Furnish(Transform world,out HouseCues cues)
        {
            cues=new HouseCues(world,Hall(world));
            var room=Group(world,"Hamza's room",Upstairs);
            const string wood="875538", teal="287872", cream="FFEBC4";
            // A single wood surface replaces nearly coplanar plank and rug layers.
            Box(room,"Oak plank",0,.003f,1.65f,7.90f,.006f,5.81f,"DFB17B");
            Box(room,"Bedroom partition",0,1.382f,2.47f,.116f,2.764f,4.16f,cream,true,true);
            foreach(int side in new[]{-1,1})
            {
                // Narrow painted dado edge stays flush to the partition.
                // Decorative only; the existing wall still owns collision.
                Box(room,"Upper skirting",side*.067f,.084f,2.47f,.018f,.168f,4.16f,"D2B797");
                Box(room,"Upper skirting",side*.078f,.176f,2.47f,.016f,.025f,4.16f,"E2CBB0");
                float x=1.98f*side;
                var bay=Group(room,side<0?"Brothers":"Grandparents",new(x,0,0));
                foreach(int j in new[]{-1,1})
                {
                    float dx=j*1.261f;
                    Box(bay,"Entry jamb",dx,1.38f,.426f,1.392f,2.76f,.115f,cream,true,true);
                    Box(bay,"Door trim",j*.587f,1.094f,.355f,.063f,2.188f,.045f,wood);
                    // Real open garden windows with a safety bar and invisible glass collider.
                    Box(bay,"Apron",dx,.436f,4.545f,1.392f,.872f,.148f,cream,true);
                    Box(bay,"Sill",dx,.895f,4.545f,1.39f,.055f,.223f,wood);
                    var pane=Group(bay,"Fixed glass",new(dx,1.526f,4.545f));
                    pane.gameObject.AddComponent<BoxCollider>().size=new(1.392f,1.24f,.053f);
                    var shutter=Group(bay,"Open shutters",new(dx+j*.638f,1.526f,4.655f));
                    shutter.localRotation=Quaternion.Euler(0,j*23,0);
                    Box(shutter,"Shutter frame",0,0,0,.28f,1.29f,.059f,"22615D");
                    for(int slat=-5;slat<=5;slat++)
                        Box(shutter,"Louvre",0,.105f*slat,.034f,.234f,.092f,.043f,"4E9988")
                            .localRotation=Quaternion.Euler(-19,0,0);
                    Box(bay,"Sash",dx,1.526f,4.545f,.041f,1.24f,.06f,teal);
                    Box(bay,"Transom",dx,1.84f,4.545f,1.39f,.038f,.06f,teal);
                    Box(bay,"Door stile",j*.579f,1.08f,4.545f,.07f,2.16f,.15f,teal,true);
                    Box(bay,"Open balcony door",j*.96f,1.067f,4.655f,.787f,.064f,.047f,wood);
                    Box(bay,"Door runner",j*.617f,1.066f,4.655f,.045f,2.10f,.047f,teal);
                    Box(bay,"Balcony pull",j*.66f,.978f,4.616f,.025f,.225f,.034f,"E3B25D");
                    // Short gathered panels stop above the desks and sill.
                    // Keep both the clear opening and handle accessible.
                    Box(bay,"Curtain bracket",j*1.69f,2.268f,4.413f,.048f,.052f,.168f,wood);
                    for(int fold=0;fold<6;fold++)
                    {
                        bool front=fold%2==0;
                        string fabric=side<0?(front?"44877E":"326B68"):(front?"E9AD62":"CA8043");
                        Box(bay,"Linen fold",j*(1.338f+.073f*fold),1.59f,front?4.322f:4.357f,
                            .086f,1.314f,.048f,fabric);
                    }
                    Box(bay,"Sliding track",0,2.18f,j<0?.426f:4.545f,3.935f,.06f,.17f,wood);
                    Box(bay,"Lintel",0,2.48f,j<0?.426f:4.545f,3.935f,.56f,.14f,cream,true,true);
                    if(side<0) Study(bay,j*DeskOffset,j);
                    else
                    {
                        var table=Group(room,"Bedside pair",new(2.925f,0,2.48f));
                        table.localRotation=Quaternion.Euler(0,-90,0);
                        dx=j*1.025f;
                        Box(table,"Nightstand",dx,.336f,-.728f,.266f,.522f,.439f,wood,true);
                        Box(table,"Table top",dx,.605f,-.728f,.278f,.034f,.464f,"B78052");
                        Box(table,"Table foot",dx,.041f,-.728f,.246f,.082f,.37f,wood);
                        Box(table,"Drawer",dx,.419f,-.50f,.233f,.18f,.028f,"D59963");
                        Ball(table,"Brass pull",new(dx,.42f,-.47f),new(.064f,.064f,.047f),"E8C479");
                        Shape(table,"Lamp shade",PrimitiveType.Cylinder,new(dx,.873f,-.728f),new(.244f,.10f,.244f),cream);
                        Shape(table,"Lamp foot",PrimitiveType.Cylinder,new(dx,.635f,-.728f),new(.149f,.013f,.149f),teal);
                        Box(table,"Lamp stem",dx,.722f,-.728f,.049f,.152f,.049f,teal);
                    }
                }
                // Sliding fronts open into the aisle, away from the headboards.
                var cabinet=Group(room,"Storage",side<0?new(-3.70f,0,2.92f):new(.756f,0,.728f));
                if(side<0) cabinet.localRotation=Quaternion.Euler(0,90,0);
                Box(cabinet,"Wardrobe",0,1.01f,0,.714f,2.02f,.446f,wood,true);
                foreach(int j in new[]{-1,1})
                {
                    Box(cabinet,"Door panel",.177f*j,1.04f,.235f,.346f,1.86f,.027f,"B88052");
                    Box(cabinet,"Pull",.047f*j,1.11f,.266f,.024f,.22f,.034f,cream);
                }
                Box(bay,"Balcony fascia",0,-.105f,5.726f,3.96f,.209f,.123f,cream);
                var rail=Group(bay,"Balcony",new(0,.553f,5.664f));
                rail.gameObject.AddComponent<BoxCollider>().size=new(3.96f,1.106f,.092f);
                Box(rail,"Oak rail",0,.542f,0,3.96f,.072f,.093f,wood);
                for(int j=-15;j<=15;j++) Box(rail,"Baluster",j*.13f,0,0,.037f,1.09f,.037f,wood);
                Box(rail,"Painted rail",0,-.391f,0,3.935f,.062f,.063f,teal);
                for(int j=-3;j<=3;j++)
                    Box(rail,"Copper diamond",j*.52f,-.02f,.022f,.148f,.148f,.029f,"CE9456")
                        .localRotation=Quaternion.Euler(0,0,45);
                // Cantilevered timber shade anchored to the porch roof edge.
                // The soffit is at 2.768 m. The ledger bears on the roof,
                // above the curtain pole and behind the outer edge.
                Box(bay,"Cedar beam",0,2.7605f,4.573f,3.67f,.015f,.094f,wood);
                Box(bay,"Cedar beam",0,2.564f,5.545f,3.67f,.126f,.105f,wood);
                for(int joist=-4;joist<=4;joist++)
                    Box(bay,"Overhead trellis",joist*.426f,2.69f,5.13f,.085f,.126f,1.138f,wood);
                Box(bay,"Curtain pole",0,2.258f,4.339f,3.72f,.041f,.045f,wood);
                // The underside of the shell is 2.768 m above the upper deck.
                Box(bay,"Ceiling plate",0,2.746f,2.45f,.217f,.048f,.217f,wood);
                Box(bay,"Pendant stem",0,2.655f,2.45f,.025f,.15f,.025f,wood);
                Shape(bay,"Lamp",PrimitiveType.Cylinder,new(0,2.495f,2.45f),new(.42f,.096f,.42f),"FFE6AD");
            }
            for(int i=-1;i<=1;i++)
            {
                var end=Group(room,"Balcony return",new(i*3.916f,.55f,5.106f));
                end.gameObject.AddComponent<BoxCollider>().size=new(.095f,1.10f,1.16f);
                Box(end,"Return",0,.54f,0,.085f,.074f,1.16f,wood);
                for(int j=-4;j<=4;j++) Box(end,"Spindle",0,0,j*.124f,.037f,1.09f,.037f,wood);
            }
            var hanging=Boulevard.Put(room,"Kilim");
            hanging.localPosition=new(-.058f,1.63f,2.44f);
            hanging.localRotation=Quaternion.Euler(0,-90,0);
            Runner(room);
            MakeBed(room,Bed-Upstairs,.91f,"A0504B",false);
            MakeBed(room,new(-1.98f+BedOffset,0,1.505f),.91f,"657989",false);
            MakeBed(room,new(2.925f,0,2.48f),1.49f,"39887F",true);
            Box(room,"Picture frame",0,1.65f,-2.772f,1.53f,1.04f,.07f,wood);
            Box(room,"Nile sky",0,1.65f,-2.727f,1.39f,.90f,.026f,"89CBD9");
            Box(room,"Nile",0,1.328f,-2.702f,1.39f,.25f,.026f,teal);
            Ball(room,"Setting sun",new(.31f,1.78f,-2.682f),new(.38f,.38f,.04f),"FFB348");
            Box(room,"Sail",-.22f,1.66f,-2.672f,.21f,.35f,.03f,cream).localRotation=Quaternion.Euler(0,0,-21);
            Box(room,"Felucca",-.21f,1.46f,-2.656f,.49f,.071f,.03f,wood);
            // Flush-mounted miniature landscape on the solid east wall.
            var print=Group(room,"River at dusk",new(3.927f,1.67f,2.48f));
            print.localRotation=Quaternion.Euler(0,-90,0);
            Box(print,"Framed print",0,0,0,1.31f,.734f,.041f,wood);
            Box(print,"Mount",0,0,.022f,1.246f,.671f,.009f,cream);
            Box(print,"Sky",0,0,.03f,1.14f,.57f,.01f,"8BBFBF");
            Box(print,"Distant palms",0,-.083f,.038f,1.14f,.085f,.01f,"7D9B67");
            Box(print,"River",0,-.193f,.045f,1.14f,.18f,.009f,"327678");
            Ball(print,"Sun",new(-.31f,.111f,.04f),new(.192f,.192f,.012f),"F8B965");
            Box(print,"Light on water",-.31f,-.192f,.055f,.209f,.012f,.009f,"F8D19E");
            Box(room,"Woven bedside mat",2.58f,.012f,2.48f,2.65f,.012f,2.44f,"DCC4A0");
            foreach(int side in new[]{-1,1})
            {
                Box(room,"Border stripe",2.58f,.020f,2.48f+side*1.124f,2.51f,.004f,.031f,teal);
                Box(room,"Border return",2.58f+side*1.2395f,.020f,2.48f,.031f,.004f,2.217f,teal);
            }
            var windows=Group(world,"Front room windows",Origin);
            foreach(int side in new[]{-1,1})
            {
                float x=side*3.935f;
                Box(windows,"Side frame",x+side*.016f,1.605f,1.046f,.019f,1.381f,1.07f,cream);
                Box(windows,"Side light",x,1.605f,1.046f,.033f,1.282f,.976f,"A4CCCD");
                Box(windows,"Side sash",x-side*.023f,1.605f,1.046f,.026f,1.291f,.048f,cream);
                Box(windows,"Side sash",x-side*.027f,1.809f,1.046f,.026f,.047f,.991f,cream);
            }
            var floor=windows;
            foreach(int side in new[]{-1,1})
            {
                float x=side*2.56f;
                // Back the recessed frame without obstructing the open door.
                Box(floor,"Window backing",x,1.61f,1.902f,1.13f,1.56f,.168f,cream);
                foreach(int edge in new[]{-1,1})
                    Box(floor,"Pelmet return",x+edge*.52f,2.435f,1.836f,.064f,.063f,.304f,wood);
                Box(floor,"Window lining",x,1.61f,1.796f,1.32f,1.56f,.045f,cream);
                Box(floor,"Sunlit glass",x,1.61f,1.761f,1.20f,1.45f,.026f,"A4CCCD");
                Box(floor,"Window bar",x,1.61f,1.742f,.046f,1.47f,.024f,cream);
                Box(floor,"Window bar",x,1.90f,1.741f,1.21f,.047f,.025f,cream);
                if(side<0)
                {
                    Box(floor,"Rolled blind",x,2.417f,1.684f,1.435f,.132f,.094f,teal);
                    Box(floor,"Blind binding",x,2.353f,1.663f,1.438f,.032f,.104f,wood);
                    continue;
                }
                Box(floor,"Sill",x,.804f,1.679f,1.41f,.095f,.246f,wood);
                Box(floor,"Curtain rail",x,2.453f,1.686f,1.607f,.042f,.044f,wood);
                for(int j=0;j<6;j++)
                    Box(floor,"Pleat",x+side*(.33f+j*.062f),1.69f,1.669f-.025f*(j%2),.081f,1.51f,.06f,j%2==0?"D69253":"F4BF77");
            }
            var lamp=Group(room,"Warm reading light",new(-1.42f,2.41f,2.45f)).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.range=4.1f;
            lamp.intensity=1.03f;
            lamp.color=ColorOf("FFE1BA");
            lamp.shadows=LightShadows.None;
            BakeBlocks(windows,painted:true);
            BakeBlocks(room,painted:true);
            // A pocket door avoids a swing through a waiting player. It slides
            // on the inside face of the front wall, clear of the arch.
            var door=Group(world,"Sliding cedar door",Origin+Vector3.forward*DoorTrack);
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
