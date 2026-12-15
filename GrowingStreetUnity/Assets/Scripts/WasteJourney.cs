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
            "Paper desk","Street lookout","Nile overlook","Bottle desk",
            "Waste bin","Street corner","Nile overlook","Service call point"
        };
        static readonly string[] Consequences={
            "Smoke can make breathing harder","Plastic can harm fish",
            "Blocked drains trap rain","Dirty water can harm river life"
        };
        static Vector3 Desk(int id)=>Services[id]+(id<2?Vector3.back*.86f:id==2?Vector3.right*.72f:Vector3.left*.83f);
        Transform parcel;
        bool InTransit=>onMission && Step==TaskId.Travel && story.delivered<3;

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
            parcel=Group(hamza.LeftHand,"Return tote",Vector3.zero);
            Box(parcel,"Canvas bag",0,-.311f,0,.28f,.295f,.36f,"D9B582");
            foreach(int sign in new[]{-1,1})
                Rod(parcel,Vector3.down*.068f,new(0,-.174f,sign*.137f),.014f,"447668");
        }

        void Pack()
        {
            parcel.gameObject.SetActive(InTransit);
            if(!InTransit) return;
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
            attendant.position=TankBase+Vector3.forward*.766f;
            attendant.rotation=Quaternion.identity;
            for(float t=0;t<1;t+=Time.deltaTime/4.17f)
            {
                Vector3 prev=attendant.position;
                float travel=3.28f*Ease(t,.07f,.94f);
                tank.position=TankBase+Vector3.forward*travel;
                attendant.position=tank.position+Vector3.forward*.766f;
                caretaker.Travel(attendant.position-prev,0);
                caretaker.LeftArm.localRotation=Quaternion.Euler(39,0,-15);
                caretaker.RightArm.localRotation=Quaternion.Euler(39,0,15);
                Shot(tank.position+new Vector3(2.68f,1.75f,-1.12f),tank.position+new Vector3(0,.75f,.35f),51);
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

        IEnumerator Simulation(int kind,bool still=false)
        {
            outcomeLabel=null;
            filmKind=kind;
            bool river=kind==1 || kind==3;
            Vector3 anchor=river?new Vector3(-23.54f,-.09f,1.42f):
                kind==2?Lookouts[2]+Vector3.right*1.63f:new Vector3(-1.44f,.032f,-14.27f);
            negative=!still;
            if(kind==0 && !still) yield return StreetCollection(anchor);
            if(kind==0) anchor=new Vector3(-1.21f,.032f,-14.16f);
            var root=imaginarySet=Group(transform,"What if",anchor);
            var moving=new Transform[12];
            for(int i=0;i<moving.Length;i++)
            {
                if(kind==0 || kind==3)
                    moving[i]=Ball(root,"Pollution",Vector3.zero,Vector3.one,i%2==0?"676F71":kind==0?"898482":"706343");
                else moving[i]=Scrap(root,kind);
            }
            Transform fish=null,backwater=null;
            AirScene air=kind==0?new AirScene(root,walks[3].rig):null;
            if(kind==3)
                for(int i=0;i<4;i++)
                {
                    var drop=moving[i];
                    drop.localPosition=new Vector3(1.73f,0,-.1f);
                    drop.localScale=Vector3.zero;
                }
            if(river)
            {
                fish=Group(root,"Tilapia",Vector3.zero);
                Ball(fish,"Fish",Vector3.zero,new(.25f,.18f,.59f),"DF934B");
                Ball(fish,"Fin",new(0,0,-.3f),new(.24f,.16f,.12f),"CC7047");
                Ball(fish,"Eye",new(.081f,.059f,.144f),Vector3.one*.039f,"203C44");
            }
            if(kind==2) backwater=Ball(root,"Backed up water",Vector3.zero,Vector3.one,"608C97");
            for(float t=still?.82f:0;t<1;t+=FilmDelta/(kind==0?6.55f:4.91f))
            {
                if(river)
                {
                    Shot(anchor+new Vector3(3.44f-1.02f*t,1.91f+.84f*t,-1.17f),anchor,53);
                    float escape=Ease(t,.43f,.91f);
                    fish.localPosition=new(.63f+.12f*Mathf.Sin(t*11),.012f,-.88f+1.21f*t-2.68f*escape);
                    fish.localRotation=Quaternion.Euler(0,Mathf.Sin(t*42)*11+180*Ease(t,.40f,.58f),0);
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
                    backwater.localScale=new Vector3(1.54f,.092f,1.82f)*Ease(t,.41f,.89f);
                }
                for(int i=0;i<moving.Length;i++)
                {
                    var obj=moving[i];
                    float f=Ease(t,i*.043f,.41f+i*.043f);
                    Vector3 radial=new(Mathf.Sin(i*2.4f),0,Mathf.Cos(i*2.4f));
                    if(kind==0)
                    {
                        obj.localScale=Vector3.one*f*(.31f+.58f*t);
                        obj.localPosition=radial*f*.39f+new Vector3(t*f*2.08f,.18f+f*(.92f+i*.219f)+t*.42f,0);
                    }
                    else if(kind==3)
                    {
                        obj.localScale=new Vector3(1.34f,.056f,1.23f)*f;
                        obj.localPosition=radial*f*(.28f+.088f*i)+Vector3.right*1.72f*(1-f);
                        obj.localRotation=Quaternion.Euler(0,t*39+i*41,0);
                    }
                    else
                    {
                        obj.localScale=Vector3.one*f;
                        obj.localPosition=radial*(kind==2?.275f:.73f+.039f*i)+Vector3.up*(kind==2?.024f+i*.012f:-.027f+.027f*Mathf.Sin(14*t+i))
                            +Vector3.forward*(1-f)*1.7f;
                        obj.localRotation=Quaternion.Euler(0,57*i+t*26,0);
                    }
                }
                if(still) break;
                yield return null;
            }
            yield return Photograph(1,eye,subject,lens);
            if(kind==3 && !still) yield return CareCutaway(root);
            outcomeLabel=null;
            negative=false;
            root.gameObject.SetActive(false);
            Destroy(root.gameObject);
        }

        bool negative;
    }
}
