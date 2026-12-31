using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        Transform tree,rootBall,earthCap,moisture,plotMarker;
        Mesh youngTree;
        const float FigHeight=GardenReach.FigHeight, BulbHeight=.042f, SoilHeight=.034f;
        // A field initializer in another partial can read Plot before its
        // initializer and silently put the entire lesson at the world origin.
        static Vector3 RootPoint=>Plot+Vector3.up*FigHeight;
        readonly Transform[] crumbs=new Transform[7];

        static Transform FigRoots(Transform host,Vector3 at)
        {
            var clump=Group(host,"Fig roots",at);
            Ball(clump,"Root ball",Vector3.zero,new(.236f,.143f,.223f),"61402C");
            for(int i=0;i<6;i++)
            {
                var outwards=Quaternion.Euler(0,i*60+13,0)*Vector3.forward;
                var bend=outwards*.091f+Vector3.up*.046f;
                Rod(clump,Vector3.up*.059f,bend,.008f,"C59158");
                Rod(clump,bend,outwards*.118f-Vector3.up*(.042f+.009f*(i%3)),.006f,"AF7946");
            }
            return clump;
        }

        // Absolute sample, shared by practice, seek, replay and checkpoint restore.
        void FigSoil(float open,bool showRoots,float lift=0)
        {
            plotMarker.gameObject.SetActive(open>.01f);
            plotMarker.localScale=new(open,1,open);
            earthCap.gameObject.SetActive(open<.99f);
            earthCap.localScale=new(1-open,.96f-.63f*open,1-open);
            rootBall.gameObject.SetActive(showRoots && open>.16f);
            rootBall.localPosition=Vector3.up*(BulbHeight+lift-.044f*(1-open));
            for(int i=0;i<crumbs.Length;i++)
            {
                var part=crumbs[i];
                part.gameObject.SetActive(open>.005f);
                float u=Ease(open,0,.80f+(i%3)*.1f);
                float arc=Mathf.Sin(u*Mathf.PI);
                part.localPosition=new Vector3(.047f+u*(.189f+.063f*(i%2)),
                    .032f+.021f*u+arc*(.024f+.008f*(i%3)),(i-3)*(.022f+.035f*u));
            }
        }

        // Uneven feathered contours for soil, pooled water and spreading silt.
        static Transform Patch(Transform parent,string name,float y,float x,float z,float relief,
                               string centre,string edge)
        {
            return StreetMesh.Place(parent,Contour(name,x,z,relief,centre,edge),Vector3.up*y);
        }

        static Mesh Contour(string name,float x,float z,float relief,string centre,string edge)
        {
            const int sides=44;
            var mesh=new StreetMesh();
            mesh.Vertex(Vector3.up*relief,ColorOf(centre));
            for(int band=0;band<3;band++)
            for(int i=0;i<sides;i++)
            {
                float a=i*(Mathf.PI*2/sides);
                float r=(1+.078f*Mathf.Sin(5*a)+.061f*Mathf.Sin(3*a+.9f)+.028f*Mathf.Sin(9*a))
                    *(band==0?.54f:band==1?.86f:1);
                int k=mesh.Count, next=k+(i==sides-1?1-sides:1);
                mesh.Vertex(new Vector3(x*r*Mathf.Sin(a),relief*(band==0?.95f:band==1?.57f:0),
                    z*r*Mathf.Cos(a)),Color.Lerp(ColorOf(centre),ColorOf(edge),band==0?.12f:band==1?.61f:1));
                if(band==0) mesh.Face(0,k,next);
                else mesh.Quad(k-sides,k,next,next-sides);
            }
            return mesh.Finish(name);
        }
        static Mesh FigTree()
        {
            var mesh=new StreetMesh();
            void Twig(Vector3 start,Vector3 end,float width)
            {
                var q=Quaternion.FromToRotation(Vector3.up,end-start);
                for(int j=0;j<7;j++)
                {
                    var a=q*Quaternion.Euler(0,j*360f/7f,0)*Vector3.right*width;
                    var b=q*Quaternion.Euler(0,(j+1)*360f/7f,0)*Vector3.right*width;
                    mesh.Panel(start+a,start+b,end+b*.61f,end+a*.61f,ColorOf(j%2==0?"81543C":"926742"));
                }
            }
            var bend=new Vector3(.04f,.68f,.025f);
            Twig(new(0,-.1f,0),bend,.053f);
            Twig(bend,new(0,1.62f,0),.034f);
            for(int i=0;i<14;i++)
            {
                float u=i/14f;
                var basePoint=Vector3.Lerp(bend,new(0,1.62f,0),u);
                Quaternion axis=Quaternion.Euler(0,137.51f*i,0);
                var joint=basePoint+axis*new Vector3(.024f,.16f,.19f-.11f*u);
                var end=joint+axis*new Vector3(.04f,.13f+.06f*Mathf.Sin(i),.224f-.14f*u);
                Twig(basePoint,joint,.015f);
                Twig(joint,end,.011f);
                for(int j=0;j<9;j++)
                {
                    var p=Vector3.Lerp(joint,end,j/8f);
                    var q=axis*Quaternion.Euler(-25+22*Mathf.Sin(j*4+i),j*137.5f,12*Mathf.Sin(i+j));
                    var tip=p+q*Vector3.forward*(.187f+.034f*Mathf.Sin(i*12+j));
                    var mid=Vector3.Lerp(p,tip,.5f)+Vector3.up*.039f;
                    var l=mid+q*new Vector3(-.058f,-.016f,-.014f);
                    var r=mid+q*new Vector3(.058f,-.016f,-.014f);
                    Color32 light=ColorOf((i+j)%2==0?"85B949":"65A241");
                    Color32 shade=ColorOf(i%3==0?"497E35":"3C8447");
                    mesh.Panel(p,l,tip,mid,light);
                    mesh.Panel(p,mid,tip,r,shade);
                    mesh.Panel(mid,tip,l,p,shade);
                    mesh.Panel(r,tip,mid,p,shade);
                }
            }
            return mesh.Finish("Young fig");
        }

        void ShapeLooseSoil()
        {
            // The seven settled clumps and the moving soil share a silhouette.
            for(int i=0;i<crumbs.Length;i++)
            {
                crumbs[i].GetComponent<MeshFilter>().sharedMesh=EarthFragment();
                crumbs[i].localRotation=Quaternion.Euler(i%2*15,137*i,9*(i%3-1));
                crumbs[i].localScale=Vector3.Scale(crumbs[i].localScale,new Vector3(1.1f,1.25f,1.1f));
            }
        }

        void BuildOrchard()
        {
            youngTree=FigTree();
            var bed=Group(transform,"Restored ground",Plot);
            var weeds=new StreetMesh();
            for(int i=0;i<9;i++)
            {
                Vector3 root=Quaternion.Euler(0,137*i,0)*Vector3.forward*(.022f*i);
                for(int j=0;j<7;j++)
                {
                    Vector3 outward=Quaternion.Euler(0,51*j+81*i,0)*Vector3.forward;
                    Leaf(weeds,root,outward*(.052f+.011f*j)+Vector3.up*(.18f-.023f*j),
                        .014f,ColorOf(j%2==0?"958243":"AEA052"));
                }
            }
            plotWeeds=StreetMesh.Place(bed,OwnStationMesh(weeds.Finish("Tangled roots")),Vector3.up*.029f);
            plotMarker=Patch(bed,"Open soil",SoilHeight+.004f,.226f,.199f,.004f,"241715","704A31");
            earthCap=Patch(bed,"Crumbled soil",SoilHeight,.29f,.254f,.054f,"6A4B35","956445");
            moisture=Patch(bed,"Damp earth",SoilHeight+.005f,.42f,.37f,.061f,"4A3323","6A4B35");
            rootBall=FigRoots(bed,Vector3.up*BulbHeight);
            for(int i=0;i<crumbs.Length;i++)
                crumbs[i]=Ball(bed,"Loose earth",Vector3.zero,new(.078f+.016f*(i%3),.046f+.015f*(i%2),.084f),
                    i%2==0?"936441":"755039");
            ShapeLooseSoil();
            tree=StreetMesh.Place(bed,youngTree,Vector3.up*FigHeight);
            var trunk=bed.gameObject.AddComponent<CapsuleCollider>();
            trunk.center=new(.015f,.35f,.012f);
            trunk.radius=.117f;
            trunk.height=.69f;
            trunk.enabled=false;
            figGuard=trunk;
        }

        CapsuleCollider figGuard;
        void Dampen(float fraction)
        {
            moisture.gameObject.SetActive(fraction>0);
            moisture.localScale=new(fraction,1,fraction);
        }

        // Absolute samples also support replay, interrupted strokes and cold loads.
        void ClearRoots(float sweep)
        {
            float u=Ease(sweep,0,.72f);
            bool visible=u<1 && !duel;
            if(plotWeeds.gameObject.activeSelf!=visible) plotWeeds.gameObject.SetActive(visible);
            if(!visible) return;
            plotWeeds.localPosition=new Vector3(.207f*u,.029f+.099f*Mathf.Sin(u*Mathf.PI),0);
            plotWeeds.localRotation=Quaternion.Euler(0,0,-68*u);
            plotWeeds.localScale=Vector3.one*(1-Ease(u,.44f,1));
        }

        void ShowTree()
        {
            SyncRows(story.drainLesson && Step>=TaskId.Fill,story.Restored?1:0);
            ClearRoots(Step<=TaskId.Dig?0:1);
            bool planted=Step>=TaskId.Cover;
            tree.gameObject.SetActive(planted);
            FigSoil(Step is TaskId.Place or TaskId.Cover?1:0,Step==TaskId.Cover);
            figGuard.enabled=planted;
            earthCap.gameObject.SetActive(Step==TaskId.Dig || Step>TaskId.Cover);
            Dampen(Step>=TaskId.Home?1:0);
            float growth=story.Restored?.79f+.069f*story.delivered+.06f*StreetProgress:
                Step==TaskId.Visit?.343f:.334f;
            tree.localScale=Vector3.one*growth;
        }

        IEnumerator TreeWork(TaskId step)
        {
            bool fill=step==TaskId.Fill;
            Vector3 target=fill?Tap:Plot;
            chosen=fill?3:1;
            float distance=step==TaskId.Place?GardenReach.PlantReach:GardenReach.GroundReach;
            yield return SettleAt(target,fill,distance);
            float gap=Flat(hero.position,target);
            // Test the front of the blue fountain, never the sealed trolley.
            if(fill?!ClearToWork(target,true):gap<.46f || gap>distance+(step==TaskId.Place?.04f:.08f))
            {
                RouteToGoal(true);
                yield break;
            }
            if(step==TaskId.Place)
            {
                var cutting=held.GetChild(0);
                for(float t=0;t<1;t+=Time.deltaTime/1.61f)
                {
                    float f=Ease(t,.04f,.72f);
                    float bend=f*(1-Ease(t,.74f,1));
                    workCamera=bend;
                    ReachGround(bend);
                    var rest=first?FirstGrip():hero.TransformPoint(GripOffset);
                    hand.SetPositionAndRotation(Vector3.Lerp(rest,RootPoint+Vector3.up*GardenReach.StemGrip,bend),hero.rotation);
                    if(!first) FitTool();
                    // Keep the trunk in the grip until planted, then release it as the arm rises.
                    // Match the planted mesh orientation before changing from hand to plot.
                    cutting.rotation=Quaternion.Slerp(hero.rotation,Quaternion.identity,f);
                    if(f>=1) cutting.position=RootPoint;
                    yield return null;
                }
                cutting.localPosition=Vector3.down*GardenReach.StemGrip;
                cutting.localRotation=Quaternion.identity;
                ReachGround(0);
                workCamera=0;
            }
            else
            {
                var action=step switch { TaskId.Dig=>Act.Dig,TaskId.Cover=>Act.Cover,TaskId.Fill=>Act.Fill,_=>Act.Water };
                if(story.drainLesson && step==TaskId.Irrigate)
                    yield return DayPrompt(DayPanel.Water);
                yield return ActOut(action,target);
                if(story.drainLesson && step==TaskId.Cover)
                {
                    yield return DayPrompt(DayPanel.Seeds);
                    SyncRows(true,0);
                }
            }
            if(!fill) Equip(Tool.Hand);
            Checkpoint(step);
            if(step==TaskId.Irrigate) yield return Dusk();
        }

        IEnumerator Dusk()
        {
            for(float t=0;t<1;t+=Time.deltaTime/4.64f)
            {
                float f=Ease(t,0,1);
                SetDaylight(f*.5f);
                Shot(Plot+new Vector3(1.37f+f,1.32f+f*1.42f,2.06f+.73f*f),
                    Vector3.Lerp(RootPoint+Vector3.up*.38f,new Vector3(-1.28f,2.52f,-6.23f),f),51+f*8);
                yield return null;
            }
            SetDaylight(.5f);
        }

        IEnumerator SleepInRoom()
        {
            bool wasFirst=first;
            if(first) ToggleCamera();
            body.enabled=false;
            Vector3 start=hero.position;
            var initial=hero.rotation;
            var end=Bedroom.Bed+new Vector3(0,.73f,.68f);
            for(float t=0;t<1;t+=Time.deltaTime/4.57f)
            {
                float sit=Ease(t,0,.22f),rest=Ease(t,.22f,.49f);
                var sitting=Bedroom.Bed+new Vector3(.44f,.045f,.18f);
                hero.position=Vector3.Lerp(Vector3.Lerp(start,sitting,sit),end,rest);
                // Local up turns towards the pillow. The face turns upwards.
                hero.rotation=Quaternion.Slerp(Quaternion.Slerp(initial,Quaternion.Euler(0,90,0),sit),
                    Quaternion.Euler(-90,0,0),rest);
                hamza.Crouch(.67f*sit*(1-rest));
                Shot(Bedroom.Bed+new Vector3(1.23f,1.99f,1.051f),Bedroom.Bed+Vector3.up*.81f,57);
                cutFade=Ease(t,.48f,.62f)*(1-Ease(t,.81f,1));
                SetDaylight(.5f+.5f*Ease(t,.62f,.94f));
                yield return null;
            }
            cutFade=0;
            hero.SetPositionAndRotation(Bedroom.Wake,Quaternion.identity);
            hamza.ResetPose();
            hamza.SetHipHeight(0);
            hamza.ResetSteps();
            body.enabled=true;
            if(wasFirst) ToggleCamera();
            ResetBoom();
            Checkpoint(TaskId.Sleep);
        }

        IEnumerator Weeks()
        {
            bool wasFirst=first;
            if(first) ToggleCamera();
            yield return SettleAt(Plot,false,GardenReach.GroundReach);
            CreateEffects();
            Equip(Tool.Can);
            // Keep the grip under the same reach solver as interactive watering.
            var rest=hero.TransformPoint(GripOffset);
            int lastPour=-1;
            float duration=story.drainLesson?14:9.4f;
            for(float t=0;t<1;t+=Time.deltaTime/duration)
            {
                filmTime=t;
                if(story.drainLesson) SyncRows(true,t);
                float week=Mathf.Repeat(t*4,1);
                SetDaylight(Mathf.InverseLerp(.36f,1,week));
                var orbit=hero.rotation*Quaternion.Euler(0,64+t*49,0)*Vector3.forward;
                Shot(Plot+orbit*(2.64f+t*.46f)+Vector3.up*(1.23f+.53f*t),
                    RootPoint+Vector3.up*(.42f+.44f*t)-hero.forward*.39f,49);
                tree.localScale=Vector3.one*Mathf.Lerp(.343f,.79f,Ease(t,.08f,1));
                tree.localRotation=Quaternion.Euler(0,0,2*Mathf.Sin(27*t));
                float jet=Ease(week,.06f,.14f)*(1-Ease(week,.28f,.38f));
                float reach=Ease(week,0,.10f)*(1-Ease(week,.34f,.46f));
                float sweep=Ease(week,.07f,.35f);
                hamza.Crouch(.28f*reach);
                hamza.Chest.localRotation=Quaternion.Euler(17*reach,-15*reach,-4*reach);
                var aim=RootPoint-hero.forward*.34f+Vector3.up*.64f+hero.right*(.18f-.29f*sweep);
                hand.SetPositionAndRotation(Vector3.Lerp(rest,aim,reach),
                    hero.rotation*Quaternion.Euler(32*reach+5*jet,0,4*reach));
                FitTool();
                ShowCan(1-sweep);
                if(jet>.2f && lastPour!=(int)(4*t))
                {
                    lastPour=(int)(4*t);
                    if(pour) gardenAudio.PlayOneShot(pour,.29f);
                }
                WaterJets(false,held.TransformPoint(CanRose),RootPoint+hero.right*(.21f-.42f*sweep),t*duration,jet);
                yield return null;
            }
            hamza.Crouch(0);
            hamza.ResetPose();
            hand.localPosition=GripOffset;
            hand.localRotation=Quaternion.identity;
            Equip(Tool.Hand);
            foreach(var line in streams) line.enabled=false;
            foreach(var particle in flecks) particle.gameObject.SetActive(false);
            tree.localRotation=Quaternion.identity;
            if(wasFirst) ToggleCamera();
            Checkpoint(TaskId.Visit);
            Celebrate();
            yield return Lesson(5,2.35f);
        }
    }
}
