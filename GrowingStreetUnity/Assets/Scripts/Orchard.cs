using UnityEngine;
using System.Collections;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        Transform tree,rootBall,earthCap,moisture,plotMarker;
        Mesh youngTree,wiltedTree;
        Transform surplus;
        MeshFilter plantedFig;
        // Overflow is a reversible preview. Only the existing sapling can wilt
        // here, since both seed rows are still below ground.
        Material floodSurface;
        void WaterView()
        {
            // Leave the lower third free for touch controls. Look from the side
            // of the patch so the can and the furrows stay above the card.
            Shot(Plot+new Vector3(-1.43f,2.12f,-1.65f),Plot+new Vector3(-.24f,.22f,-.21f),51);
        }
        void PreviewMoisture(int dose)
        {
            bool flooded=dose==3;
            if(flooded && !wiltedTree)
            {
                wiltedTree=OwnStationMesh(FigTree(true));
                surplus=StreetMesh.Place(tree.parent,OwnStationMesh(
                    Contour("Standing water",.24f,.20f,.005f,"579998","99C6AC")),Vector3.up*.073f);
                floodSurface=new Material(Resources.Load<Shader>("Maadi/BasinWater"));
                surplus.GetComponent<Renderer>().sharedMaterial=floodSurface;
            }
            if(surplus) surplus.gameObject.SetActive(flooded);
            plantedFig.sharedMesh=flooded?wiltedTree:youngTree;
            Dampen(Mathf.Min(1,dose*.5f));
            WaterView();
        }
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
        // From the stem sinus round the right two lobes to the central tip.
        static readonly Vector2[] FigEdge={
            new(0,0),new(.18f,-.09f),new(.43f,-.10f),new(.62f,-.04f),new(.71f,.09f),
            new(.69f,.18f),new(.57f,.25f),new(.36f,.28f),new(.65f,.34f),new(.79f,.46f),
            new(.8f,.61f),new(.72f,.74f),new(.56f,.77f),new(.41f,.72f),new(.21f,.54f),
            new(.27f,.83f),new(.22f,.98f),new(.13f,1.08f),new(0,1.11f)
        };
        static void FigLeaf(StreetMesh mesh,Vector3 joint,Quaternion q,float size,bool pale)
        {
            Vector3 Point(float x,float z)=>joint+q*new Vector3(x*size,
                .091f*Mathf.Sin(3.48f*z)-.18f*x*x+.058f*z+.019f*Mathf.Sin(x*9+z*3),z*size);
            var mid=Point(0,.26f);
            var sun=ColorOf(pale?"88B752":"739F46");
            var shade=ColorOf(pale?"4E8939":"39773F");
            for(int side=-1;side<=1;side+=2)
            {
                for(int face=-1;face<=1;face+=2)
                {
                    int start=mesh.Count;
                    mesh.Vertex(mid,sun);
                    for(int i=0;i<FigEdge.Length;i++)
                    {
                        Vector2 edge=FigEdge[i];
                        mesh.Vertex(Point(side*edge.x,edge.y),Color.Lerp(shade,sun,.29f*edge.y));
                        if(i==0) continue;
                        int k=start+i;
                        if(side==face) mesh.Face(start,k+1,k);
                        else mesh.Face(start,k,k+1);
                    }
                }
                // The veins follow the folds, splitting low like the fingers of a hand.
                foreach(int tip in new[]{4,10,18})
                {
                    if(tip==18 && side<0) continue;
                    Vector2 p=FigEdge[tip];
                    Vector3 end=Point(side*p.x,p.y);
                    var width=Vector3.Cross(end-mid,Vector3.up).normalized*.0042f;
                    var lift=Vector3.up*.003f;
                    mesh.Triangle(mid-width+lift,mid+width+lift,Vector3.Lerp(mid,end,.87f)+lift,ColorOf("91B55A"));
                }
            }
        }

        static Transform Basin(Transform bed,bool damp)
        {
            var m=new StreetMesh();
            const int n=40;
            float[] radius={0,.28f,.54f,.65f,.74f,.82f,.91f,1};
            float[] height={.011f,.009f,.011f,.022f,.053f,.077f,.051f,-.008f};
            string[] earth={"755032","815237","92613C","84512F","95623E","C28A56","AC7245","925634"};
            // The water stains only the recessed well, never a second raised ring.
            for(int ring=0;ring<(damp?4:radius.Length);ring++)
            {
                for(int j=0;j<n;j++)
                {
                    float a=2*Mathf.PI*j/n;
                    float rough=Mathf.Sin(9*a)+.6f*Mathf.Cos(15*a);
                    float d=radius[ring]*(1+.031f*rough);
                    float y=height[ring]+rough*d*.005f;
                    var shade=Color.Lerp(ColorOf(earth[ring]),ColorOf("432719"),
                        .09f*(1+Mathf.Cos(37*j+ring))+(damp?.62f*(1-Ease(d,.46f,.87f)):0));
                    m.Vertex(new Vector3(.368f*d*Mathf.Sin(a),y,.321f*d*Mathf.Cos(a)),shade);
                    if(ring==0) continue;
                    int k=(ring-1)*n+j, next=(ring-1)*n+(j+1)%n;
                    m.Quad(k,k+n,next+n,next);
                }
            }
            return StreetMesh.Place(bed,m.Finish(damp?"Watered basin":"Fig basin"),Vector3.up*SoilHeight);
        }

        static Mesh FigTree(bool wilt=false)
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
            var bend=new Vector3(.044f,.72f,.018f);
            var tip=new Vector3(-.036f,1.61f,.04f);
            Twig(new(0,-.1f,0),bend,.052f);
            Twig(bend,tip,.034f);
            for(int i=0;i<6;i++)
            {
                float u=i/5f;
                var origin=Vector3.Lerp(bend,tip,u);
                var q=Quaternion.Euler(0,137.51f*i+13,0);
                var joint=origin+q*new Vector3(.018f,.082f+.087f*u,.307f-.122f*u);
                Twig(origin,joint,.015f);
                FigLeaf(mesh,joint,q*Quaternion.Euler(wilt?67-10*u:15-34*u,0,16*Mathf.Sin(i*5)),.462f-.084f*u,i%2==0);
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
            earthCap=Basin(bed,false);
            moisture=Basin(bed,true);
            rootBall=FigRoots(bed,Vector3.up*BulbHeight);
            for(int i=0;i<crumbs.Length;i++)
                crumbs[i]=Ball(bed,"Loose earth",Vector3.zero,new(.078f+.016f*(i%3),.046f+.015f*(i%2),.084f),
                    i%2==0?"936441":"755039");
            ShapeLooseSoil();
            tree=StreetMesh.Place(bed,youngTree,Vector3.up*FigHeight);
            plantedFig=tree.GetComponent<MeshFilter>();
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
            // Keep the berm in place as the wet front spreads.
            moisture.localScale=new(fraction,1,fraction);
            moisture.localPosition=Vector3.up*(SoilHeight+.002f);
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
                bool pouring=story.drainLesson && step==TaskId.Irrigate;
                if(pouring)
                {
                    yield return DayPrompt(DayPanel.Water);
                    WaterView();
                }
                yield return ActOut(action,target);
                if(pouring) storyCamera=false;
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
            // Keep the feet outside the timber until the knees have tucked.
            // Roll from the hip on top of the duvet, without floor IK pulling
            // the soles through the mattress as the body turns horizontal.
            Vector3 edge=Bedroom.Bed+new Vector3(.695f,.028f,.16f);
            Vector3 end=Bedroom.Bed+new Vector3(0,.758f,PupilHeight-.69f);
            for(float t=0;t<1;t+=Time.deltaTime/4.57f)
            {
                float sit=Ease(t,0,.17f),tuck=Ease(t,.17f,.29f),rest=Ease(t,.27f,.49f);
                var side=Quaternion.Euler(0,90,0);
                hero.rotation=Quaternion.Slerp(initial,side,sit);
                if(tuck==0)
                {
                    Vector3 previous=hero.position;
                    hero.position=Vector3.Lerp(start,edge,sit);
                    hamza.Travel(hero.position-previous,0,levelPatio:true);
                }
                else
                {
                    float hip=.71f*PupilHeight/1.5625f;
                    var contact=Bedroom.Bed+new Vector3(.40f,.742f,.14f);
                    Vector3 support=Vector3.Lerp(edge+Vector3.up*hip,contact,tuck);
                    Vector3 pivot=Vector3.Lerp(support,end+Vector3.back*hip,rest);
                    hero.rotation=Quaternion.Euler(0,90*(1-rest),0)*Quaternion.Euler(-90*rest,0,0);
                    hero.position=pivot-hero.up*hip;
                    hamza.RestOnBed(tuck,rest);
                }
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

        void InspectCrop(float days)
        {
            // Shoot from the outside of each row. Neither the watering can nor
            // the taller fig crosses the line of sight to the growing tips.
            bool rocket=days<10;
            var row=Plot+new Vector3(-.73f,.064f,rocket?.481f:.095f);
            float growth=Ease(days,15,50);
            var aim=row+Vector3.up*(rocket?.04f:.068f+.291f*growth);
            var offset=rocket?new Vector3(.042f,.359f,.505f):
                new Vector3(-.045f,.35f+.12f*growth,-.512f-.725f*growth);
            Shot(aim+offset,aim,46);
        }

        bool weeksCue;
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
            weeksCue=story.drainLesson;
            float duration=story.drainLesson?14:9.4f;
            for(float t=0;t<1;t+=Time.deltaTime/duration)
            {
                filmTime=t;
                if(story.drainLesson) SyncRows(true,t);
                float week=Mathf.Repeat(t*4,1);
                float days=CropDay(t);
                bool insert=story.drainLesson && days>=3 && days<81;
                if(insert)
                {
                    SetDaylight(.04f+.044f*Mathf.Sin(week*Mathf.PI));
                    InspectCrop(days);
                }
                else
                {
                    SetDaylight(story.drainLesson?0:Mathf.InverseLerp(.36f,1,week));
                    var orbit=hero.rotation*Quaternion.Euler(0,64+t*49,0)*Vector3.forward;
                    Shot(Plot+orbit*(2.64f+t*.46f)+Vector3.up*(1.23f+.53f*t),
                        RootPoint+Vector3.up*(.42f+.44f*t)-hero.forward*.39f,49);
                }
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
            weeksCue=false;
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
            if(DayOneDone)
            {
                ReturnFromWeeks();
                Shot(Plot+new Vector3(-2.6f,1.86f,-3.4f),Plot+new Vector3(-.63f,.57f,-.25f),46);
            }
            Celebrate();
            yield return Lesson(5,2.35f);
        }
    }
}
