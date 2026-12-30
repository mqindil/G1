using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        static readonly string[] Options={
            "Paper collection","Leave outside",
            "Leave by the Nile","Plastic collection",
            "Local waste bin","Leave in the street",
            "By the Nile","Call water service",
            "Ask an adult","Take to the river"
        };
        static readonly string[] Destinations={
            "Find paper desk","Go to the lookout","Go to the river","Find bottle desk",
            "Find the bin","Go to the corner","Go to the river","Find the phone"
        };
        static readonly string[] Consequences={
            "Smoke can make breathing harder","Plastic can harm fish",
            "Blocked drains trap rain","Dirty water can harm river life"
        };
        static Vector3 Desk(int id)=>Services[id]+(id<2?Vector3.back*.86f:id==2?Vector3.right*.72f:Vector3.left*.83f);
        Transform parcel,riverToken;
        bool InTransit=>onMission && (story.RiverToken || Step==TaskId.Travel && story.delivered<3);
        static readonly Vector3 RiverScene=new(-23.54f,-.09f,PatioRoute.GateZ);
        static readonly Vector3 RippleCentre=RiverScene+new Vector3(2.94f,.03f,0);

        void CarryToken()
        {
            if(!riverToken || !riverToken.gameObject.activeSelf) return;
            // Keep the sealed symbol upright, with the bar at the curled palm.
            // A camera-relative crop in first person mirrors the harvest basket.
            if(first && !storyCamera)
                riverToken.SetPositionAndRotation(view.transform.TransformPoint(new(-.31f,-.116f,.72f)),
                    view.transform.rotation*Quaternion.Euler(0,66,0));
            else riverToken.SetPositionAndRotation(hamza.LeftHand.TransformPoint(new(.0395f,-.0535f,.009f)),
                hero.rotation*Quaternion.Euler(4*hamza.Sway,0,0));
        }

        void BuildDestinations()
        {
            var root=Group(transform,"Neighbourhood collection",Vector3.zero);
            for(int i=0;i<3;i++)
            {
                var desk=Group(root,i==2?"Residual waste":"Recycling desk",Desk(i));
                if(i==2) desk.localRotation=Quaternion.Euler(0,-90,0);
                Box(desk,"Receptacle",0,.45f,0,.79f,.9f,.60f,BinPaint[i],true);
                Box(desk,"Slot",0,.728f,.308f,.56f,.167f,.023f,"183C3F");
                Box(desk,"Lid",0,.927f,0,.854f,.071f,.654f,"284D55");
                var sample=Scrap(desk,i);
                sample.localPosition=new Vector3(0,.372f,.319f);
                sample.localRotation=Quaternion.Euler(90,0,0);
            }
            var post=Group(root,"Municipal service",Desk(3));
            Box(post,"Service pedestal",0,.596f,0,.48f,1.192f,.65f,"306472",true);
            Box(post,"Screen",.241f,.934f,0,.036f,.386f,.51f,"A4E1C2");
            Ball(post,"Call switch",new(.241f,.59f,0),new(.121f,.156f,.156f),"EAB253");
            var drain=Group(root,"Storm drain",Lookouts[2]+Vector3.right*1.63f);
            Box(drain,"Grate",0,.004f,0,.85f,.008f,.62f,"203636");
            for(int i=-4;i<=4;i++) Box(drain,"Grille",i*.088f,.013f,0,.039f,.016f,.63f,"84908A");
            BakeBlocks(root);
            // A solid mission token with no removable lid, liquid or pour animation.
            riverToken=Group(transform,"River choice symbol",Vector3.zero);
            Box(riverToken,"Sealed case",0,-.214f,0,.203f,.252f,.293f,"346C80");
            Rod(riverToken,new(0,0,-.094f),new(0,0,.094f),.014f,"274644");
            foreach(int side in new[]{-1,1})
            {
                Rod(riverToken,new(0,0,side*.094f),new(0,-.101f,side*.094f),.013f,"274644");
                Box(riverToken,"Safety band",0,-.21f+side*.107f,0,.211f,.022f,.305f,"E6B050");
                Ball(riverToken,"Water badge",new(side*.102f,-.23f,0),new(.014f,.085f,.088f),"B8EDDE");
                Ball(riverToken,"Water bead",new(side*.102f,-.195f,0),new(.015f,.077f,.049f),"B8EDDE");
            }
            riverToken.gameObject.SetActive(false);
            parcel=Group(hamza.LeftHand,"Return tote",Vector3.zero);
            Box(parcel,"Canvas bag",0,-.311f,0,.28f,.295f,.36f,"D9B582");
            foreach(int sign in new[]{-1,1})
                Rod(parcel,Vector3.down*.068f,new(0,-.174f,sign*.137f),.014f,"447668");
        }

        void Pack()
        {
            riverToken.gameObject.SetActive(onMission && story.RiverToken);
            CarryToken();
            parcel.gameObject.SetActive(InTransit && !story.RiverToken);
            if(!parcel.gameObject.activeSelf) return;
            for(int i=story.delivered;i<litter.Length;i+=3)
            {
                var item=litter[i];
                item.SetParent(parcel,false);
                item.localPosition=new(0,-.164f,i==story.delivered?-.077f:.077f);
                item.localRotation=Quaternion.Euler(0,0,16);
                item.gameObject.SetActive(true);
            }
        }

        IEnumerator VisitDestination()
        {
            int kind=story.delivered;
            bool accepted=story.ServiceRoute;
            if(!accepted) { yield return WrongTurn(kind); yield break; }
            {
                bool wasFirst=first;
                if(first) ToggleCamera();
                var desk=Desk(kind);
                yield return SettleAt(desk,false,.65f);
                // Don't perform the handoff through a pedestrian or a counter.
                if(Flat(hero.position,desk)>.815f)
                {
                    if(wasFirst) ToggleCamera();
                    RouteToGoal(true);
                    yield break;
                }
                if(kind==3) yield return CallService();
                else yield return ReturnItems(kind);
                if(wasFirst) ToggleCamera();
            }
            Checkpoint(TaskId.Travel);
            Celebrate();
            yield return Review(kind);
            yield return Lesson(story.Complete?6:7,story.Complete?2.45f:1.35f);
            // All routes return to the same collection point for the next
            // choice. A failed route leaves both groups of items untouched.
            if(story.Complete)
            {
                storyCamera=false;
                busy=false;
                Home();
            }
        }

        IEnumerator ReturnItems(int kind)
        {
            var end=Desk(kind)+Vector3.up*.73f+(kind==2?Vector3.left:Vector3.forward)*.323f;
            var from=hero.rotation;
            var dir=end-hero.position;
            dir.y=0;
            var facing=dir.sqrMagnitude>.001f?Quaternion.LookRotation(dir):from;
            for(int i=kind;i<litter.Length;i+=3)
            {
                var item=litter[i];
                Vector3 origin=item.position;
                item.SetParent(transform,true);
                for(float t=0;t<1;t+=Time.deltaTime/1.02f)
                {
                    if(i==kind) hero.rotation=Quaternion.Slerp(from,facing,Ease(t,0,.32f));
                    float f=Ease(t,.1f,.91f);
                    var point=Vector3.Lerp(origin,end,f)+Vector3.up*(.446f*Mathf.Sin(f*Mathf.PI));
                    hamza.Grip(point+Vector3.up*.088f,facing);
                    item.SetPositionAndRotation(point,facing);
                    item.localScale=Vector3.one*(1-Ease(t,.81f,1));
                    yield return null;
                }
                item.gameObject.SetActive(false);
                item.localScale=Vector3.one;
            }
            hamza.ResetPose();
        }

        IEnumerator CallService()
        {
            var start=hero.rotation;
            for(float t=0;t<1;t+=Time.deltaTime/1.16f)
            {
                hero.rotation=Quaternion.Slerp(start,Quaternion.Euler(0,-90,0),Ease(t,0,.46f));
                hamza.Grip(Vector3.Lerp(hero.TransformPoint(GripOffset),Desk(3)+new Vector3(.313f,.59f,0),
                    Mathf.Sin(t*Mathf.PI)),hero.rotation);
                yield return null;
            }
            hamza.ResetPose();
            attendant.gameObject.SetActive(true);
            attendant.position=TankBase+TrolleyFloor+Vector3.forward*PusherGap;
            attendant.rotation=Quaternion.Euler(0,180,0);
            caretaker.ResetPose();
            for(float t=0;t<1;t+=FilmDelta/5.11f)
            {
                var angle=Quaternion.Slerp(Quaternion.identity,CartHeading,Ease(t,0,.31f));
                Transport(attendant,caretaker,Vector3.Lerp(TankBase,TankStore,Ease(t,.31f,.98f)),angle);
                Shot(tank.position+new Vector3(1.23f,1.71f,2.93f),tank.position+new Vector3(-.24f,.77f,.21f),51);
                cutFade=Ease(t,.87f,.99f);
                yield return null;
            }
            cutFade=0;
        }

        // Temporary models and camera only. No fire, ignition, real-world
        // dumping or permanent changes to the player's inventory.
        IEnumerator RiskStill(int kind)
        {
            yield return Simulation(kind,true);
        }

        // A projected decision mark resolves into a ripple beyond the rail.
        // The real tote, sealed token, hands and trolley never enter the water.
        IEnumerator RiverTransition(int kind)
        {
            negative=true;
            filmKind=kind;
            outcomeLabel=kind==3?"Dirty water":"Plastic waste";
            bool here=story.AtRiverBranch && AtGoal;
            var effect=imaginarySet=Group(transform,"Imagined branch",RippleCentre);
            var ring=Group(effect,"Surface ripple",Vector3.zero);
            for(int i=0;i<16;i++)
            {
                float a=i*22.5f;
                Box(ring,"Ripple arc",.35f*Mathf.Sin(a*Mathf.Deg2Rad),0,.35f*Mathf.Cos(a*Mathf.Deg2Rad),
                    .141f,.009f,.019f,"C2E9DC").localRotation=Quaternion.Euler(0,a,0);
            }
            var symbol=Ball(effect,"Imagined impact",Vector3.zero,Vector3.one,kind==1?"4EAABB":"99875A");
            var mark=here?(kind==3?riverToken.position-Vector3.up*.19f:parcel.position-Vector3.up*.24f)
                :RiverView+Vector3.up*.78f;
            for(float t=0;t<1;t+=FilmDelta/1.92f)
            {
                float pan=Ease(t,.09f,.97f),fall=Ease(t,.18f,.68f),spread=Ease(t,.60f,.98f);
                Vector3 pulse=Vector3.Lerp(mark,RippleCentre,fall)+Vector3.up*(1.26f*Mathf.Sin(fall*Mathf.PI));
                symbol.position=pulse;
                symbol.localScale=new Vector3(.24f+.63f*spread,.23f*(1-spread),.24f+.39f*spread)*Ease(t,.09f,.24f);
                ring.localScale=Vector3.one*spread;
                var focus=RiverScene+Vector3.right*(kind==3?2.01f:0);
                Shot(Vector3.Lerp(RiverView+new Vector3(.94f,1.71f,-1.83f),focus+new Vector3(.85f,2.32f,-2.61f),pan),
                    Vector3.Lerp(mark+Vector3.up*.36f,focus,pan),54);
                yield return null;
            }
            effect.gameObject.SetActive(false);
            Destroy(effect.gameObject);
            imaginarySet=null;
            outcomeLabel=null;
        }

        IEnumerator Simulation(int kind,bool still=false)
        {
            bool prior=isWhatIfPreview;
            isWhatIfPreview=true;
            try { yield return SimulateOutcome(kind,still); }
            finally { isWhatIfPreview=prior; }
        }

        IEnumerator SimulateOutcome(int kind,bool still)
        {
            outcomeLabel=null;
            filmKind=kind;
            bool river=kind==1 || kind==3;
            Vector3 anchor=river?RiverScene:
                kind==2?Lookouts[2]+Vector3.right*1.63f:new Vector3(-1.44f,.032f,-14.27f);
            negative=!still;
            if(river && !still) yield return RiverTransition(kind);
            if(kind==0 && !still) yield return StreetCollection(anchor);
            if(kind==0) anchor=new Vector3(-1.21f,.032f,-14.16f);
            var root=imaginarySet=Group(transform,"What if",anchor);
            var moving=new Transform[kind==3?3:12];
            if(kind==3 && !suspendedSilt)
                suspendedSilt=Contour("River plume",1,1,.003f,"776744","509290");
            for(int i=0;i<moving.Length;i++)
            {
                moving[i]=kind switch {
                    0=>Ball(root,"Drifting smoke",Vector3.zero,Vector3.one,i%2==0?"676F71":"898482"),
                    3=>StreetMesh.Place(root,suspendedSilt,Vector3.zero),
                    _=>Scrap(root,kind)
                };
            }
            Transform backwater=null;
            Transform[] rain=null;
            var fish=river?RiverLife(root):null;
            var wings=kind==3 && !still?new Transform[2]:null;
            var bird=wings!=null?Dove(root,wings):null;
            AirScene air=kind==0?new AirScene(root,StandIn(vendorRig,root)):null;
            if(kind==2)
            {
                if(!drainWater) drainWater=Contour("Trapped rain",1.33f,1.04f,.045f,"587580","829691");
                backwater=StreetMesh.Place(root,drainWater,Vector3.up*.006f);
                rain=new Transform[22];
                for(int i=0;i<rain.Length;i++)
                    rain[i]=Ball(root,"Rain",Vector3.zero,Vector3.one,"ABDADE");
            }
            for(float t=still?.73f:0;t<1;t+=FilmDelta/(kind==0?6.55f:kind==3?5.68f:4.91f))
            {
                if(river)
                {
                    float wide=Ease(t,.04f,.82f);
                    var focus=anchor+Vector3.right*(kind==3?Mathf.Lerp(2.01f,.32f,wide):0);
                    Shot(focus+new Vector3(.85f+1.08f*wide,2.32f+1.07f*wide,-2.61f),focus,54);
                    SwimAway(fish,t);
                    if(bird) BirdAtWater(bird,wings,t,anchor);
                }
                else if(kind==0)
                {
                    if(t>.38f) outcomeLabel=null;
                    air.Pose(t);
                    var watch=anchor+new Vector3(.68f+1.03f*t,1.26f,0);
                    Shot(watch+new Vector3(-.78f,1.06f,4.65f-1.66f*t),watch,51);
                }
                else
                {
                    Shot(anchor+new Vector3(-1.21f,1.63f,-1.19f+t*.59f),anchor,55);
                    float level=Ease(t,.41f,.89f);
                    backwater.localScale=new Vector3(level,level,level);
                    // A downpour meets the already blocked grate. Each drop
                    // flattens to a small surface splash on impact.
                    for(int j=0;j<rain.Length;j++)
                    {
                        float fall=Mathf.Repeat(t*9+j*.537f,1);
                        float splash=Ease(fall,.82f,.97f);
                        rain[j].localPosition=new(.91f*Mathf.Sin(17*j+.76f),.052f+1.46f*Mathf.Max(0,1-fall/.82f),
                            .74f*Mathf.Sin(23*j)+.14f*fall);
                        rain[j].localScale=Vector3.Lerp(new(.011f,.133f,.011f),new(.093f,.007f,.054f),splash)
                            *Ease(t,.26f,.43f)*(1-Ease(t,.84f,.99f));
                    }
                }
                for(int i=0;i<moving.Length;i++)
                {
                    var obj=moving[i];
                    float f=Ease(t,i*.043f,.41f+i*.043f);
                    Vector3 radial=new(Mathf.Sin(i*2.4f),0,Mathf.Cos(i*2.4f));
                    if(kind==0)
                    {
                        float age=Mathf.Repeat(t*1.57f+i*.327f,1);
                        float size=(.22f+.54f*age)*Ease(age,0,.24f)*(1-Ease(age,.65f,1))*
                            Ease(t,0,.11f)*(1-Ease(t,.73f,1));
                        obj.localScale=new Vector3(1.25f,.77f,1)*size;
                        obj.localPosition=radial*age*.27f+new Vector3(2.11f*age*age,
                            .13f+2.24f*age,.131f*Mathf.Sin(14*t+i));
                    }
                    else if(kind==3)
                    {
                        // Three staggered lobes share a mesh. Lead with
                        // the source and let the wider edge follow the current.
                        float extent=Ease(t,i*.123f,.72f+i*.124f);
                        float width=Ease(t,.11f+i*.139f,.79f+i*.094f);
                        float distance=3.12f-.82f*i;
                        float radius=i==0?.17f+extent*1.01f:1.09f*extent;
                        if(i==0) width=.24f+.76f*width;
                        obj.localPosition=new(distance-radius,.022f+i*.004f,
                            .15f*Mathf.Sin(t*5+i)*width+.15f*i);
                        obj.localScale=new(radius,1,width*(.61f+.342f*i));
                    }
                    else
                    {
                        obj.localScale=Vector3.one*f;
                        Vector3 flow=kind==2?Vector3.forward*1.7f:Vector3.right*2.94f;
                        obj.localPosition=radial*(kind==2?.275f:.73f+.039f*i)*f+
                            Vector3.up*(kind==2?.024f+i*.009f:-.007f+.013f*Mathf.Sin(14*t+i))+flow*(1-f);
                        if(kind==1)
                        {
                            obj.localPosition+=Vector3.forward*(.093f*Mathf.Sin(7*t+i)*f);
                            obj.localRotation=Quaternion.Euler(6*Mathf.Sin(14*t+i),57*i+t*34,9*Mathf.Cos(i+12*t));
                        }
                        else obj.localRotation=Quaternion.Euler(0,57*i+f*32,0);
                    }
                }
                if(still) break;
                yield return null;
            }
            // Keep the school and the spreading edge together in the summary.
            if(river)
            {
                // A separate still camera must not flash its framing into the film.
                yield return ReviewPhoto(1,anchor+new Vector3(1.19f,3.91f,-2.32f),anchor+new Vector3(.35f,0,-.24f),51);
            }
            else yield return ReviewPhoto(1,eye,subject,lens);
            if(bird) yield return CareCutaway(root,bird,wings);
            outcomeLabel=null;
            negative=false;
            root.gameObject.SetActive(false);
            Destroy(root.gameObject);
        }

        bool negative;
    }
}
