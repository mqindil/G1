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
        const float PusherGap=.788f;
        static Vector3 PickupStand=>TankStore+TrolleyFloor+Vector3.left*PusherGap;
        Transform deliveryHose,pumpLight;
        static Vector3 SwitchPoint=>Pool+new Vector3(-.205f,.426f,-.915f);
        bool cartMoving,cartParked;
        static readonly Vector3 PumpSide=new(-1.73f,.024f,3.14f);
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
            for(int i=0;i<176;i++)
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
        void SoilStrip(Transform yard)
        {
            const int sides=64, rings=7;
            var vertices=new Vector3[1+sides*rings];
            var uv=new Vector2[vertices.Length];
            var faces=new int[3*sides*(2*rings-1)];
            Vector3 middle=SoilCentre+Vector3.up*.027f;
            vertices[0]=middle;
            var grass=new StreetMesh();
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
            soil.AddComponent<MeshRenderer>().sharedMaterial=Finish("825E42","Loam");
            StreetMesh.Place(yard,grass.Finish("Wild grass"),Vector3.zero);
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
            debris[id]=StreetMesh.Place(transform,patch.Finish("Windblown leaves"),Pieces[id]);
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
            for(int i=0;i<3;i++)
            {
                var bin=Group(fixedParts,Materials[i]+" tray",Bay(i));
                Box(bin,"Bin",0,.28f,0,.642f,.56f,.55f,BinPaint[i],true);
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
                BuildDebris(i);
            }
            puddle=Group(transform,"Standing water",Pool);
            var surface=Patch(puddle,"Silt and still water",.033f,.683f,.657f,.018f,"717B58","9D935F");
            for(int i=0;i<9;i++)
            {
                float x=.39f*Mathf.Sin(4*i+.46f);
                float z=.32f*Mathf.Cos(3*i);
                Ball(surface,"Broken reflection",new(x,.019f,z),new(.071f+.028f*(i%4),.005f,.011f),"C9C692");
                if(i%3==0)
                    Ball(surface,"Ripple",new(x+.021f,.018f,z+.024f),new(.057f,.004f,.008f),"AFB996");
            }
            poolEdge=puddle.gameObject.AddComponent<BoxCollider>();
            poolEdge.size=new(1.46f,.72f,1.48f);
            poolEdge.center=Vector3.up*.36f;
            pipe=Group(transform,"Intake",Pool);
            Rod(pipe,new(0,.071f,0),new(0,.10f,-.85f),.035f,"283E4B");
            deliveryHose=Group(pipe,"Sealed delivery line",Vector3.zero);
            Rod(deliveryHose,new(0,.10f,-.85f),TankBase-Pool+Vector3.up*.56f,.035f,"283E4B");
            Box(pipe,"Pump",0,.205f,-.912f,.42f,.41f,.37f,"236966",true);
            Box(pipe,"Sealed switch",-.19f,.412f,-.91f,.09f,.163f,.23f,"FFB63F");
            // Protective frame, inlet coupling and a visible running indicator.
            foreach(int s in new[]{-1,1})
            {
                Rod(pipe,new(s*.175f,.05f,-1.11f),new(s*.175f,.45f,-1.11f),.023f,"254841");
                Rod(pipe,new(s*.175f,.45f,-1.11f),new(s*.175f,.45f,-.736f),.023f,"254841");
            }
            Rod(pipe,new(0,.10f,-.714f),new(0,.10f,-.646f),.055f,"B7B8A8");
            for(int i=0;i<4;i++)
                Box(pipe,"Motor vent",.211f,.143f+.047f*i,-.912f,.011f,.014f,.217f,"163C40");
            pumpLight=Ball(pipe,"Running light",new(.098f,.414f,-.908f),new(.076f,.024f,.076f),"9BEAC6");
            tank=Group(transform,"Sealed service trolley",TankBase);
            Box(tank,"Trolley",0,.167f,0,.76f,.095f,.75f,"294247",true);
            foreach(int side in new[]{-1,1})
                Rod(tank,new(side*.264f,.18f,.306f),new(side*.264f,.94f,.421f),.024f,"284048");
            Rod(tank,new(-.277f,.94f,.421f),new(.277f,.94f,.421f),.028f,"284048");
            foreach(int s in new[]{-1,1}) foreach(int v in new[]{-1,1})
            {
                Rod(tank,new(s*.273f,.079f,v*.26f),new(s*.341f,.079f,v*.26f),.079f,"1C3537");
                Rod(tank,new(s*.341f,.079f,v*.26f),new(s*.349f,.079f,v*.26f),.034f,"89AAA5");
            }
            Shape(tank,"Closed tank",PrimitiveType.Cylinder,new(0,.685f,0),new(.688f,.469f,.688f),"325A71",true);
            Shape(tank,"Locking cap",PrimitiveType.Cylinder,new(0,1.17f,0),new(.719f,.048f,.719f),"E1A642");
            Box(tank,"Scale",.339f,.67f,0,.033f,.752f,.125f,"162C39");
            gauge=Box(tank,"Level",.361f,.67f,0,.018f,.01f,.089f,"9DE7E0");
            for(int i=0;i<=4;i++)
                Box(tank,"Level tick",.361f,.32f+.1775f*i,.064f,.016f,.011f,.032f,"F2E6C1");
            attendant=Resident("Walker",PumpSide,1.14f,65);
            caretaker=new FamilyRig(attendant,"Walker");
            BakeBlocks(fixedParts);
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

        void Fluid(float amount)
        {
            pumpLight.gameObject.SetActive(amount>0 && amount<1);
            float width=1-Ease(amount,.08f,1)*.994f;
            puddle.localScale=new Vector3(width,1-.46f*amount,width);
            gauge.localScale=new(.018f,.71f*amount+.01f,.089f);
            gauge.localPosition=new(.361f,.32f+.355f*amount,0);
        }

        void ShowResults()=>nurseryResults.gameObject.SetActive(!duel && story.NurseryResults);

        void SyncYard(bool preview=false)
        {
            DressHands();
            kitRack.gameObject.SetActive(!story.HasGrabber);
            trowelRack.gameObject.SetActive(!story.HasKit);
            for(int i=0;i<litter.Length;i++)
            {
                var item=litter[i];
                debris[i].gameObject.SetActive(!duel && (story.sorted & (1<<i))==0);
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
            pipe.gameObject.SetActive(wet);
            puddle.gameObject.SetActive(wet);
            tank.gameObject.SetActive(!story.Complete);
            attendant.gameObject.SetActive(onMission && preview);
            if(attendant.gameObject.activeSelf)
                attendant.SetPositionAndRotation(PumpSide,Quaternion.Euler(0,65,0));
            Fluid(wet?0:1);
        }
    }
}
