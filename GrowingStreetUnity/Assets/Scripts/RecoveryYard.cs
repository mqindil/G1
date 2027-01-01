using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        readonly Transform[] litter=new Transform[Restoration.Count];
        static readonly string[] BinPaint={"E2A54B","4196AF","AB5A48"};
        static readonly string[] Materials={"Paper","Bottles","Wrappers","Collected water"};
        static readonly Vector3 TankBase=new(-1.05f,0,1.90f);
        static readonly Vector3 TankStore=new(-3.70f,0,1.90f);
        static readonly Quaternion CartHeading=Quaternion.Euler(0,-90,0);
        static readonly Vector3 TrolleyFloor=Vector3.up*.024f;
        // Extend the handle with the stand-off. The reach from shoulders to
        // grips stays fixed and there is space for the toe during the turn.
        const float PusherGap=.912f;
        public const float HandleDepth=PusherGap-.367f;
        static Vector3 PickupStand=>TankStore+TrolleyFloor+Vector3.left*PusherGap;
        Transform deliveryHose,pumpLight;
        const float PumpYaw=112;
        static Vector3 SwitchPoint=>TankBase+TrolleyFloor+new Vector3(-.237f,.612f,.331f);
        readonly Transform[] casters=new Transform[4];
        Mesh hoseMesh;
        readonly Vector3[] hosePath=new Vector3[(GardenReach.HoseLinks+1)*6];
        Transform strainer;
        float hoseOut=-1;
        bool cartMoving,cartParked;
        static readonly Vector3 PumpSide=new(-1.68f,.024f,2.55f);
        Transform tank,gauge,puddle,attendant,pipe,grabber,kitRack,trowelRack;
        FamilyRig caretaker;
        BoxCollider poolEdge;
        static Vector3 Bay(int i)=>Station+new Vector3((i%3-1)*.71f,0,.86f);
        static Vector3 SortedSlot(int i)=>Bay(i)+new Vector3(0,i%3==0?.5555f:.56f,i<3?-.106f:.106f);

        static Transform Scrap(Transform parent,int kind)
        {
            var t=Group(parent,Materials[kind],Vector3.zero);
            if(kind==0)
            {
                Box(t,"Paper",0,.012f,0,.29f,.015f,.185f,"FFF4DB");
                for(int i=0;i<3;i++) Box(t,"Print",0,.021f,i*.035f-.04f,.194f,.003f,.009f,"69848B");
                Box(t,"Fold",.15f,.032f,0,.061f,.012f,.183f,"F1E7D0").localRotation=Quaternion.Euler(0,0,36);
            }
            else if(kind==1)
            {
                void Band(float x,float length,float width,string color)
                {
                    Shape(t,"Bottle",PrimitiveType.Cylinder,new(x,.069f,0),new(width,length/2,width),color)
                        .localRotation=Quaternion.Euler(0,0,90);
                }
                Band(-.034f,.243f,.136f,"A4DBDF");
                Band(-.04f,.097f,.14f,"2D91BC");
                Ball(t,"Bottle shoulder",new(.083f,.069f,0),new(.107f,.134f,.134f),"A4DBDF");
                Band(.147f,.077f,.048f,"B7E5E7");
                Band(.181f,.049f,.059f,"20608B");
            }
            else
            {
                Ball(t,"Foil bag",new(0,.04f,0),new(.255f,.08f,.165f),"E34428");
                foreach(int side in new[]{-1,1}) Box(t,"Crimp",side*.128f,.035f,0,.038f,.015f,.16f,"FFB934");
                Ball(t,"Snack label",new(0,.074f,0),new(.119f,.015f,.094f),"FFDB6D");
            }
            return t;
        }

        static void Rod(Transform parent,Vector3 a,Vector3 b,float radius,string color)
        {
            var v=b-a;
            Shape(parent,"Shaft",PrimitiveType.Cylinder,(a+b)/2,new(radius*2,v.magnitude/2,radius*2),color)
                .localRotation=Quaternion.FromToRotation(Vector3.up,v);
        }

        static readonly Vector3 GrabContact=new(0,.018f,.75f);
        static readonly Vector3 GrabLoad=GrabContact-Vector3.up*.042f;
        Transform jawLeft,jawRight,grabTrigger;
        void OpenClaw(float amount)
        {
            if(!jawLeft) return;
            grabTrigger.localRotation=Quaternion.Euler(22*(1-amount),0,0);
            jawLeft.localRotation=Quaternion.Euler(0,-25*amount,0);
            jawRight.localRotation=Quaternion.Euler(0,25*amount,0);
        }

        static Transform GardenGlove(Transform parent,int side)
        {
            var glove=Group(parent,"Garden glove",Vector3.zero);
            Ball(glove,"Knitted palm",new(0,-.041f,0),new(.109f,.11f,.061f),"358669");
            Shape(glove,"Cuff",PrimitiveType.Cylinder,new(0,.009f,0),new(.096f,.023f,.069f),"195846");
            Shape(glove,"Cuff trim",PrimitiveType.Cylinder,new(0,.029f,0),new(.098f,.004f,.071f),"E5B961");
            for(int finger=0;finger<4;finger++)
            {
                float length=finger==3?.057f:finger==1?.08f:.071f;
                var baseAt=new Vector3(side*(finger-1.5f)*.024f,-.075f,0);
                var end=baseAt+new Vector3(0,-length*.91f,0);
                var digit=Ball(glove,"Rubber finger",(baseAt+end)*.5f,new(.026f,(end-baseAt).magnitude+.026f,.031f),"266956");
                digit.localRotation=Quaternion.FromToRotation(Vector3.up,end-baseAt);
            }
            Ball(glove,"Thumb",new(-side*.054f,-.053f,.018f),new(.034f,.074f,.042f),"327B61")
                .localRotation=Quaternion.Euler(-27,0,-side*31);
            return glove;
        }

        void StockSafetyKit()
        {
            for(int side=-1;side<=1;side+=2)
            {
                var glove=GardenGlove(kitRack,side);
                glove.localPosition=new(.215f+side*.074f,.017f,-.121f);
                glove.localRotation=Quaternion.Euler(90,side*9,0);
            }
            var grab=MakeGrabber(kitRack);
            grab.localPosition=new(.04f,.082f,.012f);
            grab.localRotation=Quaternion.Euler(6,-90,0);
        }

        Transform MakeGrabber(Transform grip,bool live=false)
        {
            var tool=Group(grip,"Litter grabber",Vector3.zero);
            // Socket stays at the palm. Shaft and padded jaws sit above it.
            Rod(tool,new(0,-.068f,-.013f),new(0,.063f,.012f),GardenReach.GrabRadius,"287763");
            Rod(tool,new(0,.059f,-.015f),new(0,.059f,.124f),.021f,"205A54");
            Rod(tool,new(0,.059f,.12f),new(0,.059f,.571f),.011f,"C1CBC7");
            Rod(tool,new(0,-.068f,-.018f),new(0,-.068f,.026f),.014f,"205A54");
            Rod(tool,new(0,-.068f,.026f),new(0,-.042f,.084f),.010f,"205A54");
            Rod(tool,new(0,-.042f,.084f),new(0,.059f,.105f),.010f,"205A54");
            var trigger=Group(tool,"Finger lever",new(0,.041f,.049f));
            Rod(trigger,Vector3.zero,new(0,-.036f,-.007f),.008f,"EEAE4B");
            if(live) grabTrigger=trigger;
            Ball(tool,"Swivel",new(0,.059f,.56f),new(.051f,.044f,.05f),"287763");
            Rod(tool,new(0,.035f,.56f),new(0,.083f,.56f),.011f,"C1CBC7");
            foreach(int s in new[]{-1,1})
            {
                var pivot=Group(tool,"Hinge",new(0,.059f,.56f));
                if(live) { if(s<0) jawLeft=pivot; else jawRight=pivot; }
                var bend=new Vector3(s*.069f,.044f,.673f)-pivot.localPosition;
                var end=GrabContact+Vector3.right*(s*.036f)-pivot.localPosition;
                // A woven pocket on each half opens with the jaws. Keep the
                // existing grip, padded contact points and load socket clear.
                var net=new StreetMesh();
                Vector3 Knot(float u,float v)
                {
                    Vector3 rim=u<.6f?Vector3.Lerp(Vector3.zero,bend,u/.6f):
                        Vector3.Lerp(bend,end,(u-.6f)/.4f);
                    return rim+new Vector3(s*.013f,-.039f,0)*(4*u*(1-u)*v);
                }
                void Thread(Vector3 a,Vector3 b,Vector3 across)
                {
                    Vector3 d=across*.0022f;
                    Color c=ColorOf("E8C582");
                    net.Panel(a-d,b-d,b+d,a+d,c);
                    net.Panel(a+d,b+d,b-d,a-d,c);
                }
                for(int k=0;k<10;k++)
                {
                    float u=k*.1f;
                    for(int row=1;row<=3;row++)
                        Thread(Knot(u,row/3f),Knot(u+.1f,row/3f),Vector3.up);
                    if(k!=0) Thread(Knot(u,0),Knot(u,1),Vector3.forward);
                }
                StreetMesh.Place(pivot,OwnStationMesh(net.Finish("Woven litter pocket")),Vector3.zero);
                Rod(pivot,Vector3.zero,bend,.014f,"287763");
                Rod(pivot,bend,end,.016f,"E69A46");
                Ball(pivot,"Grip pad",end,new(.034f,.035f,.033f),"E69A46");
            }
            return tool;
        }

        readonly Transform[] debris=new Transform[Restoration.Count];

        // Folded leaves share the family shader. Each group clears with its own deposit.
        static void Leaf(StreetMesh mesh,Vector3 root,Vector3 axis,float width,Color color)
        {
            var side=Vector3.Cross(Vector3.up,axis).normalized*width;
            var tip=root+axis;
            var middle=root+axis*.54f;
            var ridge=middle+Vector3.up*(width*.52f);
            Color light=Color.Lerp(color,Color.white,.14f);
            mesh.Panel(root,middle-side,tip,ridge,color);
            mesh.Panel(root,ridge,tip,middle+side,light);
            mesh.Panel(root,ridge,tip,middle-side,color);
            mesh.Panel(root,middle+side,tip,ridge,light);
        }

        void PlantMargins(Transform yard)
        {
            var foliage=new StreetMesh();
            for(int i=0;i<176;i+=5)
            {
                int side=i%2==0?1:-1;
                var basePoint=new Vector3(side*(6.24f+.14f*Mathf.Sin(i*7.3f)),.117f,-4.48f+i*.039f);
                for(int j=0;j<5;j++)
                {
                    var stem=Quaternion.Euler(0,i*77+j*72,0)*new Vector3(.106f,.12f+.063f*Mathf.Sin(i+j),0);
                    Leaf(foliage,basePoint,stem,.025f,ColorOf(j%2==0?"649455":"417553"));
                }
                if(i%3!=0) continue;
                var blossom=basePoint+Vector3.up*.165f;
                for(int j=0;j<6;j++)
                    Leaf(foliage,blossom,Quaternion.Euler(0,j*60,0)*new Vector3(.054f,.035f,0),
                        .021f,ColorOf(i%2==0?"F8C368":"FFF2D9"));
            }
            // Hang the trough on the street-facing side of the enlarged deck.
            var trough=Group(yard,"Hanging garden",Bedroom.Origin+new Vector3(.65f,3.29f,5.88f));
            Box(trough,"Terracotta",0,0,0,1.04f,.28f,.265f,"B56544");
            Box(trough,"Potting soil",0,.14f,0,.98f,.019f,.226f,"574030");
            foreach(int side in new[]{-1,1})
                Box(trough,"Rail bracket",side*.36f,-.11f,-.139f,.05f,.05f,.328f,"274644");
            // Fan stems from the planter, over the outside
            // of the railing. Keep the arch and the cleaning strip untouched.
            Vector3 Facade(float x,float y,float z)=>Bedroom.Origin-Vector3.up*.024f+
                new Vector3(x*1.30f,y*1.18f,z+3.21f);
            for(int strand=0;strand<6;strand++)
            {
                float start=.26f+.095f*strand, length=.45f+.17f*(strand%3);
                var prev=Facade(start,2.94f,2.66f);
                for(int i=0;i<=10;i++)
                {
                    float t=i*.1f;
                    var point=Facade(start+(.14f*strand-.58f)*t+.035f*Mathf.Sin(i+strand),
                        2.95f+.14f*Mathf.Sin(t*Mathf.PI)-length*t*t,2.68f+.28f*Mathf.Min(1,t*2.7f));
                    Leaf(foliage,prev,point-prev,.008f,ColorOf("5A7134"));
                    for(int j=0;j<3;j++)
                        Leaf(foliage,point,Quaternion.Euler(0,91*i+j*120,0)*new Vector3(.114f,.06f-.072f*t,0),
                            .047f,ColorOf((i+j)%2==0?"578335":"416A3A"));
                    if((strand+i)%3==1)
                        for(int petal=0;petal<5;petal++)
                            Leaf(foliage,point,Quaternion.Euler(0,petal*72,0)*new Vector3(.071f,.042f,.04f),
                                .034f,ColorOf(petal%2==0?"CE3968":"EC6691"));
                    prev=point;
                }
            }
            StreetMesh.Place(yard,foliage.Finish("Flowering edges"),Vector3.zero);
        }

        // A worn, unplanted strip between the paving and the nursery path.
        // Reuse the loam and terrace collision. The thin rim sinks into the
        // paving while the contact patches stay flat under the actual litter.
        Transform dryRim,greenRim,plotWeeds;
        void SoilStrip(Transform yard)
        {
            const int sides=64, rings=7;
            var vertices=new Vector3[1+sides*rings];
            var uv=new Vector2[vertices.Length];
            var faces=new int[3*sides*(2*rings-1)];
            Vector3 middle=SoilCentre+Vector3.up*.027f;
            vertices[0]=middle;
            var grass=new StreetMesh();
            var green=new StreetMesh();
            int n=0;
            for(int i=0;i<sides;i++)
            {
                float a=i*(2*Mathf.PI/sides);
                float edge=1+.054f*Mathf.Sin(5*a)+.035f*Mathf.Sin(11*a);
                var radius=new Vector3(3.83f*Mathf.Sin(a),0,1.79f*Mathf.Cos(a))*edge;
                for(int ring=1;ring<=rings;ring++)
                {
                    int k=1+(ring-1)*sides+i;
                    int next=i==sides-1?k-sides+1:k+1;
                    float u=ring==rings?1:ring*.153f;
                    var point=middle+radius*u;
                    float away=1;
                    foreach(var piecePosition in Pieces)
                        away=Mathf.Min(away,Mathf.InverseLerp(.21f,.45f,Flat(point,piecePosition)));
                    point.y=ring==rings?.016f:.026f+away*(.0035f+.003f*Mathf.Sin(7*a+ring*3));
                    vertices[k]=point;
                    uv[k]=new Vector2(point.x-middle.x,point.z-middle.z)*.83f;
                    if(ring==1) { faces[n++]=0; faces[n++]=k; faces[n++]=next; }
                    else
                    {
                        faces[n++]=k-sides; faces[n++]=k; faces[n++]=next;
                        faces[n++]=k-sides; faces[n++]=next; faces[n++]=next-sides;
                    }
                    if(ring!=rings-1 || i%5==0) continue;
                    // Keep the approach to the tap, fig and collection kiosk open.
                    if(Mathf.Abs(point.z-middle.z)>1.14f && point.x>middle.x-2.55f)
                    {
                        for(int j=0;j<11;j++)
                        {
                            var heading=Quaternion.Euler(0,i*91+j*137,0)*Vector3.forward;
                            float size=.104f+.056f*Mathf.Sin(7*i+3*j);
                            Leaf(green,point-Vector3.up*.006f,heading*size+
                                Vector3.up*(.164f-size*.68f),.032f,ColorOf(j%2==0?"558345":"87A849"));
                        }
                    }
                    for(int j=0;j<9;j++)
                    {
                        var offset=Quaternion.Euler(0,47*j+79*i,0)*Vector3.forward;
                        var basePoint=point+offset*(.016f*j)-Vector3.up*.006f;
                        var blade=offset*.044f+Vector3.up*(.081f+.041f*Mathf.Sin(j*3+i));
                        Leaf(grass,basePoint,blade,.009f,ColorOf(j%3==0?"ACB863":"708849"));
                    }
                }
            }
            var mesh=new Mesh {name="Bare loam",vertices=vertices,uv=uv,triangles=faces};
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            var soil=Group(yard,"Unplanted soil",Vector3.zero).gameObject;
            soil.AddComponent<MeshFilter>().sharedMesh=mesh;
            soil.AddComponent<MeshRenderer>().sharedMaterial=Finish("6A4B35","Loam");
            sunsetSoil=soil.GetComponent<MeshRenderer>();
            dryRim=StreetMesh.Place(yard,OwnStationMesh(grass.Finish("Wild grass")),Vector3.zero);
            greenRim=StreetMesh.Place(yard,OwnStationMesh(green.Finish("New ground cover")),Vector3.zero);
            greenRim.gameObject.SetActive(false);
        }

        void BuildDebris(int id)
        {
            var patch=new StreetMesh();
            for(int i=0;i<24;i++)
            {
                float angle=id*61+i*137.51f;
                var direction=Quaternion.Euler(0,angle,0)*Vector3.forward;
                var point=direction*(.21f+.38f*Mathf.Abs(Mathf.Sin(i*3.42f+id)))+Vector3.up*.006f;
                var dry=ColorOf(i%3==0?"BB8651":i%3==1?"A49654":"976541");
                var blade=Quaternion.Euler(0,angle*2,0)*new Vector3(.096f,.003f,.026f);
                Leaf(patch,point,blade,.034f,dry);
                if(i%6!=0) continue;
                for(int j=0;j<5;j++)
                    Leaf(patch,point,Quaternion.Euler(0,72*j,0)*new Vector3(.061f,.078f,0),.014f,ColorOf("858B45"));
            }
            debris[id]=StreetMesh.Place(transform,OwnStationMesh(patch.Finish("Windblown leaves")),Pieces[id]);
        }

        // The table appears only after the return from the Nile. Keep the
        // pump route and all six C01 pickups free until then.
        static readonly Vector3 ExchangePoint=new(-4.62f,.024f,3.03f);
        Transform exchangeTable,gift,seedling;
        Mesh displayTray;
        int displayState=-1;
        float givenAt=-1,sproutedAt=-1;

        void SetUpExchange()
        {
            exchangeTable=Group(transform,"Neighbour exchange",ExchangePoint);
            var top=exchangeTable.gameObject.AddComponent<BoxCollider>();
            top.center=Vector3.up*.388f;
            top.size=new(.58f,.776f,1.16f);
            var frame=Group(exchangeTable,"Joinery",Vector3.zero);
            for(int i=-2;i<=2;i++)
                Box(frame,"Plank",i*.116f,.749f,0,.115f,.054f,1.16f,i%2==0?"B57A4C":"C88E57");
            foreach(int side in new[]{-1,1})
            {
                Box(frame,"Brace",0,.675f,side*.49f,.51f,.094f,.059f,"70503C");
                foreach(int foot in new[]{-1,1})
                    Box(frame,"Leg",foot*.215f,.355f,side*.49f,.064f,.71f,.071f,"34675F");
            }
            BakeBlocks(frame,stationMeshes);
            displayTray=OwnStationMesh(new Mesh { name="Seed carrier" });
            StreetMesh.Place(exchangeTable,displayTray,Vector3.up*.776f);
            gift=Group(exchangeTable,"Shared seed envelope",Vector3.zero);
            Box(gift,"Envelope",0,.007f,0,.154f,.014f,.205f,"E7B762");
            Box(gift,"Label",0,.015f,0,.091f,.003f,.134f,"FFF2CC");
            Ball(gift,"Bean mark",new(0,.017f,-.033f),new(.043f,.005f,.035f),"477E49");
            for(int i=-1;i<=1;i++)
                Box(gift,"Date mark",i*.019f,.017f,.031f,.01f,.002f,.032f,"4F6551");
            BakeBlocks(gift,stationMeshes);
            seedling=Group(exchangeTable,"Later growth",new(.105f,.776f,0));
            Shape(seedling,"Clay pot",PrimitiveType.Cylinder,new(0,.063f,0),new(.158f,.063f,.158f),"BB6441");
            Shape(seedling,"Soil",PrimitiveType.Cylinder,new(0,.126f,0),new(.134f,.006f,.134f),"573829");
            Rod(seedling,new(0,.128f,0),new(0,.298f,0),.009f,"45863D");
            foreach(int side in new[]{-1,1})
                Ball(seedling,"First leaf",new(.045f*side,.272f,0),new(.126f,.028f,.064f),"72A446")
                    .localRotation=Quaternion.Euler(0,0,side*27);
            BakeBlocks(seedling,stationMeshes);
            fixtures=null;
            surveyAt=0;
            courseDirty=true;
        }

        static void DrawSeedCarrier(StreetMesh mesh,CornerProject task)
        {
            // Local +Z is screen right when looking at the table from the east.
            float centre=task.ReceptionLeft?.331f:-.331f;
            string wood=task.CaseStand?"297873":task.Spare?"44857B":"AD724A";
            mesh.Board(0,.013f,centre,.36f,.026f,.408f,wood);
            foreach(int s in new[]{-1,1})
            {
                mesh.Board(.167f*s,.052f,centre,.026f,.067f,.408f,wood);
                mesh.Board(0,.064f,centre+s*.191f,.308f,.089f,.026f,wood);
            }
            for(int i=0;i<task.Kept;i++)
                mesh.Board(0,.036f+.019f*i,centre,.197f,.019f,.214f,"E8B863");
        }

        void SyncExchange()
        {
            if(project.Number!=12) return;
            if(!exchangeTable)
            {
                var offset=hero.position-ExchangePoint;
                if(Mathf.Abs(offset.x)<.65f && Mathf.Abs(offset.z)<.94f) return;
                SetUpExchange();
            }
            if(!inLobby && !busy && !onMission && !duel && mode==ScreenMode.Play)
                project.ObserveGuest(GuestAtTable,Time.deltaTime);
            int state=project.Phase<4?0:1+(project.CaseStand?1:0)+(project.ReceptionLeft?2:0);
            if(state!=displayState)
            {
                var mesh=new StreetMesh();
                if(state>0) DrawSeedCarrier(mesh,project);
                mesh.WriteTo(displayTray);
                displayState=state;
            }
            bool show=project.Phase>=3;
            if(gift.gameObject.activeSelf!=show) gift.gameObject.SetActive(show);
            if(project.Given && givenAt<0) givenAt=Time.unscaledTime;
            float t=project.Given?Mathf.SmoothStep(0,1,(Time.unscaledTime-givenAt)/.82f):0;
            float side=project.ReceptionLeft?-1:1;
            gift.localPosition=new Vector3(-.034f-(project.LeftForPickup?.076f:.155f)*t,
                .776f+.045f*Mathf.Sin(Mathf.PI*t),side*(.143f+.097f*t));
            if(seedling.gameObject.activeSelf!=project.SeedlingVisible)
                seedling.gameObject.SetActive(project.SeedlingVisible);
            if(!project.SeedlingVisible) return;
            if(sproutedAt<0) sproutedAt=Time.unscaledTime;
            seedling.localScale=Vector3.one*Mathf.SmoothStep(.04f,1,(Time.unscaledTime-sproutedAt)/1.55f);
        }

        void BuildYard()
        {
            var fixedParts=Group(transform,"Recovery yard",Vector3.zero);
            PlantMargins(fixedParts);
            SoilStrip(fixedParts);
            var desk=Group(fixedParts,"Nursery tool desk",Kiosk+Vector3.forward*.68f);
            Box(desk,"Counter",0,.41f,0,1.73f,.82f,.55f,"27645D",true);
            Box(desk,"Countertop",0,.845f,0,1.82f,.052f,.60f,"E4B273");
            for(int i=-4;i<=4;i++)
            {
                string c=(i&1)==0?"D57643":"FDE1AD";
                Box(desk,"Canvas",i*.224f,2.15f,0,.224f,.053f,.84f,c).localRotation=Quaternion.Euler(-14,0,0);
                Box(desk,"Valance",i*.224f,1.988f,-.412f,.224f,.145f,.036f,c);
            }
            foreach(int s in new[]{-1,1}) Box(desk,"Awning post",s*.83f,1.53f,.18f,.055f,1.34f,.055f,"86604A");
            for(int i=-3;i<=3;i++)
                Box(desk,"Cedar slat",i*.223f,.397f,-.289f,.195f,.722f,.026f,i%2==0?"33796D":"357166");
            for(int i=0;i<3;i++)
            {
                var seedPot=Group(desk,"Nursery stock",new(.327f+.167f*i,.872f,.11f));
                Shape(seedPot,"Seed pot",PrimitiveType.Cylinder,new(0,.062f,0),new(.142f,.062f,.142f),"B96E46");
                for(int j=-1;j<=1;j++)
                    Ball(seedPot,"Sprout",new(.028f*j,.157f,.01f),new(.076f,.142f,.083f),"619849")
                        .localRotation=Quaternion.Euler(0,0,-37*j);
            }
            // Keep the tool silhouette clear when the notebook and pots appear.
            Box(desk,"Tool board",0,1.477f,.228f,1.69f,.642f,.04f,"AD7950");
            foreach(int side in new[]{-1,1})
                Box(desk,"Cedar beam",0,1.477f+side*.298f,.196f,1.69f,.046f,.024f,"774629");
            for(int row=0;row<4;row++)
                for(int column=-8;column<=8;column++)
                    Box(desk,"Peg socket",column*.091f,1.259f+row*.138f,.207f,.017f,.017f,.002f,"543422");
            // Two supports and clips keep the shared trowel above the counter.
            Box(desk,"Cedar beam",0,1.51f,.182f,1.66f,.129f,.052f,"976F4D");
            foreach(int side in new[]{-1,1})
                Box(desk,"Tool peg",-.545f+side*.033f,1.51f,.102f,.022f,.023f,.104f,"D9A259");
            trowelRack=Boulevard.Put(desk,"Scoop");
            trowelRack.localPosition=new Vector3(-.545f,1.506f,.093f);
            trowelRack.localRotation=Quaternion.Euler(90,0,0);
            trowelRack.localScale=Vector3.one*.88f;
            kitRack=Group(transform,"Checked out at nursery",desk.position+Vector3.up*.875f);
            BuildResults(desk.position+Vector3.up*.871f);
            StockSafetyKit();
            BakeBlocks(kitRack,painted:true);
            for(int i=0;i<3;i++)
            {
                var bin=Group(fixedParts,Materials[i]+" tray",Bay(i));
                Box(bin,"Bin",0,.28f,0,.642f,.56f,.55f,i==2?"465C4F":"545B59",true);
                // Preserve the colour keys and open drop slots. The 68 mm
                // between adjacent bins takes two 24 mm wheels.
                Box(bin,"Sorting stripe",0,.475f,-.278f,.633f,.068f,.006f,BinPaint[i]);
                foreach(int side in new[]{-1,1})
                {
                    Vector3 hub=new(side*.321f,.078f,.173f);
                    Rod(bin,hub,hub+Vector3.right*(side*.024f),.078f,"25302E");
                    Rod(bin,hub+Vector3.right*(side*.024f),hub+Vector3.right*(side*.028f),.031f,"8D9490");
                }
                Box(bin,"Bin lip",0,.547f,-.265f,.65f,.061f,.049f,"F1DDB9");
                foreach(int side in new[]{-1,1}) Box(bin,"Tray side",.302f*side,.6f,0,.042f,.16f,.55f,BinPaint[i]);
                Box(bin,"Sample card",0,.32f,-.282f,.42f,.254f,.018f,"143843");
                var example=Scrap(bin,i);
                example.localRotation=Quaternion.Euler(-90,0,0);
                example.localPosition=new(0,.318f,-.296f);
                example.localScale=Vector3.one*.85f;
            }
            for(int i=0;i<litter.Length;i++)
            {
                litter[i]=Scrap(transform,i%3);
                BakeBlocks(litter[i],painted:true);
                BuildDebris(i);
            }
            puddle=Group(transform,"Standing water",Pool);
            Patch(puddle,"Damp bank",.0315f,.744f,.692f,.012f,"55462C","77603D");
            var surface=Patch(puddle,"Silt and still water",.033f,.683f,.657f,.018f,"000000","FFFFFF");
            surface.GetComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("Maadi/Water_Maadi"));
            poolEdge=puddle.gameObject.AddComponent<BoxCollider>();
            poolEdge.size=new(1.46f,.72f,1.48f);
            poolEdge.center=Vector3.up*.36f;
            tank=Group(transform,"Sealed service trolley",TankBase);
            Box(tank,"Trolley",0,.167f,0,.76f,.095f,.75f,"294247",true);
            foreach(int side in new[]{-1,1})
                Rod(tank,new(side*.264f,.18f,.306f),new(side*.264f,.94f,HandleDepth),.024f,"284048");
            Rod(tank,new(-.277f,.94f,HandleDepth),new(.277f,.94f,HandleDepth),.028f,"284048");
            int wheel=0;
            foreach(int s in new[]{-1,1}) foreach(int v in new[]{-1,1})
            {
                var axle=casters[wheel++]=Group(tank,"Wheel",new(s*.304f,.079f,v*.26f));
                Rod(axle,new(-.033f,0,0),new(.033f,0,0),.079f,"1C3537");
                Rod(axle,new(s*.033f,0,0),new(s*.045f,0,0),.041f,"89AAA5");
                Box(axle,"Hub mark",s*.046f,.017f,0,.006f,.034f,.012f,"FFBE49");
            }
            Shape(tank,"Closed tank",PrimitiveType.Cylinder,new(0,.648f,-.097f),new(.514f,.43f,.514f),"305D8F",true);
            Ball(tank,"Shoulder",new(0,1.066f,-.097f),new(.512f,.193f,.512f),"3B73A3");
            Shape(tank,"Locking cap",PrimitiveType.Cylinder,new(0,1.167f,-.097f),new(.217f,.023f,.217f),"183953");
            for(int i=0;i<3;i++)
                Shape(tank,"Band",PrimitiveType.Cylinder,new(0,.292f+i*.361f,-.097f),new(.532f,.014f,.532f),"457EAD");
            Box(tank,"Scale",.269f,.67f,-.097f,.033f,.752f,.125f,"162C39");
            gauge=Box(tank,"Level",.289f,.32f,-.097f,.018f,.01f,.089f,"9DE7E0");
            for(int i=0;i<=4;i++)
                Box(tank,"Level tick",.289f,.32f+.1775f*i,-.033f,.016f,.011f,.032f,"F2E6C1");

            // All equipment travels on the same chassis, even before the adult arrives.
            pipe=Group(tank,"Pump",Vector3.zero);
            Box(pipe,"Motor base",0,.241f,.263f,.468f,.053f,.21f,"182E38");
            Rod(pipe,new(-.191f,.373f,.267f),new(.162f,.373f,.267f),.105f,"A44433");
            for(int i=0;i<5;i++)
                Box(pipe,"Cooling fin",-.16f+i*.037f,.387f,.267f,.012f,.199f,.203f,"3E484B");
            Rod(pipe,new(.128f,.373f,.267f),new(.22f,.373f,.267f),.111f,"263E46");
            Rod(pipe,new(.181f,.41f,.267f),new(.181f,.54f,.267f),.037f,"7F9D9E");
            Rod(pipe,new(.181f,.53f,.267f),new(.181f,.53f,.049f),.039f,"445D62");
            Box(pipe,"Control panel",-.203f,.51f,.267f,.082f,.234f,.113f,"21373E");
            Box(pipe,"Sealed switch",-.237f,.612f,.315f,.073f,.068f,.044f,"FFB63F");
            pumpLight=Ball(pipe,"Running light",new(-.18f,.646f,.27f),new(.062f,.061f,.062f),"9BEAC6");
            Rod(pipe,new(.049f,.373f,.321f),new(.049f,.373f,.401f),.057f,"ABAFA4");
            // Keep the moving gauge, wheels and running light independent.
            foreach(var axle in casters) BakeBlocks(axle,painted:true);
            gauge.gameObject.SetActive(false);
            pumpLight.gameObject.SetActive(false);
            BakeBlocks(tank,painted:true);
            gauge.gameObject.SetActive(true);
            var hose=Group(pipe,"Intake hose",Vector3.zero).gameObject;
            hoseMesh=OwnStationMesh(new Mesh {name="Flexible intake"});
            hoseMesh.MarkDynamic();
            hoseMesh.vertices=hosePath;
            var indices=new int[GardenReach.HoseLinks*36];
            for(int j=0,k=0;j<GardenReach.HoseLinks;j++)
            for(int side=0;side<6;side++)
            {
                int a=j*6+side,b=j*6+(side+1)%6;
                indices[k++]=a; indices[k++]=b; indices[k++]=a+6;
                indices[k++]=b; indices[k++]=b+6; indices[k++]=a+6;
            }
            hoseMesh.triangles=indices;
            hose.AddComponent<MeshFilter>().sharedMesh=hoseMesh;
            hose.AddComponent<MeshRenderer>().sharedMaterial=Paint("21414B");
            strainer=Shape(pipe,"Intake head",PrimitiveType.Cylinder,Vector3.zero,new(.106f,.034f,.106f),"A8BABC");
            Shape(strainer,"Intake screen",PrimitiveType.Cylinder,Vector3.zero,new(1.035f,.61f,1.035f),"38565A");
            Shape(strainer,"Safety cap",PrimitiveType.Cylinder,Vector3.up,new(.76f,.12f,.76f),"E0A447");
            deliveryHose=Group(pipe,"Connected collar",new(.049f,.373f,.399f));
            Rod(deliveryHose,Vector3.zero,Vector3.forward*.046f,.043f,"F0B44D");
            DeployHose(0);
            attendant=Resident("Neighbour",PumpSide,1.14f,PumpYaw);
            caretaker=new FamilyRig(attendant,"Neighbour");
            BakeBlocks(fixedParts,painted:true);
        }

        Transform nurseryResults;
        void BuildResults(Vector3 counter)
        {
            nurseryResults=Group(transform,"Recycled supplies",counter);
            var pad=Group(nurseryResults,"Recycled notebook",new(-.484f,0,-.04f));
            pad.localRotation=Quaternion.Euler(0,-9,0);
            Box(pad,"Backing",0,.006f,0,.308f,.012f,.395f,"2A6E68");
            Box(pad,"Paper",0,.025f,0,.298f,.026f,.387f,"F3E8CE");
            Box(pad,"Cover",0,.043f,0,.308f,.01f,.395f,"EDA947");
            Box(pad,"Label",.021f,.05f,.055f,.19f,.004f,.115f,"FFEFBD");
            for(int i=0;i<8;i++)
                Box(pad,"Binding",-.144f,.047f,-.157f+.045f*i,.047f,.019f,.013f,"214653");
            for(int i=0;i<2;i++)
            {
                var pot=Group(nurseryResults,"Recycled planter",new(-.147f+.226f*i,0,.039f-.119f*i));
                Shape(pot,"Planter",PrimitiveType.Cylinder,new(0,.085f,0),new(.183f,.085f,.183f),"4196AF");
                Shape(pot,"Rim",PrimitiveType.Cylinder,new(0,.166f,0),new(.199f,.013f,.199f),"8DD4D9");
                Shape(pot,"Soil",PrimitiveType.Cylinder,new(0,.176f,0),new(.164f,.005f,.164f),"573829");
                Rod(pot,new(0,.18f,0),new(0,.338f,0),.009f,"45863D");
                for(int j=0;j<6;j++)
                {
                    var rot=Quaternion.Euler(0,137*j+i*36,0);
                    Ball(pot,"Basil",rot*new Vector3(.059f,.237f+.022f*j,0),new(.153f,.034f,.068f),
                        j%2==0?"79AF3E":"499347").localRotation=rot*Quaternion.Euler(0,0,23);
                }
            }
            BakeBlocks(nurseryResults);
        }

        // One continuous line from the motor to the screen at the pool. A
        // stored coil unwinds in local space and follows the cart on return.
        void DeployHose(float extension)
        {
            if(Mathf.Approximately(hoseOut,extension)) return;
            hoseOut=extension;
            float depth=Pool.z-TankBase.z;
            Vector3 Joint(int index)
            {
                var point=GardenReach.HoseJoint(index,extension,depth);
                return new Vector3(point.x,point.y,point.z);
            }
            Vector3 axis=Vector3.right;
            for(int i=0;i<=GardenReach.HoseLinks;i++)
            {
                var centre=Joint(i);
                var tangent=(Joint(Mathf.Min(i+1,GardenReach.HoseLinks))-Joint(Mathf.Max(i-1,0))).normalized;
                axis=Vector3.ProjectOnPlane(axis,tangent).normalized;
                if(axis.sqrMagnitude<.01f) axis=Vector3.Cross(tangent,Vector3.up).normalized;
                for(int side=0;side<6;side++)
                    hosePath[i*6+side]=centre+Quaternion.AngleAxis(60*side,tangent)*axis*.024f;
            }
            hoseMesh.vertices=hosePath;
            hoseMesh.RecalculateNormals();
            hoseMesh.RecalculateBounds();
            strainer.localPosition=Joint(GardenReach.HoseLinks);
        }

        void Fluid(float amount)
        {
            if(drainValve)
            {
                drainValve.localRotation=Quaternion.Euler(0,90*Ease(amount,0,.12f),0);
                drainLeak.gameObject.SetActive(amount<.12f);
                drainPlug.gameObject.SetActive(amount<.57f);
            }
            pumpLight.gameObject.SetActive(amount>0 && amount<1);
            float width=1-Ease(amount,.08f,1)*.994f;
            puddle.localScale=new Vector3(width,1-.46f*amount,width);
            gauge.localScale=new(.018f,.71f*amount+.01f,.089f);
            gauge.localPosition=new(.289f,.32f+.355f*amount,-.097f);
        }

        void ShowResults()=>nurseryResults.gameObject.SetActive(!duel && story.NurseryResults);

        void SyncYard(bool preview=false)
        {
            DressHands();
            dryRim.gameObject.SetActive(!duel && story.Deposits<story.LitterCount);
            greenRim.gameObject.SetActive(!duel && Step>=TaskId.Visit);
            greenRim.localScale=new Vector3(1,story.Restored?1:.46f,1);
            kitRack.gameObject.SetActive(!story.HasGrabber);
            trowelRack.gameObject.SetActive(!story.HasKit);
            for(int i=0;i<litter.Length;i++)
            {
                var item=litter[i];
                debris[i].gameObject.SetActive(!duel && i<story.LitterCount && (story.sorted & (1<<i))==0);
                bool moving=story.carried==i;
                bool sorted=story.InBin(i);
                item.gameObject.SetActive(!duel && (story.Available(i) || sorted || moving && onMission));
                if(moving && grabber)
                {
                    item.SetParent(grabber,false);
                    item.localPosition=GrabLoad;
                    item.localRotation=Quaternion.identity;
                }
                else
                {
                    item.SetParent(transform,false);
                    item.SetPositionAndRotation(sorted?SortedSlot(i):Pieces[i],Quaternion.Euler(0,sorted?0:i*71+19,0));
                }
            }
            // The preview borrows the same equipment. On exit, restore its
            // real position. A resumed request starts at storage without credit.
            if(story.waterPlan!=3)
            {
                cartMoving=false;
                cartParked=Step>TaskId.Pump;
            }
            bool connected=cartParked || preview;
            if(!cartMoving)
                tank.SetPositionAndRotation((connected?TankBase:TankStore)+TrolleyFloor,
                    connected?Quaternion.identity:CartHeading);
            deliveryHose.gameObject.SetActive(connected);
            bool wet=Step<=TaskId.Pump;
            pipe.gameObject.SetActive(true);
            DeployHose(0);
            puddle.gameObject.SetActive(wet);
            tank.gameObject.SetActive(!story.Complete);
            attendant.gameObject.SetActive(false);
            SyncDrain();
            Fluid(wet?0:1);
        }
    }
}
