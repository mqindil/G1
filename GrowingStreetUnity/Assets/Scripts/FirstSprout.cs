using System.Collections;
using UnityEngine;
using static GrowingStreet.CourtyardArt;

namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        // These short activities share the enclosing action's checkpoint.
        // Quitting halfway through always resumes before the activity.
        enum DayPanel { None, Drain, Saeed, Omar, Order, Seeds, Water }
        DayPanel dayPanel;
        int dayIndex,dayRevision,paintedDay;
        bool dayRetry,orderHint;
        static float HintWait(int grade)=>grade<=2?6f:grade<=4?12f:float.PositiveInfinity;
        float orderIdle;
        void TickOrderHint(float dt)
        {
            if(dayPanel!=DayPanel.Order || orderHint || dayRetry || applicationPaused) return;
            orderIdle+=dt;
            if(orderIdle<HintWait(confirmedGrade)) return;
            orderHint=true;
            dayRevision++;
        }
        static readonly string[] OrderKeys={"Loosen","MakeHole","PlantFig","HideRoots"};
        static readonly string[] SeedKeys={"BeansRow","RocketRow"};
        static readonly string[] WetKeys={"DryBed","AddWater","MoistBed","DrainBed"};
        static readonly int[] OrderSlots={2,0,3,1};
        string DayLine=>dayPanel switch
        {
            DayPanel.Drain=>dayRetry?"WaterBlocked":"LeakAlert",
            DayPanel.Saeed=>"SaeedChallenge",
            DayPanel.Omar=>"OmarPromise",
            DayPanel.Order=>dayRetry?"TryOrder":"NextPlantStep",
            DayPanel.Seeds=>SeedKeys[dayIndex],
            DayPanel.Water=>WetKeys[dayIndex],
            _=>null
        };

        // Aim across both furrows. The gameplay camera still owns the strokes.
        void FrameRows()=>Shot(Plot+new Vector3(-.47f,1.84f,-.52f),
            Plot+new Vector3(-.47f,.025f,.035f),52);

        IEnumerator DayPrompt(DayPanel panel)
        {
            dayIndex=0;
            dayRetry=orderHint=false;
            orderIdle=0;
            bool frameRows=panel is DayPanel.Order or DayPanel.Seeds or DayPanel.Water;
            if(frameRows) FrameRows();
            dayPanel=panel;
            dayRevision++;
            touchButtons.Clear();
            buttons.Clear();
            try
            {
                while(dayPanel!=DayPanel.None)
                {
                    yield return null;
                    TickOrderHint(Time.deltaTime);
                }
            }
            finally
            {
                dayPanel=DayPanel.None;
                if(frameRows) storyCamera=false;
                dayRevision++;
                touchButtons.Clear();
                buttons.Clear();
            }
        }

        void AnswerDay(int input)
        {
            if(applicationPaused || paintedDay!=dayRevision || dayPanel==DayPanel.None) return;
            dayRevision++;
            touchButtons.Clear();
            buttons.Clear();
            dayRetry=orderHint=false;
            orderIdle=0;
            switch(dayPanel)
            {
                case DayPanel.Drain:
                    if(input!=1) { dayRetry=true; return; }
                    break;
                case DayPanel.Order:
                    if(input!=dayIndex) { dayRetry=true; return; }
                    if(++dayIndex<OrderKeys.Length) return;
                    break;
                case DayPanel.Seeds:
                    if(input!=dayIndex) return;
                    SyncRows(true,0,dayIndex+1);
                    if(++dayIndex<2) return;
                    break;
                case DayPanel.Water:
                    // A dose changes the preview only. Commit water once, on stop.
                    if(dayIndex==3) { dayIndex=1; return; }
                    if(input==0) { dayIndex++; return; }
                    if(dayIndex!=2) return;
                    break;
            }
            dayPanel=DayPanel.None;
        }

        Transform drainSet,drainValve,drainLeak,drainPlug;
        void SyncDrain()
        {
            bool show=onMission && story.drainLesson && Step>=TaskId.Garden && !duel;
            if(show && !drainSet)
            {
                drainSet=Group(transform,"Garden drain",Pool);
                var iron=new StreetMesh();
                iron.Board(0,.048f,0,.49f,.04f,.38f,"354448");
                for(int i=-4;i<=4;i++) iron.Board(i*.051f,.079f,0,.022f,.026f,.36f,"8B9B8B");
                foreach(int side in new[]{-1,1}) iron.Board(0,.079f,side*.18f,.49f,.028f,.03f,"849087");
                StreetMesh.Place(drainSet,OwnStationMesh(iron.Finish("Slotted drain")),Vector3.zero);
                drainPlug=Group(drainSet,"Trapped leaves",Vector3.zero);
                for(int i=0;i<6;i++)
                    Ball(drainPlug,"Leaf",new Vector3(.07f*(i%3-1),.105f+i*.004f,.08f*(i%2)-.04f),
                        new Vector3(.135f,.022f,.071f),i%2==0?"AF6539":"C39741").localRotation=Quaternion.Euler(0,i*59,0);
                var stem=new Vector3(-.37f,.35f,.15f);
                Rod(drainSet,stem-Vector3.up*.33f,stem,.035f,"346655");
                Rod(drainSet,stem,stem+Vector3.right*.19f,.033f,"B98A48");
                Rod(drainSet,stem,stem+Vector3.up*.055f,.02f,"936642");
                drainValve=Box(drainSet,"Valve handle",stem.x,.42f,stem.z,.21f,.039f,.063f,"CD5033");
                drainLeak=Group(drainSet,"Leak",stem+Vector3.right*.19f);
                Rod(drainLeak,Vector3.zero,new Vector3(.025f,-.27f,0),.013f,"88D9E5");
                for(int i=0;i<3;i++)
                    Ball(drainLeak,"Spray",new(.025f*i,-.24f,.027f*(i-1)),new(.019f,.04f,.019f),"ADE6E0");
            }
            if(drainSet) drainSet.gameObject.SetActive(show);
        }

        // Spend the first third of the 14-second montage on emergence, then
        // turn the calendar faster. The date label uses this same clock.
        static float CropDay(float t)=>t<=.36f?t*(12f/.36f):12+72*Mathf.InverseLerp(.36f,1,t);

        // Half widths from petiole to tip. Each blade folds about a raised vein.
        static readonly float[] FigEdge={.04f,.72f,.89f,.84f,.49f,.95f,1,.92f,.33f,.46f,.39f,.25f,.015f};
        static readonly float[] OvalEdge={.05f,.63f,.92f,1,.92f,.68f,.04f};
        static readonly float[] RocketEdge={.055f,.08f,.65f,.18f,.85f,.22f,.98f,.32f,.91f,1,.7f,.05f};
        static void Blade(StreetMesh m,Vector3 at,Vector3 axis,Vector3 wing,float[] shape,string green,string vein)
        {
            int start=m.Count;
            Color dark=ColorOf(green),light=ColorOf(vein);
            for(int j=0;j<shape.Length;j++)
            {
                float t=(float)j/(shape.Length-1);
                var arch=Vector3.up*(wing.magnitude*Mathf.Sin(t*Mathf.PI));
                var p=at+axis*t+arch*.35f;
                var spread=wing*shape[j];
                m.Vertex(p-spread,Color.Lerp(dark,light,.16f*t));
                m.Vertex(p+arch*.19f,Color.Lerp(light,dark,.36f*t));
                m.Vertex(p+spread,Color.Lerp(dark,light,.23f+.22f*t));
                if(j==0) continue;
                for(int side=0;side<2;side++)
                {
                    int k=start+(j-1)*3+side;
                    m.Quad(k,k+3,k+4,k+1);
                }
            }
            // Separate back vertices keep opposite normals from cancelling.
            int back=m.Count;
            for(int j=0;j<shape.Length;j++)
            {
                float t=(float)j/(shape.Length-1);
                var arch=Vector3.up*(wing.magnitude*Mathf.Sin(t*Mathf.PI));
                var p=at+axis*t+arch*.35f;
                var spread=wing*shape[j];
                m.Vertex(p-spread,dark);
                m.Vertex(p+arch*.19f,Color.Lerp(light,dark,.65f));
                m.Vertex(p+spread,dark);
                if(j==0) continue;
                for(int side=0;side<2;side++)
                {
                    int k=back+(j-1)*3+side;
                    m.Quad(k+1,k+4,k+3,k);
                }
            }
        }

        static void Stem(StreetMesh m,Vector3 a,Vector3 b,float radius,string shade,string sun)
        {
            var q=Quaternion.FromToRotation(Vector3.up,b-a);
            for(int j=0;j<6;j++)
            {
                var d=q*Quaternion.Euler(0,j*60,0)*Vector3.right*radius;
                var e=q*Quaternion.Euler(0,j*60+60,0)*Vector3.right*radius;
                m.Panel(a+d,a+e,b+e*.73f,b+d*.73f,ColorOf(j<3?shade:sun));
            }
        }

        static void Crop(StreetMesh leaves,StreetMesh shoots,StreetMesh pods,Vector3 root,int i,bool fava)
        {
            var up=Vector3.up;
            var crown=root+up*(fava?.068f:.031f);
            Stem(shoots,root,crown,.005f,"60893A","98B840");
            for(int j=0;j<2;j++)
            {
                var q=Quaternion.Euler(0,117*i+180*j,0);
                Blade(shoots,crown,q*new Vector3(0,.02f,.038f),q*Vector3.right*.016f,OvalEdge,"81A943","C4D96B");
            }
            if(!fava)
            {
                for(int j=0;j<8;j++)
                {
                    var q=Quaternion.Euler(0,71*i+137.51f*j,0);
                    Blade(leaves,root,q*new Vector3(0,.039f+j*.013f,.157f-.01f*j),
                        q*Vector3.right*.032f,RocketEdge,j%2==0?"63952E":"80AC39","C0D967");
                }
                return;
            }
            float h=.33f+.033f*(i%3);
            Stem(leaves,root,root+up*h,.014f,"50813E","85A85B");
            for(int j=0;j<4;j++)
            {
                var fork=root+up*(h*(.36f+.21f*j));
                var q=Quaternion.Euler(0,44*i+93*j,0);
                for(int side=-1;side<=1;side+=2)
                    Blade(leaves,fork,q*new Vector3(.025f,.043f,.114f*side),q*Vector3.right*.043f,
                          OvalEdge,j%2==0?"397D50":"4C8C53","91BF74");
            }
            var node=root+up*(h*.54f);
            var bend=node+new Vector3(.028f,-.045f,-.042f);
            Stem(pods,node,bend,.014f,"75983D","ADD055");
            Stem(pods,bend,bend+new Vector3(.012f,-.078f,-.008f),.018f,"75983D","ADD055");
        }

        readonly Transform[] plantedRows=new Transform[2],rowLeaves=new Transform[2],rowShoots=new Transform[2];
        Transform favaPods;
        void BuildRow(int row)
        {
            bool fava=row==0;
            var soil=new StreetMesh();
            var shoots=new StreetMesh();
            var leaves=new StreetMesh();
            var pods=new StreetMesh();
            var offset=Plot+new Vector3(-.73f,.04f,.095f+row*.386f);
            for(int i=0;i<7;i++)
            {
                float x=.101f*(i-3);
                float left=x-.051f;
                for(int band=0;band<4;band++)
                {
                    Vector3 Ridge(float u,int side)
                    {
                        float d=(side-2)*.5f;
                        return new(u,.034f*(1-d*d)-.013f+.007f*Mathf.Cos(29*u),d*(.141f+.012f*Mathf.Sin(34*u)));
                    }
                    soil.Panel(Ridge(left,band),Ridge(left,band+1),Ridge(left+.102f,band+1),Ridge(left+.102f,band),
                        ColorOf(band==1?"94613F":band==2?"805233":"603F2C"));
                }
                // Small seed impressions remain in the furrow after covering.
                var spot=new Vector3(x,.021f+.007f*Mathf.Cos(29*x),.009f*Mathf.Sin(i*5));
                Stem(soil,spot-Vector3.up*.004f,spot+Vector3.up*.005f,fava?.021f:.012f,"593821","AC7441");
                if(i%2==0) Crop(leaves,shoots,pods,new Vector3(x,0,spot.z),i,fava);
            }
            var bed=plantedRows[row]=StreetMesh.Place(transform,OwnStationMesh(soil.Finish(fava?"Fava":"Rocket")),offset);
            Transform Layer(StreetMesh m,string label)=>StreetMesh.Place(bed,OwnStationMesh(m.Finish(label)),Vector3.up*.013f);
            rowShoots[row]=Layer(shoots,"First shoots");
            rowLeaves[row]=Layer(leaves,fava?"Paired leaflets":"Rocket rosettes");
            if(fava) favaPods=Layer(pods,"Developing pods");
        }

        void SyncRows(bool show,float time,int count=2)
        {
            float days=CropDay(time);
            for(int row=0;row<2;row++)
            {
                bool active=show && row<count && onMission;
                if(active && !plantedRows[row]) BuildRow(row);
                if(!plantedRows[row]) continue;
                plantedRows[row].gameObject.SetActive(active);
                if(!active) continue;
                bool fava=row==0;
                float emergence=fava?10:4;
                float firstLeaf=fava?15:8;
                float growth=Ease(days,firstLeaf,fava?58:27);
                var shoot=rowShoots[row];
                shoot.gameObject.SetActive(days>=emergence && growth<.25f);
                shoot.localScale=new Vector3(1,Mathf.Lerp(.3f,1,Ease(days,emergence,firstLeaf)),1);
                rowLeaves[row].gameObject.SetActive(days>=firstLeaf);
                // Preserve seed spacing as stems rise instead of scaling the whole bed to its centre.
                float height=Mathf.Lerp(fava?.15f:.35f,1,growth);
                rowLeaves[row].localScale=new Vector3(1,height,Mathf.Lerp(.49f,1,growth));
                if(fava) favaPods.gameObject.SetActive(days>=68);
            }
        }
    }
}
