using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    static class StreetDetails
    {
        const string Trim="EFDFC3", Iron="274644";
        public static void Facade(Transform house,float height,int variant,bool home)
        {
            foreach(int side in new[]{-1,1})
            {
                Box(house,"Pilaster",side*2.48f,home?1.14f:height*.5f,2.048f,.245f,home?2.28f:height,.125f,Trim);
                if(!home) Box(house,"Raised door panel",side*.225f,1.05f,2.106f,.35f,1.42f,.045f,"275952");
                Box(house,"Door surround",side*.58f,1.05f,2.085f,.112f,2.1f,.14f,Trim);
                Box(house,"Stone base",side*1.615f,.18f,2.04f,1.97f,.36f,.13f,"C0A384");
                Box(house,home?"Villa parapet":"Roof parapet",side*2.56f,height+.22f,home?.8625f:0,.15f,.40f,home?6.755f:4,Trim);
            }
            Box(house,"Lintel",0,2.08f,2.1f,1.35f,.14f,.22f,Trim);
            Box(house,home?"Villa parapet":"Roof parapet",0,height+.21f,home?4.16f:1.92f,5.15f,.34f,.14f,Trim);
            Box(house,"Roof lip",0,height+.41f,home?4.16f:1.92f,5.25f,.07f,.21f,"D7C29E");
            if(!home) Ball(house,"Door knob",new Vector3(.32f,1.06f,2.156f),Vector3.one*.086f,"D7A65B");
            Box(house,"Street number",-.796f,1.54f,2.045f,.255f,.225f,.095f,"30777A");
            Box(house,"Lantern bracket",.77f,1.93f,2.16f,.035f,.05f,.32f,Iron);
            Box(house,"Frosted lantern",.77f,1.78f,2.27f,.15f,.235f,.15f,"FFE6AD");
            for(int j=0;j<2;j++)
                Box(house,"Lantern frame",.77f,1.66f+j*.24f,2.27f,.19f,.035f,.19f,Iron);
            if(home)
            {
                var tanks=Boulevard.Put(house,"VillaRoof");
                tanks.localScale=new Vector3(1f/house.localScale.x,1f/house.localScale.y,1f/house.localScale.z);
                tanks.localPosition=Vector3.up*(height+.11f);
            }
            else if(variant%3==0)
            {
                Shape(house,"Roof cistern",PrimitiveType.Cylinder,new Vector3(1.21f,height+.61f,-.36f),
                    new Vector3(1.05f,.56f,1.05f),"54777B");
                for(int j=0;j<3;j++) Shape(house,"Cistern band",PrimitiveType.Cylinder,
                    new Vector3(1.21f,height+.34f+j*.36f,-.36f),new Vector3(1.095f,.023f,1.095f),Iron);
            }
        }

        public static void SideWindows(Transform house,int floors,string shutter)
        {
            for (int side=-1;side<=1;side+=2)
            {
                var facade=Group(house,"Side elevation",new Vector3(2.65f*side,0,0));
                facade.localRotation=Quaternion.Euler(0,90*side,0);
                for (int f=0;f<floors;f++)
                {
                    float y=f*2.45f+1.38f;
                    for (int j=-1;j<=1;j+=2)
                    {
                        float x=j*.96f;
                        Box(facade,"Side frame",x,y,.035f,.97f,1.17f,.09f,Trim);
                        Box(facade,"Glazing",x,y,.092f,.84f,1.04f,.045f,"274856");
                        Box(facade,"Side sash",x,y,.135f,.042f,1.05f,.035f,Trim);
                        Box(facade,"Shutter",x+j*.58f,y,.081f,.26f,1.09f,.095f,shutter);
                        if(Mathf.Abs(house.localPosition.x)<10)
                        {
                            // Recessed upper pane, operable louvres and a drip moulding.
                            Box(facade,"Skylight",x,y+.323f,.118f,.81f,.351f,.016f,"4B7278");
                            Box(facade,"Crossbar",x,y+.14f,.137f,.87f,.047f,.042f,Trim);
                            Box(facade,"Hood",x,y+.631f,.082f,1.116f,.096f,.232f,"EAD5B7");
                            for(int l=0;l<6;l++)
                                Box(facade,"Shutter slat",x+j*.58f,y-.44f+.176f*l,.138f,
                                    .232f,.042f,.029f,"425E53");
                        }
                        Box(facade,"Sill",x,y-.62f,.087f,1.11f,.085f,.24f,Trim);
                    }
                }
            }
        }

        // The playable island, map, and road loop all use the same survey, in metres.
        public const float EdgeX=10.82f, EdgeZ=12.54f, VillaX=6.68f, HomeX=6.20f, VillaZ=-9.16f;
        public const float StreetX=13.61f, StreetZ=21.65f, RoadWidth=5.2f;
        // Garden plan viewed from above, north up. The nursery and river
        // are west of the beds. The tap is east, the market is south.
        public const float GateZ=PatioRoute.MarketGateZ;
        public static readonly Vector3 Stand=new(1.13f,0,-16.74f);
        public static readonly Vector3 RepairBase=Stand+new Vector3(-1.68f,.792f,-.89f);
        public static readonly Vector3 Nursery=new(-5.15f,0,8.83f);
        public static readonly Vector3 WaterPoint=new(5.10f,0,1.60f);
        public static Vector3 MarketPlanter(int i)=>new(-2.70f+.61f*i,.423f,-18.105f);
        public const float Bank=20.4f, RiverEnd=26.2f;
        public const float BlockStep=7.64f;
        public static float BlockX(int i)=>20.42f+.30f*(i%2);
        // Group the higher roofs at the east end. The number of balcony
        // planters (including trailing vines) stays constant, preserving
        // the subsequent seeded planting sequence in the family garden.
        public static int BlockFloors(int i)=>i==4?2:3;

        static void Railing(Transform root,float x,float z,float yaw,float half)
        {
            var fence=Group(root,"Garden promenade",new Vector3(x,0,z));
            fence.localRotation=Quaternion.Euler(0,yaw,0);
            int n=Mathf.RoundToInt(half);
            float span=half*2/n;
            Box(fence,"Limestone base",0,.142f,0,half*2,.284f,.31f,"CBAA85");
            Box(fence,"Coping",0,.299f,0,half*2,.06f,.342f,"EAD5AF");
            Box(fence,"Handrail",0,.92f,0,half*2,.065f,.072f,Iron);
            Box(fence,"Lower rail",0,.48f,0,half*2,.041f,.043f,Iron);
            for(int i=0;i<n;i++)
            {
                float start=-half+i*span;
                Box(fence,"Finial",start,.993f,0,.126f,.09f,.126f,"B3A071");
                for(int j=0;j<7;j++)
                {
                    float width=j==0?.087f:.028f;
                    Box(fence,"Picket",start+j*span/7,.628f,0,width,.636f,width,Iron);
                }
            }
            var limit=fence.gameObject.AddComponent<BoxCollider>();
            limit.center=Vector3.up*.48f;
            limit.size=new Vector3(half*2,.96f,.32f);
        }

        public const float WestShift=1.37f;
        static void WestWalk(Transform root)
        {
            const float near=PatioRoute.NearCurb,far=PatioRoute.FarCurb;
            const float gate=PatioRoute.GateZ, cross=PatioRoute.CrossZ, reach=PatioRoute.HalfCross;
            foreach(int s in new[]{-1,1})
            {
                float post=gate+s*1.19f, end=s*EdgeZ;
                Railing(root,-EdgeX,(post+end)*.5f,90,Mathf.Abs(end-post)*.5f);
                Box(root,"West gate pier",-EdgeX,.72f,post,.38f,1.44f,.32f,"D1B28B",true,true);
                Box(root,"Pier cap",-EdgeX,1.48f,post,.44f,.10f,.40f,Trim);
                Box(root,"Pier lamp",-EdgeX,1.635f,post,.18f,.22f,.18f,"FFE6AD");
                Box(root,"Lamp lid",-EdgeX,1.76f,post,.25f,.045f,.25f,Iron);
                Railing(root,(near-EdgeX)*.5f,end,0,(-EdgeX-near)*.5f);
                Railing(root,(far-20.29f)*.5f,end,0,(far+20.29f)*.5f);
                float tip=cross+s*reach, centre=(end+tip)*.5f,length=Mathf.Abs(end-tip);
                foreach(float x in new[]{near,far})
                {
                    Box(root,"Kerb",x,.072f,centre,.136f,.144f,length,"E4D4B9");
                    Box(root,"Pedestrian rail",x,.725f,centre,.054f,.064f,length,Iron);
                    Box(root,"Mid rail",x,.404f,centre,.036f,.035f,length,Iron);
                    int posts=Mathf.CeilToInt(length/1.51f);
                    for(int i=0;i<=posts;i++)
                        Box(root,"Upright",x,.457f,Mathf.Lerp(tip,end,(float)i/posts),.064f,.68f,.064f,Iron);
                    var rail=Group(root,"Kerb guard",new(x,.394f,centre));
                    rail.gameObject.AddComponent<BoxCollider>().size=new(.14f,.788f,length);
                }
            }
            Box(root,"Family pavement",(near-10.97f)*.5f,.036f,0,-10.97f-near,.072f,37.8f,"CEBAA0",true,true);
            Box(root,"Walk to gate",-10.82f,.028f,gate,.38f,.056f,1.94f,"DCC8A2",true);
            Box(root,"Pedestrian crossing",(near+far)*.5f,.026f,cross,near-far,.04f,2*reach,"777D79",true);
            for(int i=-4;i<=4;i++)
                Box(root,"Zebra",(near+far)*.5f+i*.548f,.049f,cross,.312f,.006f,2.12f,"F4F1DF");
            for(int i=-12;i<=12;i++)
            {
                Box(root,"Paving joint",-11.685f,.073f,i*1.46f,1.375f,.003f,.017f,"AA967F");
                Box(root,"Paving joint",-18.88f,.099f,i*1.46f,2.55f,.003f,.017f,"A99177");
            }
        }

        public static void Build(Transform root,Canopy canopy)
        {
            House(root,canopy,-HomeX,VillaZ,2,0);
            House(root,canopy, VillaX,VillaZ,2,1);
            foreach(int side in new[]{-1,1})
            {
                for(int i=-1;i<=1;i++)
                {
                    if(side<0 && i==0) continue;
                    int floors=i<0?1:i==0 || side<0?3:2;
                    House(root,canopy,i*7.52f,side*16.35f,floors,4+i+side,side>0?180:0);
                }
                // Leave the west frontage open to the river promenade.
                if(side>0)
                    for(int i=0;i<5;i++)
                        House(root,canopy,BlockX(i),(i-2)*BlockStep,BlockFloors(i),i+1,-90);
                if(side>0)
                {
                    Railing(root,EdgeX,0,90,EdgeZ);
                    Railing(root,0,EdgeZ,0,EdgeX);
                    Box(root,"Opposite pavement",17.2f,.043f,0,1.94f,.087f,38,"BBAA95");
                }
                else WestWalk(root);
                float roadX=side*StreetX-(side<0?WestShift:0);
                Box(root,"Asphalt",roadX,.004f,0,RoadWidth,.018f,StreetZ*2+RoadWidth,"626665");
                Box(root,"Cross street",-WestShift*.5f,.004f,side*StreetZ,StreetX*2-RoadWidth+WestShift,.018f,RoadWidth,"626665");
                for(int i=-12;i<=12;i++)
                {
                    if(side>0) Box(root,"Curb",16.30f,.076f,i*1.5f,.17f,.15f,1.48f,
                        i%2==0?"E6D8B6":"59605A");
                    if(i%2==0 && (side>0 || Mathf.Abs(i*1.5f-PatioRoute.CrossZ)>1.85f))
                        Box(root,"Road marking",roadX,.016f,i*1.50f,.087f,.008f,1.15f,"DECEAC");
                }
                for(int i=-3;i<=3;i++)
                    if(i!=0) Box(root,"Road marking",3*i,.016f,side*StreetZ,1.15f,.008f,.087f,"DECEAC");
                for(int i=0;i<3;i++)
                {
                    Vector3 pos=new(side*10.27f,0,side<0 && i<2?-4.74f+i*2.39f:-9.8f+i*8.48f);
                    var lamp=Group(root,"Promenade lantern",pos);
                    Shape(lamp,"Post",PrimitiveType.Cylinder,Vector3.up*1.7f,new Vector3(.106f,1.7f,.106f),Iron,true);
                    Shape(lamp,"Foot",PrimitiveType.Cylinder,Vector3.up*.24f,new Vector3(.24f,.24f,.24f),Iron);
                    Box(lamp,"Lantern",0,3.45f,0,.33f,.52f,.33f,"FFE6AD");
                    Box(lamp,"Lantern cap",0,3.74f,0,.43f,.09f,.43f,Iron);
                    Box(lamp,"Lantern base",0,3.19f,0,.38f,.085f,.38f,Iron);
                    for(int j=0;j<4;j++)
                        Box(lamp,"Frame",j%2==0?-.16f:.16f,3.45f,j<2?-.16f:.16f,.031f,.54f,.031f,Iron);
                }
            }
            // A real opening on the south walk. The play space ends at the curb.
            const float opening=1.48f, bay=3.32f, kerb=18.73f;
            float half=(EdgeX-opening)*.5f;
            foreach(int s in new[]{-1,1})
            {
                Railing(root,s*(opening+half),-EdgeZ,0,half);
                Railing(root,s*bay,-(EdgeZ+kerb)*.5f,90,(kerb-EdgeZ)*.5f);
                Box(root,"Market pier",s*opening,.59f,-EdgeZ,.32f,1.18f,.38f,"C5A37A",true,true);
                Box(root,"Cap",s*opening,1.22f,-EdgeZ,.41f,.11f,.46f,"EDD5AB");
            }
            // A street-facing shutter behind the grocer replaces this length
            // of rail. Keep the same continuous boundary with the road.
            float start=Stand.x-1.49f;
            Railing(root,(start-bay)*.5f,-kerb,0,(start+bay)*.5f);
            float shopEnd=Stand.x+1.49f;
            Box(root,"Corner pier",(shopEnd+bay)*.5f,.71f,-kerb,bay-shopEnd,1.42f,.31f,"D1B28B",true,true);
            Box(root,"Stone cap",(shopEnd+bay)*.5f,1.46f,-kerb,bay-shopEnd+.042f,.08f,.34f,"F8E5BE");
            Box(root,"Shop return",Stand.x,1.319f,-kerb,2.98f,2.638f,.218f,"BC9063",true,true);
            var apron=Group(root,"Market terrace",new Vector3(0,.016f,-15.64f)).gameObject;
            apron.AddComponent<BoxCollider>().size=new Vector3(6.27f,.032f,5.79f);
            var fittings=Group(root,"Market furniture",Vector3.up*.032f);
            Market(fittings,Stand,0);
            // The seller walks along the back of the counter. Keep the apron open.
            for(int i=0;i<3;i++)
            {
                Vector3 planter=MarketPlanter(i);
                Box(fittings,"Crate",planter.x,.191f,planter.z,.556f,.382f,.543f,"B06444",true);
                Box(fittings,"Border earth",planter.x,.385f,planter.z,.526f,.021f,.508f,"79553E");
            }
            // Keep the narrow service aisle for the seller, with room to turn in front.
            Box(fittings,"Crate",Stand.x-1.68f,.38f,Stand.z-.89f,.54f,.76f,1.84f,"A87548",true);
            // The same solid plinth supports the bench. Keep its work face on
            // the west aisle, away from the seller and the approach to lunch.
            Box(fittings,"Tool board",RepairBase.x+.24f,1.32f,RepairBase.z,.044f,1.04f,1.77f,"83523B",true);
            Box(fittings,"Crate",Stand.x+1.54f,.38f,Stand.z-.94f,.272f,.76f,1.66f,"A87548",true);
            var seat=Group(fittings,"Market bench",new Vector3(-2.68f,0,-17.02f));
            Box(seat,"Seat",0,.458f,0,.61f,.13f,1.32f,"AD7042",true);
            for(int slat=-1;slat<=1;slat++)
                Box(seat,"Slat",-.2225f,.758f+.125f*slat,0,.02f,.11f,1.32f,"B37D51");
            Box(seat,"Back",-.27f,.758f,0,.075f,.39f,1.32f,"A46238",true);
            foreach(int end in new[]{-1,1})
            {
                Box(seat,"Foot",0,.21f,.49f*end,.51f,.42f,.16f,Iron);
                Box(seat,"Back support",-.27f,.55f,.49f*end,.064f,.39f,.068f,Iron);
            }
            for(int lane=-1;lane<=1;lane+=2)
                for(int i=-7;i<=7;i++)
                {
                    Box(root,"Painted curb",i*1.4f,.069f,lane*18.99f,1.389f,.132f,.14f,
                        i%2==0?"D6C9AE":"484E4D");
                    if(Mathf.Abs(i)>4) continue;
                    Box(root,"Crossing",i*.41f,.019f,lane*StreetZ,.245f,.006f,4.06f,"DCD5BF");
                }
            // The existing timber deck now leads out onto the house-side walk.
            var overlook=Group(root,"Nile overlook",new(-9.71f,0,-.40f));
            for(int i=-6;i<=6;i++)
                Box(overlook,"Deck plank",0,.023f,i*.164f,1.842f,.024f,.159f,i%2==0?"B9875D":"B08057");
            // Flush landing, below the controller step and outside the camera boom.
            var deck=overlook.gameObject.AddComponent<BoxCollider>();
            deck.center=Vector3.up*.0175f;
            deck.size=new Vector3(1.842f,.035f,2.128f);
            Glasshouse(root);
            Promenade(root);
            // Both ends of each rope are embedded in masonry between side windows.
            // Keep the outdoor strand across the market only.
            var marketFlags=Boulevard.Put(root,"Bunting");
            marketFlags.localPosition=new Vector3(0,0,-16.35f);
            marketFlags.localScale=new Vector3(1.215f,1,1);
            const int rows=7;
            const float depth=5f/rows;
            var arch=Group(root,"Garden walk",new Vector3(0,0,-7.745f));
            for(int row=0;row<rows;row++)
            {
                float z=-(row+.5f)*depth;
                if(row>=2 && row<=4) continue;
                for(int j=-1;j<=1;j++)
                    Box(arch,"Terracotta paver",j*.73f,.011f,z,.715f,.026f,depth-.012f,
                        (row+j)%2==0?"E8B58B":"C88661");
                for(int side=-1;side<=1;side+=2)
                    Box(arch,"Border trim",side*1.17f,.015f,z,.135f,.03f,depth-.009f,"397675");
            }
            // A traffic-free residential lane between the gate and market.
            // The bin on its eastern pavement used to sit beyond the tiled floor.
            float laneZ=-3.5f*depth;
            Box(arch,"Shared lane",0,.006f,laneZ,3.188f,.036f,3*depth,"656D71");
            Box(arch,"Shop pavement",2.273f,.006f,laneZ,1.35f,.036f,3*depth,"CEB89F");
            Box(arch,"Verge",-1.897f,.006f,laneZ,.6f,.036f,3*depth,"BEAC91");
            for(int line=-2;line<=2;line++)
                Box(arch,"Pedestrian crossing",line*.356f,.026f,laneZ,.203f,.004f,1.94f,"F2ECD4");
            foreach(int direction in new[]{-1,1})
            {
                Box(arch,"Flush curb",direction*1.58f,.027f,laneZ,.062f,.008f,3*depth,"E0CFAB");
                for(int i=-5;i<=5;i++)
                    Box(arch,"Crossing strip",i*.132f,.027f,laneZ+direction*1.19f,.105f,.008f,.159f,"D6A85C");
            }
            var crossing=arch.gameObject.AddComponent<BoxCollider>();
            crossing.center=new Vector3(.373f,.012f,laneZ);
            crossing.size=new Vector3(5.14f,.024f,3*depth);
            var floor=arch.gameObject.AddComponent<BoxCollider>();
            floor.center=new Vector3(0,.012f,-2.5f);
            floor.size=new Vector3(2.20f,.024f,5f);
        }

        // A closed seed nursery facing the plots. The pale upper panes use
        // opaque glazing so the roof needs no sorting or double rendering.
        static void Glasshouse(Transform root)
        {
            var house=Group(root,"Family nursery",Nursery);
            const string frame="386C5F";
            Box(house,"Nursery plinth",0,.24f,0,3.32f,.48f,3.46f,"CBAA85",true,true);
            Box(house,"Nursery glazing",0,1.34f,0,3.18f,1.78f,3.33f,"6F9E98",true);
            for(int sign=-1;sign<=1;sign+=2)
            {
                Box(house,"Roof glass",sign*.815f,2.64f,0,1.86f,.075f,3.62f,"A8CCC0")
                    .localRotation=Quaternion.Euler(0,0,-sign*27);
                Box(house,"Eave",sign*1.61f,2.21f,0,.09f,.10f,3.62f,frame);
                for(int i=-2;i<=2;i++)
                {
                    Box(house,"Rafter",sign*.815f,2.686f,i*.86f,1.88f,.075f,.069f,frame)
                        .localRotation=Quaternion.Euler(0,0,-sign*27);
                    Box(house,"Side post",sign*1.61f,1.33f,i*.83f,.07f,1.82f,.07f,frame);
                    Box(house,"Sash",i*.79f,1.33f,sign*1.68f,.065f,1.82f,.08f,frame);
                }
                Box(house,"Transom",0,2.20f,sign*1.7f,3.28f,.1f,.08f,frame);
                Box(house,"Sill",0,1.12f,sign*1.7f,3.28f,.068f,.08f,frame);
                Box(house,"Serving hatch",sign*.406f,1.346f,-1.765f,.79f,.912f,.064f,"26504C");
                Box(house,"Wooden shutter",sign*1.184f,1.346f,-1.784f,.688f,.935f,.063f,"367564");
                for(int y=0;y<7;y++)
                    Box(house,"Louvre",sign*1.184f,1.013f+y*.108f,-1.826f,.595f,.062f,.054f,"518C74");
                Box(house,"Tool rack",sign*.406f,1.053f,-1.819f,.815f,.077f,.148f,"AF794D");
                // Fanlights are triangular to meet the roof without gaps.
                var fan=new StreetMesh();
                Vector3 a=new(-1.6f,2.21f,0), b=new(0,3.045f,0), c=new(1.6f,2.21f,0);
                if(sign<0) fan.Triangle(a,b,c,ColorOf("88B5AC"));
                else fan.Triangle(c,b,a,ColorOf("88B5AC"));
                StreetMesh.Place(house,fan.Finish("Fanlight"),new Vector3(0,0,sign*1.68f));
            }
            Box(house,"Ridge",0,3.075f,0,.115f,.095f,3.69f,frame);
        }

        public static readonly Vector3 RestBay=new(-18.07f,.098f,9.14f);
        static void RestStop(Transform root)
        {
            // The bench and frame occupy a single surveyed footprint. The
            // canopy cantilevers over the pedestrian side without front posts.
            var bay=Group(root,"Corniche shade",RestBay);
            const string timber="AC7045", sand="F2DAAA", aqua="368279";
            var baseBox=bay.gameObject.AddComponent<BoxCollider>();
            baseBox.size=new(.56f,.89f,1.54f);
            baseBox.center=Vector3.up*.445f;
            for(int i=0;i<5;i++)
                Box(bay,"Seat slat",-.222f+i*.097f,.433f,0,.087f,.054f,1.52f,timber);
            for(int i=0;i<3;i++)
                Box(bay,"Back slat",.181f,.553f+i*.124f,0,.052f,.111f,1.52f,timber);
            foreach(int side in new[]{-1,1})
            {
                Box(bay,"Iron foot",0,.025f,side*.665f,.542f,.05f,.136f,Iron);
                Box(bay,"Upright",.233f,1.15f,side*.665f,.077f,2.3f,.084f,Iron,true);
                Box(bay,"Seat leg",-.214f,.219f,side*.665f,.06f,.382f,.079f,Iron);
                Box(bay,"Seat bearer",0,.386f,side*.665f,.526f,.066f,.08f,Iron);
                Box(bay,"Canopy arm",-.436f,2.264f,side*.665f,1.41f,.077f,.082f,Iron);
                Box(bay,"Knee brace",-.007f,2.046f,side*.665f,.644f,.051f,.059f,Iron)
                    .localRotation=Quaternion.Euler(0,0,-45);
            }
            for(int i=-4;i<=4;i++)
            {
                string tone=i%2==0?aqua:sand;
                Box(bay,"Shade panel",-.434f,2.321f,.206f*i,1.46f,.044f,.206f,tone);
                Box(bay,"Valance",-1.148f,2.242f,.206f*i,.032f,.131f,.206f,tone);
            }
            var roof=bay.gameObject.AddComponent<BoxCollider>();
            roof.center=new(-.434f,2.321f,0);
            roof.size=new(1.46f,.044f,1.854f);
        }

        static void Promenade(Transform root)
        {
            RestStop(root);
            Box(root,"Corniche paving",-18.88f,.038f,0,2.60f,.12f,RiverEnd*2,"CCB697",true,true);
            var barrier=Group(root,"Quay barrier",new(-20.29f,.53f,0));
            barrier.gameObject.AddComponent<BoxCollider>().size=new(.22f,1.06f,2*RiverEnd);
            Box(root,"River coping",-20.29f,.15f,0,.22f,.3f,RiverEnd*2,"EFDFC3");
            Box(root,"River handrail",-20.29f,1.02f,0,.063f,.067f,RiverEnd*2,Iron);
            Box(root,"River rail",-20.29f,.56f,0,.044f,.042f,RiverEnd*2,Iron);
            for(int i=-24;i<=24;i++)
            {
                Box(root,"Quay post",-20.29f,.61f,i*1.08f,.086f,.91f,.086f,Iron);
                if(i<24)
                    for(int bar=1;bar<=3;bar++)
                        Box(root,"Quay spindle",-20.29f,.648f,i*1.08f+bar*.27f,.028f,.696f,.028f,Iron);
                if(i%4==0) Box(root,"Finial",-20.29f,1.09f,i*1.08f,.128f,.10f,.128f,"B3A071");
            }
            for(int s=-1;s<=1;s+=2)
            {
                // Continuous sidewalks under the houses and a shaded green
                // strip beyond the turning lanes replace the bare earth plane.
                if(s>0) Box(root,"Pavement",0,.012f,15.80f,21.67f,.024f,6.27f,"BBAA95");
                else
                {
                    for(int side=-1;side<=1;side+=2)
                        Box(root,"Pavement",side*6.985f,.012f,-15.80f,7.70f,.024f,6.27f,"BBAA95");
                    Box(root,"Pavement",0,.012f,-18.735f,6.27f,.024f,.40f,"BBAA95");
                }
                Box(root,"Outer verge",0,.012f,s*27.62f,39.5f,.024f,6.33f,"688152");
                Box(root,"Stone kerb",0,.078f,s*24.39f,39.5f,.156f,.22f,"CBAA85");
                Box(root,"North walk",0,.038f,s*25.08f,37,.055f,1.12f,"BBAA95");
            }
            Box(root,"Eastern plots",24.93f,.013f,0,5.17f,.026f,45,"748B52");
            Box(root,"Shopfront paving",19.95f,.009f,0,3.53f,.018f,38,"BBAA95");
        }

        static void Market(Transform root,Vector3 at,float yaw)
        {
            var stall=Group(root,"Produce stand",at);
            stall.localRotation=Quaternion.Euler(0,yaw,0);
            Box(stall,"Counter",0,.408f,0,2.76f,.816f,.92f,"A36943",true);
            Box(stall,"Shutter trim",0,2.12f,-1.858f,2.84f,.11f,.072f,Iron);
            for(int i=0;i<8;i++)
                Box(stall,"Shutter slat",0,.51f+.189f*i,-1.858f,2.81f,.171f,.059f,i%2==0?"4C7D75":"478076");
            Box(stall,"Cedar beam",0,2.432f,-.31f,2.76f,.083f,.115f,"855236");
            for(int row=0;row<5;row++)
                Box(stall,"Slat",0,.106f+.15f*row,.465f,2.69f,.128f,.034f,row%2==0?"BC8150":"AE7245");
            foreach(int side in new[]{-1,1})
                Box(stall,"Cedar post",side*1.29f,1.23f,-.31f,.092f,2.46f,.092f,"855236");
            for(int j=0;j<11;j++)
            {
                string stripe=j%2==0?"E6AE52":"FFF2D4";
                Box(stall,"Canvas",.266f*(j-5),2.34f,.27f,.266f,.044f,1.78f,stripe).localRotation=Quaternion.Euler(12,0,0);
                Box(stall,"Valance",.266f*(j-5),2.061f,1.13f,.266f,.198f,.043f,stripe);
            }
            // The roof over the merchant joins the sloped canvas to the
            // back shutter. Block the boom without closing the customer aisle.
            var shade=Group(stall,"Shade clearance",new Vector3(0,2.523f,-1.228f));
            shade.gameObject.AddComponent<BoxCollider>().size=new Vector3(2.91f,.109f,1.39f);
            var awning=Group(stall,"Canvas clearance",new Vector3(0,2.34f,.27f));
            awning.localRotation=Quaternion.Euler(12,0,0);
            awning.gameObject.AddComponent<BoxCollider>().size=new Vector3(2.92f,.068f,1.78f);
            Boulevard.Put(stall,"Market");
        }
    }
}
