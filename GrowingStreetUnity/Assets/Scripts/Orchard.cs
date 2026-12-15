using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        Transform tree,rootBall,earthCap,moisture,plotMarker;
        Mesh youngTree;
        static readonly Vector3 RootPoint=Plot+Vector3.up*.298f;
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

        void BuildOrchard()
        {
            youngTree=FigTree();
            var bed=Group(transform,"Fig tree bed",Plot);
            var soil=Group(bed,"Stone ring",Vector3.zero);
            for(int i=0;i<16;i++)
            {
                Quaternion rot=Quaternion.Euler(0,22.5f*i,0);
                var a=rot*Vector3.forward*.68f;
                Box(soil,"Front stone",a.x,.116f,a.z,.258f,.232f,.135f,i%2==0?"C69062":"D6AB82")
                    .localRotation=rot;
                var b=rot*Vector3.forward*.427f;
                Box(soil,"Soil",b.x,.151f,b.z,.249f,.271f,.426f,"825E42").localRotation=rot;
            }
            BakeBlocks(soil);
            // Include the stone rim in the reach sweep.
            Shape(bed,"Recess base",PrimitiveType.Cylinder,new(0,.076f,0),new(1.49f,.076f,1.49f),"664630",true);
            earthCap=Shape(bed,"Soil",PrimitiveType.Cylinder,new(0,.221f,0),new(.49f,.066f,.49f),"855C42");
            moisture=Shape(bed,"Wet earth",PrimitiveType.Cylinder,new(0,.289f,0),new(1.12f,.003f,1.12f),"563A2A");
            rootBall=Ball(bed,"Root ball",new(0,.226f,0),new(.32f,.171f,.32f),"4F392A");
            tree=StreetMesh.Place(bed,youngTree,Vector3.up*.298f);
            plotMarker=Group(bed,"Site guide",Vector3.zero);
            for(int i=0;i<12;i++)
            {
                Quaternion rot=Quaternion.Euler(0,i*30,0);
                var p=rot*Vector3.forward*.55f;
                Box(plotMarker,"Chalk",p.x,.296f,p.z,.192f,.01f,.021f,"FFE59B").localRotation=rot;
            }
        }

        void ShowTree()
        {
            bool planted=Step>=TaskId.Cover;
            tree.gameObject.SetActive(planted);
            rootBall.gameObject.SetActive(Step==TaskId.Cover);
            earthCap.gameObject.SetActive(Step<TaskId.Place || Step>TaskId.Cover);
            moisture.gameObject.SetActive(Step>=TaskId.Home);
            plotMarker.gameObject.SetActive(Step==TaskId.Dig || Step==TaskId.PlantKit);
            float growth=story.Restored?.79f+.069f*story.delivered+.06f*StreetProgress:
                Step==TaskId.Visit?.343f:.334f;
            tree.localScale=Vector3.one*growth;
        }

        IEnumerator TreeWork(TaskId step)
        {
            bool fill=step==TaskId.Fill;
            Vector3 target=fill?Tap:Plot;
            chosen=fill?3:1;
            yield return SettleAt(target,fill);
            // Test the front of the blue fountain, never the sealed trolley.
            if(fill?!ClearToWork(target,true):Flat(hero.position,target)>1.09f)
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
                    hamza.Crouch(bend);
                    hamza.Chest.localRotation=Quaternion.Euler(42*bend,-13*bend,0);
                    var rest=first?FirstGrip():hero.TransformPoint(GripOffset);
                    hand.SetPositionAndRotation(Vector3.Lerp(rest,RootPoint+Vector3.up*.13f-hero.forward*.09f,bend),hero.rotation);
                    if(!first) FitTool();
                    cutting.position=Vector3.Lerp(hand.position-Vector3.up*.09f,RootPoint,f*f)+Vector3.up*(.09f*Mathf.Sin(f*Mathf.PI));
                    yield return null;
                }
                cutting.localPosition=Vector3.down*.09f;
                hamza.Crouch(0);
                hamza.Chest.localRotation=Quaternion.identity;
                workCamera=0;
            }
            else
            {
                var action=step switch { TaskId.Dig=>Act.Dig,TaskId.Cover=>Act.Cover,TaskId.Fill=>Act.Fill,_=>Act.Water };
                yield return ActOut(action,target);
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
            yield return SettleAt(Plot,false);
            CreateEffects();
            Equip(Tool.Can);
            // Keep the grip under the same reach solver as interactive watering.
            var rest=hero.TransformPoint(GripOffset);
            int lastPour=-1;
            for(float t=0;t<1;t+=Time.deltaTime/9.4f)
            {
                filmTime=t;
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
                WaterJets(false,held.TransformPoint(CanRose),RootPoint+hero.right*(.21f-.42f*sweep),t*9.4f,jet);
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
